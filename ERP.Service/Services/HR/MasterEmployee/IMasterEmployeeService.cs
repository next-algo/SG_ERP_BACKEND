using ERP.Common;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IMasterEmployeeService
    {
        public Task<MasterEmployeeVM> Insert(MasterEmployeeVM entity);
        public Task<MasterEmployeeVM> Update(MasterEmployeeVM entity);
        public Task<(IEnumerable<MasterEmployeeBasicVM> List, int TotalCount)> GetAllMasterEmployees(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null);
        public Task<List<MasterEmployeeExportVM>> GetMasterEmployeesForExport(QueryParameters queryParameters, MasterEmployeeFilterVM? filter);
        public Task<bool> IsEmpNoExists(int? empNo);
        public Task<Dictionary<string, int>> GetEmpFormStatusCounts(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null);
        public Task<MasterEmployeeVM?> GetDetails(GetDetailsParameters queryParameters);
        public Task<List<EmployeeHierarchyVM>> GetEmployeeHierarchy();
        public Task<int?> GetNextCode();
        public Task<List<dynamic>> GetEmployeesByBranchCode(string branchCode);
        public Task<List<LocationDepartmentVM>> GetLocationDepartments(int locationId);
        public Task<List<dynamic>> GetEmployeesByLocationCode(string locationCode, string DepartmentCode, string DesignationCode, HrAccessScope? accessScope = null);
        public Task<List<LocationAssignmentVM>> GetLocationAssignments();
        public Task<Dictionary<int, int>> GetLocationEmployeeCounts();
        public Task<int> AssignLocation(LocationAssignVM entity);
        public Task<List<ESSAccountHeadVM>> GetEmployeeAccountHeads(int masterEmployeeId);
        public Task<bool> IsAccountOwnedByUser(string userId, string accountCode, string branchCode);
        public Task<List<ESSAccountHeadVM>> GetEmployeeSalaryBranches(int masterEmployeeId);
    }
}
