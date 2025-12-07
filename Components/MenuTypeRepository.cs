using DotNetNuke.Data;
using DotNetNuke.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuTypeRepository : ServiceLocator<IMenuTypeRepository, MenuTypeRepository>, IMenuTypeRepository
    {
        private readonly IDataContext _dataContext;

        public MenuTypeRepository() : this(DotNetNuke.Data.DataContext.Instance()) { }

        public MenuTypeRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        protected override Func<IMenuTypeRepository> GetFactory()
        {
            return () => new MenuTypeRepository();
        }

        #region Public Methods (Implementing IMenuTypeRepository)

        // Corrected: Now takes moduleId and filters by it
        public MenuType GetMenuType(int menuTypeId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            // Retrieve based on ModuleId and then filter by MenuTypeID
            return repository.Get(moduleId).FirstOrDefault(mt => mt.MenuTypeID == menuTypeId);
        }

        public IEnumerable<MenuType> GetMenuTypes(int moduleId, bool onlyActive)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            IEnumerable<MenuType> menuTypes;

            if (onlyActive)
            {
                menuTypes = repository.Get(moduleId).Where(mt => mt.IsActive == true).ToList();
            }
            else
            {
                menuTypes = repository.Get(moduleId).ToList();
            }
            return menuTypes;
        }

        public void AddMenuType(MenuType menuType)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            repository.Insert(menuType);
            MenuTypeCacheController.FlushMenuTypesCache(menuType.ModuleId);
        }

        public void UpdateMenuType(MenuType menuType)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            repository.Update(menuType);
            MenuTypeCacheController.FlushMenuTypesCache(menuType.ModuleId);
        }

        public void DeleteMenuType(int menuTypeId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            repository.Delete("WHERE MenuTypeID = @0 AND ModuleId = @1", menuTypeId, moduleId);
            MenuTypeCacheController.FlushMenuTypesCache(moduleId);
        }

        public int GetMaxSortOrder(int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuType>();
            return repository.Get(moduleId).Select(mt => mt.SortOrder).DefaultIfEmpty(0).Max();
        }
        #endregion

        public class MenuTypeCacheController
        {
            public static void FlushMenuTypesCache(int moduleId)
            {
                string cacheKey = string.Format("{0}_ModuleID={1}", "GIBS_MenuTypesCache", moduleId);
                DotNetNuke.Common.Utilities.DataCache.ClearCache(cacheKey);
            }

            public static void ClearAllMenuTypesCache()
            {
                DotNetNuke.Common.Utilities.DataCache.ClearCache("GIBS_MenuTypesCache");
            }
        }
    }
}