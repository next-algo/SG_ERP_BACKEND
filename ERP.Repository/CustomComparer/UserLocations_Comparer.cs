using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class UserLocations_Comparer : IEqualityComparer<UserLocation>
    {
        public bool Equals(UserLocation? x, UserLocation? y)
        {
            // Compare the required fields here
            return
                   x.LocationId == y.LocationId;
        }

        public int GetHashCode([DisallowNull] UserLocation obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.LocationId.GetHashCode();
        }
    }
}