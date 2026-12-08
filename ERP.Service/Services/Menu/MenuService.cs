using AutoMapper;
using ERP.Common;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepo _menuRepository;
        private readonly IMapper _mapper;


        public MenuService(IMenuRepo menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public List<MenuVM> GetAllowedMenu(string userId)
        {
            var _allowedMenuList = _menuRepository.GetAllowedMenu(userId);

            var _allmenuList = _menuRepository.GetMenuList();

            var _subMenu = _allowedMenuList.Where(x => !x.MCode.EndsWith("000")).ToList();

            foreach (var item in _subMenu)
            {
                //Find Parent Menu
                var __parentMenu = _allmenuList.Where(x => x.MCode == item.MCode.Substring(0, 7) + "000").ToList().FirstOrDefault();
                if (__parentMenu != null && _allowedMenuList.Where(x => x.MCode == __parentMenu.MCode).ToList().Count == 0)
                {
                    _allowedMenuList.Add(__parentMenu);
                }
            }

            var _topMenu = GetTopMenuList(_allmenuList);

            //Creating Task List To Keep Track on Each Task
            Task<List<MenuVM>>[] menuTaskList = new Task<List<MenuVM>>[_topMenu.Count];

            //Get Menus
            for (int i = 0; i < _topMenu.Count; i++)
            {
                string __menuCode = _topMenu[i].MCode;
                menuTaskList[i] = Task.Run(() =>
                {
                    return GetMenuType(__menuCode, _allowedMenuList);
                });
            }

            //Wait To Complete All Tasks.
            Task.WaitAll(menuTaskList);

            //Finalizing the Menu
            List<MenuVM> _finalMenu = new List<MenuVM>();

            for (int i = 0; i < _topMenu.Count; i++)
            {
                var __menuTaskListResult = menuTaskList[i].GetAwaiter().GetResult();

                //If Count Zero Means there is no menu list in top level menu
                if (__menuTaskListResult.Count == 0)
                    continue;

                _topMenu[i].Sub = __menuTaskListResult;
                _finalMenu.Add(_topMenu[i]);
            }

            return _finalMenu;
        }
        public List<MenuVM> GetMenuList()
        {
            var _menuList = _menuRepository.GetMenuList();

            var _topMenu = GetTopMenuList(_menuList);

            //Get Menu List Without Top Menu
            _menuList = _menuList.Except(_topMenu).ToList();

            //Creating Task List To Keep Track on Each Task
            Task<List<MenuVM>>[] menuTaskList = new Task<List<MenuVM>>[_topMenu.Count];

            //Get Menus
            for (int i = 0; i < _topMenu.Count; i++)
            {
                string __menuCode = _topMenu[i].MCode;
                menuTaskList[i] = Task.Run(() =>
                {
                    return GetMenuType(__menuCode, _menuList);
                });
            }

            //Wait To Complete All Tasks.
            Task.WaitAll(menuTaskList);

            //Finalizing the Menu
            List<MenuVM> _finalMenu = new List<MenuVM>();

            for (int i = 0; i < _topMenu.Count; i++)
            {
                _topMenu[i].Sub = menuTaskList[i].GetAwaiter().GetResult();
                _finalMenu.Add(_topMenu[i]);
            }

            return _finalMenu;
        }
        public List<MenuVM> GetMenuType(string mCode, List<MenuVM> menuList)
        {
            //Menu Having Specialized Type and Having type of LINK & DROPDOWN / In Sorted Form
            List<MenuVM> _tempMenu = menuList.Where(x => x.MCode.StartsWith(mCode.Substring(0, 2)) && (x.Type == MenuTypes.DropDown || x.Type == MenuTypes.Link)).OrderBy(x => x.WebIndex).ToList();

            //Now Insert Menu in DROPDOWN
            _tempMenu.Where(x => x.Type == MenuTypes.DropDown).ToList().ForEach(x => x.Sub = GetDropDownList(x.MCode.Remove(6), menuList));

            return new List<MenuVM>(_tempMenu);
        }
        public List<MenuVM> GetDropDownList(string sMenuCode, List<MenuVM> menuList)
        {
            //In Sorted Form
            return menuList.Where(x => x.MCode.StartsWith(sMenuCode) && !x.MCode.EndsWith("000")).OrderBy(x => x.WebIndex).ToList();
        }
        public List<MenuVM> GetTopMenuList(List<MenuVM> menuList)
        {
            //In Sorted Form
            return menuList.Where(x => x.MCode.EndsWith("-000-000")).OrderBy(x => x.WebIndex).ToList();
        }
        public List<UserPriviligiesVM> GetUserMenuPriviligies(string userId)
        {
            return _menuRepository.GetUserMenuPriviligies(userId);
        }

        public async Task<string?> GetMenuCodeByURL(string URL)
        {
            return await _menuRepository.GetMenuCodeByURL(URL);
        }
        public async Task<List<dynamic>> UserDetailsWithPermission(string webCode)
        {
            return await _menuRepository.UserDetailsWithPermission(webCode);
        }

        #region For Super Admin
        public List<MenuVM> GetMenuForSA()
        {
            var _allowedMenuList = _menuRepository.GetMenuWithoutTopLevel();

            var _allmenuList = _menuRepository.GetMenuList();

            var _subMenu = _allowedMenuList.Where(x => !x.MCode.EndsWith("000")).ToList();

            foreach (var item in _subMenu)
            {
                //Find Parent Menu
                var __parentMenu = _allmenuList.Where(x => x.MCode == item.MCode.Substring(0, 7) + "000").ToList().FirstOrDefault();
                if (__parentMenu != null && _allowedMenuList.Where(x => x.MCode == __parentMenu.MCode).ToList().Count == 0)
                {
                    _allowedMenuList.Add(__parentMenu);
                }
            }

            var _topMenu = GetTopMenuList(_allmenuList);

            //Creating Task List To Keep Track on Each Task
            Task<List<MenuVM>>[] menuTaskList = new Task<List<MenuVM>>[_topMenu.Count];

            //Get Menus
            for (int i = 0; i < _topMenu.Count; i++)
            {
                string __menuCode = _topMenu[i].MCode;
                menuTaskList[i] = Task.Run(() =>
                {
                    return GetMenuType(__menuCode, _allowedMenuList);
                });
            }

            //Wait To Complete All Tasks.
            Task.WaitAll(menuTaskList);

            //Finalizing the Menu
            List<MenuVM> _finalMenu = new List<MenuVM>();

            for (int i = 0; i < _topMenu.Count; i++)
            {
                var __menuTaskListResult = menuTaskList[i].GetAwaiter().GetResult();

                //If Count Zero Means there is no menu list in top level menu
                if (__menuTaskListResult.Count == 0)
                    continue;

                _topMenu[i].Sub = __menuTaskListResult;
                _finalMenu.Add(_topMenu[i]);
            }

            return _finalMenu;
        }

        public List<UserPriviligiesVM> SetAllPermissionForSA()
        {
            var _menu = _menuRepository.GetMenuWithoutTopLevel();
            List<UserPriviligiesVM> priviligiesVM = new List<UserPriviligiesVM>();
            foreach (var item in _menu)
            {
                priviligiesVM.Add(new UserPriviligiesVM { WebCode = item.MCode, Permission = new bool[] { true, true, true, true, true, true } });
            }
            return priviligiesVM;
        }

        public List<MenuVM> UpdateMenu(List<MenuVM> menus)
        {
            List<Repository.Menu> menu = new List<Repository.Menu>();
            foreach (var level1 in menus)
            {
                menu.Add(_mapper.Map<Repository.Menu>(level1));
                if (level1?.Sub != null)
                {
                    foreach (var level2 in level1?.Sub)
                    {
                        menu.Add(_mapper.Map<Repository.Menu>(level2));
                        if (level2?.Sub != null)
                        {
                            foreach (var level3 in level2?.Sub)
                            {
                                menu.Add(_mapper.Map<Repository.Menu>(level3));
                            }
                        }
                    }
                }

            }
            return _mapper.Map<List<MenuVM>>(_menuRepository.UpdateMenu(menu));
        }
        #endregion

        #region For Super Admin - Delete Also
        public List<MenuVM> GetMenuForSA_ALL_MENU()
        {
            var _allowedMenuList = _menuRepository.GetMenuWithoutTopLevel_ALL_MENU();

            var _allmenuList = _menuRepository.GetMenuList_ALL_MENU();

            var _subMenu = _allowedMenuList.Where(x => !x.MCode.EndsWith("000")).ToList();

            foreach (var item in _subMenu)
            {
                //Find Parent Menu
                var __parentMenu = _allmenuList.Where(x => x.MCode == item.MCode.Substring(0, 7) + "000").ToList().FirstOrDefault();
                if (__parentMenu != null && _allowedMenuList.Where(x => x.MCode == __parentMenu.MCode).ToList().Count == 0)
                {
                    _allowedMenuList.Add(__parentMenu);
                }
            }

            var _topMenu = GetTopMenuList(_allmenuList);

            //Creating Task List To Keep Track on Each Task
            Task<List<MenuVM>>[] menuTaskList = new Task<List<MenuVM>>[_topMenu.Count];

            //Get Menus
            for (int i = 0; i < _topMenu.Count; i++)
            {
                string __menuCode = _topMenu[i].MCode;
                menuTaskList[i] = Task.Run(() =>
                {
                    return GetMenuType(__menuCode, _allowedMenuList);
                });
            }

            //Wait To Complete All Tasks.
            Task.WaitAll(menuTaskList);

            //Finalizing the Menu
            List<MenuVM> _finalMenu = new List<MenuVM>();

            for (int i = 0; i < _topMenu.Count; i++)
            {
                var __menuTaskListResult = menuTaskList[i].GetAwaiter().GetResult();

                //If Count Zero Means there is no menu list in top level menu
                if (__menuTaskListResult.Count == 0)
                    continue;

                _topMenu[i].Sub = __menuTaskListResult;
                _finalMenu.Add(_topMenu[i]);
            }

            return _finalMenu;
        }
        #endregion


        public async Task<List<MenuVM>> GetMenuList_UserCount()
        {
            var allMenus = await _menuRepository.GetMenuListWithUserCount();

            // Partition in a single pass — avoids Except() which is O(n²)
            var topMenus = new List<MenuVM>();
            var subMenus = new List<MenuVM>();

            foreach (var menu in allMenus)
            {
                if (menu.MCode.EndsWith("-000-000"))
                    topMenus.Add(menu);
                else
                    subMenus.Add(menu);
            }

            topMenus.Sort((a, b) => a.WebIndex.CompareTo(b.WebIndex));

            // Pre-group sub-menus by their 2-char prefix to avoid repeated scans per top menu
            var subMenusByPrefix = subMenus
                .GroupBy(m => m.MCode[..2])
                .ToDictionary(g => g.Key, g => g.ToList());

            // Process each top menu's subtree in parallel
            var results = new MenuVM[topMenus.Count];
            Parallel.For(0, topMenus.Count, i =>
            {
                var top = topMenus[i];
                top.Sub = BuildSubMenu(top.MCode[..2], subMenusByPrefix);
                results[i] = top;
            });

            return new List<MenuVM>(results);
        }

        private List<MenuVM> BuildSubMenu(string prefix, Dictionary<string, List<MenuVM>> subMenusByPrefix)
        {
            if (!subMenusByPrefix.TryGetValue(prefix, out var candidates))
                return new List<MenuVM>();

            // Single pass: separate links/dropdowns from deeper items
            var visible = new List<MenuVM>();
            foreach (var menu in candidates)
            {
                if (menu.Type == MenuTypes.DropDown || menu.Type == MenuTypes.Link)
                    visible.Add(menu);
            }

            visible.Sort((a, b) => a.WebIndex.CompareTo(b.WebIndex));

            // Populate dropdown children — group by 6-char prefix once
            var dropdownChildLookup = candidates
                .GroupBy(m => m.MCode.Length >= 6 ? m.MCode[..6] : m.MCode)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var menu in visible)
            {
                if (menu.Type == MenuTypes.DropDown)
                {
                    string dropKey = menu.MCode.Length >= 6 ? menu.MCode[..6] : menu.MCode;
                    menu.Sub = dropdownChildLookup.TryGetValue(dropKey, out var children)
                        ? children
                            .Where(c => c != menu)                  // exclude self
                            .OrderBy(c => c.WebIndex)
                            .ToList()
                        : new List<MenuVM>();
                }
            }

            return visible;
        }

    }
}
