using ERP.Common;
using Microsoft.AspNetCore.SignalR;

namespace ERP
{
    /// <summary>
    /// Pushes godown feed events over the existing /users hub connection - no extra socket. Each event goes only to
    /// the groups of the godowns the document touches (screens join with UsersHub.JoinGodownFeed), and it carries
    /// just enough for the screen to decide whether to reload its list.
    /// </summary>
    public class GodownFeedNotifier : IGodownFeedNotifier
    {
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly ILogger<GodownFeedNotifier> _logger;

        public GodownFeedNotifier(IHubContext<UsersHub> hubContext, ILogger<GodownFeedNotifier> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public void Publish(GodownFeedEvent feedEvent, IReadOnlyCollection<string> storeCodes)
        {
            var _groups = storeCodes.Select(GodownFeed.GroupOf).ToList();

            var _payload = new
            {
                docType = feedEvent.DocType,
                branchCode = feedEvent.BranchCode,
                number = feedEvent.Number,
                financialYear = feedEvent.FinancialYear,
                action = feedEvent.Action,
                storeCodes,
            };

            //Fire and forget: the save that raised this has already committed and must not wait on SignalR
            _ = Task.Run(async () =>
            {
                try
                {
                    await _hubContext.Clients.Groups(_groups).SendAsync(GodownFeed.EVENT, _payload);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Godown feed push failed for {Type} {Number}", feedEvent.DocType, feedEvent.Number);
                }
            });
        }
    }
}
