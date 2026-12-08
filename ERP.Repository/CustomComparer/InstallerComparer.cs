using ERP.Repository.Model.Domain;
using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository.CustomComparer
{
    public class InstallerComparer : IEqualityComparer<InstallerDetails>
    {
        public bool Equals(InstallerDetails? x, InstallerDetails? y)
        {
            // Compare the required fields here
            return
                   x.Id == y.Id &&
                   x.TransactionDate == y.TransactionDate &&
                   x.ItemCode == y.ItemCode &&
                   x.BranchCode == y.BranchCode &&
                   x.Rate == y.Rate &&
                   x.Quantity == y.Quantity &&
                   x.Amount == y.Amount &&

                   x.Status == y.Status;
        }

        public int GetHashCode([DisallowNull] InstallerDetails obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
