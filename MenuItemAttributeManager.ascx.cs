using DotNetNuke.Abstractions;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Framework;
using DotNetNuke.Modules.NavigationProvider;
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using GIBS.Modules.GIBS_Menu.Components;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;

namespace GIBS.Modules.GIBS_Menu
{
    public partial class MenuItemAttributeManager : PortalModuleBase
    {
        private readonly IMenuItemAttributeRepository _repository;
        private readonly INavigationManager _navigationManager;

        // Constructor for the manager control
        public MenuItemAttributeManager()
        {
            // Get the singleton instance of the repository
            _repository = MenuItemAttributeRepository.Instance;
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            ServicesFramework.Instance.RequestAjaxScriptSupport(); // Ensures DNN's client-side framework is loaded
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // Default state: show only active attributes
                    BindAttributesToGrid();
                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        private void BindAttributesToGrid()
        {
            bool showActiveItemsOnly = true;
            if (chkShowInactive != null) // Add null check for the checkbox too
            {
                showActiveItemsOnly = !chkShowInactive.Checked;
            }

            // Get attributes based on the ModuleId and the state of the "Show Inactive" checkbox
            IEnumerable<MenuItemAttribute> attributes = _repository.GetMenuItemAttributes(ModuleId, showActiveItemsOnly);

            // Important: Order the data for consistent display and sort operations
            // This order should match the order used in MoveCategorySortOrder
            attributes = attributes.OrderBy(a => a.SortOrder).ThenBy(a => a.AttributeName);

            gvMenuItemAttributes.DataSource = attributes.ToList();
            gvMenuItemAttributes.DataBind();

            // Handle no records found scenario
            if (attributes == null || !attributes.Any())
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "No menu item attributes found matching the criteria. Click 'Add New Attribute' to create one.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);

            }
           
        }

        protected void gvMenuItemAttributes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMenuItemAttributes.PageIndex = e.NewPageIndex;
            BindAttributesToGrid(); // Rebind with the new page index
        }

        protected void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            gvMenuItemAttributes.PageIndex = 0; // Reset to the first page when filter changes
            BindAttributesToGrid(); // Rebind with the new filter
        }

        protected void gvMenuItemAttributes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int attributeId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "EditAttribute":
                    const string AttributeEditControlKey = "AttributeEdit"; // This will be the key for your edit control
                    string navigateUrl = _navigationManager.NavigateURL(AttributeEditControlKey, "mid=" + ModuleId, "attributeId=" + attributeId.ToString());
                    Response.Redirect(navigateUrl);
                    break;

                case "Delete":
                    // Delete is handled by RowDeleting event, which is triggered after client-side confirm
                    break;

                case "MoveUp":
                    MoveAttributeSortOrder(attributeId, -1); // -1 indicates move up
                    break;

                case "MoveDown":
                    MoveAttributeSortOrder(attributeId, 1); // 1 indicates move down
                    break;
            }
        }

        // Handles the actual deletion of a MenuItemAttribute
        protected void gvMenuItemAttributes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int attributeId = Convert.ToInt32(gvMenuItemAttributes.DataKeys[e.RowIndex].Value);

            try
            {
                // Use the ModuleId in the delete to prevent cross-module deletion issues
                _repository.DeleteMenuItemAttribute(attributeId, ModuleId);

                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Attribute deleted successfully!", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
            }
            catch (Exception ex)
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Error deleting attribute:", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
               
                Exceptions.ProcessModuleLoadException(this, ex);
            }

            BindAttributesToGrid(); // Rebind the grid to reflect changes
        }

        // Logic for moving attributes up or down in sort order
        private void MoveAttributeSortOrder(int attributeId, int direction) // direction: -1 for up, 1 for down
        {
            try
            {
                // Get ALL attributes for the current module, ordered by SortOrder, then by AttributeID (as tie-breaker)
                // This ensures consistent ordering when swapping
                List<MenuItemAttribute> attributes = _repository.GetMenuItemAttributes(ModuleId, chkShowInactive.Checked)
                                                            .OrderBy(a => a.SortOrder)
                                                            .ThenBy(a => a.AttributeID) // Important tie-breaker
                                                            .ToList();

                MenuItemAttribute currentAttribute = attributes.FirstOrDefault(a => a.AttributeID == attributeId);

                if (currentAttribute == null)
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Attribute not found.", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                   
                    return;
                }

                int currentIndex = attributes.IndexOf(currentAttribute);
                int targetIndex = currentIndex + direction;

                // Check bounds
                if (targetIndex >= 0 && targetIndex < attributes.Count)
                {
                    MenuItemAttribute targetAttribute = attributes[targetIndex];

                    // Swap SortOrder values
                    int tempSortOrder = currentAttribute.SortOrder;
                    currentAttribute.SortOrder = targetAttribute.SortOrder;
                    targetAttribute.SortOrder = tempSortOrder;

                    // Update both attributes in the database
                    // Note: UpdateMenuItemAttribute takes care of setting LastModifiedDate/User
                    _repository.UpdateMenuItemAttribute(currentAttribute);
                    _repository.UpdateMenuItemAttribute(targetAttribute);

                  
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SuccessUpdatingSortOrder.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
                }
                else
                {
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Cannot move attribute further " + (direction == -1 ? "up" : "down") + ".", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                   
                }
            }
            catch (Exception ex)
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("ErrorUpdatingSortOrder.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
               
                Exceptions.ProcessModuleLoadException(this, ex);
            }
            finally
            {
                BindAttributesToGrid(); // Always rebind the grid to reflect changes
            }
        }

        // Handles the click for the "Add New Attribute" button
        protected void btnAddAttribute_Click(object sender, EventArgs e)
        {
            // Navigate to the edit control, passing -1 to indicate a new attribute
        //    Response.Redirect(EditUrl("AttributeEdit", "attributeId=-1"));

            const string ControlKey = "AttributeEdit"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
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

        protected void lnkManageMenuItems_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuItemManager"; // This will be the control key for your new page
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