using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            _employeeRepo = employeeRepo;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(EmployeeVM Entity)
        {
            return await _employeeRepo.CheckCodeAvailability(_mapper.Map<Employee>(Entity));
        }

        public async Task<List<EmployeeVM>> GetAll(QueryParameters queryParameters)
        {
            return _mapper.Map<List<EmployeeVM>>(await _employeeRepo.GetAll(queryParameters));
        }
        public async Task<List<Dictionary<string, int>>> GetEmployeeCounts(string? BranchCode)
        {
            return await _employeeRepo.GetEmployeeCounts(BranchCode);
        }

        public async Task<EmployeeVM> GetEmployeeDetail(GetEmployeeDetailParameters queryParameters)
        {
            return _mapper.Map<EmployeeVM>(await _employeeRepo.GetEmployeeDetail(queryParameters));
        }

        public async Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode)
        {
            return await _employeeRepo.GetEmployeeOfBranch(zoneCode, branchCode);
        }

        public async Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode, string employeeStatus)
        {
            return await _employeeRepo.GetEmployeeOfBranch(zoneCode, branchCode, employeeStatus);
        }

        public async Task<List<dynamic>> GetSalemanOfBranch(string branchCode)
        {
            return await _employeeRepo.GetSalemanOfBranch(branchCode);
        }

        public async Task<EmployeeVM> Insert(EmployeeVM Entity)
        {
            var _Entity = _mapper.Map<Employee>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<EmployeeVM>(await _employeeRepo.Insert(_Entity));
        }

        public async Task<EmployeeVM> Update(EmployeeVM Entity)
        {
            var _Entity = _mapper.Map<Employee>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<EmployeeVM>(await _employeeRepo.Update(_Entity));
        }

        public async Task<int> InsertOrUpdate(EmployeeDVM employee)
        {
            var entity = _mapper.Map<Repository.Employee>(employee);

            if (employee.EmployeeStatus == "A")
                entity.Status = (int)Status.Active;
            else
                entity.Status = (int)Status.NotActive;

            entity.BranchCode = entity.BranchCode.PadLeft(entity.BranchCode.Length + 1, '0');

            return await _employeeRepo.InsertOrUpdate(entity);
        }

        public async Task<string?> GetNextCode(string branchCode)
        {
            return await _employeeRepo.GetNextCode(branchCode);
        }

        public async Task<dynamic> GetEmployeeByCode(string branchCode, string employeeCode, int? salaryId)
        {
            return await _employeeRepo.GetEmployeeByCode(branchCode, employeeCode, salaryId);
        }

        public async Task<dynamic> GetEmployeeByCode_ForSalary(string branchCode, string employeeCode, string financialYear, int currentMonth, int? salaryId)
        {
            return await _employeeRepo.GetEmployeeByCode_ForSalary(branchCode, employeeCode, financialYear, currentMonth, salaryId);
        }

        public async Task<double> CalculateCurrentMonthTax(string branchCode, string employeeCode, string financialYear, int currentMonth, double grossAmount, int? salaryId)
        {
            return await _employeeRepo.CalculateCurrentMonthTax(branchCode, employeeCode, financialYear, currentMonth, grossAmount, salaryId);
        }

        public async Task<dynamic> GetEmployeeHavingWelfare(string branchCode)
        {
            return await _employeeRepo.GetEmployeeHavingWelfare(branchCode);
        }

        public async Task<dynamic> GetEmployeeHavingExtraWelfare(string branchCode)
        {
            return await _employeeRepo.GetEmployeeHavingExtraWelfare(branchCode);
        }

        public async Task<dynamic?> GetEmployeeHavingExtraWelfare(string branchCode, string employeeCode)
        {
            return await _employeeRepo.GetEmployeeHavingExtraWelfare(branchCode, employeeCode);
        }
    }

    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo _departmentRepo;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepo departmentRepo, IMapper mapper)
        {
            _departmentRepo = departmentRepo;
            _mapper = mapper;
        }

        public async Task<int> Delete(string Id)
        {
            return await _departmentRepo.Delete(Id);
        }

        public async Task<List<Department>> Get(string Query)
        {
            return await _departmentRepo.Get(Query);
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _departmentRepo.GetAll(queryParameters);
        }

        public async Task<Department?> Insert(Department Entity)
        {
            return await _departmentRepo.Insert(Entity);
        }

        public async Task<Department?> Update(Department Entity)
        {
            return await _departmentRepo.Update(Entity);
        }

        public async Task<int> InsertOrUpdate(DepartmentDVM department)
        {
            var entity = _mapper.Map<Department>(department);

            if (department.DepartmentStatus == "A")
                entity.Status = (int)Status.Active;
            else
                entity.Status = (int)Status.NotActive;

            return await _departmentRepo.InsertOrUpdate(entity);
        }
        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _departmentRepo.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _departmentRepo.GetNextCode();
        }
    }

    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepo _designationRepo;
        private readonly IMapper _mapper;

        public DesignationService(IDesignationRepo designationRepo, IMapper mapper)
        {
            _designationRepo = designationRepo;
            _mapper = mapper;
        }

        public async Task<int> Delete(string Id)
        {
            return await _designationRepo.Delete(Id);
        }

        public async Task<List<Designation>> Get(string Query)
        {
            return await _designationRepo.Get(Query);
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _designationRepo.GetAll(queryParameters);
        }

        public async Task<Designation?> Insert(Designation Entity)
        {
            return await _designationRepo.Insert(Entity);
        }

        public async Task<Designation?> Update(Designation Entity)
        {
            return await _designationRepo.Update(Entity);
        }

        public async Task<int> InsertOrUpdate(DesignationDVM designation)
        {
            var entity = _mapper.Map<Designation>(designation);

            if (designation.DesignationStatus == "A")
                entity.Status = (int)Status.Active;
            else
                entity.Status = (int)Status.NotActive;

            return await _designationRepo.InsertOrUpdate(entity);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _designationRepo.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _designationRepo.GetNextCode();
        }
    }

}
