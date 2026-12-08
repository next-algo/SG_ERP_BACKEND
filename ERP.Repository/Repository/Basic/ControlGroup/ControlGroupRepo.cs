using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    /// <summary>
    /// Control Group maintenance (STM-1431). A group only gathers control codes for the Control Group
    /// ledgers: saving a group sets Controls.ControlGroupCode and never touches accounts or ledgers.
    /// </summary>
    public class ControlGroupRepo : IControlGroupRepo
    {
        private readonly DbContext _dbContext;

        public ControlGroupRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Paged list. FilterDescription: empty / "NULL" / "1" = Active, "0" = Not Active, anything else = all.
        /// </summary>
        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            var _filter = queryParameters.FilterDescription;
            var _activeOnly = string.IsNullOrEmpty(_filter) || _filter.ToUpper() == "NULL" || _filter == "1";

            var _query = _dbContext.ControlGroups
                                   .AsNoTracking()
                                   .WhereIf(_activeOnly, x => x.Status == (int)Status.Active)
                                   .WhereIf(_filter == "0", x => x.Status == (int)Status.NotActive);

            if (queryParameters.HasQuery() && !string.IsNullOrEmpty(queryParameters.Search))
            {
                var _search = queryParameters.Search.ToUpper();
                _query = _query.Where(x => x.Code.Contains(_search) || x.Name.ToUpper().Contains(_search));
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            _query = !string.IsNullOrEmpty(queryParameters.OrderBy) && queryParameters.OrderBy != "null"
                ? _query.OrderBy(queryParameters.FindSortOrder())
                : _query.OrderBy(x => x.Code);

            var _page = queryParameters.PageCount > 0 ? queryParameters.PageCount : int.MaxValue;

            return await _query
                .Skip(queryParameters.Skip)
                .Take(_page)
                .Select(x => new
                {
                    x.Code,
                    x.Name,
                    x.Status,
                    Description = x.Code + "-" + x.Name,
                    //Code + name of each control code in the group (list pills, popup pre-select)
                    Controls = _dbContext.Controls
                                         .Where(c => c.ControlGroupCode == x.Code)
                                         .OrderBy(c => c.Code)
                                         .Select(c => new { c.Code, c.Name })
                                         .ToList(),
                })
                .ToListAsync();
        }

        /// <summary>
        /// Every control code (Active and Not Active) with the group it sits in, for the group popup's
        /// picker. The Controls table is a small static lookup (about 200 rows), so it is sent whole.
        /// </summary>
        public async Task<dynamic> GetControlCodes()
        {
            return await _dbContext.Controls
                                   .AsNoTracking()
                                   .OrderBy(x => x.Code)
                                   .Select(x => new
                                   {
                                       x.Code,
                                       x.Name,
                                       x.Status,
                                       x.ControlGroupCode,
                                       ControlGroupName = x.ControlGroup != null ? x.ControlGroup.Name : null,
                                   })
                                   .ToListAsync();
        }

        public async Task<ControlGroupVM?> Get(string code)
        {
            return await _dbContext.ControlGroups
                                   .AsNoTracking()
                                   .Where(x => x.Code == code)
                                   .Select(x => new ControlGroupVM
                                   {
                                       Code = x.Code,
                                       Name = x.Name,
                                       Status = x.Status,
                                       ControlCodes = _dbContext.Controls
                                                                .Where(c => c.ControlGroupCode == x.Code)
                                                                .OrderBy(c => c.Code)
                                                                .Select(c => c.Code)
                                                                .ToList(),
                                   })
                                   .FirstOrDefaultAsync();
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            var _code = NormalizeCode(code);

            return !await _dbContext.ControlGroups
                                    .IgnoreQueryFilters()
                                    .AnyAsync(x => x.Code == _code);
        }

        public async Task<string?> GetNextCode()
        {
            var _codes = await _dbContext.ControlGroups
                                         .IgnoreQueryFilters()
                                         .Select(x => x.Code)
                                         .ToListAsync();

            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(_codes, Constants.CONTROL_GROUP_LENGTH);
        }

        public async Task<ControlGroupVM?> Insert(ControlGroupVM entity)
        {
            var _code = NormalizeCode(entity.Code);
            var _name = ValidateName(entity.Name);
            var _controlCodes = await ValidateControlCodes(entity.ControlCodes);

            if (!await CheckCodeAvailability(_code))
                throw new Exception("Control Group Code " + _code + " already exists.");

            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            await _dbContext.ControlGroups.AddAsync(new ControlGroup
            {
                Code = _code,
                Name = _name,
                Status = entity.Status ?? (int)Status.Active,
                CreationDate = DateTime.UtcNow,
                CreatedBy = UserSession.CUser(),
            });

            await _dbContext.SaveChangesAsync();
            await AssignControlCodes(_code, _controlCodes);
            await _transaction.CommitAsync();

            return await Get(_code);
        }

        public async Task<ControlGroupVM?> Update(ControlGroupVM entity)
        {
            var _code = NormalizeCode(entity.Code);
            var _name = ValidateName(entity.Name);
            var _controlCodes = await ValidateControlCodes(entity.ControlCodes);

            var _entity = await _dbContext.ControlGroups.FirstOrDefaultAsync(x => x.Code == _code)
                          ?? throw new Exception("Control Group " + _code + " not found.");

            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            _entity.Name = _name;
            _entity.Status = entity.Status ?? _entity.Status;
            _entity.ModificationDate = DateTime.UtcNow;
            _entity.ModifiedBy = UserSession.CUser();

            await _dbContext.SaveChangesAsync();
            await AssignControlCodes(_code, _controlCodes);
            await _transaction.CommitAsync();

            return await Get(_code);
        }

        /// <summary>
        /// Soft delete (Status = Deleted, like every other maintenance table) and frees its control codes.
        /// The code stays taken, so an old group code is never reused for a different group.
        /// </summary>
        public async Task<bool> Delete(string code)
        {
            var _code = NormalizeCode(code);

            var _entity = await _dbContext.ControlGroups.FirstOrDefaultAsync(x => x.Code == _code)
                          ?? throw new Exception("Control Group " + _code + " not found.");

            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            _entity.Status = (int)Status.Deleted;
            _entity.ModificationDate = DateTime.UtcNow;
            _entity.ModifiedBy = UserSession.CUser();

            await _dbContext.SaveChangesAsync();
            await AssignControlCodes(_code, Array.Empty<string>());
            await _transaction.CommitAsync();

            return true;
        }

        /// <summary>
        /// The control codes of the given groups - what the Control Group ledgers filter on.
        /// </summary>
        public async Task<string[]> GetControlCodesOfGroups(string[] groupCodes)
        {
            if (groupCodes.Length == 0)
                return Array.Empty<string>();

            return await _dbContext.Controls
                                   .AsNoTracking()
                                   .Where(x => x.ControlGroupCode != null && groupCodes.Contains(x.ControlGroupCode))
                                   .Select(x => x.Code)
                                   .ToArrayAsync();
        }

        /// <summary>
        /// Makes the group hold exactly these codes: codes left out are freed, listed codes move in
        /// (out of whichever group held them before - the popup asks the user before that).
        /// </summary>
        private async Task AssignControlCodes(string groupCode, IReadOnlyCollection<string> controlCodes)
        {
            var _now = DateTime.UtcNow;
            var _user = UserSession.CUser();

            await _dbContext.Controls
                            .Where(x => x.ControlGroupCode == groupCode && !controlCodes.Contains(x.Code))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.ControlGroupCode, (string?)null)
                                                      .SetProperty(p => p.ModificationDate, _now)
                                                      .SetProperty(p => p.ModifiedBy, _user));

            if (controlCodes.Count == 0)
                return;

            await _dbContext.Controls
                            .Where(x => controlCodes.Contains(x.Code) && x.ControlGroupCode != groupCode)
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.ControlGroupCode, groupCode)
                                                      .SetProperty(p => p.ModificationDate, _now)
                                                      .SetProperty(p => p.ModifiedBy, _user));
        }

        private async Task<string[]> ValidateControlCodes(List<string>? controlCodes)
        {
            var _codes = (controlCodes ?? new List<string>())
                         .Where(x => !string.IsNullOrWhiteSpace(x))
                         .Select(x => x.Trim())
                         .Distinct()
                         .ToArray();

            if (_codes.Length == 0)
                throw new Exception("Select at least one Control Code.");

            var _found = await _dbContext.Controls
                                         .Where(x => _codes.Contains(x.Code))
                                         .Select(x => x.Code)
                                         .ToListAsync();

            var _missing = _codes.Except(_found).ToList();

            if (_missing.Count > 0)
                throw new Exception("Control Code not found: " + string.Join(", ", _missing));

            return _codes;
        }

        private static string ValidateName(string? name)
        {
            var _name = name?.Trim();

            if (string.IsNullOrEmpty(_name))
                throw new Exception("Control Group Name is required.");

            if (_name.Length > 40)
                throw new Exception("Control Group Name can have at most 40 characters.");

            return _name;
        }

        private static string NormalizeCode(string? code)
        {
            var _code = code?.Trim() ?? string.Empty;

            if (_code.Length == 0 || !_code.All(char.IsDigit))
                throw new Exception("Control Group Code must be a number.");

            _code = _code.PadLeft(Constants.CONTROL_GROUP_LENGTH, '0');

            if (_code.Length > Constants.CONTROL_GROUP_LENGTH)
                throw new Exception("Control Group Code can have at most " + Constants.CONTROL_GROUP_LENGTH + " digits.");

            return _code;
        }
    }
}
