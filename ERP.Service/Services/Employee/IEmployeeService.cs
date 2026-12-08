using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Service.Services
{
    public interface IEmployeeService
    {
        public Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode);
        public Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode, string employeeStatus);
        public Task<List<dynamic>> GetSalemanOfBranch(string branchCode);
        public Task<List<EmployeeVM>> GetAll(QueryParameters queryParameters);
        public Task<List<Dictionary<string, int>>> GetEmployeeCounts(string? BranchCode);
        public Task<EmployeeVM> GetEmployeeDetail(GetEmployeeDetailParameters queryParameters);
        public Task<EmployeeVM> Insert(EmployeeVM Entity);
        public Task<EmployeeVM> Update(EmployeeVM Entity);
        public Task<int> InsertOrUpdate(EmployeeDVM employee);
        public Task<bool> CheckCodeAvailability(EmployeeVM Entity);
        public Task<string?> GetNextCode(string branchCode);
        public Task<dynamic> GetEmployeeByCode(string branchCode, string employeeCode, int? salaryId);
        public Task<dynamic> GetEmployeeByCode_ForSalary(string branchCode, string employeeCode, string financialYear, int currentMonth, int? salaryId);
        public Task<double> CalculateCurrentMonthTax(string branchCode, string employeeCode, string financialYear, int currentMonth, double grossAmount, int? salaryId);
        public Task<dynamic> GetEmployeeHavingWelfare(string branchCode);
        public Task<dynamic> GetEmployeeHavingExtraWelfare(string branchCode);
        public Task<dynamic?> GetEmployeeHavingExtraWelfare(string branchCode, string employeeCode);
    }

    public interface IDepartmentService
    {
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Department?> Insert(Department Entity);
        public Task<Department?> Update(Department Entity);
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<List<Department>> Get(string Query);
        public Task<int> Delete(string Id);
        public Task<int> InsertOrUpdate(DepartmentDVM department);
    }

    public interface IDesignationService
    {
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Designation?> Insert(Designation Entity);
        public Task<Designation?> Update(Designation Entity);
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<List<Designation>> Get(string Query);
        public Task<int> Delete(string Id);
        public Task<int> InsertOrUpdate(DesignationDVM designation);
    }
}
