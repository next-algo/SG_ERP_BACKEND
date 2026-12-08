using ERP.Common;
using ERP.Service;

namespace ERP.BankReceiver
{
    /// <summary>
    /// Every minute, stores the notifications that were parked on disk while the database was down.
    /// A file is deleted only after the service has written its row (whatever the outcome - accepted,
    /// unmatched or rejected); while the database still fails, the file stays and is tried again.
    /// </summary>
    public class SpoolReplayService : BackgroundService
    {
        private static readonly TimeSpan INTERVAL = TimeSpan.FromMinutes(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly NotificationSpool _spool;
        private readonly ILogger<SpoolReplayService> _logger;

        public SpoolReplayService(IServiceScopeFactory scopeFactory, NotificationSpool spool, ILogger<SpoolReplayService> logger)
        {
            _scopeFactory = scopeFactory;
            _spool = spool;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ReplayAll(stoppingToken);

                try { await Task.Delay(INTERVAL, stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }

        private async Task ReplayAll(CancellationToken stoppingToken)
        {
            foreach (var _file in _spool.Pending())
            {
                if (stoppingToken.IsCancellationRequested) return;

                NotificationSpool.Item? _item;
                try
                {
                    _item = await _spool.Read(_file);
                }
                catch (Exception ex)
                {
                    //A damaged file is set aside, not retried forever - someone has to look at it.
                    _logger.LogError(ex, "Spooled notification {File} is unreadable; renamed to .bad", Path.GetFileName(_file));
                    File.Move(_file, Path.ChangeExtension(_file, ".bad"));
                    continue;
                }

                if (_item == null) continue;

                try
                {
                    using var _scope = _scopeFactory.CreateScope();
                    var _service = _scope.ServiceProvider.GetRequiredService<IBankAlfalahQRService>();

                    var _response = await _service.ProcessNotification(_item.Body, _item.RemoteIp, _item.ReceivedAtUtc, BAFL_QR.SOURCE_RECEIVER_SPOOL);

                    File.Delete(_file);
                    _logger.LogInformation("Spooled notification {File} stored: {Code} {Description}",
                                           Path.GetFileName(_file), _response.StatusCode, _response.StatusDescription);
                }
                catch (Exception ex)
                {
                    if (!await DatabaseReachable())
                    {
                        //Database still unreachable - stop this round, keep the order, try again next minute.
                        _logger.LogWarning(ex, "Spool replay paused, {Count} notification(s) waiting", _spool.PendingCount());
                        return;
                    }

                    //The database answers but this one still fails - set it aside so it does not block the rest.
                    _logger.LogError(ex, "Spooled notification {File} fails with the database up; renamed to .failed", Path.GetFileName(_file));
                    File.Move(_file, Path.ChangeExtension(_file, ".failed"));
                }
            }
        }

        private async Task<bool> DatabaseReachable()
        {
            try
            {
                using var _scope = _scopeFactory.CreateScope();
                return await _scope.ServiceProvider.GetRequiredService<ERP.Repository.DbContext>().Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }
    }
}
