using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class Detail_Comparer : IEqualityComparer<Detail>
    {
        public bool Equals(Detail? x, Detail? y)
        {
            // Compare the required fields here
            return
                   x.Id == y.Id &&

                   x.TransactionDate == y.TransactionDate &&
                   x.AccountCode == y.AccountCode &&
                   x.ReferenceCode == y.ReferenceCode &&
                   x.Description == y.Description &&
                   x.DebitAmount == y.DebitAmount &&
                   x.CreditAmount == y.CreditAmount &&

                   x.NetAmount == y.NetAmount &&
                   x.TaxAmount == y.TaxAmount &&

                   x.EmployeeCode == y.EmployeeCode &&

                   x.EmployeeDay == y.EmployeeDay &&

                   x.SalaryAmount == y.SalaryAmount &&
                   x.IncentiveAmount == y.IncentiveAmount &&
                   x.OverTime == y.OverTime &&
                   x.GrossAmount == y.GrossAmount &&
                   x.EOBAmount == y.EOBAmount &&
                   x.InsuranceAmount == y.InsuranceAmount &&
                   x.OtherDeduction == y.OtherDeduction &&
                   x.LoanDeduction == y.LoanDeduction &&
                   x.AdvanceAmount == y.AdvanceAmount &&

                   x.ItemCode == y.ItemCode &&
                   x.Quantity == y.Quantity &&

                   x.PurchaseRate == y.PurchaseRate &&
                   x.SaleRate == y.SaleRate &&
                   x.SalemanRate == y.SalemanRate &&
                   x.FixRate == y.FixRate &&
                   x.ActualRate == y.ActualRate &&

                   //Discount Columns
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
                   x.AnnualIncentive == y.AnnualIncentive &&
                   x.HeadOfficeOverhead == y.HeadOfficeOverhead &&

                   x.HalafRate == y.HalafRate &&
                   x.LockRate == y.LockRate &&
                   x.RetailRate == y.RetailRate &&

                   x.StoreCode == y.StoreCode &&

                   (x.SerialNumbers == null && y.SerialNumbers == null ||
                    x.SerialNumbers != null && y.SerialNumbers != null &&
                    x.SerialNumbers.SequenceEqual(y.SerialNumbers)) &&

                   x.Status == y.Status;
        }

        public int GetHashCode([DisallowNull] Detail obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
