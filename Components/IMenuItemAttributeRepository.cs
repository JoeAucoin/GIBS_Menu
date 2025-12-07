using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuItemAttributeRepository
    {
        IEnumerable<MenuItemAttribute> GetMenuItemAttributes(int moduleId, bool isActive);
        MenuItemAttribute GetMenuItemAttribute(int attributeId, int moduleId);
        void AddMenuItemAttribute(MenuItemAttribute attribute);
        void UpdateMenuItemAttribute(MenuItemAttribute attribute);
        void DeleteMenuItemAttribute(int attributeId, int moduleId);

        // ADD THIS LINE:
        int GetMaxSortOrder(int moduleId); // Assuming it takes moduleId as a scope/filter

        // Ensure this method signature is present
        IEnumerable<MenuItemAttribute> GetByMenuItemID(int itemID, int moduleId);

    }
}