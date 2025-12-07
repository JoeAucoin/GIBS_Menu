using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuTypeRepository
    {
        // Corrected: Now takes moduleId as a second argument
        MenuType GetMenuType(int menuTypeId, int moduleId);
        IEnumerable<MenuType> GetMenuTypes(int moduleId, bool onlyActive);
        void AddMenuType(MenuType menuType);
        void UpdateMenuType(MenuType menuType);
        void DeleteMenuType(int menuTypeId, int moduleId);
        int GetMaxSortOrder(int moduleId);
    }
}