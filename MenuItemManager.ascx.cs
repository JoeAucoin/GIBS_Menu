using DotNetNuke.Abstractions;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Framework; // Add this using directive for ServicesFramework.Instance
using DotNetNuke.Framework.JavaScriptLibraries;
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using GIBS.Modules.GIBS_Menu.Components; // Ensure this is present for your custom components
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls; // Needed for SortDirection

namespace GIBS.Modules.GIBS_Menu
{
    public partial class MenuItemManager : PortalModuleBase
    {
        // Repositories
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IMenuCategoryRepository _menuCategoryRepository;
        private readonly IMenuTypeRepository _menuTypeRepository;
        private readonly IMenuItemAttributeRepository _menuItemAttributeRepository;
        private readonly IMenuItem_MenuItemAttributeRepository _menuItemMenuItemAttributeRepository;
        private readonly IMenuOptionRepository _menuOptionRepository;
        private readonly INavigationManager _navigationManager;

        // Properties for sorting
        private string CurrentSortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "SortOrder"; }
            set { ViewState["SortExpression"] = value; }
        }

        private SortDirection CurrentSortDirection
        {
            get { return (SortDirection)(ViewState["SortDirection"] ?? SortDirection.Ascending); }
            set { ViewState["SortDirection"] = value; }
        }

        public MenuItemManager()
        {
            // Initialize repositories using their static Instance properties
            _menuItemRepository = MenuItemRepository.Instance;
            _menuCategoryRepository = MenuCategoryRepository.Instance;
            _menuTypeRepository = MenuTypeRepository.Instance;
            _menuItemAttributeRepository = MenuItemAttributeRepository.Instance;
            _menuItemMenuItemAttributeRepository = MenuItem_MenuItemAttributeRepository.Instance;
            _menuOptionRepository = MenuOptionRepository.Instance; // Add this line
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            JavaScript.RequestRegistration(CommonJs.jQuery);
            JavaScript.RequestRegistration(CommonJs.jQueryUI);

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Ensure DNN's Services Framework for AJAX is loaded
                JavaScript.RequestRegistration(CommonJs.DnnPlugins); // For DNN 9+, or specific needs
                ServicesFramework.Instance.RequestAjaxScriptSupport();

                if (!IsPostBack)
                {
                    // Initial load: bind dropdowns and grid
                    BindMenuTypeDropdownForFilter();
                    PopulateCategoryDropdownForFilter();
                    BindMenuTypeDropdownForForm(); // Populate MenuType dropdown for form
                    BindCategoryDropdownForForm(null); // Populate categories based on selected MenuType
                    // Bind the grid with initial data
                    BindGrid();

                    // Check if a MenuItemId is provided in the query string (for editing)
                    if (Request.QueryString["menuItemId"] != null)
                    {
                        int menuItemId;
                        if (int.TryParse(Request.QueryString["menuItemId"], out menuItemId))
                        {
                            hidItemID.Value = menuItemId.ToString();
                            LoadMenuItemDetails(menuItemId); // Load existing menu item data

                        }
                    }

                    if (Request.QueryString["cmd"] != null)
                    {

                        if (Request.QueryString["cmd"].ToString() == "new")
                        {
                            //AddNew
                            // Clear the form fields to prepare for a new item entry
                          //  ClearForm();

                            pnlEditMenuItem.Visible = true; // Show the edit panel
                            PanelGrid.Visible = false; // Hide the grid panel
                        }
                    }
                }   
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
            }
        }

        private void BindMenuTypeDropdownForFilter()
        {
            ddlMenuTypeFilter.Items.Clear();
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, true).ToList(); // Get active menu types
            ddlMenuTypeFilter.DataSource = menuTypes.OrderBy(mt => mt.SortOrder);
            ddlMenuTypeFilter.DataValueField = "MenuTypeID";
            ddlMenuTypeFilter.DataTextField = "MenuTypeName";
            ddlMenuTypeFilter.DataBind();
            ddlMenuTypeFilter.Items.Insert(0, new ListItem("-- Select Menu --", "-1")); // "All" option
            ddlMenuTypeFilter.SelectedValue = "-1";
        }

        // In MenuItemManager.ascx.cs
        // Inside your BindGrid() method:

        //private void BindGrid()
        //{
        //    int? menuTypeIdFilter = null;
        //    if (ddlMenuTypeFilter != null && int.TryParse(ddlMenuTypeFilter.SelectedValue, out int selectedMenuType) && selectedMenuType > 0)
        //    {
        //        menuTypeIdFilter = selectedMenuType;
        //    }

        //    int? categoryIdFilter = null;
        //    if (ddlCategoryFilter != null && int.TryParse(ddlCategoryFilter.SelectedValue, out int selectedCategory) && selectedCategory > 0)
        //    {
        //        categoryIdFilter = selectedCategory;
        //    }

        //    bool showActiveItemsOnly = true; // Defaulting to true, then overwritten by checkbox
        //    if (chkShowInactive != null) // Add null check for the checkbox too
        //    {
        //        showActiveItemsOnly = !chkShowInactive.Checked;
        //    }


        //    //// --- ADD THESE DEBUGGING LINES ---
        //    //Response.Write($"<div style='color:red;'>Debugging BindGrid:</div>");
        //    //Response.Write($"<div style='color:red;'>ModuleId: {ModuleId}</div>");
        //    //Response.Write($"<div style='color:red;'>MenuTypeID Filter: {(menuTypeIdFilter.HasValue ? menuTypeIdFilter.Value.ToString() : "NULL")}</div>");
        //    //Response.Write($"<div style='color:red;'>CategoryID Filter: {(categoryIdFilter.HasValue ? categoryIdFilter.Value.ToString() : "NULL")}</div>");
        //    //Response.Write($"<div style='color:red;'>Show Active Items Only: {showActiveItemsOnly}</div>");
        //    //Response.Write($"<div style='color:red;'>ddlMenuTypeFilter.SelectedValue: {(ddlMenuTypeFilter != null ? ddlMenuTypeFilter.SelectedValue : "NULL")}</div>");
        //    //Response.Write($"<div style='color:red;'>ddlCategoryFilter.SelectedValue: {(ddlCategoryFilter != null ? ddlCategoryFilter.SelectedValue : "NULL")}</div>");
        //    //Response.Write($"<div style='color:red;'>chkShowInactive.Checked: {(chkShowInactive != null ? chkShowInactive.Checked.ToString() : "NULL")}</div>");
        //    //// --- END DEBUGGING LINES ---

        //    // var menuItems = _menuItemRepository.GetMenuItems(ModuleId, menuTypeIdFilter, categoryIdFilter, showActiveItemsOnly).ToList();
        //    var menuItems = _menuItemRepository.GetMenuItems(ModuleId, menuTypeIdFilter, categoryIdFilter, showActiveItemsOnly);

        //    // --- ADD THIS DEBUGGING LINE ---
        //    //   Response.Write($"<div style='color:red;'>Items returned by repository: {menuItems.Count}</div>");
        //    // --- END DEBUGGING LINE ---

        //    // Apply sorting
        //    if (!string.IsNullOrEmpty(CurrentSortExpression))
        //    {
        //        if (CurrentSortDirection == SortDirection.Ascending)
        //        {
        //            menuItems = menuItems.OrderBy(mi => GetSortValue(mi, CurrentSortExpression)).ToList();
        //        }
        //        else
        //        {
        //            menuItems = menuItems.OrderByDescending(mi => GetSortValue(mi, CurrentSortExpression)).ToList();
        //        }
        //    }

        //    gvMenuItems.DataSource = menuItems;
        //    gvMenuItems.DataBind();
        //}

        // In MenuItemManager.ascx.cs
        // ... after your BindGrid() method or other helper methods ...

        private void BindGrid()
        {
            try
            {
                int? menuTypeId = null;
                if (ddlMenuTypeFilter.SelectedValue != "-1" && !string.IsNullOrEmpty(ddlMenuTypeFilter.SelectedValue))
                {
                    menuTypeId = Convert.ToInt32(ddlMenuTypeFilter.SelectedValue);
                }

                int? categoryId = null;
                if (ddlCategoryFilter.SelectedValue != "-1" && !string.IsNullOrEmpty(ddlCategoryFilter.SelectedValue))
                {
                    categoryId = Convert.ToInt32(ddlCategoryFilter.SelectedValue);
                }

                bool showInactive = chkShowInactive.Checked;

                //IEnumerable<MenuItem> menuItems = _menuItemRepository.GetMenuItems(ModuleId, menuTypeId, categoryId, !showInactive);
                // Changed to use the ViewModel version from IMenuItemRepository
                IEnumerable<MenuItemViewModel> menuItems = _menuItemRepository.GetMenuItems(ModuleId, menuTypeId, categoryId, !showInactive);


                if (menuItems == null)
                {
                    menuItems = new List<MenuItemViewModel>(); // Ensure it's not null for sorting
                }

                // Apply sorting
                if (!string.IsNullOrEmpty(CurrentSortExpression))
                {
                    // Ensure GetSortValue can handle MenuItemViewModel if that's what GetMenuItems returns
                    if (CurrentSortDirection == SortDirection.Ascending)
                    {
                        menuItems = menuItems.OrderBy(item => GetSortValue(item, CurrentSortExpression)).ToList();
                    }
                    else
                    {
                        menuItems = menuItems.OrderByDescending(item => GetSortValue(item, CurrentSortExpression)).ToList();
                    }
                }

                gvMenuItems.DataSource = menuItems;
                gvMenuItems.DataBind();

                if (!menuItems.Any())
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "No menu items found for the selected criteria.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.YellowWarning);
                }
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
            }
        }

        // Add this event handler for paging
        protected void gvMenuItems_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMenuItems.PageIndex = e.NewPageIndex;
            BindGrid(); // Re-bind data for the new page
        }

        // ... (rest of your existing methods like cmdNewItem_Click, ddlMenuTypeFilter_SelectedIndexChanged, etc.) ...

        // Make sure GetSortValue can handle MenuItemViewModel if your repository returns that
        private object GetSortValue(MenuItemViewModel item, string expression)
        {
            switch (expression)
            {
                case "ItemName": return item.ItemName;
                case "Price": return item.Price;
                case "PriceNote": return item.PriceNote;
                case "MenuTypeName": return item.MenuTypeName; // Assuming MenuItemViewModel has MenuTypeName
                case "CategoryName": return item.CategoryName; // Assuming MenuItemViewModel has CategoryName
                case "MenuTypeID": return item.MenuTypeID;
                case "IsActive": return item.IsActive;
                case "IsNewItem": return item.IsNewItem;
                case "SortOrder": return item.SortOrder;
                default: return item.ItemID; // Fallback or handle error
            }
        }


        /// <summary>
        /// Populates the ddlCategoryFilter dropdown based on the selected MenuType.
        /// </summary>
        private void PopulateCategoryDropdownForFilter(int? selectedMenuTypeId = null)
        {
            // Clear existing items
            ddlCategoryFilter.Items.Clear();

            // Add a default "All Categories" option
            ddlCategoryFilter.Items.Add(new ListItem(Localization.GetString("AllCategories.Text", LocalResourceFile), "-1"));

            IEnumerable<Components.MenuCategory> categories;

            int menuTypeIdFilter = -1;
            if (ddlMenuTypeFilter != null && int.TryParse(ddlMenuTypeFilter.SelectedValue, out int selectedMenuType) && selectedMenuType > 0)
            {
                menuTypeIdFilter = selectedMenuType;
            }

            // Get categories for the selected MenuTypeID
            if (selectedMenuTypeId.HasValue && selectedMenuTypeId.Value > 0)
            {
                // Assuming GetMenuCategories requires moduleId and menuTypeId, and returns active categories
                categories = _menuCategoryRepository.GetMenuCategories(ModuleId, selectedMenuTypeId.Value, true);
            }
            else
            {
                // If no specific MenuType is selected, you might want to load all categories for the module
                // This would require an overload in your IMenuCategoryRepository like:
                // IEnumerable<MenuCategory> GetMenuCategories(int moduleId, bool onlyActive);
                // For now, let's assume it gets all if menuTypeId is not specified, or you'll need to implement that overload.
                // For simplicity, let's assume for now it gets all IF a default category doesn't filter out everything
                // For accurate results, we really need a GetMenuCategories that doesn't filter by MenuTypeId if none is selected
                categories = _menuCategoryRepository.GetMenuCategories(ModuleId, -1, true).ToList();
            }

            foreach (var category in categories.OrderBy(c => c.SortOrder)) // Order by SortOrder for consistent display
            {
                ddlCategoryFilter.Items.Add(new ListItem(category.CategoryName, category.CategoryID.ToString()));
            }

            // Attempt to preserve selected value if available
            if (ViewState["SelectedCategory"] != null)
            {
                string savedCategory = ViewState["SelectedCategory"].ToString();
                ListItem item = ddlCategoryFilter.Items.FindByValue(savedCategory);
                if (item != null)
                {
                    item.Selected = true;
                }
            }
        }

        // ... rest of your class ...

        protected void cmdNewItem_Click(object sender, EventArgs e)
        {
            // Clear the form fields to prepare for a new item entry
            ClearForm();

            pnlEditMenuItem.Visible = true; // Show the edit panel
            PanelGrid.Visible = false; // Hide the grid panel


        }

        protected void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            // When the 'Show Inactive' checkbox state changes, rebind the grid.
            // The BindGrid() method will then use the new state of this checkbox.
            BindGrid();
        }



        private object GetSortValue(Components.MenuItem item, string expression)
        {
            switch (expression)
            {
                case "ItemName": return item.ItemName;
                // Lines 122, 154, 156 errors CS1061: 'MenuItem' does not contain a definition for 'MenuTypeID'
                // These are resolved by adding MenuTypeID and CategoryID to the MenuItem class.
                case "MenuTypeID": return item.MenuTypeID;
                case "CategoryID": return item.CategoryID;
                case "SortOrder": return item.SortOrder;
                case "IsActive": return item.IsActive;
                default: return item.SortOrder;
            }
        }

        protected void ddlMenuTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid(); // Rebind grid when filter changes
            // Populate the category dropdown based on the selected MenuType
            PopulateCategoryDropdownForFilter(Int32.Parse(ddlMenuTypeFilter.SelectedValue.ToString())); // This will repopulate categories based on the selected MenuType
        }

        // Create a separate method for selecting the MenuType
        private void SelectMenuTypeInDropdown(int? menuTypeIdToSelect)
        {
            if (menuTypeIdToSelect.HasValue && ddlMenuType.Items.FindByValue(menuTypeIdToSelect.Value.ToString()) != null)
            {
                ddlMenuType.SelectedValue = menuTypeIdToSelect.Value.ToString();
            }
            else
            {
                // Log the error
                string errorMessage = $"MenuTypeID {menuTypeIdToSelect} not found in dropdown.";
                Exceptions.LogException(new Exception(errorMessage));

                // Display a user-friendly message
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("InvalidMenuType.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.YellowWarning);

                ddlMenuType.SelectedValue = "-1";
            }
        }

        // Modify LoadMenuItemDetails to use the SelectMenuTypeInDropdown method
        private void LoadMenuItemDetails(int menuItemId)
        {
            // --- ADD THIS DEBUGGING LINE ---
            // Response.Write($"<div style='color:red;'>LoadMenuItemDetails called with menuItemId: {menuItemId}</div>");
            // --- END DEBUGGING LINE ---

            PanelGrid.Visible = false;
            pnlEditMenuItem.Visible = true;
            menuuOptionSection.Visible = true;
            cmdSaveAndAddOptions.Visible = false;

            var menuItem = _menuItemRepository.GetMenuItem(menuItemId, ModuleId);

            // --- ADD THESE DEBUGGING LINES ---
            //if (menuItem != null)
            //{
            //    Response.Write($"<div style='color:red;'>MenuItem retrieved successfully.</div>");
            //    Response.Write($"<div style='color:red;'>MenuTypeID: {menuItem.MenuTypeID}</div>");
            //    Response.Write($"<div style='color:red;'>CategoryID: {menuItem.CategoryID}</div>");
            //}
            //else
            //{
            //    Response.Write($"<div style='color:red;'>MenuItem NOT found for ItemID: {menuItemId}</div>");
            //}
            // --- END DEBUGGING LINES ---

            if (menuItem != null)
            {
                hidItemID.Value = menuItem.ItemID.ToString();
                txtItemName.Text = menuItem.ItemName;
                txtItemDescription.Text = menuItem.ItemDescription;
                txtPrice.Text = menuItem.Price.ToString();
                txtSortOrder.Text = menuItem.SortOrder.ToString();
                chkIsActive.Checked = menuItem.IsActive;
                txtPriceNote.Text = menuItem.PriceNote ?? string.Empty;

                txtCalories.Text = menuItem.Calories.HasValue ? menuItem.Calories.Value.ToString() : string.Empty;
                txtProtein.Text = menuItem.Protein.HasValue ? menuItem.Protein.Value.ToString() : string.Empty;
                txtCarbohydrates.Text = menuItem.Carbohydrates.HasValue ? menuItem.Carbohydrates.Value.ToString() : string.Empty;
                txtFat.Text = menuItem.Fat.HasValue ? menuItem.Fat.Value.ToString() : string.Empty; 
                txtSodium.Text = menuItem.Sodium.HasValue ? menuItem.Sodium.Value.ToString() : string.Empty;    
                chkIsNewItem.Checked = menuItem.IsNewItem; // Assuming you have a checkbox for new items
                txtItemImage.Text = menuItem.ItemImage ?? string.Empty;
                // Select the MenuType and Category in the dropdowns
                //// --- ADD THESE DEBUGGING LINES ---
                //Response.Write("<div style='color:red;'>Items in ddlCategory before SelectCategoryInDropdown:</div>");
                //foreach (ListItem item in ddlCategory.Items)
                //{
                //    Response.Write($"<div style='color:red;'>Text: {item.Text}, Value: {item.Value}</div>");
                //}
                //// --- END DEBUGGING LINES ---
                SelectMenuTypeInDropdown(menuItem.MenuTypeID);
               //   BindCategoryDropdownForForm(menuItem.MenuTypeID, menuItem.CategoryID); // REMOVE THIS LINE
              // int myMenuTypeID = menuItem.MenuTypeID;
             //   Response.Write("<div style='color:red;'>myMenuTypeID: " + myMenuTypeID.ToString() + "</div>");
                BindCategoryDropdownForForm(menuItem.MenuTypeID);

                SelectCategoryInDropdown(menuItem.CategoryID);

                BindMenuItemAttributes(menuItemId);
                BindMenuOptions(menuItemId);
            }
            else
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuItemNotFound.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                ClearForm();
            }
        }

        private void SelectCategoryInDropdown(int? categoryIdToSelect)
        {
            if (categoryIdToSelect.HasValue && ddlCategory.Items.FindByValue(categoryIdToSelect.Value.ToString()) != null)
            {
                ddlCategory.SelectedValue = categoryIdToSelect.Value.ToString();
            }
            else
            {
                // Log the error
                string errorMessage = $"CategoryID {categoryIdToSelect} not found in dropdown.";
                Exceptions.LogException(new Exception(errorMessage));

                // Display a user-friendly message
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("InvalidCategory.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.YellowWarning);

                ddlCategory.SelectedValue = "-1";
            }
        }

        private void ClearForm()
        {
            BindMenuTypeDropdownForForm();
            BindMenuItemAttributes(-1); // Bind with no selections for new item

            hidItemID.Value = "-1";
            txtItemName.Text = "";
            txtItemDescription.Text = "";
            txtPrice.Text = "";
            txtPriceNote.Text = ""; // Clear price note
            txtSortOrder.Text = "";
            txtCalories.Text = "";
            txtProtein.Text = "";
            txtCarbohydrates.Text = "";
            txtFat.Text = "";
            txtSodium.Text = "";
            txtItemImage.Text = ""; // Clear item image
            chkIsNewItem.Checked = false; // Reset new item checkbox
            chkIsActive.Checked = true;
            ddlMenuType.SelectedValue = "-1";
            ddlCategory.Items.Clear(); // Clear categories as MenuType is not selected
            ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", "-1"));
            ddlCategory.SelectedValue = "-1";
            cblMenuItemAttributes.ClearSelection(); // Clear all checkboxes
                                                    // Ensure dropdowns are re-bound for new item

        }


        private void BindMenuTypeDropdownForForm(int? menuTypeIdToSelect = null)
        {
            ddlMenuType.Items.Clear();
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, false).ToList(); // Get all (active/inactive)

            // If an inactive menu type is being edited, ensure it's in the list
            if (menuTypeIdToSelect.HasValue && menuTypeIdToSelect.Value > 0)
            {
                // Check if the menu type is already in the list
                var currentMenuType = menuTypes.FirstOrDefault(mt => mt.MenuTypeID == menuTypeIdToSelect.Value);
                if (currentMenuType == null)
                {
                    // If not, retrieve it (even if it's inactive)
                    var inactiveMenuType = _menuTypeRepository.GetMenuType(menuTypeIdToSelect.Value, ModuleId);
                    if (inactiveMenuType != null)
                    {
                        menuTypes.Add(inactiveMenuType);
                    }
                }
            }

            ddlMenuType.DataSource = menuTypes.OrderBy(mt => mt.SortOrder);
            ddlMenuType.DataValueField = "MenuTypeID";
            ddlMenuType.DataTextField = "MenuTypeName";
            ddlMenuType.DataBind();
            ddlMenuType.Items.Insert(0, new ListItem("-- Select Menu --", "-1"));

            // **CRITICAL: Check if the item exists BEFORE setting SelectedValue**
            if (menuTypeIdToSelect.HasValue && ddlMenuType.Items.FindByValue(menuTypeIdToSelect.Value.ToString()) != null)
            {
                ddlMenuType.SelectedValue = menuTypeIdToSelect.Value.ToString();
            }
            else
            {
                ddlMenuType.SelectedValue = "-1"; // Or handle the error appropriately
            }
        }

        protected void ddlMenuType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // When Menu Type changes, re-bind Category dropdown
            int selectedMenuTypeId;
            // ddlCategory.SelectedValue = selectedMenuTypeId.ToString();
            if (int.TryParse(ddlMenuType.SelectedValue, out selectedMenuTypeId) && selectedMenuTypeId > 0)
            {
                BindCategoryDropdownForForm(selectedMenuTypeId);
            }
            //else
            //{
            //    ddlCategory.Items.Clear();
            //    ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", "-1"));
            //    ddlCategory.SelectedValue = "-1";
            //}
        }

        private void BindCategoryDropdownForForm(int? menuTypeId, int? categoryIdToInclude = null)
        {
            ddlCategory.EnableViewState = false;
            ddlCategory.Items.Clear();

            List<Components.MenuCategory> categories = new List<Components.MenuCategory>();

            // --- ADD THIS DEBUGGING LINE ---
           // Response.Write($"<div style='color:red;'>BindCategoryDropdownForForm called with menuTypeId: {(menuTypeId.HasValue ? menuTypeId.Value.ToString() : "NULL")}</div>");
            // --- END DEBUGGING LINE ---

            if (menuTypeId.HasValue && menuTypeId.Value > 0)
            {
                categories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId.Value, true).ToList();
            }
            else
            {
                categories = _menuCategoryRepository.GetMenuCategories(ModuleId, 0, true).ToList();
            }

            // If a categoryIdToInclude is provided (e.g., for editing a Menu Item that belongs to an inactive category),
            // ensure that category is also in the list for selection.
            if (categoryIdToInclude.HasValue && categoryIdToInclude.Value > 0)
            {
                var categoryToEnsure = categories.FirstOrDefault(c => c.CategoryID == categoryIdToInclude.Value);
                if (categoryToEnsure == null)
                {
                    var inactiveCategory = _menuCategoryRepository.GetCategory(categoryIdToInclude.Value, ModuleId);
                    if (inactiveCategory != null)
                    {
                        categories.Add(inactiveCategory);
                        categories = categories.OrderBy(c => c.SortOrder).ToList(); // Re-sort after adding
                    }
                }
            }

            ddlCategory.DataSource = categories.OrderBy(c => c.CategoryName);
            ddlCategory.DataValueField = "CategoryID";
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataBind();
            ddlCategory.EnableViewState = true; // Re-enable after binding

            ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", "-1"));
          //  ddlCategory.SelectedValue = "-1"; // Default to select

            if (categoryIdToInclude.HasValue && ddlCategory.Items.FindByValue(categoryIdToInclude.Value.ToString()) != null)
            {
                ddlCategory.SelectedValue = categoryIdToInclude.Value.ToString();
            }
        }



        private void BindMenuItemAttributes(int menuItemId)
        {
            cblMenuItemAttributes.Items.Clear();
            var allAttributes = _menuItemAttributeRepository.GetMenuItemAttributes(ModuleId, true).ToList();

            cblMenuItemAttributes.DataSource = allAttributes.OrderBy(a => a.SortOrder);
            cblMenuItemAttributes.DataValueField = "AttributeID";
            cblMenuItemAttributes.DataTextField = "AttributeName";
            cblMenuItemAttributes.DataBind();

            if (menuItemId > 0)
            {
                var selectedAttributes = _menuItemMenuItemAttributeRepository.GetAttributesByMenuItem(menuItemId).ToList();

                foreach (ListItem item in cblMenuItemAttributes.Items)
                {
                    item.Selected = selectedAttributes.Any(sa => sa.AttributeID.ToString() == item.Value);
                }
            }
        }

        private void SaveMenuItemAttributes(int menuItemId)
        {
            if (menuItemId <= 0)
            {
                throw new ArgumentException("menuItemId must be a valid, non-zero value.", nameof(menuItemId));
            }


            var selectedAttributeIds = cblMenuItemAttributes.Items.Cast<ListItem>()
    .Where(item => item.Selected)
    .Select(item => Convert.ToInt32(item.Value));
            _menuItemMenuItemAttributeRepository.SaveMenuItemAttributes(menuItemId, selectedAttributeIds);

        }



        protected void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveMenuItem();
                menuuOptionSection.Visible = false;

                pnlEditMenuItem.Visible = false; // Hide the edit panel after saving
                PanelGrid.Visible = true; // Show the grid panel again
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveError.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
            }
        }

        protected void cmdSaveAndAddOptions_Click(object sender, EventArgs e)
        {
            try
            {
                // Save the menu item (either new or existing)
                SaveMenuItem();

                // After saving, show the menu option section
                menuuOptionSection.Visible = true;
                cmdSaveAndAddOptions.Visible = false; // Hide the "Save and Add Options" button

                // Load existing menu options for the item
                if (int.TryParse(hidItemID.Value, out int menuItemId) && menuItemId > 0)
                {
                    BindMenuOptions(menuItemId);
                }
                else
                {
                    // Handle the case where the item ID is not valid
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Invalid MenuItemID. Please save the item first.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                }
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveError.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
            }
        }

        private void SaveMenuItem()
        {
            
            int menuItemId = -1;
            if (int.TryParse(hidItemID.Value, out menuItemId) && menuItemId > 0)
            {
                Components.MenuItem menuItem;
                // Update existing MenuItem
                menuItem = _menuItemRepository.GetMenuItem(menuItemId, ModuleId);
                if (menuItem == null)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuItemNotFoundUpdate.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                    return;
                }
                menuItem.ItemID = menuItemId;
                menuItem.ItemName = txtItemName.Text.Trim();
                menuItem.ItemDescription = txtItemDescription.Text.Trim();
                decimal price;
                if (decimal.TryParse(txtPrice.Text.Trim(), out price))
                {
                    menuItem.Price = price;
                }
                else
                {
                    menuItem.Price = 0; // Default or error handling
                }
                menuItem.PriceNote = txtPriceNote.Text.Trim(); // Handle nulls gracefully

                int sortOrder;
                if (int.TryParse(txtSortOrder.Text.Trim(), out sortOrder))
                {
                    menuItem.SortOrder = sortOrder;
                }
                else
                {
                    menuItem.SortOrder = 0; // Default
                }
                menuItem.Calories = txtCalories.Text.Trim() != "" ? (int?)Convert.ToInt32(txtCalories.Text.Trim()) : null;
                menuItem.Protein = txtProtein.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtProtein.Text.Trim()) : null;
                menuItem.Fat = txtFat.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtFat.Text.Trim()) : null;
                menuItem.Carbohydrates = txtCarbohydrates.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtCarbohydrates.Text.Trim()) : null;
                menuItem.Sodium = txtSodium.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtSodium.Text.Trim()) : null;

                menuItem.IsActive = chkIsActive.Checked;
                menuItem.IsNewItem = chkIsNewItem.Checked; // Assuming you have a checkbox for new items
                menuItem.MenuTypeID = Convert.ToInt32(ddlMenuType.SelectedValue);
                menuItem.CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);
                menuItem.LastModifiedByUserID = UserId;
                menuItem.LastModifiedOnDate = DateTime.Now;


                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuItemUpdated.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);

                _menuItemRepository.UpdateMenuItem(menuItem);

                if (menuItemId > 0)
                {
                    SaveMenuItemAttributes(menuItemId);
                }
            }
            else
            {
                // Add new MenuItem
                Components.MenuItem menuItem = new Components.MenuItem();


                menuItem.ItemName = txtItemName.Text.Trim();
                menuItem.ItemDescription = txtItemDescription.Text.Trim();
                menuItem.ModuleID = ModuleId; // Ensure ModuleId is set for new items
               

                decimal price;
                if (decimal.TryParse(txtPrice.Text.Trim(), out price))
                {
                    menuItem.Price = price;
                }
                else
                {
                    menuItem.Price = 0; // Default or error handling
                }

                int sortOrder;
                if (int.TryParse(txtSortOrder.Text.Trim(), out sortOrder))
                {
                    menuItem.SortOrder = sortOrder;
                }
                else
                {
                    // Get next sort order based on ModuleId, MenuTypeID, and CategoryID
                    menuItem.SortOrder = _menuItemRepository.GetMaxSortOrder(ModuleId, Convert.ToInt32(ddlCategory.SelectedValue)) + 10;
                }
                menuItem.PriceNote = txtPriceNote.Text.Trim(); // Handle nulls gracefully
                menuItem.IsActive = chkIsActive.Checked;
                menuItem.MenuTypeID = Convert.ToInt32(ddlMenuType.SelectedValue);
                menuItem.CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);
                menuItem.Calories = txtCalories.Text.Trim() != "" ? (int?)Convert.ToInt32(txtCalories.Text.Trim()) : null;
                menuItem.Protein = txtProtein.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtProtein.Text.Trim()) : null;
                menuItem.Fat = txtFat.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtFat.Text.Trim()) : null;
                menuItem.Carbohydrates = txtCarbohydrates.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtCarbohydrates.Text.Trim()) : null;
                menuItem.Sodium = txtSodium.Text.Trim() != "" ? (decimal?)Convert.ToDecimal(txtSodium.Text.Trim()) : null;
                menuItem.IsNewItem = chkIsNewItem.Checked; // Assuming you have a checkbox for new items
                menuItem.CreatedByUserID = UserId;
                menuItem.CreatedOnDate = DateTime.Now;
                menuItem.LastModifiedByUserID = UserId;
                menuItem.LastModifiedOnDate = DateTime.Now;

                _menuItemRepository.AddMenuItem(menuItem);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuItemAdded.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);

                // Update hidden field and private field for future saves
                hidItemID.Value = menuItem.ItemID.ToString();
            }

            // After save, refresh grid and clear form for next entry or keep current for more editing
            BindGrid();
            // ClearForm(); // Uncomment if you want to clear the form after save

            // Redirect back to the original page
            if (!string.IsNullOrEmpty(Request.QueryString["ReturnURL"]))
            {
                string returnURL = HttpUtility.HtmlDecode(Request.QueryString["ReturnURL"]);
                // Validate that the returnURL is within the same domain
                if (IsValidReturnURL(returnURL))
                {
                    Response.Redirect(returnURL);
                }
                else
                {
                    // Log the invalid URL and redirect to a safe default
                    Exceptions.LogException(new Exception($"Invalid ReturnURL: {returnURL}"));
                    Response.Redirect(_navigationManager.NavigateURL());
                }
            }

           
        }

        private bool IsValidReturnURL(string url)
        {
            try
            {
                Uri uri = new Uri(url);
                // Check if the host of the return URL matches the current portal's host
                return uri.Host.Equals(PortalSettings.DefaultPortalAlias.ToLower());
            }
            catch (UriFormatException)
            {
                // Invalid URL format
                return false;
            }
        }

        

        private void BindMenuOptions(int menuItemId)
        {
            var menuOptions = _menuOptionRepository.GetMenuOptionsByItem(menuItemId).ToList();
            gvMenuOptions.DataSource = menuOptions;
            gvMenuOptions.DataBind();
        }

        protected void btnAddOption_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a valid MenuItemID exists
                if (!int.TryParse(hidItemID.Value, out int menuItemId) || menuItemId <= 0)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Invalid MenuItemID. Please save the menu item first.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                    return;
                }

                // Create a new MenuOption object
                var menuOption = new Components.MenuOption
                {
                    ItemID = menuItemId, // Set the foreign key
                    OptionName = txtOptionName.Text.Trim(),
                    OptionPrice = decimal.TryParse(txtOptionPrice.Text.Trim(), out decimal price) ? (decimal?)price : null,
                    OptionImage = txtOptionImage.Text.Trim(),
                    MOCalories = int.TryParse(txtOptionCalories.Text.Trim(), out int calories) ? (int?)calories : null,
                    MOProtein = decimal.TryParse(txtOptionProtein.Text.Trim(), out decimal protein) ? (decimal?)protein : null,
                    MOFat = decimal.TryParse(txtOptionFat.Text.Trim(), out decimal fat) ? (decimal?)fat : null,
                    MOCarbohydrates = decimal.TryParse(txtOptionCarbs.Text.Trim(), out decimal carbs) ? (decimal?)carbs : null,
                    MOSodium = decimal.TryParse(txtOptionSodium.Text.Trim(), out decimal sodium) ? (decimal?)sodium : null,
                    IsActive = true
                };

                int optionId = hidOptionID.Value.ToString() == "-1" ? -1 : Convert.ToInt32(hidOptionID.Value);
                // Add the new menu option to the database
                if (optionId < 0)
                {
                    // If editing an existing option
                    _menuOptionRepository.AddMenuOption(menuOption);
                }
                else
                {
                    // If adding a new option, let the repository handle the ID assignment
                    menuOption.OptionID = optionId;
                    _menuOptionRepository.UpdateMenuOption(menuOption); // Ensure the option is saved with the correct ID
                }
                
               
                // Clear the form fields
                ClearOptionForm();

                // Rebind the menu options grid
                BindMenuOptions(menuItemId);

                // Show a success message
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuOptionAdded.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveError.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
            }
        }

        private void ClearOptionForm()
        {
            hidOptionID.Value = "-1"; // Reset hidden field for new option
            txtOptionName.Text = "";
            txtOptionPrice.Text = "";
            txtOptionImage.Text = "";
            txtOptionCalories.Text = "";
            txtOptionProtein.Text = "";
            txtOptionFat.Text = "";
            txtOptionCarbs.Text = "";
            txtOptionSodium.Text = "";
            chkOptionIsActive.Checked = true;
            btnAddOption.Text = Localization.GetString("AddOption.Text", LocalResourceFile); // Reset button text to "Add Option"
        }


        // In MenuItemManager.ascx.cs
        // ... other methods ...

        protected void ddlCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // When the category filter changes, rebind the grid to apply the filter.
            // You will need to ensure your BindGrid() method correctly uses the
            // selected values from ddlCategoryFilter (and possibly ddlMenuTypeFilter).
            BindGrid();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            
            pnlEditMenuItem.Visible = false; // Hide the edit panel
            PanelGrid.Visible = true; // Show the grid panel again

        }

        protected void gvMenuItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CustomEdit" || e.CommandName == "DeleteItem")
            {
                int menuItemId = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "CustomEdit")
                {
                    LoadMenuItemDetails(menuItemId);
                   
                }
                else if (e.CommandName == "DeleteItem")
                {
                    _menuItemRepository.DeleteMenuItem(menuItemId, ModuleId);
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuItemDeleted.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
                    BindGrid();
                    ClearForm();
                  
                }
            }
        }

        protected void gvMenuItems_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (e.SortExpression == CurrentSortExpression)
            {
                CurrentSortDirection = (CurrentSortDirection == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending;
            }
            else
            {
                CurrentSortExpression = e.SortExpression;
                CurrentSortDirection = SortDirection.Ascending;
            }
            BindGrid();
        }

        protected void gvMenuOptions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CustomEdit" || e.CommandName == "DeleteItem")
            {
                int optionId = Convert.ToInt32(e.CommandArgument);
                int menuItemId;

                if (!int.TryParse(hidItemID.Value, out menuItemId) || menuItemId <= 0)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Invalid MenuItemID.  Cannot edit or delete options.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                    return;
                }

                if (e.CommandName == "CustomEdit")
                {
                    LoadMenuOptionDetails(optionId);  // Implement this method to load details into the form
                    menuuOptionSection.Visible = true; // Ensure the Menu Options section is visible
                    string script = "$('#menuOptions').collapse('show'); $('html, body').animate({ scrollTop: $('#menuuOptionSection').offset().top }, 'slow');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ExpandMenuOptions", script, true);
                }
                else if (e.CommandName == "DeleteItem")
                {
                    _menuOptionRepository.DeleteMenuOption(optionId);
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuOptionDeleted.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
                    BindMenuOptions(menuItemId);
                    menuuOptionSection.Visible = true; // Keep the Menu Options section visible after deleting
                    string script = "$('#menuOptions').collapse('show'); $('html, body').animate({ scrollTop: $('#menuuOptionSection').offset().top }, 'slow');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ExpandMenuOptions", script, true);
                }
                BindMenuOptions(menuItemId); // Refresh the grid
            }
        }

        private void LoadMenuOptionDetails(int optionId)
        {
            var menuOption = _menuOptionRepository.GetMenuOption(optionId);
            if (menuOption != null)
            {
                btnAddOption.Text = Localization.GetString("UpdateOption.Text", LocalResourceFile);
                hidOptionID.Value = menuOption.OptionID.ToString();
                txtOptionName.Text = menuOption.OptionName;
                txtOptionPrice.Text = menuOption.OptionPrice.HasValue ? menuOption.OptionPrice.Value.ToString() : string.Empty;
                txtOptionImage.Text = menuOption.OptionImage;
                txtOptionCalories.Text = menuOption.MOCalories.HasValue ? menuOption.MOCalories.Value.ToString() : string.Empty;
                txtOptionProtein.Text = menuOption.MOProtein.HasValue ? menuOption.MOProtein.Value.ToString() : string.Empty;
                txtOptionFat.Text = menuOption.MOFat.HasValue ? menuOption.MOFat.Value.ToString() : string.Empty;
                txtOptionCarbs.Text = menuOption.MOCarbohydrates.HasValue ? menuOption.MOCarbohydrates.Value.ToString() : string.Empty;
                txtOptionSodium.Text = menuOption.MOSodium.HasValue ? menuOption.MOSodium.Value.ToString() : string.Empty;
                chkOptionIsActive.Checked = menuOption.IsActive;
            }
            else
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuOptionNotFound.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                ClearOptionForm();
            }
        }

        protected void cmdMenuTypeManager_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuTypeManager control
            const string ControlKey = "MenuTypeManager"; 
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }

        protected void lnkManageCategories_Click(object sender, EventArgs e)
        {
            const string CategoryManagerControlKey = "CategoryManager"; 
            string navigateUrl = _navigationManager.NavigateURL(TabId, CategoryManagerControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }

        protected void lnkMenuItemAttribute_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            const string ControlKey = "MenuItemAttributeManager"; 
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            // Navigate to View.ascx 
            string navigateUrl = _navigationManager.NavigateURL();
            Response.Redirect(navigateUrl, true);

        }

    }
}