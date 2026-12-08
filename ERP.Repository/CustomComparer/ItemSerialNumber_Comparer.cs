using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class ItemSerialNumber_Comparer : IEqualityComparer<ItemSerialNumberHistory>
    {
        public bool Equals(ItemSerialNumberHistory? x, ItemSerialNumberHistory? y)
        {
            // Compare the required fields here
            return
                    x.TransactionDate == y.TransactionDate &&

                    x.TransactionNumber == y.TransactionNumber &&
                    x.BranchCode == y.BranchCode &&
                    x.TransactionYear == y.TransactionYear &&
                    x.Type == y.Type &&

                    x.ItemCode == y.ItemCode &&
                    x.SerialNumber == y.SerialNumber &&
                    x.StoreCode == y.StoreCode &&

                    x.Status == y.Status;

        }
        public int GetHashCode([DisallowNull] ItemSerialNumberHistory obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.SerialNumber.GetHashCode();
        }
    }
}
