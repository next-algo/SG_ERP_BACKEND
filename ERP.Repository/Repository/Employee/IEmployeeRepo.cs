using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IEmployeeRepo
    {
        public Task<string?> GetNextCode(string branchCode);
        public Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode);
        public Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode, string employeeStatus);
        public Task<List<dynamic>> GetSalemanOfBranch(string branchCode);
        public Task<List<Employee>> GetAll(QueryParameters queryParameters);
        public Task<List<Dictionary<string, int>>> GetEmployeeCounts(string? BranchCode);
        public Task<Employee> GetEmployeeDetail(GetEmployeeDetailParameters queryParameters);
        public Task<Employee> Insert(Employee Entity);
        public Task<Employee> Update(Employee Entity);
        public Task<int> InsertOrUpdate(Employee employee);
        public Task<bool> CheckCodeAvailability(Employee Entity);
        public Task<dynamic> GetEmployeeByCode(string branchCode, string employeeCode, int? salaryId);
        public Task<dynamic> GetEmployeeByCode_ForSalary(string branchCode, string employeeCode, string financialYear, int currentMonth, int? salaryId);
        public Task<double> CalculateCurrentMonthTax(string branchCode, string employeeCode, string financialYear, int currentMonth, double grossAmount, int? salaryId);
        public Task<bool> IsTaxCalculationCorrect(string branchCode, List<SalaryTaxVM> employeeList, string financialYear, int currentMonth, int? salaryId);
        public Task<dynamic> GetEmployeeHavingWelfare(string branchCode);
        public Task<dynamic> GetEmployeeHavingExtraWelfare(string branchCode);
        public Task<dynamic?> GetEmployeeHavingExtraWelfare(string branchCode, string employeeCode);
        public Task<Dictionary<string, Employee>> GetEmployeeOfBranch_Dictionary(string branchCode);
    }

    public interface IDepartmentRepo
    {
        public Task<Department?> Insert(Department Entity);
        public Task<Department?> Update(Department Entity);
        public Task<IEnumerable<Department>> GetAll(QueryParameters queryParameters);
        public Task<List<Department>> Get(string Query);
        public Task<int> Delete(string Id);
        public Task<int> InsertOrUpdate(Department department);

        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
    }

    public interface IDesignationRepo
    {
        public Task<Designation?> Insert(Designation Entity);
        public Task<Designation?> Update(Designation Entity);
        public Task<IEnumerable<Designation>> GetAll(QueryParameters queryParameters);
        public Task<List<Designation>> Get(string Query);
        public Task<int> Delete(string Id);
        public Task<int> InsertOrUpdate(Designation designation);

        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
    }
}
