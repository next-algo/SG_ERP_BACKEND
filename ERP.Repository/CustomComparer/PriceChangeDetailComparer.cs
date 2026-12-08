using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class PriceChangeDetailComparer : IEqualityComparer<PriceChangeDetail>
    {
        public bool Equals(PriceChangeDetail? x, PriceChangeDetail? y)
        {
            // Compare the required fields here
            return
                   x.Id == y.Id &&

                   x.CreationDate == y.CreationDate &&

                   x.ItemCode == y.ItemCode &&
                   x.Description == y.Description &&
                   x.SaleRate == y.SaleRate &&
                   x.PurchaseRate == y.PurchaseRate &&
                   x.SalemanRate == y.SalemanRate &&
                   x.FixRate == y.FixRate &&
                   x.HalafRate == y.HalafRate &&
                   x.ActualRate == y.ActualRate &&
                   x.RetailRate == y.RetailRate &&
                   x.LockRate == y.LockRate &&
                   x.GroupRate == y.GroupRate &&

                   //Cost fields
                   x.MRPExlusiveOfSalesTax == y.MRPExlusiveOfSalesTax &&
                   x.SalesTax == y.SalesTax &&
                   x.DiscountOnInvoice == y.DiscountOnInvoice &&
                   x.AdvanceIncomeTax == y.AdvanceIncomeTax &&
                   x.SalesmanCommission == y.SalesmanCommission &&
                   x.EarlyPaymentDiscount == y.EarlyPaymentDiscount &&
                   x.RebateDiscount == y.RebateDiscount &&
                   x.SpecialDiscount == y.SpecialDiscount &&
                   x.SlabDiscount == y.SlabDiscount &&
                   x.SellInIncentive == y.SellInIncentive &&
                   x.SellOutIncentive == y.SellOutIncentive &&
                   x.QuarterDiscount == y.QuarterDiscount &&
                   x.TourDiscount == y.TourDiscount &&
                   x.Other1 == y.Other1 &&
                   x.Other2 == y.Other2 &&
                   x.Other3 == y.Other3 &&
                   x.Other4 == y.Other4 &&
                   x.Other5 == y.Other5 &&
                   x.Total == y.Total &&
                   x.AnnualIncentive == y.AnnualIncentive &&
                   x.TotalDiscount == y.TotalDiscount &&
                   x.NetCost == y.NetCost &&
                   x.HeadOfficeOverhead == y.HeadOfficeOverhead &&

                   x.CashCommission == y.CashCommission &&
                   x.FixCommission == y.FixCommission &&

                   x.SMTurnoverPercentage == y.SMTurnoverPercentage &&
                   x.BMTurnoverPercentage_Part1 == y.BMTurnoverPercentage_Part1 &&

                   x.WebRate == y.WebRate &&
                   x.WebDiscountRate == y.WebDiscountRate &&

                   x.Status == y.Status;
        }

        public int GetHashCode([DisallowNull] PriceChangeDetail obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
