using ERP.Common;
using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class Transaction_Comparer : IEqualityComparer<Transaction>
    {
        private readonly ItemSerialNumber_Comparer _serialNumberComparer = new ItemSerialNumber_Comparer();
        public bool Equals(Transaction? x, Transaction? y)
        {
            var serialNumberEqual = true;

            // Compare BOMs only if both have values
            if (x.ItemSerialNumberHistories != null || y.ItemSerialNumberHistories != null)
            {
                if (x.ItemSerialNumberHistories == null || y.ItemSerialNumberHistories == null)
                    return false;

                // Compare by only required fields using BOM_Comparer.
                // Ordered by SerialNumber on BOTH sides first: the stored list keeps the
                // original insert order (new scans get appended at the end) while the client
                // sends them in whatever order the grid holds, so a plain SequenceEqual
                // reported "changed" for a mere re-order. The order of serial numbers
                // carries no meaning - only the SET of them does.
                serialNumberEqual = x.ItemSerialNumberHistories
                                        .Where(s => s.Status != (int)Status.Deleted)
                                        .OrderBy(s => s.SerialNumber)
                                        .SequenceEqual(y.ItemSerialNumberHistories
                                                        .Where(s => s.Status != (int)Status.Deleted)
                                                        .OrderBy(s => s.SerialNumber), _serialNumberComparer);
            }

            // Compare the required fields here
            return
                    x.Id == y.Id &&
                    x.TransactionDate == y.TransactionDate &&
                    x.AccountCode == y.AccountCode &&
                    x.ReferenceCode == y.ReferenceCode &&
                    x.Description == y.Description &&
                    x.DebitAmount == y.DebitAmount &&
                    x.CreditAmount == y.CreditAmount &&

                    x.DigitalInvoiceNumber == y.DigitalInvoiceNumber &&

                    x.TaxAmount == y.TaxAmount &&
                    x.TaxAmountPerUnit == y.TaxAmountPerUnit &&
                    x.FurtherTax == y.FurtherTax &&
                    x.FurtherTaxPerUnit == y.FurtherTaxPerUnit &&
                    x.IncomeTax == y.IncomeTax &&
                    x.IncomeTaxPerUnit == y.IncomeTaxPerUnit &&
                    x.DiscountAmount == y.DiscountAmount &&
                    x.DiscountAmountPerUnit == y.DiscountAmountPerUnit &&

                    x.OrderNumber == y.OrderNumber &&
                    x.OrderDate == y.OrderDate &&

                    x.ItemCode == y.ItemCode &&
                    x.ItemSerial == y.ItemSerial &&
                    x.Quantity == y.Quantity &&
                    x.EmployeeCode == y.EmployeeCode &&

                    x.PurchaseRate == y.PurchaseRate &&
                    x.SaleRate == y.SaleRate &&
                    x.SalemanRate == y.SalemanRate &&
                    x.FixRate == y.FixRate &&
                    x.ActualRate == y.ActualRate &&
                    x.AverageRate == y.AverageRate &&
                    x.HalafRate == y.HalafRate &&
                    x.LockRate == y.LockRate &&
                    x.RetailRate == y.RetailRate &&

                     x.SalesmanCommission == y.SalesmanCommission &&
                    //Discount Columns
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

                    x.CashCommission == y.CashCommission &&
                    x.FixCommission == y.FixCommission &&

                    x.StoreCode == y.StoreCode &&

                    x.TransactionStatus == y.TransactionStatus &&

                    //Same reasoning as above - compare the serial numbers as a set, not as an
                    //ordered list.
                    (x.SerialNumbers == null && y.SerialNumbers == null ||
                     x.SerialNumbers != null && y.SerialNumbers != null &&
                     x.SerialNumbers.OrderBy(s => s).SequenceEqual(y.SerialNumbers.OrderBy(s => s))) &&

                    serialNumberEqual &&

                    x.Status == y.Status;

        }
        public int GetHashCode([DisallowNull] Transaction obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
