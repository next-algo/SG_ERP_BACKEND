using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class Quotation_Comparer : IEqualityComparer<Quotation_Detail>
    {
        public bool Equals(Quotation_Detail? x, Quotation_Detail? y)
        {
            // Compare the required fields here
            return
                   x.Id == y.Id &&

                   x.TransactionDate == y.TransactionDate &&
                   x.ItemCode == y.ItemCode &&
                   x.Description == y.Description &&
                   x.Quantity == y.Quantity &&
                   x.SaleRate == y.SaleRate &&
                   x.TotalAmount == y.TotalAmount &&

                   x.Status == y.Status;
        }

        public int GetHashCode([DisallowNull] Quotation_Detail obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
