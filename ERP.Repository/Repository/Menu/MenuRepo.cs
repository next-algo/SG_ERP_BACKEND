using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    public class MenuRepo : IMenuRepo
    {
        private DbContext _dbContext;

        public MenuRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<MenuVM> GetMenuList()
        {
            var returnResult = _dbContext.Menu.Where(x => x.Status != (int)Common.Status.Deleted).Select(x => new MenuVM
            {
                Type = x.Type,
                State = x.State,
                MCode = x.MCode,
                Name = x.Name,
                WebIndex = x.WebIndex,
                Icon = x.Icon,
                Description = x.Description,
            }).ToList();
            return returnResult;
        }

        public async Task<List<MenuVM>> GetMenuListWithUserCount()
        {
            var result = await _dbContext.Menu
                                        .Where(m => m.Status != (int)Common.Status.Deleted)
                                        .GroupJoin(
                                            _dbContext.UserPriviliges,
                                            m => m.MCode,
                                            up => up.WebCode,
                                            (m, userGroup) => new MenuVM
                                            {
                                                MCode = m.MCode,
                                                Name = m.Name,
                                                Type = m.Type,
                                                State = m.State,
                                                WebIndex = m.WebIndex,
                                                Icon = m.Icon,
                                                Description = m.Description,

                                                // No need for Any() — Count handles empty
                                                UserCount = userGroup.Count(),

                                                // EF will translate this
                                                Users = userGroup
                                                .Select(u => u.User.UserName)
                                                .OrderBy(x => x)
                                                .ToList()
                                            })
                                        .AsNoTracking()
                                        .ToListAsync();

            return result;
        }
        public async Task<List<dynamic>> UserDetailsWithPermission(string webCode)
        {
            var result = await _dbContext.UserPriviliges
                .Where(x => x.WebCode == webCode)
                .Select(x => new
                {
                    x.UserId,
                    x.User!.UserName,
                    x.User.FirstName,
                    x.User.LastName,
                    x.User.IRole.Name,
                    x.Permission
                })
                .OrderBy(x => x.FirstName)
                .AsNoTracking()
                .ToListAsync();

            return result.Cast<dynamic>().ToList();
        }

        public List<MenuVM> GetAllowedMenu(string userId)
        {
            var returnResult = (from m in _dbContext.Menu
                                join up in _dbContext.UserPriviliges
                                on m.MCode equals up.WebCode
                                where up.User.Id == userId && m.Status != (int)Common.Status.Deleted
                                select new MenuVM
                                {
                                    MCode = m.MCode,
                                    WebIndex = m.WebIndex,
                                    Name = m.Name,
                                    Icon = m.Icon,
                                    Type = m.Type,
                                    State = m.State,
                                    Description = m.Description,
                                }).ToList();

            return returnResult;
        }
        public List<UserPriviligiesVM> GetUserMenuPriviligies(string userId)
        {
            var returnResult = (from up in _dbContext.UserPriviliges
                                where up.User.Id == userId
                                select new UserPriviligiesVM
                                {
                                    WebCode = up.WebCode,
                                    Permission = _Converter.ConvertStringToBoolArray(up.Permission)
                                }).ToList();

            return returnResult;
        }
        public List<MenuVM> GetTopLevelMenu()
        {
            var returnResult = _dbContext.Menu
            .Where(x => x.Status != (int)Common.Status.Deleted && x.MCode.EndsWith("-000-000"))
            .OrderBy(x => x.WebIndex)
            .Select(x => new MenuVM
            {
                Type = x.Type,
                State = x.State,
                MCode = x.MCode,
                Name = x.Name,
                WebIndex = x.WebIndex,
                Icon = x.Icon,
            }).ToList();
            return returnResult;
        }

        public async Task<string?> GetMenuCodeByURL(string URL)
        {
            string? _finalMenuCode = "";
            var _query = URL.Split('/');

            if (_query.Length >= 1)
            {
                _finalMenuCode = await _dbContext.Menu
               .Where(x => x.Status != (int)Common.Status.Deleted && x.Name == _query[0])
               .Select(x => x.MCode)
               .FirstOrDefaultAsync();
            }

            if (_query.Length >= 2)
            {
                _finalMenuCode = await _dbContext.Menu
               .Where(x => x.Status != (int)Common.Status.Deleted && x.State == _query[1] && x.MCode.StartsWith(_finalMenuCode.Substring(0, 2)))
               .Select(x => x.MCode)
               .FirstOrDefaultAsync();
            }

            if (_query.Length == 3)
            {
                _finalMenuCode = await _dbContext.Menu
               .Where(x => x.Status != (int)Common.Status.Deleted && x.State == _query[2] && x.MCode.StartsWith(_finalMenuCode.Substring(0, 6)))
               .Select(x => x.MCode)
               .FirstOrDefaultAsync();
            }
            return _finalMenuCode;
        }


        #region For Super Admin
        public List<MenuVM> GetMenuWithoutTopLevel()
        {
            var returnResult = _dbContext.Menu
            .Where(x => x.Status != (int)Common.Status.Deleted && !x.MCode.EndsWith("-000-000"))
            .OrderBy(x => x.WebIndex)
            .Select(x => new MenuVM
            {
                Type = x.Type,
                State = x.State,
                MCode = x.MCode,
                Name = x.Name,
                WebIndex = x.WebIndex,
                Icon = x.Icon,
                Description = x.Description,
            }).ToList();
            return returnResult;
        }
        #endregion

        #region  For Super Admin - All Menu
        public List<MenuVM> GetMenuWithoutTopLevel_ALL_MENU()
        {
            var returnResult = _dbContext.Menu
            .Where(x => !x.MCode.EndsWith("-000-000"))
            .OrderBy(x => x.WebIndex)
            .Select(x => new MenuVM
            {
                Type = x.Type,
                State = x.State,
                MCode = x.MCode,
                Name = x.Name,
                WebIndex = x.WebIndex,
                Icon = x.Icon,
                Description = x.Description,
                Status = x.Status,
            }).ToList();
            return returnResult;
        }

        public List<MenuVM> GetMenuList_ALL_MENU()
        {
            var returnResult = _dbContext.Menu.Select(x => new MenuVM
            {
                Type = x.Type,
                State = x.State,
                MCode = x.MCode,
                Name = x.Name,
                WebIndex = x.WebIndex,
                Icon = x.Icon,
                Description = x.Description,
                Status = x.Status,
            }).ToList();
            return returnResult;
        }

        public List<Menu> UpdateMenu(List<Menu> menus)
        {
            _dbContext.Menu.RemoveRange(_dbContext.Menu);

            _dbContext.AddRange(menus);

            _dbContext.SaveChanges();

            return menus;
        }
        #endregion

    }
}
