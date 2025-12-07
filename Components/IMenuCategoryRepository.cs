using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuCategoryRepository
    {
        // Corrected: Now takes moduleId as a second argument
        // ... other methods ...
        MenuCategory GetCategory(int categoryId, int moduleId); // Added moduleId for consistency
        IEnumerable<MenuCategory> GetMenuCategories(int moduleId, int menuTypeId, bool onlyActive);
        // ... other methods ...
        void AddCategory(MenuCategory category);
        void UpdateCategory(MenuCategory category);
        void DeleteCategory(int categoryId, int moduleId);
        int GetMaxSortOrder(int moduleId);
        int GetMaxSortOrder(int moduleId, int menuTypeId);
    }
}