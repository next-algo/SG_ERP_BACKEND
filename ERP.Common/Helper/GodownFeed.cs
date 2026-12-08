namespace ERP.Common
{
    /// <summary>
    /// A branch / head-office document that godown status screens list was saved, edited or deleted.
    /// Only what the screen needs to decide whether to reload - never the document itself.
    /// </summary>
    public record GodownFeedEvent(string DocType, string BranchCode, string Number, string? FinancialYear, string Action);

    /// <summary>
    /// Live feed for the godown status screens (Sale Status, Sale Return Status, Item Receive Auto). The repository
    /// raises an event after a save; the web project pushes it over SignalR to the screens open on the godowns
    /// the document touches. Never blocks or fails the save.
    /// </summary>
    public interface IGodownFeedNotifier
    {
        void Publish(GodownFeedEvent feedEvent, IReadOnlyCollection<string> storeCodes);
    }

    public static class GodownFeed
    {
        /// <summary>SignalR group of everyone watching one godown.</summary>
        public static string GroupOf(string storeCode) => "GODOWN:" + storeCode.Trim();

        public const string EVENT = "GodownDocChanged";

        public const string SAVED = "saved";
        public const string DELETED = "deleted";
    }
}
