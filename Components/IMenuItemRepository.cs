// Components/IMenuItemRepository.cs
using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuItemRepository
    {
        MenuItem GetMenuItem(int menuItemId, int moduleId);
        void AddMenuItem(MenuItem menuItem);
        void UpdateMenuItem(MenuItem menuItem);
        void DeleteMenuItem(int menuItemId, int moduleId);
        // Corrected GetMaxSortOrder signature
        int GetMaxSortOrder(int moduleId, int categoryId);

        // This is the specific overload that will resolve CS1501
        IEnumerable<MenuItemViewModel> GetMenuItems(int moduleId, int? menuTypeId, int? categoryId, bool onlyActive);
    }
}