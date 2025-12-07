using DotNetNuke.Abstractions;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Entities.Portals; // For PortalController
using DotNetNuke.Entities.Users; // For DotNetNuke.Entities.Users.RoleController
using DotNetNuke.Framework.Providers;
using DotNetNuke.Security.Roles;
using DotNetNuke.Services.Exceptions;
using GIBS.Modules.GIBS_Menu.Components;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls; // Make sure this is present for ListItem

namespace GIBS.Modules.GIBS_Menu
{
    /// -----------------------------------------------------------------------------  
    /// <summary>  
    /// The Settings class applies to the DotNetNuke.Community_ActiveDirectoryModule  
    /// </summary>  
    /// -----------------------------------------------------------------------------  
    public partial class Settings : GIBS_MenuModuleSettingsBase
    {
        private readonly IMenuTypeRepository _menuTypeRepository; // Add this field  
        private readonly INavigationManager _navigationManager;

        public Settings()
        {
            _menuTypeRepository = new MenuTypeRepository(); // Initialize the repository  
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        #region Base Method Implementations  

        public override void LoadSettings()
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadRolesToListBox();
                    LoadAvailableMenusForDefault();

                    if (Settings.Contains("CategoryManageRoles"))
                    {
                        var savedRoleIds = Settings["CategoryManageRoles"].ToString();
                        foreach (ListItem item in lstCategoryManageRoles.Items)
                        {
                            if (savedRoleIds.Contains(item.Value))
                            {
                                item.Selected = true;
                            }
                        }
                    }

                    if (Settings.Contains("MenuFooter"))
                    {
                        txtMenuFooter.Text = Settings["MenuFooter"].ToString();
                    }

                    if (Settings.Contains("DefaultMenu"))
                    {
                        ddlDefaultMenu.SelectedValue = Settings["DefaultMenu"].ToString();
                    }
                }
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        public override void UpdateSettings()
        {
            try
            {
                var modules = new ModuleController();

                var selectedRoleIds = new List<string>();
                foreach (ListItem item in lstCategoryManageRoles.Items)
                {
                    if (item.Selected)
                    {
                        selectedRoleIds.Add(item.Value);
                    }
                }
                modules.UpdateModuleSetting(ModuleId, "CategoryManageRoles", string.Join(",", selectedRoleIds));
                modules.UpdateModuleSetting(ModuleId, "DefaultMenu", ddlDefaultMenu.SelectedValue.ToString());
                modules.UpdateModuleSetting(ModuleId, "MenuFooter", txtMenuFooter.Text.ToString().Trim());
                Response.Redirect(_navigationManager.NavigateURL());
            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        #endregion

        private void LoadRolesToListBox()
        {
            var roles = RoleController.Instance.GetRoles(PortalId)
                                      .Where(r => r.Status == RoleStatus.Approved)
                                      .OrderBy(r => r.RoleName)
                                      .ToList();

            lstCategoryManageRoles.DataSource = roles;
            lstCategoryManageRoles.DataBind();
        }

        private void LoadAvailableMenusForDefault()
        {
            ddlDefaultMenu.Items.Clear();
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, true).OrderBy(mt => mt.SortOrder).ToList();

            // Create a new list of anonymous objects with the concatenated value
            var menuTypeList = menuTypes.Select(mt => new
            {
                MenuTypeID = mt.MenuTypeID,
                MenuTypeName = mt.MenuTypeName,
                CombinedValue = mt.MenuTypeID.ToString() + "," + mt.MenuTypeName // Concatenate the values
            }).ToList();

            ddlDefaultMenu.DataSource = menuTypeList;
            ddlDefaultMenu.DataValueField = "CombinedValue"; // Bind to the concatenated value
            ddlDefaultMenu.DataTextField = "MenuTypeName";
            ddlDefaultMenu.DataBind();

            ddlDefaultMenu.Items.Insert(0, new ListItem("-- Select Default Menu --", "-1"));
            ddlDefaultMenu.SelectedValue = "-1";
        }
    }
}