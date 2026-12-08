using ERP.Common;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class SecurityLayerService : ISecurityLayerService
    {
        private readonly IUserRepo _userRepository;
        private readonly IZoneService _zoneService;
        public SecurityLayerService(IUserRepo userRepository, IZoneService zoneService)
        {
            _userRepository = userRepository;
            _zoneService = zoneService;
        }

        public async Task<string> CheckBranches(string Branches, UserSessionVM UserSession)
        {
            var allowedBranches = UserSession.UserRole == Roles.SuperAdmin ?
                (await _userRepository.FindUserBranchesForSA()).Select(b => b.BranchCode).ToList() :
                (await _userRepository.FindUserBranchesByUsername(UserSession.UserId)).Select(b => b.BranchCode).ToList();

            if (string.Equals(Branches, Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
            {
                return string.Join(",", allowedBranches);
            }

            var toCheckBranchArray = Branches.Split(',');

            // Check whether the user has access to all the branches in the salesFilter
            if (toCheckBranchArray.Any(x => !allowedBranches.Contains(x)))
            {
                throw new Exception("User has no access to this branch!");
            }

            return Branches;
        }

        public async Task<string> CheckLocations(string Locations, UserSessionVM UserSession)
        {
            // Super Admin can see every location - "ALL" stays ALL, so even employees with no location come back
            if (UserSession.UserRole == Roles.SuperAdmin)
                return Locations;

            var allowedLocations = (await _userRepository.FindUserLocationsByUsername(UserSession.UserId)).Select(x => x.Location.Code).ToList();

            // No location ticked in Location Access = nothing to see (never "every location").
            if (allowedLocations.Count == 0)
                throw new Exception("No location is assigned to your user. Ask the admin to set Location Access in User Management.");

            if (string.IsNullOrWhiteSpace(Locations) || string.Equals(Locations.Trim(), Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
            {
                return string.Join(",", allowedLocations);
            }

            var toCheckLocationArray = Locations.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // Check whether the user has access to all the requested locations
            if (toCheckLocationArray.Any(x => !allowedLocations.Contains(x)))
            {
                throw new Exception("User has no access to this location!");
            }

            return Locations;
        }

        public async Task<HrAccessScope?> GetHrAccessScope(UserSessionVM UserSession)
        {
            // Super Admin: no limit
            if (UserSession.UserRole == Roles.SuperAdmin)
                return null;

            // Own attendance is always visible (dashboard My Attendance, ESS)
            var _scope = new HrAccessScope { SelfMasterEmployeeId = await _userRepository.FindUserMasterEmployeeId(UserSession.UserId) };

            foreach (var userLocation in await _userRepository.FindUserLocationsByUsername(UserSession.UserId))
            {
                var _locationCode = userLocation.Location?.Code;
                var _departments = HrAccessScope.NormalizeDepartmentCodes(userLocation.DepartmentCodes);

                // No departments given yet = nothing from this location
                if (string.IsNullOrEmpty(_locationCode) || _departments == null)
                    continue;

                if (_departments == HrAccessScope.ALL_DEPARTMENTS)
                    _scope.FullLocationCodes.Add(_locationCode);
                else
                    _scope.LocationDepartmentKeys.AddRange(_departments.Split(',').Select(d => HrAccessScope.Key(_locationCode, d)));
            }

            return _scope;
        }

        //public async Task<string> CheckBranches(string Branches)
        //{
        //    var allowedBranches = Common.UserSession.UserRole == Common.Roles.SuperAdmin ?
        //        (await _userRepository.FindUserBranchesForSA()).Select(b => b.BranchCode).ToList() :
        //        (await _userRepository.FindUserBranchesByUsername(Common.UserSession.UserID)).Select(b => b.BranchCode).ToList();

        //    if (string.Equals(Branches, Common.Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
        //    {
        //        return string.Join(",", allowedBranches);
        //    }

        //    var toCheckBranchArray = Branches.Split(',');

        //    // Check whether the user has access to all the branches in the salesFilter
        //    if (toCheckBranchArray.Any(x => !allowedBranches.Contains(x)))
        //    {
        //        throw new Exception("User has no access to this branch!");
        //    }

        //    return Branches;
        //}

        public async Task<string> CheckZones(string Zones)
        {
            var allowed = Common.UserSession.UserRole == Common.Roles.SuperAdmin ?
                (await _zoneService.GetZoneListForAdmin()).Select(b => b.Code).ToList() :
                (await _zoneService.GetZoneListForUser()).Select(b => b.Code).ToList();

            if (string.Equals(Zones, Common.Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
            {
                return string.Join(",", allowed);
            }

            var toCheckBranchArray = Zones.Split(',');

            // Check whether the user has access to all the branches in the salesFilter
            if (toCheckBranchArray.Any(x => !allowed.Contains(x)))
            {
                throw new Exception("User has no access to these zones!");
            }

            return Zones;
        }


    }
}
