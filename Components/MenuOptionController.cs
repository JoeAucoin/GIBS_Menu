using GIBS.Modules.GIBS_Menu.Components;
using System.Collections.Generic;
using System.Linq;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public static class MenuOptionController
    {
        private static readonly IMenuOptionRepository _repository = MenuOptionRepository.Instance;

        /// <summary>
        /// Gets all active MenuOption entities for a specific MenuItem.
        /// </summary>
        /// <param name="itemId">The ID of the MenuItem.</param>
        /// <returns>A list of MenuOption objects.</returns>
        public static List<MenuOption> GetMenuOptionsByItemID(int itemId)
        {
            // The repository method GetMenuOptionsByItem already filters by ItemID.
            // We might add an IsActive filter here if the repository doesn't handle it.
            // Assuming GetMenuOptionsByItem returns all options for an item,
            // and we only want active ones for display.
            var options = _repository.GetMenuOptionsByItem(itemId);
            return options?.Where(o => o.IsActive).ToList() ?? new List<MenuOption>();
        }

        // You can add other static methods here to interact with MenuOptions if needed
        // for other parts of your module, e.g.:
        // public static MenuOption GetMenuOption(int optionId)
        // {
        //     return _repository.GetMenuOption(optionId);
        // }
    }
}