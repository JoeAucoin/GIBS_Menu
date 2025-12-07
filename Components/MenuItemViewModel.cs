// Components/MenuItemViewModel.cs
using System.Collections.Generic;
// using System; // Already present from previous version

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuItemViewModel : MenuItem
    {
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public string MenuTypeName { get; set; }
        public List<MenuItemAttribute> Attributes { get; set; }
        public List<MenuOption> Options { get; set; } // New property for Menu Options

        public MenuItemViewModel()
        {
            Attributes = new List<MenuItemAttribute>();
            Options = new List<MenuOption>(); // Initialize the new list
        }
    }
}