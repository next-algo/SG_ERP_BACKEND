using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class UserBranches_Comparer : IEqualityComparer<UserBranch>
    {
        public bool Equals(UserBranch? x, UserBranch? y)
        {
            // Compare the required fields here
            return
                   x.BranchCode == y.BranchCode;
        }

        public int GetHashCode([DisallowNull] UserBranch obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.BranchCode.GetHashCode();
        }
    }
}
