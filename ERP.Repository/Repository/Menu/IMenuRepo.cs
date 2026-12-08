using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IMenuRepo
    {
        public List<MenuVM> GetMenuList();
        public List<MenuVM> GetAllowedMenu(string userId);
        public List<MenuVM> GetTopLevelMenu();
        public List<UserPriviligiesVM> GetUserMenuPriviligies(string userId);
        public List<MenuVM> GetMenuWithoutTopLevel();
        public Task<string?> GetMenuCodeByURL(string URL);
        public List<MenuVM> GetMenuWithoutTopLevel_ALL_MENU();
        public List<MenuVM> GetMenuList_ALL_MENU();
        public List<Menu> UpdateMenu(List<Menu> menus);


        public Task<List<MenuVM>> GetMenuListWithUserCount();
        public Task<List<dynamic>> UserDetailsWithPermission(string webCode);

    }
}
