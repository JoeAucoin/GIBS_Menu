// Components/IMenuItem_MenuItemAttributeRepository.cs (Update this file)
using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuItem_MenuItemAttributeRepository
    {
        // Get all attributes for a specific MenuItem (consolidated name)
        IEnumerable<MenuItem_MenuItemAttribute> GetAttributesByMenuItem(int menuItemId);

        // Delete all attributes for a specific MenuItem
        void DeleteByMenuItem(int menuItemId); // Renamed for clarity from DeleteMenuItemMenuItemAttributesByMenuItem

        // Add a single relationship
        void AddMenuItemAttribute(MenuItem_MenuItemAttribute link); // Renamed for clarity from AddMenuItemMenuItemAttribute

        /// <summary>
        /// Saves the selected attributes for a given MenuItem.
        /// This typically involves deleting existing relationships and then re-inserting the new ones.
        /// </summary>
        /// <param name="menuItemId">The ID of the MenuItem.</param>
        /// <param name="selectedAttributeIds">A collection of AttributeIDs to associate with the MenuItem.</param>
        void SaveMenuItemAttributes(int menuItemId, IEnumerable<int> selectedAttributeIds);
    }
}