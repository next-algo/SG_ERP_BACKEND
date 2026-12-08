using ERP.Common;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface IMasterEmployeeRepo
    {
        public Task<MasterEmployee?> Insert(MasterEmployee entity);
        public Task<MasterEmployee?> Update(MasterEmployee entity);
        public Task<(IEnumerable<MasterEmployeeBasicVM> List, int TotalCount)> GetAllMasterEmployees(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null);
        public Task<List<MasterEmployeeExportVM>> GetMasterEmployeesForExport(QueryParameters queryParameters, MasterEmployeeFilterVM? filter);
        public Task<bool> IsEmpNoExists(int? empNo);
        public Task<Dictionary<string, int>> GetEmpFormStatusCounts(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null);
        public Task<MasterEmployee?> GetDetails(GetDetailsParameters queryParameters);
        public Task<List<EmployeeHierarchyVM>> GetEmployeeHierarchy();
        public Task<int?> GetNextCode();
        public Task<List<dynamic>> GetEmployeesByBranchCode(string branchCode);
        public Task<List<LocationDepartmentVM>> GetLocationDepartments(int locationId);
        public Task<List<dynamic>> GetEmployeesByLocationCode(string locationCode, string DepartmentCode, string DesignationCode, HrAccessScope? accessScope = null);
        public Task<List<LocationAssignmentVM>> GetLocationAssignments();
        public Task<Dictionary<int, int>> GetLocationEmployeeCounts();
        public Task<int> AssignLocation(int? locationId, List<int> masterEmployeeIds, string? userName);
    }
}
