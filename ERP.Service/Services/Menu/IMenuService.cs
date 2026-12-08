using ERP.Common;

namespace ERP.Service.Services
{
    public interface IMenuService
    {
        public List<MenuVM> GetMenuList();
        public List<MenuVM> GetAllowedMenu(string userId);
        public List<UserPriviligiesVM> GetUserMenuPriviligies(string userId);

        public List<MenuVM> GetMenuForSA();
        public List<MenuVM> GetMenuForSA_ALL_MENU();
        public List<UserPriviligiesVM> SetAllPermissionForSA();

        public Task<string?> GetMenuCodeByURL(string URL);
        public List<MenuVM> UpdateMenu(List<MenuVM> menus);

        public Task<List<MenuVM>> GetMenuList_UserCount();
        public Task<List<dynamic>> UserDetailsWithPermission(string webCode);
    }
}
