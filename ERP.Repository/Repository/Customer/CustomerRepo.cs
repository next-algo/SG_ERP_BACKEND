using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class CustomerRepo : ICustomerRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        private readonly IMapper _mapper;

        public CustomerRepo(DbContext dbContext, /*TestingDbContext testingDbContext,*/ IMapper mapper)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
            _mapper = mapper;
        }

        public async Task<int> InsertOrUpdate(Customer customer)
        {
            var _duplicateCheck = await _dbContext.Customers
                                    .Where(x => x.Code == customer.Code && x.BranchCode == customer.BranchCode)
                                    .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = customer.Name;
                _duplicateCheck.FatherName = customer.FatherName;
                _duplicateCheck.Address = customer.Address;
                _duplicateCheck.PermanentAddress = customer.PermanentAddress;
                _duplicateCheck.PhoneNumber = customer.PhoneNumber;
                _duplicateCheck.MobileNumber = customer.MobileNumber;
                _duplicateCheck.EmailAddress = customer.EmailAddress;
                _duplicateCheck.Profession = customer.Profession;
                _duplicateCheck.CNIC = customer.CNIC;
                _duplicateCheck.GuarantorName = customer.GuarantorName;
                _duplicateCheck.GuarantorAddress = customer.GuarantorAddress;
                _duplicateCheck.GuarantorPhoneNumber = customer.GuarantorPhoneNumber;
                _duplicateCheck.GuarantorMobileNumber = customer.GuarantorMobileNumber;
                _duplicateCheck.EngineNumber = customer.EngineNumber;
                _duplicateCheck.ChassisNumber = customer.ChassisNumber;
                _duplicateCheck.RegistrationNumber = customer.RegistrationNumber;
                _duplicateCheck.Remarks = customer.Remarks;
                _duplicateCheck.EmployeeCode = customer.EmployeeCode;
                _duplicateCheck.AreaCode = customer.AreaCode;
                _duplicateCheck.CollectorCode = customer.CollectorCode;
                _duplicateCheck.GroupCode = customer.GroupCode;
                _duplicateCheck.VerificationCode = customer.VerificationCode;
                _duplicateCheck.Status = customer.Status;

                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                customer.CreationDate = DateTime.UtcNow;
                _dbContext.Customers.Add(customer);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Customer> _query = _dbContext.Customers
                                                    .WhereIf(queryParameters.FilterDescription?.ToUpper() == "1", x => x.Status == (int)Status.Active)
                                                    .WhereIf(queryParameters.FilterDescription?.ToUpper() == "2", x => x.Status == (int)Status.NotActive)
                                                    .Where(x => x.BranchCode == queryParameters.ReportType && x.Code.StartsWith(SaleCode.Installment))
                                                    .Include(x => x.Branch)
                                                    .Include(x => x.Area)
                                                    .Include(x => x.Collector)
                                                    .Include(x => x.Verification)
                                                    .Include(x => x.Group);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.Name.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.CNIC.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.PhoneNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.MobileNumber.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return await _query
                 .Skip(queryParameters.Skip)
                 .Take(queryParameters.PageCount)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<bool> CheckCodeAvailability(string code, string branchCode)
        {
            return (await _dbContext.Masters
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.AccountCode == code && x.BranchCode == branchCode)) == null ? true : false;
        }

        public async Task<string?> GetNextCode(string branchCode)
        {
            var maxAccountCode = await _dbContext.Masters
                                      .Where(x => x.AccountCode.StartsWith(SaleCode.Installment) &&
                                                  !x.AccountCode.Contains("-00-") &&
                                                  !x.AccountCode.EndsWith("-000") &&
                                                  x.BranchCode == branchCode)
                                      .IgnoreQueryFilters()
                                      .MaxAsync(x => x.AccountCode);
            if (maxAccountCode == null)
                return SaleCode.Installment + "-" + "01" + "-" + "001";

            var codeParts = maxAccountCode.Split("-");

            var level1 = codeParts[0];
            var level2 = codeParts[1];
            var level3 = codeParts[2];

            var level3Value = int.Parse(codeParts[2]);
            level3Value++;

            if (level3Value > 999)
            {
                var level2Value = int.Parse(codeParts[1]);
                level2Value++;

                if (level2Value > 99)
                {
                    throw new Exception("LIMITE EXCEED!");
                }
                return level1 + "-" + level2Value.ToString().PadLeft(Constants.LEVEL2_LENGTH, '0') + "-001";
            }
            else
            {
                return level1 + "-" + level2 + "-" + level3Value.ToString().PadLeft(Constants.LEVEL3_LENGTH, '0');
            }
        }

        public async Task<Customer?> Insert(Customer entity)
        {

            if (!await CheckCodeAvailability(entity.Code, entity.BranchCode))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;

            entity.Branch = null;
            entity.Area = null;
            entity.Collector = null;
            entity.Verification = null;
            entity.Group = null;

            await _dbContext.Customers.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();
            if (_result > 0)
            {
                var _chartOfAccount = new Master
                {
                    AccountCode = entity.Code,
                    AccountDescription = entity.Name,
                    BranchCode = entity.BranchCode,
                    ControlCode = Constants.INSTALLMENT_CONTROL_LEDGER,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    CreationDate = DateTime.UtcNow,
                    CreatedBy = entity.CreatedBy,
                    Status = entity.Status,
                };

                await _dbContext.Masters.AddAsync(_chartOfAccount);
                _result = await _dbContext.SaveChangesAsync();
            }
            return await _dbContext.Customers
                                   .Include(x => x.Branch)
                                   .Include(x => x.Area)
                                   .Include(x => x.Collector)
                                   .Include(x => x.Verification)
                                   .Include(x => x.Group)
                                   .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Customer?> Update(Customer entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.Customers.FirstOrDefaultAsync(x => x.Code == entity.Code && x.BranchCode == entity.BranchCode);

            if (entity == null)
                throw new Exception("Not Found!");

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.FatherName = _ValueComparison.IsUpdatedValue(_existingEntity.FatherName, _existingEntity.FatherName, entity.FatherName, entity.FatherName, "FatherName", ref headerChangeLog, "", "HEADER");
            _existingEntity.Address = _ValueComparison.IsUpdatedValue(_existingEntity.Address, _existingEntity.Address, entity.Address, entity.Address, "Address", ref headerChangeLog, "", "HEADER");
            _existingEntity.AreaCode = _ValueComparison.IsUpdatedValue(_existingEntity.AreaCode, _existingEntity.AreaCode, entity.AreaCode, entity.AreaCode, "AreaCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.PhoneNumber = _ValueComparison.IsUpdatedValue(_existingEntity.PhoneNumber, _existingEntity.PhoneNumber, entity.PhoneNumber, entity.PhoneNumber, "PhoneNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.MobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.MobileNumber, _existingEntity.MobileNumber, entity.MobileNumber, entity.MobileNumber, "MobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.EmailAddress = _ValueComparison.IsUpdatedValue(_existingEntity.EmailAddress, _existingEntity.EmailAddress, entity.EmailAddress, entity.EmailAddress, "EmailAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.Profession = _ValueComparison.IsUpdatedValue(_existingEntity.Profession, _existingEntity.Profession, entity.Profession, entity.Profession, "Profession", ref headerChangeLog, "", "HEADER");
            _existingEntity.CNIC = _ValueComparison.IsUpdatedValue(_existingEntity.CNIC, _existingEntity.CNIC, entity.CNIC, entity.CNIC, "CNIC", ref headerChangeLog, "", "HEADER");
            _existingEntity.Type = _ValueComparison.IsUpdatedValue(_existingEntity.Type, _existingEntity.Type, entity.Type, entity.Type, "Type", ref headerChangeLog, "", "HEADER");
            _existingEntity.Mode = _ValueComparison.IsUpdatedValue(_existingEntity.Mode, _existingEntity.Mode, entity.Mode, entity.Mode, "Mode", ref headerChangeLog, "", "HEADER");
            _existingEntity.PermanentAddress = _ValueComparison.IsUpdatedValue(_existingEntity.PermanentAddress, _existingEntity.PermanentAddress, entity.PermanentAddress, entity.PermanentAddress, "PermanentAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.CollectorCode = _ValueComparison.IsUpdatedValue(_existingEntity.CollectorCode, _existingEntity.CollectorCode, entity.CollectorCode, entity.CollectorCode, "CollectorCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.EmployeeCode = _ValueComparison.IsUpdatedValue(_existingEntity.EmployeeCode, _existingEntity.EmployeeCode, entity.EmployeeCode, entity.EmployeeCode, "EmployeeCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.GuarantorName = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorName, _existingEntity.GuarantorName, entity.GuarantorName, entity.GuarantorName, "GuarantorName", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorFatherName = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorFatherName, _existingEntity.GuarantorFatherName, entity.GuarantorFatherName, entity.GuarantorFatherName, "GuarantorFatherName", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorAddress = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorAddress, _existingEntity.GuarantorAddress, entity.GuarantorAddress, entity.GuarantorAddress, "GuarantorAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorPhoneNumber = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorPhoneNumber, _existingEntity.GuarantorPhoneNumber, entity.GuarantorPhoneNumber, entity.GuarantorPhoneNumber, "GuarantorPhoneNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorMobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorMobileNumber, _existingEntity.GuarantorMobileNumber, entity.GuarantorMobileNumber, entity.GuarantorMobileNumber, "GuarantorMobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorCNIC = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorCNIC, _existingEntity.GuarantorCNIC, entity.GuarantorCNIC, entity.GuarantorCNIC, "GuarantorCNIC", ref headerChangeLog, "", "HEADER");
            _existingEntity.GuarantorProfession = _ValueComparison.IsUpdatedValue(_existingEntity.GuarantorProfession, _existingEntity.GuarantorProfession, entity.GuarantorProfession, entity.GuarantorProfession, "GuarantorProfession", ref headerChangeLog, "", "HEADER");

            _existingEntity.EngineNumber = _ValueComparison.IsUpdatedValue(_existingEntity.EngineNumber, _existingEntity.EngineNumber, entity.EngineNumber, entity.EngineNumber, "EngineNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.ChassisNumber = _ValueComparison.IsUpdatedValue(_existingEntity.ChassisNumber, _existingEntity.ChassisNumber, entity.ChassisNumber, entity.ChassisNumber, "ChassisNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.RegistrationNumber = _ValueComparison.IsUpdatedValue(_existingEntity.RegistrationNumber, _existingEntity.RegistrationNumber, entity.RegistrationNumber, entity.RegistrationNumber, "RegistrationNumber", ref headerChangeLog, "", "HEADER");

            _existingEntity.VerificationCode = _ValueComparison.IsUpdatedValue(_existingEntity.VerificationCode, _existingEntity.VerificationCode, entity.VerificationCode, entity.VerificationCode, "VerificationCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.SMSStatus = _ValueComparison.IsUpdatedValue(_existingEntity.SMSStatus, _existingEntity.SMSStatus, entity.SMSStatus, entity.SMSStatus, "SMSStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.GroupCode = _ValueComparison.IsUpdatedValue(_existingEntity.GroupCode, _existingEntity.GroupCode, entity.GroupCode, entity.GroupCode, "GroupCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.Remarks, _existingEntity.Remarks, entity.Remarks, entity.Remarks, "Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Customers.Update(_existingEntity);
            }

            var _result = await _dbContext.SaveChangesAsync();

            if (_result > 0)
            {
                var _chartOfAccount = await _dbContext.Masters.FirstOrDefaultAsync(x => x.AccountCode == entity.Code && x.BranchCode == entity.BranchCode);
                _chartOfAccount.AccountDescription = entity.Name;

                _chartOfAccount.ModificationDate = DateTime.UtcNow;
                _chartOfAccount.ModifiedBy = entity.ModifiedBy;

                _result = await _dbContext.SaveChangesAsync();
            }

            return await _dbContext.Customers
                                    .Include(x => x.Branch)
                                    .Include(x => x.Area)
                                    .Include(x => x.Collector)
                                    .Include(x => x.Verification)
                                    .Include(x => x.Group)
                                    .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<List<Dictionary<string, int>>> GetCustomerCounts(string? BranchCode)
        {
            IQueryable<Customer> _query = _dbContext.Customers
                .WhereIf(BranchCode?.ToUpper() != Constants.ALLDATA, x => x.BranchCode == BranchCode).AsNoTracking();

            var all = await _query.CountAsync();
            var active = await _query.CountAsync(x => x.Status == (int)Status.Active);
            var notActive = await _query.CountAsync(x => x.Status == (int)Status.NotActive);

            var result = new List<Dictionary<string, int>>
            {
                new Dictionary<string, int> { { "All", all } },
                new Dictionary<string, int> { { "Active", active } },
                new Dictionary<string, int> { { "NotActive", notActive } }
            };

            return result;
        }
    }
}
