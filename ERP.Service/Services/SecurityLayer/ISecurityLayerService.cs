using ERP.Common;

namespace ERP.Service.Services
{
    public interface ISecurityLayerService
    {
        //public Task<string> CheckBranches(string Branches);
        public Task<string> CheckBranches(string Branches, UserSessionVM UserSession);
        public Task<string> CheckLocations(string Locations, UserSessionVM UserSession);
        /// <summary>The user's Location + Department Access for HR queries; null = Super Admin (no limit).</summary>
        public Task<HrAccessScope?> GetHrAccessScope(UserSessionVM UserSession);
        public Task<string> CheckZones(string Zones);
    }
}
