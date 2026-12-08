using ERP.Common;
using System.Diagnostics;
using System.Text;

namespace ERP.Service
{
    /// <summary>
    /// Builds att2000.mdb — the Access database of the old ZKTeco Attendance Management software —
    /// from attendance logs, so HR can open them there. A copy of the empty template
    /// (Templates/att2000_template.mdb: the old database's tables and settings, no people, punches or
    /// fingerprints) is filled by Templates/att2000_fill.ps1 through the Jet 4.0 engine that ships with
    /// Windows. Jet is 32-bit only, hence the 32-bit PowerShell; nothing has to be installed.
    /// </summary>
    internal static class Att2000Export
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

        public static async Task<byte[]> Build(List<Att2000PunchVM> punches)
        {
            var _templates = Path.Combine(AppContext.BaseDirectory, "Templates");
            var _template = Path.Combine(_templates, "att2000_template.mdb");
            var _script = Path.Combine(_templates, "att2000_fill.ps1");
            if (!File.Exists(_template) || !File.Exists(_script))
                throw new Exception("The att2000 template is missing on the server.");

            var _powerShell = PowerShell32();
            if (_powerShell == null)
                throw new Exception("The att2000 file can only be made on a Windows server (it uses the database engine built into Windows).");

            var _work = Path.Combine(Path.GetTempPath(), "att2000_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_work);
            try
            {
                var _mdb = Path.Combine(_work, "att2000.mdb");
                var _input = Path.Combine(_work, "punches.txt");
                File.Copy(_template, _mdb);
                await File.WriteAllLinesAsync(_input, Lines(punches), new UTF8Encoding(false));

                var _start = new ProcessStartInfo(_powerShell)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                foreach (var _arg in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass",
                                             "-File", _script, "-Mdb", _mdb, "-InputFile", _input })
                    _start.ArgumentList.Add(_arg);

                using var _process = Process.Start(_start) ?? throw new Exception("Could not start the att2000 builder.");
                var _out = _process.StandardOutput.ReadToEndAsync();
                var _err = _process.StandardError.ReadToEndAsync();
                using var _cts = new CancellationTokenSource(Timeout);
                try
                {
                    await _process.WaitForExitAsync(_cts.Token);
                }
                catch (OperationCanceledException)
                {
                    try { _process.Kill(true); } catch { }
                    throw new Exception("Making the att2000 file took too long. Narrow the dates or pick a machine.");
                }

                var _output = (await _out).Trim();
                if (_process.ExitCode != 0 || !_output.Contains("OK"))
                {
                    var _why = (await _err).Trim().Split('\n').FirstOrDefault(x => x.Trim().Length > 0)?.Trim();
                    throw new Exception("Could not make the att2000 file" + (string.IsNullOrEmpty(_why) ? "." : ": " + _why));
                }

                return await File.ReadAllBytesAsync(_mdb);
            }
            finally
            {
                try { Directory.Delete(_work, true); } catch { }
            }
        }

        /// <summary>The 32-bit PowerShell (SysWOW64 on 64-bit Windows), or null when there is none.</summary>
        private static string? PowerShell32()
        {
            if (!OperatingSystem.IsWindows())
                return null;
            var _windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            var _path = Environment.Is64BitOperatingSystem
                ? Path.Combine(_windows, "SysWOW64", "WindowsPowerShell", "v1.0", "powershell.exe")
                : Path.Combine(_windows, "System32", "WindowsPowerShell", "v1.0", "powershell.exe");
            return File.Exists(_path) ? _path : null;
        }

        /// <summary>The fill script's input: machines, then employees, then punches (see att2000_fill.ps1).</summary>
        private static IEnumerable<string> Lines(List<Att2000PunchVM> punches)
        {
            var _rows = punches.Where(x => x.EmpNo.HasValue && x.Timestamp.HasValue).ToList();

            // The old software numbers its machines; ours are "001", "002", … → 1, 2, …
            var _machineNo = new Dictionary<string, int>();
            var _next = 900;
            foreach (var m in _rows.Select(x => x.MachineId ?? "").Distinct())
                _machineNo[m] = int.TryParse(m, out var n) && n > 0 ? n : _next++;

            foreach (var m in _rows.GroupBy(x => x.MachineId ?? ""))
            {
                var _first = m.First();
                yield return string.Join('\t', "M", _machineNo[m.Key], Clean(_first.MachineName ?? m.Key, 20), Clean(_first.SerialNumber, 20));
            }

            foreach (var e in _rows.GroupBy(x => x.EmpNo!.Value))
            {
                var _name = e.Select(x => x.EmployeeName).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
                yield return string.Join('\t', "U", e.Key, e.Key, Clean(_name ?? e.Key.ToString(), 40));
            }

            foreach (var p in _rows)
            {
                var _machine = _machineNo[p.MachineId ?? ""];
                yield return string.Join('\t', "P", p.EmpNo, p.Timestamp!.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    CheckType(p.AttendanceState), p.VerifyMode, _machine.ToString(), Clean(p.SerialNumber, 20));
            }
        }

        // ZKTeco states: 0 check in, 1 check out, 2 break out, 3 break in, 4 overtime in, 5 overtime out.
        private static string CheckType(int? state) => state is 1 or 2 or 5 ? "O" : "I";

        private static string Clean(string? value, int max)
        {
            var _v = (value ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();
            return _v.Length > max ? _v[..max] : _v;
        }
    }
}
