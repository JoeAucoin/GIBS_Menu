using GIBS.Modules.GIBS_Menu.Components; // Ensures you can use MenuItemAttribute and IMenuItemAttributeRepository
using System.Collections.Generic;
using System.Linq;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public static class MenuItemAttributeController
    {
        // Get an instance of the repository.
        // This assumes MenuItemAttributeRepository.Instance provides the singleton.
        private static readonly IMenuItemAttributeRepository _repository = MenuItemAttributeRepository.Instance;

        /// <summary>
        /// Gets all active MenuItemAttribute entities associated with a specific MenuItem.
        /// </summary>
        /// <param name="itemID">The ID of the MenuItem.</param>
        /// <param name="moduleId">The ID of the current module (for scoping MenuItemAttributes).</param>
        /// <returns>A list of MenuItemAttribute objects.</returns>
        public static List<MenuItemAttribute> GetMenuItemAttributesByMenuItemID(int itemID, int moduleId)
        {
            // This calls the method GetByMenuItemID in your IMenuItemAttributeRepository implementation
            return _repository.GetByMenuItemID(itemID, moduleId).ToList();
        }

        // You can add other static methods here to interact with MenuItemAttributes if needed
        // For example:
        // public static MenuItemAttribute GetMenuItemAttribute(int attributeId, int moduleId)
        // {
        //     return _repository.GetMenuItemAttribute(attributeId, moduleId);
        // }

        // public static void AddMenuItemAttribute(MenuItemAttribute attribute)
        // {
        //     _repository.AddMenuItemAttribute(attribute);
        // }

        // public static void UpdateMenuItemAttribute(MenuItemAttribute attribute)
        // {
        //     _repository.UpdateMenuItemAttribute(attribute);
        // }

        // public static void DeleteMenuItemAttribute(int attributeId, int moduleId)
        // {
        //     _repository.DeleteMenuItemAttribute(attributeId, moduleId);
        // }
    }
}