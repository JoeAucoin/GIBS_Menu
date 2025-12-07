// Components/MenuItemRepository.cs
using DotNetNuke.Common.Utilities;
using DotNetNuke.Data;
using DotNetNuke.Framework;
using DotNetNuke.Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuItemRepository : ServiceLocator<IMenuItemRepository, MenuItemRepository>, IMenuItemRepository
    {
        private readonly IDataContext _dataContext;

        public MenuItemRepository() : this(DotNetNuke.Data.DataContext.Instance()) { }

        public MenuItemRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        protected override Func<IMenuItemRepository> GetFactory()
        {
            return () => new MenuItemRepository();
        }

        #region Public Methods

        public MenuItem GetMenuItem(int menuItemId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuItem>();
            // Add null check for Get(moduleId) result
            var items = repository.Get(moduleId);
            return items?.FirstOrDefault(mi => mi.ItemID == menuItemId);
        }

        /// <summary>
        //// Implementation for GetMenuItems matching the 4-argument signature, returning MenuItem
        /// </summary>
        /// <param name="menuItem"></param>
        //public IEnumerable<MenuItem> GetMenuItems(int moduleId, int? menuTypeId, int? categoryId, bool onlyActive)
        //{
        //    var repository = _dataContext.GetRepository<MenuItem>();
        //    var allItemsForModule = repository.Get(moduleId);

        //    // CRITICAL FIX: Add a null check here before calling AsQueryable()
        //    if (allItemsForModule == null)
        //    {
        //        return new List<MenuItem>(); // Return an empty list if the source is null
        //    }

        //    IQueryable<MenuItem> query = allItemsForModule.AsQueryable();

        //    if (menuTypeId.HasValue && menuTypeId.Value > 0)
        //    {
        //        query = query.Where(mi => mi.MenuTypeID == menuTypeId.Value);
        //    }
        //    if (categoryId.HasValue && categoryId.Value > 0)
        //    {
        //        query = query.Where(mi => mi.CategoryID == categoryId.Value);
        //    }
        //    if (onlyActive)
        //    {
        //        query = query.Where(mi => mi.IsActive == true);
        //    }

        //    return query.ToList();
        //}

        // Change return type to IEnumerable<MenuItemViewModel>
        public IEnumerable<MenuItemViewModel> GetMenuItems(int moduleId, int? menuTypeId, int? categoryId, bool onlyActive)
        {
            var menuItemRepository = _dataContext.GetRepository<MenuItem>();
            var categoryRepository = _dataContext.GetRepository<MenuCategory>(); // Get repository for MenuCategory
            var menuTypeRepository = _dataContext.GetRepository<MenuType>();     // Get repository for MenuType

            IEnumerable<MenuItem> allItemsForModule = null;
            try
            {
                allItemsForModule = menuItemRepository.Get(moduleId);
            }
            catch (Exception ex)
            {
                Exceptions.LogException(ex);
                System.Web.HttpContext.Current.Response.Write("<h2>ERROR FETCHING MENU ITEMS!</h2>");
                System.Web.HttpContext.Current.Response.Write("<p>Message: " + ex.Message + "</p>");
                System.Web.HttpContext.Current.Response.Write("<p>Source: " + ex.Source + "</p>");
                System.Web.HttpContext.Current.Response.Write("<p>StackTrace: " + ex.StackTrace + "</p>");
                if (ex.InnerException != null)
                {
                    System.Web.HttpContext.Current.Response.Write("<p>Inner Exception: " + ex.InnerException.Message + "</p>");
                    System.Web.HttpContext.Current.Response.Write("<p>Inner StackTrace: " + ex.InnerException.StackTrace + "</p>");
                }
                return new List<MenuItemViewModel>(); // Return empty list of ViewModel on error
            }

            if (allItemsForModule == null)
            {
                System.Web.HttpContext.Current.Response.Write("<h3>Repository.Get(moduleId) returned NULL with no exception caught.</h3>");
                return new List<MenuItemViewModel>(); // Return empty list of ViewModel
            }

            IQueryable<MenuItem> query = allItemsForModule.AsQueryable();

            // Apply preliminary filters here if they significantly reduce the set before joining
            if (menuTypeId.HasValue && menuTypeId.Value > 0)
            {
                query = query.Where(mi => mi.MenuTypeID == menuTypeId.Value);
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(mi => mi.CategoryID == categoryId.Value);
            }
            if (onlyActive)
            {
                query = query.Where(mi => mi.IsActive == true);
            }


            // Fetch all categories and menu types for the current module to join in memory (efficient for smaller lookups)
            var allCategoriesForModule = categoryRepository.Get(moduleId).ToList();
            var allMenuTypesForModule = menuTypeRepository.Get(moduleId).ToList();

            // Perform the LINQ join and project to MenuItemViewModel
            var result = from mi in query
                         join mc in allCategoriesForModule on mi.CategoryID equals mc.CategoryID into categoryGroup
                         from mcJoined in categoryGroup.DefaultIfEmpty() // Left Join behavior
                         join mt in allMenuTypesForModule on mi.MenuTypeID equals mt.MenuTypeID into menuTypeGroup
                         from mtJoined in menuTypeGroup.DefaultIfEmpty() // Left Join behavior
                         select new MenuItemViewModel
                         {
                             // Copy all properties from MenuItem (mi)
                             ItemID = mi.ItemID,
                             ModuleID = mi.ModuleID,
                             ItemName = mi.ItemName,
                             ItemDescription = mi.ItemDescription,
                             Price = mi.Price,
                             SortOrder = mi.SortOrder,
                             IsActive = mi.IsActive,
                             MenuTypeID = mi.MenuTypeID,
                             CategoryID = mi.CategoryID,
                             PriceNote = mi.PriceNote,
                             ItemImage = mi.ItemImage,
                             Calories = mi.Calories,
                             Protein = mi.Protein,
                             Fat = mi.Fat,
                             Carbohydrates = mi.Carbohydrates,
                             Sodium = mi.Sodium,
                             IsNewItem = mi.IsNewItem,
                             CreatedByUserID = mi.CreatedByUserID,
                             CreatedOnDate = mi.CreatedOnDate,
                             LastModifiedByUserID = mi.LastModifiedByUserID,
                             LastModifiedOnDate = mi.LastModifiedOnDate,

                             // Populate the new ViewModel properties
                             CategoryName = mcJoined != null ? mcJoined.CategoryName : "N/A", // Default if no category found
                             MenuTypeName = mtJoined != null ? mtJoined.MenuTypeName : "N/A"   // Default if no menu type found
                         };

            return result.ToList();
        }




        public void AddMenuItem(MenuItem menuItem)
        {
            var repository = _dataContext.GetRepository<MenuItem>();
            repository.Insert(menuItem);
            MenuItemCacheController.FlushMenuItemsCache(menuItem.ModuleID);
        }

        public void UpdateMenuItem(MenuItem menuItem)
        {
            var repository = _dataContext.GetRepository<MenuItem>();
            repository.Update(menuItem);
            MenuItemCacheController.FlushMenuItemsCache(menuItem.ModuleID);
        }

        public void DeleteMenuItem(int menuItemId, int moduleId)
        {
            var repository = _dataContext.GetRepository<MenuItem>();
            repository.Delete("WHERE MenuItemID = @0 AND ModuleId = @1", menuItemId, moduleId);
            MenuItemCacheController.FlushMenuItemsCache(moduleId);
        }

        public int GetMaxSortOrder(int moduleId, int categoryId)
        {
            var repository = _dataContext.GetRepository<MenuItem>();
            var items = repository.Get(moduleId);
            if (items == null)
            {
                return 0; // Return 0 if no items for module to prevent null reference
            }
            return items.Where(mi => mi.CategoryID == categoryId)
                             .Max(mi => (int?)mi.SortOrder) ?? 0;
        }

        #endregion

        public class MenuItemCacheController
        {
            public static void FlushMenuItemsCache(int moduleId)
            {
                string cacheKey = string.Format("{0}_ModuleID={1}", "GIBS_MenuItemsCache", moduleId);
                DotNetNuke.Common.Utilities.DataCache.ClearCache(cacheKey);
            }

            public static void ClearAllMenuItemsCache()
            {
                DotNetNuke.Common.Utilities.DataCache.ClearCache("GIBS_MenuItemsCache");
            }
        }
    }
}