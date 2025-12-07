using DotNetNuke.Abstractions;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Framework; // For ServicesFramework
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using GIBS.Modules.GIBS_Menu.Components; // Ensure this is present for your custom components
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq; // Needed for .FirstOrDefault() and .ToList(), .OrderBy()
using System.Web.UI.WebControls; // Needed for ListItem

namespace GIBS.Modules.GIBS_Menu
{
    public partial class Edit : PortalModuleBase
    {
        // Reference to the CategoryRepository
        private readonly IMenuCategoryRepository _menuCategoryRepository;
        // NEW: Reference to the MenuTypeRepository
        private readonly IMenuTypeRepository _menuTypeRepository;
        private readonly INavigationManager _navigationManager;

        // Constructor to initialize repositories
        public Edit()
        {
            _menuCategoryRepository = MenuCategoryRepository.Instance;
            _menuTypeRepository = MenuTypeRepository.Instance;
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
        }

        private int _categoryId = -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Ensure DNN's Services Framework for AJAX is loaded
                ServicesFramework.Instance.RequestAjaxScriptSupport();

                if (!IsPostBack)
                {
                    BindMenuTypeDropdown();
                    // Check if a categoryId is present in the query string (for editing)
                    if (Request.QueryString["categoryId"] != null)
                    {
                        if (int.TryParse(Request.QueryString["categoryId"], out _categoryId))
                        {
                            hdnCategoryID.Value = _categoryId.ToString();
                            LoadCategoryDetails(_categoryId); // Load existing category data
                        }
                    }
                    else // No categoryId, so it's a new category
                    {
                         // Ensure it's -1 for new items
                        hdnCategoryID.Value = _categoryId.ToString();
                        // Optionally, you might want to pre-select a default MenuType if adding a new category

                    }
                }
                else
                {
                    // On postback, retrieve _categoryId from hidden field
                    if (int.TryParse(hdnCategoryID.Value, out _categoryId)) { }
                }

              

            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
            }
        }

        private void LoadCategoryDetails(int categoryId)
        {
            // The error CS1501 for GetCategory would be triggered here if only categoryId was passed
            // Corrected: Pass ModuleId as the second argument
            var category = _menuCategoryRepository.GetCategory(categoryId, ModuleId); // Line 97 and 175 errors are resolved here

            if (category != null)
            {
                txtCategoryName.Text = category.CategoryName;
                txtCatDescription.Text = category.CategoryDescription;
                txtCategoryImage.Text = category.CategoryIcon;
                txtSortOrder.Text = category.SortOrder.ToString();
                chkIsActive.Checked = category.IsActive;
                ddlMenuType.SelectedValue = category.MenuTypeID.ToString(); // Ensure this is set
                                                                            // Bind and select MenuType dropdown
                                                                            //   BindMenuTypeDropdown(category.MenuTypeID);

                // No need to bind Category dropdown here as this is for editing a single category
                // If this page also showed items related to the category, you'd bind them here.
            }
            else
            {
                // Category not found, handle error or redirect
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AddCategory.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
                // Optionally redirect
             //   Response.Redirect(EditUrl("CategoryManager"));
            }
        }

        private void BindMenuTypeDropdown(int? menuTypeIdToSelect = null)
        {
            ddlMenuType.Items.Clear();
            var menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, false).ToList(); // Pass false to get all, then filter active if needed

            // If an inactive menu type is being edited, ensure it's in the list
            if (menuTypeIdToSelect.HasValue && menuTypeIdToSelect.Value > 0)
            {
                var currentMenuType = menuTypes.FirstOrDefault(mt => mt.MenuTypeID == menuTypeIdToSelect.Value);
                if (currentMenuType == null)
                {
                    // This menu type is not in the 'all' list (e.g., it's a new or old inactive one not returned by GetMenuTypes)
                    // You might need to fetch it explicitly if it's inactive and you only fetched active ones above.
                    // For now, assuming GetMenuTypes(ModuleId, false) gets all.
                }
            }

            ddlMenuType.DataSource = menuTypes.OrderBy(mt => mt.SortOrder); // Order by SortOrder for display
            ddlMenuType.DataValueField = "MenuTypeID";
            ddlMenuType.DataTextField = "MenuTypeName";
            ddlMenuType.DataBind();

            ddlMenuType.Items.Insert(0, new ListItem("-- Select Menu Type --", "-1"));

            if (menuTypeIdToSelect.HasValue && ddlMenuType.Items.FindByValue(menuTypeIdToSelect.Value.ToString()) != null)
            {
                ddlMenuType.SelectedValue = menuTypeIdToSelect.Value.ToString();
            }
            else
            {
                ddlMenuType.SelectedValue = "-1";
            }
        }

        // This method is likely for Menu Category on this specific page if its relevant,
        // but given the purpose of Edit.ascx, it's mostly about a single Category.
        // Keeping it for consistency if you have it.
        private void BindCategoryDropdownForForm(int? menuTypeId, int? categoryIdToInclude = null)
        {

            ddlMenuType.EnableViewState = false;
            ddlMenuType.Items.Clear();

            List<Components.MenuCategory> categories = new List<Components.MenuCategory>();
            if (menuTypeId.HasValue && menuTypeId.Value > 0)
            {
                // Corrected method name from GetCategories to GetMenuCategories
                categories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId.Value, true).ToList();
            }

            // If a categoryIdToInclude is provided (e.g., for editing a Menu Item that belongs to an inactive category),
            // ensure that category is also in the list for selection.
            if (categoryIdToInclude.HasValue && categoryIdToInclude.Value > 0)
            {
                var categoryToEnsure = categories.FirstOrDefault(c => c.CategoryID == categoryIdToInclude.Value);
                if (categoryToEnsure == null)
                {
                    // Corrected: Pass ModuleId to GetCategory
                    var inactiveCategory = _menuCategoryRepository.GetCategory(categoryIdToInclude.Value, ModuleId);
                    if (inactiveCategory != null)
                    {
                        categories.Add(inactiveCategory);
                        categories = categories.OrderBy(c => c.SortOrder).ToList(); // Re-sort after adding
                    }
                }
            }

            ddlMenuType.DataSource = categories.OrderBy(c => c.CategoryName);
            ddlMenuType.DataValueField = "CategoryID";
            ddlMenuType.DataTextField = "CategoryName";
            ddlMenuType.DataBind();
            ddlMenuType.EnableViewState = true; // Re-enable after binding

            ddlMenuType.Items.Insert(0, new ListItem("-- Select Category --", "-1"));
            ddlMenuType.SelectedValue = "-1"; // Default to select

            if (categoryIdToInclude.HasValue && ddlMenuType.Items.FindByValue(categoryIdToInclude.Value.ToString()) != null)
            {
                ddlMenuType.SelectedValue = categoryIdToInclude.Value.ToString();
            }
        }


        protected void cmdSave_Click(object sender, EventArgs e)
        {
            SaveCategory();
        }

        protected void SaveCategory()
        {
            try
            {
                Components.MenuCategory category;

                if (_categoryId > 0)
                {
                    // For an update, retrieve the existing category first
                    // Corrected: Pass ModuleId as the second argument
                    category = _menuCategoryRepository.GetCategory(_categoryId, ModuleId); // CS1501 error here if it was only one arg

                    if (category == null)
                    {
                        // Handle case where category not found
                        DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("CategoryNotFoundUpdate.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
                        return;
                    }

                    // Update properties
                    category.CategoryName = txtCategoryName.Text.Trim();
                    category.CategoryDescription = txtCatDescription.Text.Trim();
                    category.CategoryIcon = txtCategoryImage.Text.Trim(); // Add if you have this field
                    category.SortOrder = int.Parse(txtSortOrder.Text.Trim());
                    category.IsActive = chkIsActive.Checked;
                    category.MenuTypeID = Convert.ToInt32(ddlMenuType.SelectedValue); // Ensure this is set
                    category.LastModifiedByUserID = UserId;
                    category.LastModifiedOnDate = DateTime.Now;

                    _menuCategoryRepository.UpdateCategory(category);
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("CategoryUpdated.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);
                }
                else
                {
                    // Add new category

                    int sortOrder;
                    int _sortOrder = 0; // Default sort order
                    if (int.TryParse(txtSortOrder.Text.Trim(), out sortOrder))
                    {
                        _sortOrder = sortOrder;
                    }
                    else
                    {
                        // Get next sort order based on ModuleId, MenuTypeID, and CategoryID
                        _sortOrder = _menuCategoryRepository.GetMaxSortOrder(ModuleId, Convert.ToInt32(ddlMenuType.SelectedValue)) + 10;
                    }

                    category = new Components.MenuCategory
                    {
                        CategoryName = txtCategoryName.Text.Trim(),
                        CategoryDescription = txtCatDescription.Text.Trim(),
                        CategoryIcon = txtCategoryImage.Text.Trim(), // Add if you have this field
                        SortOrder = _sortOrder,
                        IsActive = chkIsActive.Checked,
                        ModuleId = ModuleId, // Essential for new items
                        MenuTypeID = Convert.ToInt32(ddlMenuType.SelectedValue), // Ensure this is set
                        CreatedByUserID = UserId,
                        CreatedOnDate = DateTime.Now,
                        LastModifiedByUserID = UserId,
                        LastModifiedOnDate = DateTime.Now
                    };

                    _menuCategoryRepository.AddCategory(category);
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("CategoryAdded.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.GreenSuccess);

                    // After adding, update the hidden field so subsequent saves on same page load act as updates
                    hdnCategoryID.Value = category.CategoryID.ToString();
                    _categoryId = category.CategoryID; // Update private field too
                }

                // Optional: Automatically redirect back to the manager after a successful save
                // Response.Redirect(EditUrl("CategoryManager"));

            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveErrorCategory.Text", LocalResourceFile), DotNetNuke.UI.Skins.Controls.ModuleMessage.ModuleMessageType.RedError);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            // Redirect back to the CategoryManager view
            Response.Redirect(EditUrl("CategoryManager"));
        }
    }
}