namespace ERP.Repository
{
    /// <summary>
    /// Every payment notification Bank Alfalah sends for a QR payment, accepted or not. The bank
    /// credits the money before it notifies us and never re-sends a notification, so this row is
    /// the only record we get - it is kept even when a check fails, for reconciliation against the
    /// bank's merchant portal.
    /// </summary>
    public class BankQRNotification : BaseEntity
    {
        public int Id { get; set; }

        /// <summary>The bank's transaction number - a repeated STAN that was already accepted is not stored again.</summary>
        public string? STAN { get; set; }

        public string? P2MId { get; set; }
        public string? MerchantPAN { get; set; }
        public string? ICA { get; set; }
        public string? TerminalID { get; set; }

        /// <summary>The QR's Reference ID (see BankQrReference).</summary>
        public string? OrderID { get; set; }

        public double Amount { get; set; }

        /// <summary>Installment account the Reference ID resolved to; empty when unmatched or rejected.</summary>
        public string? BranchCode { get; set; }
        public string? AccountCode { get; set; }

        /// <summary>BAFL_QR.RECEIVED / UNMATCHED / REJECTED.</summary>
        public string? ProcessingStatus { get; set; }

        public string? ResponseCode { get; set; }
        public string? ResponseDescription { get; set; }

        public string? RemoteIp { get; set; }

        /// <summary>The request exactly as received, with the password masked.</summary>
        public string? RawRequest { get; set; }
    }
}
