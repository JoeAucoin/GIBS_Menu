using DotNetNuke.Abstractions;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Entities.Users;
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using DotNetNuke.UI.Skins.Controls; // Required for ModuleMessage.ModuleMessageType
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq; // For .ToList() and .OrderBy(), etc.
using System.Web.UI.WebControls; // For GridView, LinkButton, etc.

namespace GIBS.Modules.GIBS_Menu
{
    public partial class MenuTypeManager : PortalModuleBase
    {
        // Declare an instance of your MenuTypeRepository
        private readonly Components.IMenuTypeRepository _menuTypeRepository;
        private readonly INavigationManager _navigationManager;

        // Private properties for GridView Sorting state
        private string CurrentSortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "SortOrder"; } // Default sort when not set
            set { ViewState["SortExpression"] = value; }
        }

        private SortDirection CurrentSortDirection
        {
            get { return (SortDirection)(ViewState["SortDirection"] ?? SortDirection.Ascending); } // Default direction
            set { ViewState["SortDirection"] = value; }
        }

        public MenuTypeManager()
        {
            // Get an instance of the repository using the ServiceLocator pattern
            _menuTypeRepository = Components.MenuTypeRepository.Instance;
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // Initial setup on first page load
                    // These are default values for the form, which will be overridden by ClearForm()
                    // when BindGrid() is called below, or specifically by EditMenuType().
                    hdnMenuTypeID.Value = "-1"; // Indicate no item is selected for editing
                    txtSortOrder.Text = "0"; // Default, will be updated by ClearForm with next available
                    chkIsActive.Checked = true; // Default to active

                    // Initial bind of the GridView to display existing data
                    BindGrid(chkShowInactive.Checked);

                    // Hide the edit panel initially and show the grid panel
                    pnlEditMenuType.Visible = false;
                    PanelGrid.Visible = true;
                }
            }
            catch (Exception exc)
            {
                // Log the exception using DotNetNuke's exception handling
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        /// <summary>
        /// Binds the GridView with MenuType data for the current module.
        /// Also handles clearing the form after a refresh or operation.
        /// </summary>
        private void BindGrid(bool showInactiveCategories = false) // Added default parameter
        {
            // Get menu types for the current module, based on the showInactiveCategories parameter
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, showInactiveCategories).ToList();

            // Apply sorting based on current sort expression and direction
            if (!string.IsNullOrEmpty(CurrentSortExpression))
            {
                menuTypes = SortMenuTypes(menuTypes, CurrentSortExpression, CurrentSortDirection);
            }

            gvMenuTypes.DataSource = menuTypes;
            gvMenuTypes.DataBind();

            // After binding the grid (e.g., after save/cancel/delete operations),
            // ensure the edit panel is hidden and the form fields are cleared.
            pnlEditMenuType.Visible = false;
            PanelGrid.Visible = true; // Ensure grid is visible
            ClearForm(); // Clear the form fields and pre-populate SortOrder for a potential new entry
        }

        // Add this method to your MenuTypeManager class

        protected void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // Get the current state of the checkbox
                bool showInactive = chkShowInactive.Checked;

                // Rebind the grid with the new filter setting
                BindGrid(showInactive);

                // Optional: Display a message to the user confirming the filter change
                if (showInactive)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("ShowingAllCategories.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);
                }
                else
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("ShowingActiveCategories.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);
                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("FilterError.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
            }
        }

        /// <summary>
        /// Helper method to sort the list of MenuTypes based on the specified expression and direction.
        /// </summary>
        private List<Components.MenuType> SortMenuTypes(List<Components.MenuType> menuTypes, string sortExpression, SortDirection sortDirection)
        {
            switch (sortExpression)
            {
                case "MenuTypeName":
                    menuTypes = sortDirection == SortDirection.Ascending
                        ? menuTypes.OrderBy(mt => mt.MenuTypeName).ToList()
                        : menuTypes.OrderByDescending(mt => mt.MenuTypeName).ToList();
                    break;
                case "HoursServed":
                    menuTypes = sortDirection == SortDirection.Ascending
                        ? menuTypes.OrderBy(mt => mt.HoursServed).ToList()
                        : menuTypes.OrderByDescending(mt => mt.HoursServed).ToList();
                    break;
                case "IsActive":
                    menuTypes = sortDirection == SortDirection.Ascending
                        ? menuTypes.OrderBy(mt => mt.IsActive).ToList()
                        : menuTypes.OrderByDescending(mt => mt.IsActive).ToList();
                    break;
                case "SortOrder":
                    menuTypes = sortDirection == SortDirection.Ascending
                        ? menuTypes.OrderBy(mt => mt.SortOrder).ToList()
                        : menuTypes.OrderByDescending(mt => mt.SortOrder).ToList();
                    break;
                default:
                    // Default sort is by SortOrder, then by MenuTypeName
                    menuTypes = sortDirection == SortDirection.Ascending
                        ? menuTypes.OrderBy(mt => mt.SortOrder).ThenBy(mt => mt.MenuTypeName).ToList()
                        : menuTypes.OrderByDescending(mt => mt.SortOrder).ThenByDescending(mt => mt.MenuTypeName).ToList();
                    break;
            }
            return menuTypes;
        }

        /// <summary>
        /// Handles commands from the GridView (Edit, Delete).
        /// </summary>
        protected void gvMenuTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int menuTypeId = Convert.ToInt32(e.CommandArgument);

                switch (e.CommandName)
                {
                    case "CustomEdit":
                        EditMenuType(menuTypeId); // Call method to populate form for editing
                        break;
                    case "DeleteItem":
                        DeleteMenuType(menuTypeId); // Delete the item
                        BindGrid(chkShowInactive.Checked); // Rebind grid after deletion to reflect changes
                        // Display success message using DotNetNuke's skin message system
                        DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuTypeDeleted.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.GreenSuccess);
                        break;
                    case "MoveUp":
                        MoveSortOrder(menuTypeId, -1); // Move Up
                        break;
                    case "MoveDown":
                        MoveSortOrder(menuTypeId, 1); // Move Down
                        break;
                }


            }
            catch (Exception exc)
            {
                // Log the exception and display a user-friendly error message
                Exceptions.ProcessModuleLoadException(this, exc);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("ProcessCommandError.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
            }
        }

        /// <summary>
        /// Handles GridView column sorting.
        /// </summary>
        protected void gvMenuTypes_Sorting(object sender, GridViewSortEventArgs e)
        {
            // If the same column is clicked, toggle sort direction
            if (CurrentSortExpression == e.SortExpression)
            {
                CurrentSortDirection = (CurrentSortDirection == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending;
            }
            else
            {
                // If a new column is clicked, set it as the sort expression and default to ascending
                CurrentSortExpression = e.SortExpression;
                CurrentSortDirection = SortDirection.Ascending;
            }
            BindGrid(chkShowInactive.Checked); // Rebind the grid with the new sort order
        }

        /// <summary>
        /// Populates the form fields for editing an existing MenuType.
        /// </summary>
        /// <param name="menuTypeId">The ID of the MenuType to edit.</param>
        private void EditMenuType(int menuTypeId)
        {
            Components.MenuType menuType = _menuTypeRepository.GetMenuType(menuTypeId, ModuleId);

            if (menuType != null)
            {
                // Populate form fields with existing data
                hdnMenuTypeID.Value = menuType.MenuTypeID.ToString();
                txtMenuTypeName.Text = menuType.MenuTypeName;
                txtDescription.Text = menuType.Description;
                txtImageURL.Text = menuType.ImageURL;
                txtHoursServed.Text = menuType.HoursServed;
                txtSortOrder.Text = menuType.SortOrder.ToString();
                chkIsActive.Checked = menuType.IsActive;

                // Show image preview if URL exists
                if (!string.IsNullOrEmpty(menuType.ImageURL))
                {
                    imgPreviewIcon.ImageUrl = menuType.ImageURL;
                    imgPreviewIcon.Visible = true;
                }
                else
                {
                    imgPreviewIcon.Visible = false;
                }

                // Display info message
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("EditMenuType.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);

                // Show the edit panel and hide the grid panel
                pnlEditMenuType.Visible = true;
                PanelGrid.Visible = false;
            }
            else
            {
                // Display error if menu type is not found
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuTypeNotFound.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
            }
        }

        /// <summary>
        /// Deletes a MenuType.
        /// </summary>
        /// <param name="menuTypeId">The ID of the MenuType to delete.</param>
        private void DeleteMenuType(int menuTypeId)
        {
            _menuTypeRepository.DeleteMenuType(menuTypeId, ModuleId);
        }

        /// <summary>
        /// Handles the "Add New Menu Type" button click.
        /// Clears the form and prepares it for a new entry.
        /// </summary>
        protected void cmdAddNewMenuType_Click(object sender, EventArgs e)
        {
            ClearForm(); // Clears all fields and sets hdnMenuTypeID to -1, and calculates next SortOrder

            // REMOVED: hdnMenuTypeID.Value = "-1"; // This line is now redundant as ClearForm() handles it.

            DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AddNewMenuType.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);
            pnlEditMenuType.Visible = true; // Show the edit panel
            PanelGrid.Visible = false; // Ensure the grid panel is not visible
        }

        /// <summary>
        /// Handles the "Save" button click for adding/editing MenuTypes.
        /// </summary>
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure all form validators pass before proceeding
                if (Page.IsValid)
                {
                    int menuTypeId = Convert.ToInt32(hdnMenuTypeID.Value);
                    Components.MenuType menuType;
                    ModuleMessage.ModuleMessageType messageType;
                    string messageKey;

                    if (menuTypeId == -1) // Adding a new MenuType
                    {
                        menuType = new Components.MenuType();
                        menuType.CreatedByUserID = UserId; // Set current user ID
                        menuType.CreatedOnDate = DateTime.Now;
                        messageType = ModuleMessage.ModuleMessageType.GreenSuccess;
                        messageKey = "MenuTypeAdded.Text"; // Message for successful add
                    }
                    else // Editing an existing MenuType
                    {
                        menuType = _menuTypeRepository.GetMenuType(menuTypeId, ModuleId);
                        if (menuType == null)
                        {
                            // If the item somehow isn't found during an edit operation
                            DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuTypeNotFoundUpdate.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
                            return;
                        }
                        messageType = ModuleMessage.ModuleMessageType.GreenSuccess;
                        messageKey = "MenuTypeUpdated.Text"; // Message for successful update
                    }

                    // Populate properties from form fields, common to both add and edit
                    menuType.ModuleId = ModuleId; // Ensure it's scoped to the current module instance
                    menuType.MenuTypeName = txtMenuTypeName.Text.Trim();
                    menuType.Description = txtDescription.Text.Trim();
                    menuType.ImageURL = txtImageURL.Text.Trim();
                    menuType.HoursServed = txtHoursServed.Text.Trim();
                    menuType.SortOrder = int.Parse(txtSortOrder.Text);
                    menuType.IsActive = chkIsActive.Checked;

                    // Update audit fields for modifications
                    menuType.LastModifiedByUserID = UserId; // Set current user ID
                    menuType.LastModifiedOnDate = DateTime.Now;

                    if (menuTypeId == -1)
                    {
                        _menuTypeRepository.AddMenuType(menuType); // Call repository to add
                    }
                    else
                    {
                        _menuTypeRepository.UpdateMenuType(menuType); // Call repository to update
                    }

                    // Display the appropriate success message
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString(messageKey, LocalResourceFile), messageType);

                    // Hide the edit panel and show the grid panel after saving
                    pnlEditMenuType.Visible = false;
                    PanelGrid.Visible = true;
                    BindGrid(chkShowInactive.Checked); // Rebind the grid to show updated data
                }
            }
            catch (Exception exc)
            {
                // Log the exception and display a user-friendly error message
                Exceptions.ProcessModuleLoadException(this, exc);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveError.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
            }
        }

        /// <summary>
        /// Handles the "Cancel" button click for the edit panel.
        /// Hides the edit panel and returns to the grid view.
        /// </summary>
        protected void cmdCancelEdit_Click(object sender, EventArgs e)
        {
            pnlEditMenuType.Visible = false; // Hide the edit panel
            PanelGrid.Visible = true; // Ensure the grid panel is visible
            ClearForm(); // Clear the form fields (including next sort order)

            BindGrid(chkShowInactive.Checked); // Rebind to ensure up-to-date data if anything changed elsewhere (though not strictly necessary after a cancel)
        }

        /// <summary>
        /// Clears all input fields in the add/edit form and sets default values.
        /// This now includes calculating and setting the next available SortOrder.
        /// </summary>
        private void ClearForm()
        {
            hdnMenuTypeID.Value = "-1"; // Reset hidden ID to indicate a new record
            txtMenuTypeName.Text = "";
            txtDescription.Text = "";
            txtImageURL.Text = "";
            txtHoursServed.Text = "";

            // Calculate and set the next available SortOrder for new entries
            // This retrieves the current maximum SortOrder for the module and adds 10 to it.
            int maxSortOrder = _menuTypeRepository.GetMaxSortOrder(ModuleId);
            txtSortOrder.Text = (maxSortOrder + 10).ToString();

            chkIsActive.Checked = true; // Reset 'IsActive' checkbox to checked by default
            imgPreviewIcon.Visible = false; // Hide the image preview
        }

        private void MoveSortOrder(int menuTypeId, int direction)
        {
            try
            {
                // 1. Force the grid to sort by SortOrder for consistent movement
                CurrentSortExpression = "SortOrder";
                CurrentSortDirection = SortDirection.Ascending; // Always move relative to ascending sort order

                // 2. Get all menu types relevant to the current view (active/inactive)
                // This is crucial to ensure moves only happen within the currently displayed list.
                var allMenuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, chkShowInactive.Checked)
                                                      .OrderBy(mt => mt.SortOrder)
                                                      .ThenBy(mt => mt.MenuTypeName) // Secondary sort for stability
                                                      .ToList();

                // 3. Find the current menu type and its index
                var currentMenuType = allMenuTypes.FirstOrDefault(mt => mt.MenuTypeID == menuTypeId);
                if (currentMenuType == null)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuTypeNotFoundMove.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
                    return;
                }

                int currentIndex = allMenuTypes.IndexOf(currentMenuType);
                int targetIndex = currentIndex + direction;

                // 4. Check if the target index is valid
                if (targetIndex >= 0 && targetIndex < allMenuTypes.Count)
                {
                    var targetMenuType = allMenuTypes[targetIndex];

                    // 5. Swap the SortOrder values
                    int originalCurrentSortOrder = currentMenuType.SortOrder;
                    currentMenuType.SortOrder = targetMenuType.SortOrder;
                    targetMenuType.SortOrder = originalCurrentSortOrder;

                    // 6. Update audit fields for both moved items
                    currentMenuType.LastModifiedByUserID = UserId;
                    currentMenuType.LastModifiedOnDate = DateTime.Now;
                    targetMenuType.LastModifiedByUserID = UserId;
                    targetMenuType.LastModifiedOnDate = DateTime.Now;

                    // 7. Persist changes to the database
                    _menuTypeRepository.UpdateMenuType(currentMenuType);
                    _menuTypeRepository.UpdateMenuType(targetMenuType);

                    // 8. Rebind the grid to reflect the new order
                    BindGrid(chkShowInactive.Checked);

                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MenuTypeMoved.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.GreenSuccess);
                }
                else
                {
                    // Display message if attempting to move past the boundaries (first item up, last item down)
                    string messageKey = (direction == -1) ? "CannotMoveUp.Text" : "CannotMoveDown.Text";
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString(messageKey, LocalResourceFile), ModuleMessage.ModuleMessageType.YellowWarning);
                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("MoveError.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
            }
        }

        /// <summary>
        /// Handles the "Back to Categories" button click.
        /// Redirects to the CategoryManager control within the same module instance.
        /// </summary>
        protected void cmdBackToCategories_Click(object sender, EventArgs e)
        {
            // Use EditUrl to construct the URL to the CategoryManager control.
            // This assumes "CategoryManager" is the control key defined in your module's .dnn manifest.
            Response.Redirect(EditUrl(ControlKeys.CategoryManager));
        }


        //btnReturn_Click
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            // Navigate to View.ascx 
            string navigateUrl = _navigationManager.NavigateURL();
            Response.Redirect(navigateUrl, true);

        }

        protected void lnkManageMenuItems_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuItemManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }


    }
}