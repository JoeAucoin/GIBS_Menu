using System.Collections.Generic;
using System.Linq;
using DotNetNuke.Data;
using DotNetNuke.Framework;
using DotNetNuke.Common.Utilities; // For DataCache.ClearCache and CacheItemPriority
using DotNetNuke.Collections; // Assuming this is needed for some LINQ extensions, if not, can remove

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuItemAttributeRepository : IMenuItemAttributeRepository
    {
        public static MenuItemAttributeRepository Instance
        {
            get { return new MenuItemAttributeRepository(); }
        }

        public IEnumerable<MenuItemAttribute> GetMenuItemAttributes(int moduleId, bool isActive)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                IQueryable<MenuItemAttribute> query = rep.Get(moduleId).AsQueryable(); // Uses [Scope("ModuleId")]

                if (isActive)
                {
                    query = query.Where(a => a.IsActive == true);
                }
                return query.OrderBy(a => a.SortOrder).ThenBy(a => a.AttributeName).ToList();
            }
        }

        public MenuItemAttribute GetMenuItemAttribute(int attributeId, int moduleId)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                return rep.GetById(attributeId, moduleId); // Uses [Scope("ModuleId")]
            }
        }

        public void AddMenuItemAttribute(MenuItemAttribute attribute)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                rep.Insert(attribute);
                CacheController.FlushMenuItemAttributesCache(attribute.ModuleId);
            }
        }

        public void UpdateMenuItemAttribute(MenuItemAttribute attribute)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                rep.Update(attribute);
                CacheController.FlushMenuItemAttributesCache(attribute.ModuleId);
            }
        }

        public void DeleteMenuItemAttribute(int attributeId, int moduleId)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                // CORRECTED FOR Delete: Get the entity first, then delete it by object.
                MenuItemAttribute attributeToDelete = rep.GetById(attributeId, moduleId);
                if (attributeToDelete != null)
                {
                    rep.Delete(attributeToDelete);
                }
                CacheController.FlushMenuItemAttributesCache(moduleId);
            }
        }

        
        public int GetMaxSortOrder(int moduleId)
        {
            using (var context = DataContext.Instance())
            {
                var rep = context.GetRepository<MenuItemAttribute>();
                // Get all attributes for the module, order by SortOrder descending, and take the first one.
                // If no attributes exist, return 0 or 1 as a starting point.
                return rep.Get(moduleId) // Uses the [Scope("ModuleId")]
                          .Where(a => a.ModuleId == moduleId) // Redundant with scope, but safe.
                          .OrderByDescending(a => a.SortOrder)
                          .Select(a => a.SortOrder)
                          .FirstOrDefault(); // Will return 0 if no elements, which is a good default
            }
        }


        /// <summary>
        /// Gets all active MenuItemAttribute entities associated with a specific MenuItem.
        /// </summary>
        /// <param name="itemID">The ID of the MenuItem.</param>
        /// <param name="moduleId">The ID of the current module (for scoping MenuItemAttributes).</param>
        /// <returns>An enumerable collection of MenuItemAttribute objects.</returns>
        public IEnumerable<MenuItemAttribute> GetByMenuItemID(int itemID, int moduleId)
        {
            using (var context = DataContext.Instance())
            {
                // Ensure your table and column names in the SQL match your database schema exactly.
                // Common table names:
                // MenuItemAttribute: The table storing attribute details (AttributeID, AttributeName, AttributeColor, etc.)
                // MenuItem_MenuItemAttribute: The linking table (MenuItemID, AttributeID)
                string sql = @"SELECT ma.*
                               FROM dbo.MenuItemAttribute ma
                               INNER JOIN dbo.MenuItem_MenuItemAttribute mma ON ma.AttributeID = mma.AttributeID
                               WHERE mma.MenuItemID = @0 
                                 AND ma.ModuleId = @1 
                                 AND ma.IsActive = 1
                               ORDER BY ma.SortOrder, ma.AttributeName;";
                // Added AttributeName to sort order for consistency if SortOrder is the same.

                return context.ExecuteQuery<MenuItemAttribute>(System.Data.CommandType.Text, sql, itemID, moduleId);
            }
        }

        public class CacheController
        {
            public static void FlushMenuItemAttributesCache(int moduleId)
            {
                string cacheKey = string.Format("{0}_ModuleId={1}", "MenuItemAttributesCache", moduleId);
                DataCache.ClearCache(cacheKey);
            }
        }
    }
}