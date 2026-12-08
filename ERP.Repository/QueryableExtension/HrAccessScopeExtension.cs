using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository.QueryableExtension
{
    /// <summary>
    /// Keeps HR queries inside the user's Location + Department Access (see HrAccessScope).
    /// A null scope (Super Admin) leaves the query as it is.
    /// </summary>
    public static class HrAccessScopeExtension
    {
        public static IQueryable<MasterEmployee> WhereHrAccess(this IQueryable<MasterEmployee> query, HrAccessScope? scope)
        {
            if (scope == null)
                return query;

            var _fullLocations = scope.FullLocationCodes;
            var _locationDepartments = scope.LocationDepartmentKeys;
            var _self = scope.SelfMasterEmployeeId;

            return query.Where(x => (_self != null && x.Id == _self) || (x.Location != null && x.Location.Code != null
                && (_fullLocations.Contains(x.Location.Code)
                    || (x.DepartmentCode != null && _locationDepartments.Contains(x.Location.Code + "|" + x.DepartmentCode)))));
        }

        /// <summary>Daily attendance records: only those of employees inside the scope.</summary>
        public static IQueryable<EmployeeAttendanceRecord> WhereHrAccess(this IQueryable<EmployeeAttendanceRecord> query, HrAccessScope? scope)
        {
            if (scope == null)
                return query;

            var _fullLocations = scope.FullLocationCodes;
            var _locationDepartments = scope.LocationDepartmentKeys;
            var _self = scope.SelfMasterEmployeeId;

            return query.Where(x => (_self != null && x.MasterEmployeeId == _self) || (x.MasterEmployees != null && x.MasterEmployees.Location != null && x.MasterEmployees.Location.Code != null
                && (_fullLocations.Contains(x.MasterEmployees.Location.Code)
                    || (x.MasterEmployees.DepartmentCode != null && _locationDepartments.Contains(x.MasterEmployees.Location.Code + "|" + x.MasterEmployees.DepartmentCode)))));
        }

        /// <summary>Punches: only those of employees inside the scope (unmatched punches are left out).</summary>
        public static IQueryable<AttendanceLog> WhereHrAccess(this IQueryable<AttendanceLog> query, HrAccessScope? scope)
        {
            if (scope == null)
                return query;

            var _fullLocations = scope.FullLocationCodes;
            var _locationDepartments = scope.LocationDepartmentKeys;
            var _self = scope.SelfMasterEmployeeId;

            return query.Where(x => (_self != null && x.MasterEmployeeId == _self) || (x.MasterEmployees != null && x.MasterEmployees.Location != null && x.MasterEmployees.Location.Code != null
                && (_fullLocations.Contains(x.MasterEmployees.Location.Code)
                    || (x.MasterEmployees.DepartmentCode != null && _locationDepartments.Contains(x.MasterEmployees.Location.Code + "|" + x.MasterEmployees.DepartmentCode)))));
        }
    }
}
