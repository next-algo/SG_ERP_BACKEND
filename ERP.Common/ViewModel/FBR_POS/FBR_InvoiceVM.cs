using ERP.Common.Helper;
using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel
{
    public class FBR_InvoiceVM
    {
        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;
        public int POSID { get; set; }


        [StringLength(50)]
        public string USIN { get; set; } = string.Empty;

        [StringLength(50)]
        public string? RefUSIN { get; set; }

        public DateTime DateTime { get; set; } = _DateTime.Now();


        [StringLength(150)]
        public string? BuyerName { get; set; }

        [StringLength(9)]
        public string? BuyerNTN { get; set; }

        [StringLength(13)]
        public string? BuyerCNIC { get; set; }

        [StringLength(20)]
        public string? BuyerPhoneNumber { get; set; }


        public double TotalSaleValue { get; set; }
        public double TotalTaxCharged { get; set; }
        public double TotalQuantity { get; set; }
        public double? Discount { get; set; }
        public double? FurtherTax { get; set; }
        public double TotalBillAmount { get; set; }

        public int PaymentMode { get; set; }
        public int InvoiceType { get; set; }

        public List<FBR_InvoiceDetailVM> Items { get; set; } = new();
    }

    public class FBR_InvoiceDetailVM
    {
        [StringLength(50)]
        public string ItemCode { get; set; } = string.Empty;

        [StringLength(150)]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(8)]
        public string PCTCode { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public float TaxRate { get; set; }
        public double SaleValue { get; set; }
        public double Discount { get; set; }
        public double FurtherTax { get; set; }
        public double TaxCharged { get; set; }
        public double TotalAmount { get; set; }
        public int InvoiceType { get; set; }
        public string? RefUSIN { get; set; }
    }

    public class InvoiceResponse
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public string Errors { get; set; } = string.Empty;
    }
}
