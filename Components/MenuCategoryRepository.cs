// Components/MenuCategoryRepository.cs
using DotNetNuke.Common.Utilities; // For DataCache, if used
using DotNetNuke.Data;
using DotNetNuke.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuCategoryRepository : ServiceLocator<IMenuCategoryRepository, MenuCategoryRepository>, IMenuCategoryRepository
    {
        private readonly IDataContext _dataContext;

        public MenuCategoryRepository() : this(DotNetNuke.Data.DataContext.Instance()) { }

        public MenuCategoryRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        protected override Func<IMenuCategoryRepository> GetFactory()
        {
            return () => new MenuCategoryRepository();
        }

        #region Public Methods

        public MenuCategory GetCategory(int categoryId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            // Ensure you are using Get(moduleId) to scope the query
            return repository.Get(moduleId).FirstOrDefault(mc => mc.CategoryID == categoryId);
        }

        public IEnumerable<MenuCategory> GetMenuCategories(int moduleId, int menuTypeId, bool onlyActive)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            IQueryable<MenuCategory> query = repository.Get(moduleId).AsQueryable();

            if (menuTypeId > 0)
            {
                query = query.Where(mc => mc.MenuTypeID == menuTypeId);
            }
            if (onlyActive)
            {
                query = query.Where(mc => mc.IsActive);
            }

            return query.ToList();
        }

        // Implementation for AddCategory
        public void AddCategory(MenuCategory category)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            repository.Insert(category);
            MenuCategoryCacheController.FlushMenuCategoriesCache(category.ModuleId);
        }

        // Implementation for UpdateCategory
        public void UpdateCategory(MenuCategory category)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            repository.Update(category);
            MenuCategoryCacheController.FlushMenuCategoriesCache(category.ModuleId);
        }

        // Implementation for DeleteCategory
        public void DeleteCategory(int categoryId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            // Use a WHERE clause to ensure correct deletion based on both CategoryID and ModuleId
            repository.Delete("WHERE CategoryID = @0 AND ModuleId = @1", categoryId, moduleId);
            MenuCategoryCacheController.FlushMenuCategoriesCache(moduleId);
        }

        // Implementation for GetMaxSortOrder(int moduleId)
        public int GetMaxSortOrder(int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            // Returns 0 if no categories found for the module
            return repository.Get(moduleId).Max(mc => (int?)mc.SortOrder) ?? 0;
        }

        // Implementation for GetMaxSortOrder(int moduleId, int menuTypeId)
        public int GetMaxSortOrder(int moduleId, int menuTypeId)
        {
            var repository = _dataContext.GetRepository<MenuCategory>();
            // Filter by MenuTypeID and ModuleId
            return repository.Get(moduleId)
                             .Where(mc => mc.MenuTypeID == menuTypeId)
                             .Max(mc => (int?)mc.SortOrder) ?? 0;
        }

        #endregion

        public class MenuCategoryCacheController
        {
            public static void FlushMenuCategoriesCache(int moduleId)
            {
                string cacheKey = string.Format("{0}_ModuleID={1}", "GIBS_MenuCategoriesCache", moduleId);
                DotNetNuke.Common.Utilities.DataCache.ClearCache(cacheKey);
            }

            public static void ClearAllMenuCategoriesCache()
            {
                DotNetNuke.Common.Utilities.DataCache.ClearCache("GIBS_MenuCategoriesCache");
            }
        }
    }
}