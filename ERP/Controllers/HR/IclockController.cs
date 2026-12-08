using ERP.Common;
using ERP.Common.Helper;
using ERP.Service;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// ZKTeco ADMS (PUSH / iclock) receiver. ADMS devices push punches here directly — no laptop or
    /// relay service in between. The device path is fixed by firmware (always /iclock/...), only
    /// host + port are set on the device, so this controller must live at the site root.
    ///
    /// Identity: every request carries ?SN=&lt;device serial&gt;. A machine is accepted only when HR has
    /// registered that SerialNumber on an active Machine — that SN whitelist is the only guard,
    /// since devices cannot send auth headers.
    ///
    /// Delivery guarantee: the device keeps every punch in its own memory and only advances its
    /// upload pointer when we answer "OK: n". So "OK" is sent ONLY after the punches are committed
    /// (same Insert pipeline as relay machines: EmpNo mapping, dedup, daily-record rollup). Any
    /// failure — or an unregistered SN — returns non-OK and the device simply re-sends later,
    /// including the whole backlog after an internet outage.
    /// </summary>
    [Route("iclock")]
    [ApiController]
    [AllowAnonymous]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class IclockController : ControllerBase
    {
        private readonly IAttendanceRecordService _attendanceRecordService;
        private readonly IMachineService _machineService;
        private readonly ILogger<IclockController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        // Device polls getrequest every few seconds; stamp the heartbeat at most once a minute per
        // machine so the Machines table isn't written on every poll.
        private static readonly ConcurrentDictionary<string, DateTime> _lastHeartbeatStamp = new();

        // Machines already asked for their history since the app started (see QueueHistoryBackfill).
        private static readonly ConcurrentDictionary<string, bool> _historyRequested = new();

        // A machine that has never delivered a punch is asked for this much history on first contact.
        private const int FirstContactHistoryMonths = 24;
        private static readonly TimeSpan HeartbeatThrottle = TimeSpan.FromSeconds(60);

        // Pakistan Standard Time (UTC+5). Device clock is local; punches are stored as device-local.
        private const int DeviceTimeZone = 5;

        /// <summary>
        /// Iclock Controller
        /// </summary>
        /// <param name="attendanceRecordService"></param>
        /// <param name="machineService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public IclockController(IAttendanceRecordService attendanceRecordService, IMachineService machineService, ILogger<IclockController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _attendanceRecordService = attendanceRecordService;
            _machineService = machineService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Handshake. Device asks for its upload options on boot / reconnect.
        /// GET /iclock/cdata?SN=...&amp;options=all
        /// </summary>
        [HttpGet("cdata")]
        public async Task<IActionResult> Handshake([FromQuery(Name = "SN")] string? sn)
        {
            var _machine = await FindMachine(sn);
            if (_machine == null)
                return Text("UNKNOWN DEVICE");

            await StampHeartbeat(_machine.MachineId!, force: true);
            QueueHistoryBackfill(_machine);

            var _options = new StringBuilder()
                .Append("GET OPTION FROM: ").Append(sn).Append("\r\n")
                .Append("ATTLOGStamp=None\r\n")          // let the device resume from its own pointer
                .Append("OPERLOGStamp=9999\r\n")         // operation logs not needed
                .Append("ATTPHOTOStamp=None\r\n")
                .Append("ErrorDelay=30\r\n")             // retry after 30s when we answer non-OK
                .Append("Delay=10\r\n")                  // getrequest poll interval (seconds)
                .Append("TransTimes=00:00;14:05\r\n")
                .Append("TransInterval=1\r\n")
                .Append("TransFlag=TransData AttLog\r\n")
                .Append("TimeZone=").Append(DeviceTimeZone).Append("\r\n")
                .Append("Realtime=1\r\n")                // push each punch immediately
                .Append("Encrypt=None");

            return Text(_options.ToString());
        }

        /// <summary>
        /// Data upload. table=ATTLOG carries punches, one per line, tab-separated:
        /// PIN \t yyyy-MM-dd HH:mm:ss \t Status \t VerifyMode \t WorkCode \t ...
        /// Other tables (options, OPERLOG, ATTPHOTO, ...) are acknowledged and ignored.
        /// </summary>
        [HttpPost("cdata")]
        public async Task<IActionResult> Upload([FromQuery(Name = "SN")] string? sn, [FromQuery] string? table)
        {
            using var _reader = new StreamReader(Request.Body, Encoding.UTF8);
            var _body = await _reader.ReadToEndAsync();

            var _machine = await FindMachine(sn);
            if (_machine == null)
                return Text("UNKNOWN DEVICE"); // non-OK: device keeps the data and re-sends once registered

            await StampHeartbeat(_machine.MachineId!);

            if (!string.Equals(table, "ATTLOG", StringComparison.OrdinalIgnoreCase))
                return Text("OK");

            var _lines = _body.Split('\n')
                              .Select(x => x.Trim('\r', ' '))
                              .Where(x => x.Length > 0)
                              .ToList();

            var _bulk = new AttendanceLogBulkVM
            {
                MachineId = _machine.MachineId,
                UserName = "MACHINE-" + _machine.MachineId,
            };

            foreach (var _line in _lines)
            {
                var _punch = ParseAttLogLine(_line);
                if (_punch == null)
                {
                    // Acknowledged anyway (counted in OK below) — a line we can never parse would
                    // otherwise block the device's upload queue forever.
                    _logger.LogWarning("ADMS {SN}: skipped unparseable ATTLOG line: {Line}", sn, _line);
                    continue;
                }
                _bulk.Punches.Add(_punch);
            }

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path + HttpContext.Request.QueryString,
                Data = _body,
                TransactionMode = TransactionMode.CREATE,
                Username = "ADMS-" + _machine.MachineId,
            };

            try
            {
                if (_bulk.Punches.Count > 0)
                    await _attendanceRecordService.Insert(_bulk);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Text("OK: " + _lines.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                // Non-OK + 500: nothing was committed (Insert is transactional), device re-sends.
                return StatusCode(StatusCodes.Status500InternalServerError, "ERROR");
            }
        }

        /// <summary>
        /// Command poll (every Delay seconds). Doubles as the device heartbeat. Hands out one queued
        /// command per poll (e.g. a history backfill), otherwise "OK".
        /// </summary>
        [HttpGet("getrequest")]
        public async Task<IActionResult> GetRequest([FromQuery(Name = "SN")] string? sn)
        {
            var _machine = await FindMachine(sn);
            if (_machine == null)
                return Text("OK");

            await StampHeartbeat(_machine.MachineId!);

            var _command = AdmsCommandQueue.Next(_machine.MachineId!);
            if (_command == null)
                return Text("OK");

            _logger.LogInformation("ADMS {SN}: sending command {Command} ({Left} left)", sn, _command, AdmsCommandQueue.Pending(_machine.MachineId!));
            return Text(_command);
        }

        /// <summary>
        /// Command result report from the device ("ID=..&Return=0&CMD=..."; Return 0 = success).
        /// Logged so a failed backfill is visible; the punches themselves arrive on cdata ATTLOG.
        /// </summary>
        [HttpPost("devicecmd")]
        public async Task<IActionResult> DeviceCmd([FromQuery(Name = "SN")] string? sn)
        {
            using var _reader = new StreamReader(Request.Body, Encoding.UTF8);
            var _body = (await _reader.ReadToEndAsync()).Trim();
            if (_body.Contains("Return=0"))
                _logger.LogInformation("ADMS {SN}: command result {Result}", sn, _body);
            else
                _logger.LogWarning("ADMS {SN}: command failed {Result}", sn, _body);
            return Text("OK");
        }

        /// <summary>
        /// An ADMS device only pushes punches it has not uploaded yet, so history from before it was
        /// switched to ADMS (e.g. while a relay laptop read it) never arrives on its own. Once per app
        /// run per machine, ask for it: everything since the last punch we have (minus a day of
        /// overlap), or FirstContactHistoryMonths if the machine never delivered anything. Re-sent
        /// punches are dropped by the Insert pipeline's dedup.
        /// </summary>
        private void QueueHistoryBackfill(MachineVM machine)
        {
            if (!_historyRequested.TryAdd(machine.MachineId!, true))
                return;

            var _to = DateTime.Now;
            var _from = machine.LastSync.HasValue
                ? machine.LastSync.Value.Date.AddDays(-1)
                : _to.Date.AddMonths(-FirstContactHistoryMonths);

            var _queued = AdmsCommandQueue.EnqueueAttendanceQuery(machine.MachineId!, _from, _to);
            _logger.LogInformation("ADMS {Machine}: queued history backfill {From:yyyy-MM-dd} .. {To:yyyy-MM-dd} ({Count} request(s))",
                machine.MachineId, _from, _to, _queued);
        }

        /// <summary>
        /// Keep-alive some firmware sends during long uploads.
        /// </summary>
        [HttpGet("ping")]
        public IActionResult Ping() => Text("OK");

        private async Task<MachineVM?> FindMachine(string? sn)
        {
            if (string.IsNullOrWhiteSpace(sn))
                return null;

            var _machine = await _machineService.GetBySerialNumber(sn);
            if (_machine == null || _machine.Status != (int)Status.Active)
            {
                _logger.LogWarning("ADMS: request from unregistered/inactive device SN={SN} ({IP})", sn, HttpContext.Connection.RemoteIpAddress);
                return null;
            }

            return _machine;
        }

        private async Task StampHeartbeat(string machineId, bool force = false)
        {
            var _now = DateTime.UtcNow;
            if (!force && _lastHeartbeatStamp.TryGetValue(machineId, out var _last) && _now - _last < HeartbeatThrottle)
                return;

            _lastHeartbeatStamp[machineId] = _now;
            await _machineService.RecordAdmsHeartbeat(machineId);
        }

        private static AttendanceLogPunchVM? ParseAttLogLine(string line)
        {
            var _cols = line.Split('\t');
            if (_cols.Length < 2)
                return null;

            if (!int.TryParse(_cols[0].Trim(), out var _pin))
                return null;

            if (!DateTime.TryParseExact(_cols[1].Trim(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var _timestamp))
                return null;

            return new AttendanceLogPunchVM
            {
                UserId = _pin,                                   // device PIN = employee EmpNo
                Timestamp = _timestamp,                          // device-local time, as relay sends it
                AttendanceState = ColumnInt(_cols, 2),           // 0 = ClockIn, 1 = ClockOut
                VerifyMode = ColumnInt(_cols, 3) ?? 0,           // 1 = fingerprint, 15 = face
                Type = AttandenceType.Machine,
                Source = AttandenceSource.Adms,
            };
        }

        private static int? ColumnInt(string[] cols, int index)
            => cols.Length > index && int.TryParse(cols[index].Trim(), out var _value) ? _value : null;

        private ContentResult Text(string body) => Content(body, "text/plain", Encoding.UTF8);
    }
}
