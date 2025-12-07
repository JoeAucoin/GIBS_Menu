using System.Collections.Generic;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public interface IMenuOptionRepository
    {
        IEnumerable<MenuOption> GetMenuOptionsByItem(int itemId);
        MenuOption GetMenuOption(int optionId);
        void AddMenuOption(MenuOption menuOption);
        void UpdateMenuOption(MenuOption menuOption);
        void DeleteMenuOption(int optionId);
        void DeleteMenuOptionsByItem(int itemId);
    }
}