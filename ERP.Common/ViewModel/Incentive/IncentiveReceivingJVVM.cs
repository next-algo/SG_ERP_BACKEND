namespace ERP.Common.ViewModel.Header
{
    public class IncentiveReceivingHeaderJVVM
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string TransactionNumber { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public double TotalReceivable { get; set; }
        public double TotalReceived { get; set; }
        public double RemainingAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<IncentiveReceivingLedgerJVVM> Ledgers { get; set; } = new();
    }

    public class IncentiveReceivingLedgerJVVM
    {
        public int Id { get; set; }
        public string? CreditAccount { get; set; }
        public string Description { get; set; } = string.Empty;
        public double TotalReceivable { get; set; }
        public double TotalReceived { get; set; }
        public string? DebitAccount { get; set; }
        public double Amount { get; set; }
        public double RemainingAmount { get; set; }
        //Draft Amount
        public double TaxAmount { get; set; }
        //Draft Debit Account
        public string? ReceiptNumber { get; set; }
        public string? IncentiveCompany { get; set; }
        public string? IncentiveCategory { get; set; }
        public string? IncentiveType { get; set; }
    }

    /// <summary>
    /// One receiving JV that holds a receipt against a booking JV.
    /// Used to tell the user which JVs have to be deleted before the booking JV can be updated.
    /// </summary>
    public class BlockingIncentiveReceivingJVVM
    {
        public string TransactionNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public double Amount { get; set; }
    }

    /// <summary>
    /// One line of a booking JV that already holds a receipt.
    /// Such a line must stay as it is when the booking JV is edited by hand - the receiving JVs point at it by its row id.
    /// </summary>
    public class ReceivedIncentiveLineVM
    {
        public int LedgerId { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public string? IncentiveCategory { get; set; }
        public string? IncentiveType { get; set; }
        public double ReceivedAmount { get; set; }
        public List<string> ReceivingJVNumbers { get; set; } = new();
    }
}
