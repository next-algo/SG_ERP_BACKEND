namespace ERP.Common.ViewModel.Header
{
    /// <summary>
    /// One (ItemCode, StoreCode) combination that Head Office has already issued from a
    /// godown against a sale invoice, with the total quantity issued so far.
    /// Feeds both the edit guard and the read-only "Issued" flag shown on the sale screens,
    /// so the UI and the server can never disagree about what is locked.
    /// </summary>
    public class IssuedLineVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string StoreCode { get; set; } = string.Empty;
        public int Quantity { get; set; }

        /// <summary>Issue (ISS) numbers this quantity came from, comma separated.</summary>
        public string? IssueNumbers { get; set; }
    }
}
