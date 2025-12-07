using DotNetNuke.Abstractions;
using DotNetNuke.Common;
using DotNetNuke.Common.Utilities;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;



namespace GIBS.Modules.GIBS_Menu
{
    public partial class CategoryManager : PortalModuleBase
    {
        private readonly Components.IMenuCategoryRepository _menuCategoryRepository;
        private readonly Components.IMenuTypeRepository _menuTypeRepository;
        private readonly INavigationManager _navigationManager;

        // Properties for GridView Sorting state
        private string CurrentSortExpression
        {
            get { return ViewState["CategorySortExpression"] as string ?? "SortOrder"; }
            set { ViewState["CategorySortExpression"] = value; }
        }

        private SortDirection CurrentSortDirection
        {
            get { return (SortDirection)(ViewState["CategorySortDirection"] ?? SortDirection.Ascending); }
            set { ViewState["CategorySortDirection"] = value; }
        }

        // Parameterless constructor for ASP.NET runtime
        public CategoryManager()
        {
            _menuCategoryRepository = Components.MenuCategoryRepository.Instance;
            _menuTypeRepository = Components.MenuTypeRepository.Instance;
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        // Property injection for INavigationManager
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]



        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindMenuTypeDropdownForFilter();
                    // Initial bind of the GridView
                    BindGrid();

                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        protected void ddlMenuTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid(); // Rebind grid when filter changes
            DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, "Categories Filtered by " + ddlMenuTypeFilter.SelectedItem.ToString() + " Menu", DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
        }


