using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class UserPrivilige_Comparer : IEqualityComparer<UserPrivilige>
    {
        public bool Equals(UserPrivilige? x, UserPrivilige? y)
        {
            // Compare the required fields here
            return
                   x.WebCode == y.WebCode &&
                   x.Permission == y.Permission;
        }

        public int GetHashCode([DisallowNull] UserPrivilige obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.WebCode.GetHashCode();
        }
    }
}
