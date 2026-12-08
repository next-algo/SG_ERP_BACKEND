using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class CommissionDetailComparer : IEqualityComparer<CommissionDetail>
    {
        public bool Equals(CommissionDetail? x, CommissionDetail? y)
        {
            // Compare the required fields here
            return x.TransactionDate == y.TransactionDate &&
                   x.ItemCode == y.ItemCode &&
                   x.Amount == y.Amount;
        }

        public int GetHashCode([DisallowNull] CommissionDetail obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.ItemCode.GetHashCode();
        }
    }
}
