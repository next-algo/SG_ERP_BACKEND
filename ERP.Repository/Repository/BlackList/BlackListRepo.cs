using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class BlackListRepo : IBlackListRepo
    {
        private DbContext _dbContext;

        private readonly IMapper _mapper;

        public BlackListRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BlackListNumber>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<BlackListNumber> _query = _dbContext.BlackListNumbers;

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Name.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.MobileNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.Address.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return await _query
                 .Skip(queryParameters.Skip)
                 .Take(queryParameters.PageCount)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<bool> CheckCodeAvailability(string? MobileNumber)
        {
            return (await _dbContext.BlackListNumbers
                                    .FirstOrDefaultAsync(x => x.MobileNumber == MobileNumber)) == null ? true : false;
        }

        public async Task<dynamic> CheckMobileNumber(string? MobileNumber)
        {
            var _isBlackList = (await _dbContext.BlackListNumbers
                                    .FirstOrDefaultAsync(x => x.MobileNumber == MobileNumber)) == null ? false : true;

            var _mobileData = await _dbContext.CustomerMobileDirectories
                                              .Include(x => x.Branch)
                                              .Where(x => x.MobileNumber == MobileNumber)
                                              .OrderByDescending(x => x.Date)
                                              .FirstOrDefaultAsync();

            var _customerName = string.Empty;
            var _address = string.Empty;
            var _employeeCode = string.Empty;
            var _cnic = string.Empty;
            var _ntn = string.Empty;
            var _stn = string.Empty;
            var _description = string.Empty;

            if (_mobileData != null)
            {
                if (_mobileData.CustomerName != null)
                    _customerName = _mobileData.CustomerName.Trim();

                if (_mobileData.Address != null)
                    _address = _mobileData.Address.Trim();

                if (_mobileData.EmployeeCode != null)
                    _employeeCode = _mobileData.EmployeeCode.Trim();

                if (_mobileData.CNIC != null)
                    _cnic = _mobileData.CNIC.Trim().StartsWith("-") ? null : _mobileData.CNIC.Trim();

                if (_mobileData.NTN != null)
                    _ntn = _mobileData.NTN.Trim().StartsWith("-") ? null : _mobileData.NTN.Trim();

                if (_mobileData.STN != null)
                    _stn = _mobileData.STN.Trim().StartsWith("-") ? null : _mobileData.STN.Trim();

                if (_mobileData.Date != null)
                    _description = _mobileData.Date.Value.ToString("dd/MM/yyyy") + " " + _mobileData.Branch.Name.Trim();
            }

            return new
            {
                Data = _mobileData == null ? false : true,
                BlackList = _isBlackList,
                CustomerName = _customerName,
                Address = _address,
                EmployeeCode = _employeeCode,
                CNIC = _cnic,
                NTN = _ntn,
                STN = _stn,
                Description = _description,
            };
        }

        public async Task<dynamic> CheckMobileNumberBranchWise(string? MobileNumber, string? BranchCode)
        {
            var _isBlackList = (await _dbContext.BlackListNumbers
                                    .FirstOrDefaultAsync(x => x.MobileNumber == MobileNumber)) == null ? false : true;

            var _branchGroup = await _dbContext.Branches
                                               .Where(x => x.Code == BranchCode)
                                               .Select(x => x.GroupCode)
                                               .FirstOrDefaultAsync();

            var _branchList = new List<string>
            {
                BranchCode
            };

            var _result = await _dbContext.Branches
                                    .Where(x => x.GroupCode == _branchGroup)
                                    .Select(x => x.Code)
                                    .ToListAsync();

            if (_result != null && _result.Count > 0)
                _branchList.AddRange(_result);

            var _mobileData = await _dbContext.CustomerMobileDirectories
                                              .Where(x => _branchList.Contains(x.BranchCode))
                                              .Include(x => x.Branch)
                                              .Where(x => x.MobileNumber == MobileNumber)
                                              .OrderByDescending(x => x.Date)
                                              .FirstOrDefaultAsync();

            var _customerName = string.Empty;
            var _address = string.Empty;
            var _employeeCode = string.Empty;
            var _cnic = string.Empty;
            var _ntn = string.Empty;
            var _stn = string.Empty;
            var _description = string.Empty;

            if (_mobileData != null)
            {
                if (_mobileData.CustomerName != null)
                    _customerName = _mobileData.CustomerName.Trim();

                if (_mobileData.Address != null)
                    _address = _mobileData.Address.Trim();

                if (_mobileData.EmployeeCode != null)
                {
                    _employeeCode = _mobileData.EmployeeCode.Trim();

                    //If Employee is InActive then We will send null in EmployeeCode
                    var _employeeRecord = await _dbContext.Employees
                                            .Where(x => x.BranchCode == BranchCode && x.Code == _employeeCode && x.Status == (int)Status.Active)
                                            .FirstOrDefaultAsync();

                    if (_employeeRecord == null)
                        _employeeCode = null;

                }


                if (_mobileData.CNIC != null)
                    _cnic = _mobileData.CNIC.Trim().StartsWith("-") ? null : _mobileData.CNIC.Trim();

                if (_mobileData.NTN != null)
                    _ntn = _mobileData.NTN.Trim().StartsWith("-") ? null : _mobileData.NTN.Trim();

                if (_mobileData.STN != null)
                    _stn = _mobileData.STN.Trim().StartsWith("-") ? null : _mobileData.STN.Trim();

                if (_mobileData.Date != null)
                    _description = _mobileData.Date.Value.ToString("dd/MM/yyyy") + " " + _mobileData.Branch.Name.Trim();
            }

            return new
            {
                Data = _mobileData == null ? false : true,
                BlackList = _isBlackList,
                CustomerName = _customerName,
                Address = _address,
                EmployeeCode = _employeeCode,
                CNIC = _cnic,
                NTN = _ntn,
                STN = _stn,
                Description = _description,
            };
        }

        public async Task<BlackListNumber?> Insert(BlackListNumber entity)
        {

            if (!await CheckCodeAvailability(entity.MobileNumber))
            {
                throw new Exception("Mobile Number Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();


            await _dbContext.BlackListNumbers.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.BlackListNumbers
                                   .FirstOrDefaultAsync(x => x.MobileNumber == entity.MobileNumber);
        }

        public async Task<BlackListNumber?> Update(BlackListNumber entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.BlackListNumbers.FirstOrDefaultAsync(x => x.MobileNumber == entity.MobileNumber);
            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.Address = _ValueComparison.IsUpdatedValue(_existingEntity.Address, _existingEntity.Address, entity.Address, entity.Address, "Address", ref headerChangeLog, "", "HEADER");
            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = string.IsNullOrWhiteSpace(entity.ModifiedBy) ? UserSession.CUser() : entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            // Update() marks the JSON ChangeLogs column as modified (in-place list Add is not detected by change tracking)
            _dbContext.BlackListNumbers.Update(_existingEntity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.BlackListNumbers
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(x => x.MobileNumber == entity.MobileNumber);
        }
    }
}
