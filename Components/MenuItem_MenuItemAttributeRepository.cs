// Components/MenuItem_MenuItemAttributeRepository.cs (Create/Update this file)
using DotNetNuke.Data;
using DotNetNuke.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using DotNetNuke.Common.Utilities; // For DataCache, if used

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuItem_MenuItemAttributeRepository : ServiceLocator<IMenuItem_MenuItemAttributeRepository, MenuItem_MenuItemAttributeRepository>, IMenuItem_MenuItemAttributeRepository
    {
        private readonly IDataContext _dataContext;

        public MenuItem_MenuItemAttributeRepository() : this(DotNetNuke.Data.DataContext.Instance()) { }

        public MenuItem_MenuItemAttributeRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        protected override Func<IMenuItem_MenuItemAttributeRepository> GetFactory()
        {
            return () => new MenuItem_MenuItemAttributeRepository();
        }

        #region Public Methods

        public IEnumerable<MenuItem_MenuItemAttribute> GetAttributesByMenuItem(int menuItemId)
        {
            // Corrected way to execute custom SQL using DAL2
            return _dataContext.ExecuteQuery<MenuItem_MenuItemAttribute>(System.Data.CommandType.Text,
                "SELECT MenuItemID, AttributeID FROM MenuItem_MenuItemAttribute WHERE MenuItemID = @0",
                menuItemId);
        }

        public void DeleteByMenuItem(int menuItemId)
        {
            var repository = _dataContext.GetRepository<MenuItem_MenuItemAttribute>();
            repository.Delete("WHERE MenuItemID = @0", menuItemId);
            // Consider clearing any relevant cache if you have one for this entity.
        }

        public void AddMenuItemAttribute(MenuItem_MenuItemAttribute link)
        {
            //var repository = _dataContext.GetRepository<MenuItem_MenuItemAttribute>();
            //var exists = repository.Find("WHERE MenuItemID = @0 AND AttributeID = @1", link.MenuItemID, link.AttributeID).Any();
            //if (!exists)
            //{
            //    repository.Insert(link);
            //    // Consider clearing any relevant cache.
            //}
            var repository = _dataContext.GetRepository<MenuItem_MenuItemAttribute>();
            repository.Insert(link);
        }

        //public void AddMenuItemAttribute(MenuItem_MenuItemAttribute link)
        //{
        //    _dataContext.Execute(System.Data.CommandType.Text,
        //        "INSERT INTO MenuItem_MenuItemAttribute (MenuItemID, AttributeID) VALUES (@0, @1)",
        //        link.MenuItemID, link.AttributeID);
        //    // Consider clearing any relevant cache.
        //}



        /// <summary>
        /// Saves the selected attributes for a given MenuItem.
        /// This method encapsulates the common many-to-many save pattern:
        /// 1. Delete all existing relationships for the MenuItem.
        /// 2. Insert new relationships based on the provided selectedAttributeIds.
        /// </summary>
        /// <param name="menuItemId">The ID of the MenuItem.</param>
        /// <param name="selectedAttributeIds">A collection of AttributeIDs to associate with the MenuItem.</param>
        public void SaveMenuItemAttributes(int menuItemId, IEnumerable<int> selectedAttributeIds)
        {
            if (menuItemId <= 0)
            {
                throw new ArgumentException("menuItemId must be a valid, non-zero value.", nameof(menuItemId));
            }

            DeleteByMenuItem(menuItemId);

            if (selectedAttributeIds != null)
            {
                foreach (int attributeId in selectedAttributeIds)
                {
                    AddMenuItemAttribute(new MenuItem_MenuItemAttribute
                    {
                        MenuItemID = menuItemId,
                        AttributeID = attributeId
                    });
                }
            }
        }

        #endregion

        // Optional: Implement a cache controller specific to this entity if needed.
        // public class MenuItemMenuItemAttributeCacheController : IRepositoryCacheController { ... }
    }
}