using ERP.Common;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Header : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(6)]
        public string? SubType { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [NotMapped]
        public string? ReferenceAccountName
        {
            get => string.IsNullOrEmpty(_referenceAccountName?.Trim()) ? null : _referenceAccountName?.Trim();
            set => _referenceAccountName = value;
        }
        private string? _referenceAccountName;

        public string? Remarks { get; set; }
        public double Total { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }


        [StringLength(40)]
        public string? CustomerName { get; set; }

        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Header? Invoice { get; set; }

        [StringLength(40)]
        public string? ReferenceDescription { get; set; }

        [StringLength(40)]
        public string? GSTInv { get; set; }
        public DateTime? InvDate { get; set; }
        public int? CreditDay { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }

        public string? GRNNumber { get; set; }
        public DateTime? GRNDate { get; set; }

        public string? Address { get; set; }

        [StringLength(11)]
        public string? MobileNumber { get; set; }

        public double? CashReceived { get; set; }
        public double? TotalInstallments { get; set; }
        public double? InstallmentAmount { get; set; }
        public DateTime? PromiseDate { get; set; }

        public string? Subject { get; set; }

        public double? CardCharges { get; set; }

        [StringLength(25)]
        public string? ChequeNumber { get; set; }

        public DateOnly? ChequeDate { get; set; }

        public DateOnly? IssueDate { get; set; }

        [StringLength(6)]
        public string? IssueNumber { get; set; }

        [StringLength(6)]
        public string? FromTransactionNumber { get; set; }

        [StringLength(4)]
        public string? BranchCode1 { get; set; }
        [ForeignKey("BranchCode1")]
        public Branch? Branch1 { get; set; }

        //For Cash Payment Automation
        [StringLength(9)]
        public string? HOCode { get; set; }

        //This Field also Used in Branch Item Issue to Identify
        //the type of Issue that its against normal issue or sale return
        [StringLength(20)]
        public string? TrnId { get; set; }
        public string? AccountTitle { get; set; }
        public string? FromBankName { get; set; }

        [StringLength(20)]
        public string? CNIC { get; set; }

        [StringLength(20)]
        public string? NTN { get; set; }

        [StringLength(20)]
        public string? STN { get; set; }

        public string? SalaryCode { get; set; }
        public string? SalaryType { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }

        [ForeignKey("StoreCode")]
        public Store? Store { get; set; }

        public double? WelfareAmount { get; set; }
        public int? GroupId { get; set; }


        //FBR Number Fields
        [StringLength(30)]
        public string? UniqueCode { get; set; }
        public int? RetryCount { get; set; }
        public DateTime? SendToFBR { get; set; }
        public DateTime? RetryDate { get; set; }
        public List<FBRLog>? FBRLogs { get; set; } = new List<FBRLog>();


        //Use In CPV Against INV
        public int? ReferenceTransactionId { get; set; }
        [ForeignKey("ReferenceTransactionId")]
        public Header? ReferenceTransaction { get; set; }

        public bool IsPosted { get; set; } = false;

        public SaleTypeHeaderVM? CashPaymentDetail { get; set; }
        public SaleTypeHeaderVM? ChequePaymentDetail { get; set; }
        public SaleTypeHeaderVM? OnlinePaymentDetail { get; set; }
        public SaleTypeHeaderVM? CreditCardPaymentDetail { get; set; }
        public SaleTypeHeaderVM? TemporaryPaymentDetail { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Ledger> Ledgers { get; set; } = new List<Ledger>();
        public ICollection<Detail> Details { get; set; } = new List<Detail>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