        /// <summary>
        /// Binds the GridView with MenuCategory data, optionally showing inactive records.
        /// Joins with MenuTypes to display MenuTypeName.
        /// </summary>
        /// 
        private void BindGrid()
        {

            int menuTypeIdFilter = -1;
            if (ddlMenuTypeFilter != null && int.TryParse(ddlMenuTypeFilter.SelectedValue, out int selectedMenuType) && selectedMenuType > 0)
            {
                menuTypeIdFilter = selectedMenuType;
            }

            bool showActiveItemsOnly = true; // Defaulting to true, then overwritten by checkbox
            if (chkShowInactive != null) // Add null check for the checkbox too
            {
                showActiveItemsOnly = !chkShowInactive.Checked;
            }

            // 'categories' and 'menuTypes' are defined here, within the scope of BindGrid.
            // They cannot be accessed from outside this method.
            //var menuTypeId = Request.QueryString["menuTypeId"] != null ? Convert.ToInt32(Request.QueryString["menuTypeId"]) : -1;
            var categories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeIdFilter, showActiveItemsOnly).ToList();
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, true).ToList();

            // 'categoriesForDisplay' is declared as 'dynamic' to handle the anonymous type gracefully
            dynamic categoriesForDisplay = (from cat in categories
                                            join mt in menuTypes on cat.MenuTypeID equals mt.MenuTypeID into gj
                                            from subMt in gj.DefaultIfEmpty() // Left join for MenuType
                                            select new
                                            {
                                                cat.CategoryID,
                                                cat.ModuleId,
                                                cat.CategoryName,
                                                cat.CategoryDescription,
                                                cat.CategoryIcon,
                                                cat.IsActive,
                                                cat.SortOrder,
                                                cat.MenuTypeID,
                                                MenuTypeName = subMt != null ? subMt.MenuTypeName : Localization.GetString("NoMenuTypeAssigned.Text", LocalResourceFile),
                                                cat.CreatedByUserID,
                                                cat.CreatedOnDate,
                                                cat.LastModifiedByUserID,
                                                cat.LastModifiedOnDate
                                            }).ToList();

            // Apply sorting based on ViewState
            if (!string.IsNullOrEmpty(CurrentSortExpression))
            {
                // Call SortDynamicList which now accepts IEnumerable<object>
                categoriesForDisplay = SortDynamicList(categoriesForDisplay, CurrentSortExpression, CurrentSortDirection);
            }

            gvCategories.DataSource = categoriesForDisplay;
            gvCategories.DataBind();

           
        }

        /// <summary>
        /// Helper to sort a list of dynamic/anonymous objects for the GridView.
        /// This method receives 'list' as IEnumerable<object> and works with it dynamically.
        /// </summary>
        private List<dynamic> SortDynamicList(IEnumerable<object> list, string sortExpression, SortDirection sortDirection)
        {
            if (sortDirection == SortDirection.Ascending)
            {
                // Cast each item to dynamic for property access using GetPropertyValue
                return list.OrderBy(x => GetPropertyValue((dynamic)x, sortExpression)).ToList();
            }
            else
            {
                // Cast each item to dynamic for property access using GetPropertyValue
                return list.OrderByDescending(x => GetPropertyValue((dynamic)x, sortExpression)).ToList();
            }
        }

        /// <summary>
        /// Helper method to get a property value from an object using reflection.
        /// Used by SortDynamicList to access properties of anonymous types.
        /// </summary>
        private object GetPropertyValue(object obj, string propertyName)
        {
            if (obj == null) return null;

            var prop = obj.GetType().GetProperty(propertyName);
            if (prop != null)
            {
                return prop.GetValue(obj, null);
            }
            return null; // Property not found
        }

        /// <summary>
        /// Handles the "Show Inactive Categories" checkbox change.
        /// </summary>
        protected void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        /// <summary>
        /// Handles GridView page index changing.
        /// </summary>
        protected void gvCategories_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCategories.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        /// <summary>
        /// Handles GridView row commands (EditCategory, Delete, MoveUp, MoveDown).
        /// </summary>
        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int categoryId = Convert.ToInt32(e.CommandArgument);

                switch (e.CommandName)
                {
                    case "EditCategory":
                        // Navigate to Edit.ascx for editing
                        const string EditRecord = "Edit"; // This will be the key for your edit control

                        var parameters = new Dictionary<string, string>
                        {
                            { "mid", ModuleId.ToString() },
                            { "categoryId", categoryId.ToString() }
                        };
                        string navigateUrl = _navigationManager.NavigateURL(EditRecord, parameters.Select(p => $"{p.Key}={p.Value}").ToArray());
                       // string navigateUrl = _navigationManager.NavigateURL(EditRecord, parameters.ToString());

                        Response.Redirect(navigateUrl);

                        break;
                    case "MoveUp":
                        MoveCategory(categoryId, -1); // Move Up
                        break;
                    case "MoveDown":
                        MoveCategory(categoryId, 1); // Move Down
                        break;
                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("GridCommandError.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                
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

        /// <summary>
        /// Handles actual row deletion after client-side confirmation.
        /// </summary>
        protected void gvCategories_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int categoryId = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);
                _menuCategoryRepository.DeleteCategory(categoryId, ModuleId);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("CategoryDeleted.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);

               BindGrid(); // Rebind after deletion
            }
            catch (Exception exc)
            {
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("DeleteErrorCategory.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);

                Exceptions.ProcessModuleLoadException(this, exc);
               
            }
        }

        /// <summary>
        /// Handles sorting. Your GridView didn't have AllowSorting="True" in the provided markup,
        /// but if you add it and SortExpression attributes to columns, this will be used.
        /// </summary>
        protected void gvCategories_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (CurrentSortExpression == e.SortExpression)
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

        /// <summary>
        /// Handles the "Add New Category" button click.
        /// </summary>
        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            // Navigate to Edit.ascx with no CategoryID to indicate adding a new record
            //categoryId = -1
            const string ControlKey = "Edit"; // This will be the key for your edit control
            //var parameters = new Dictionary<string, string>
            //            {
            //                { "mid", ModuleId.ToString() },
            //                { "categoryId", "-1" }
            //            };
            //string navigateUrl = _navigationManager.NavigateURL(ControlKey.ToString(), parameters.Select(p => $"{p.Key}={p.Value}").ToArray().ToString());

            string navigateUrl = _navigationManager.NavigateURL(ControlKey.ToString(), "mid=" + ModuleId.ToString(),"categoryId=-1");
            Response.Redirect(navigateUrl);

        }

        protected void cmdMenuTypeManager_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuTypeManager control
            const string ControlKey = "MenuTypeManager";
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }

        protected void lnkMenuItemAttribute_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuItemAttributeManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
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

        //btnReturn_Click
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            // Navigate to View.ascx 
            string navigateUrl = _navigationManager.NavigateURL();
            Response.Redirect(navigateUrl, true);

        }

        /// <summary>
        /// Handles moving a category up or down in sort order.
        /// </summary>
        /// <param name="categoryId">The ID of the category to move.</param>
        /// <param name="direction">Direction: -1 for up, 1 for down.</param>
        private void MoveCategory(int categoryId, int direction)
        {
            // Get all categories, ordered by current sort order
            var menuTypeId = Request.QueryString["menuTypeId"] != null ? Convert.ToInt32(Request.QueryString["menuTypeId"]) : -1;
            var allCategories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId, true)
                                                        .OrderBy(c => c.SortOrder)
                                                        .ThenBy(c => c.CategoryName)
                                                        .ToList();

            var currentCategory = allCategories.FirstOrDefault(c => c.CategoryID == categoryId);
            if (currentCategory == null) return;

            int currentIndex = allCategories.IndexOf(currentCategory);
            int targetIndex = currentIndex + direction;

            if (targetIndex >= 0 && targetIndex < allCategories.Count)
            {
                // Swap sort orders
                Components.MenuCategory targetCategory = allCategories[targetIndex];

                int tempSortOrder = currentCategory.SortOrder;
                currentCategory.SortOrder = targetCategory.SortOrder;
                targetCategory.SortOrder = tempSortOrder;

                // Update in repository
                _menuCategoryRepository.UpdateCategory(currentCategory);
                _menuCategoryRepository.UpdateCategory(targetCategory);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("CategoryMoved.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
              
                BindGrid(); // Rebind grid after move
            }
        }
    }
}