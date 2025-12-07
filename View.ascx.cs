using DotNetNuke.Abstractions;
using DotNetNuke.Common;
using DotNetNuke.Common.Utilities;
using DotNetNuke.Entities.Modules;
using DotNetNuke.Entities.Portals;
using DotNetNuke.Entities.Users;
using DotNetNuke.Framework;
using DotNetNuke.Security.Roles;
using DotNetNuke.Services.Exceptions;
using DotNetNuke.Services.Localization;
using GIBS.Modules.GIBS_Menu.Components;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using MenuItem = GIBS.Modules.GIBS_Menu.Components.MenuItem; // Explicitly alias the MenuItem type

namespace GIBS.Modules.GIBS_Menu
{
    public partial class View : GIBS_MenuModuleBase
    {
        private readonly IMenuCategoryRepository _menuCategoryRepository;
        private readonly INavigationManager _navigationManager;
        private readonly IMenuTypeRepository _menuTypeRepository;
        private readonly IMenuItemRepository _menuItemRepository;  // Inject MenuItem Repository
     
        public string MenuTypeName { get; set; }
        public string MenuTypeDescription { get; set; }
        public string MenuTypeImageUrl { get; set; }
        public string MenuTypeHoursServed { get; set; }
        public string CatName { get; set; }
        public string CatDescription { get; set; }

        public string DefaultMenu { get; set; } // Property to hold the default menu type

        public View()
        {
            _menuCategoryRepository = MenuCategoryRepository.Instance;
            _navigationManager = DependencyProvider.GetRequiredService<INavigationManager>();
            _menuTypeRepository = MenuTypeRepository.Instance;
            _menuItemRepository = MenuItemRepository.Instance; // Initialize MenuItem Repository
         
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    GetSettings();
                    BindMenuTypes();
                    if(!Request.QueryString.AllKeys.Contains("MenuType") || !Request.QueryString.AllKeys.Contains("Section"))
                    {
                        //var moduleController = new ModuleController();
                        //var moduleInfo = moduleController.GetModule(ModuleId);
                        //var settings = moduleInfo.ModuleSettings;
                       
                   //     string menuFooter = settings.ContainsKey("MenuFooter") ? settings["MenuFooter"].ToString() : "";
                        //if (!string.IsNullOrEmpty(menuFooter))
                        //{
                        //    LiteralMenuFooter.Text = menuFooter; // Set the footer text
                        //}
                        //else
                        //{
                        //    LiteralMenuFooter.Text = Localization.GetString("DefaultMenuFooter.Text", LocalResourceFile); // Fallback to default footer text
                        //}
                        if (DefaultMenu.ToString().Length > 2)
                        {
                            string[] parts = DefaultMenu.Split(',');

                            string menuTypeId = parts[0]; // "3"
                            string menuTypeName = parts[1]; // "Dinner"

                            LoadCategoriesAndMenuItems(menuTypeName.ToString(), null); // Default to "Dinner" menu type and no category
                            BindAllMenuItemsForType(Int32.Parse(menuTypeId.ToString())); // Bind all menu items initially
                        }
                        
                       
                    }
                   
                    // Check for MenuType and Category in URL on initial load
                    if (Request.QueryString.AllKeys.Contains("MenuType") || Request.QueryString.AllKeys.Contains("Section"))
                    {
                        string menuTypeName = Request.QueryString["MenuType"];
                        string categoryName = Request.QueryString["Section"];
                        LoadCategoriesAndMenuItems(menuTypeName, categoryName);
                    }

                    CheckAndDisplayManageCategoriesLink();
                }
                else
                {
                    // Handle postback with MenuType and Category
                    if (Request.QueryString.AllKeys.Contains("MenuType") || Request.QueryString.AllKeys.Contains("Section"))
                    {
                        string menuTypeName = Request.QueryString["MenuType"];
                        string categoryName = Request.QueryString["Section"];
                        LoadCategoriesAndMenuItems(menuTypeName, categoryName);
                    }
                    else
                    {
                        rptCategoriesForType.Visible = false;
                        rptMenuItems.Visible = false;
                    }
                }
            }
            catch (Exception exc) //Module failed to load
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        private void GetSettings()
        {
            // This method can be used to retrieve settings if needed
            // Currently, settings are being loaded in the Page_Load method
            var moduleController = new ModuleController();
            var moduleInfo = moduleController.GetModule(ModuleId);
            var settings = moduleInfo.ModuleSettings;

            string menuFooter = settings.ContainsKey("MenuFooter") ? settings["MenuFooter"].ToString() : "";
            if (!string.IsNullOrEmpty(menuFooter))
            {
                LiteralMenuFooter.Text = menuFooter; // Set the footer text
            }
            else
            {
                LiteralMenuFooter.Text = Localization.GetString("DefaultMenuFooter.Text", LocalResourceFile); // Fallback to default footer text
            }

            DefaultMenu = settings.ContainsKey("DefaultMenu") ? settings["DefaultMenu"].ToString() : "";

        }

        public string FormatItemName(object itemNameObj, object isNewItemObj)
        {
            string itemName = itemNameObj?.ToString() ?? string.Empty;
            bool isNewItem = false;

            if (isNewItemObj != null && bool.TryParse(isNewItemObj.ToString(), out bool parsedIsNew))
            {
                isNewItem = parsedIsNew;
            }

            if (isNewItem)
            {
                // Assuming "NewItem.Text" is the key in your App_LocalResources/View.ascx.resx file
                string newItemPrefix = Localization.GetString("NewItem.Text", this.LocalResourceFile);
                if (string.IsNullOrEmpty(newItemPrefix))
                {
                    newItemPrefix = "<span style='color:red;text-transform: none;'>New! </span>"; // Fallback if resource string is missing
                }
                return $"{newItemPrefix} {itemName}";
            }
            return itemName;
        }

        private void BindMenuTypes()
        {
            List<MenuType> menuTypes = _menuTypeRepository.GetMenuTypes(ModuleId, true).OrderBy(mt => mt.SortOrder).ToList();
            rptMenuTypes.DataSource = menuTypes;
            rptMenuTypes.DataBind();
        }

        protected string GetMenuTypeUrl(object menuTypeName, object menuTypeId)
        {
            string friendlyName = menuTypeName.ToString().Replace(" ", "-"); // Basic slug creation
            return _navigationManager.NavigateURL(TabId, "", "MenuType=" + friendlyName);
        }

        protected string GetCategoryUrl(string menuTypeName, object categoryName)
        {
            string friendlyCategoryName = categoryName.ToString().Replace(" ", "-");
            string friendlyMenuTypeName = menuTypeName.Replace(" ", "-");
            return _navigationManager.NavigateURL(TabId, "", "MenuType=" + friendlyMenuTypeName + "&Section=" + friendlyCategoryName);
        }



        private void LoadCategoriesAndMenuItems(string menuTypeName, string categoryName)
        {
            // Find the MenuTypeID based on MenuTypeName
            MenuType menuType = _menuTypeRepository.GetMenuTypes(ModuleId, true)
                .FirstOrDefault(mt => mt.MenuTypeName.Replace(" ", "-").Equals(menuTypeName, StringComparison.OrdinalIgnoreCase));

            if (menuType != null)
            {
                int menuTypeId = menuType.MenuTypeID;
                ViewState["MenuTypeId"] = menuTypeId;
                BindCategoriesForType(menuTypeId);
                rptCategoriesForType.Visible = true;

                // Check if categoryName is present
                if (!string.IsNullOrEmpty(categoryName))
                {
                    BindMenuItems(menuTypeId, categoryName); // Bind menu items for the selected category
                }
                else
                {
                    BindAllMenuItemsForType(menuTypeId); // Bind all menu items for the selected menu type
                }

                rptMenuItems.Visible = true; // Make the menu items repeater visible
            }
            else
            {
                // Handle the case where the MenuType is not found
                rptCategoriesForType.Visible = false;
                rptMenuItems.Visible = false;
                // Optionally, display an error message
            }
        }



    

        private void BindCategoriesForType(int menuTypeId)
        {
            // Retrieve the MenuType object
            MenuType menuType = _menuTypeRepository.GetMenuType(menuTypeId, ModuleId);

            // Check if the MenuType was found
            if (menuType != null)
            {
                // Assign the MenuType properties to your public properties
                MenuTypeName = menuType.MenuTypeName;
                MenuTypeDescription = menuType.Description;
                MenuTypeImageUrl = menuType.ImageURL;
                MenuTypeHoursServed = menuType.HoursServed;

                // Set the page title
                var tp = (CDefault)Page;
                tp.Title = menuType.MenuTypeName + " - " + menuType.Description + " - " + PortalSettings.PortalName;
                tp.Description = PortalSettings.PortalName + " " + menuType.MenuTypeName + " - " + menuType.Description + " - " + menuType.HoursServed;
            }
            else
            {
                // Handle the case where the MenuType is not found
                MenuTypeName = "";
                MenuTypeDescription = "";
                MenuTypeImageUrl = "";
                MenuTypeHoursServed = "";
            }

            // Retrieve the categories for the selected MenuType
            List<MenuCategory> categories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId, true).OrderBy(c => c.SortOrder).ToList();
            rptCategoriesForType.DataSource = categories;
            rptCategoriesForType.DataBind();
        }



        public string GetNutritionInfo(object calories, object protein, object fat, object carbs, object sodium)
        {
            var parts = new List<string>();

            if (calories != null)
            {
                if (decimal.TryParse(calories.ToString(), out decimal calValue))
                {
                    parts.Add("Calories: " + Math.Round(calValue, 0));
                }
                else if (calories is int || calories is long) // Already a whole number
                {
                    parts.Add("Calories: " + calories);
                }
                // Fallback for other non-empty, non-parsable-as-decimal strings
                else if (!string.IsNullOrWhiteSpace(calories.ToString()))
                {
                    parts.Add("Calories: " + calories);
                }
            }

            if (protein != null)
            {
                if (decimal.TryParse(protein.ToString(), out decimal proteinValue))
                {
                    parts.Add("Protein: " + Math.Round(proteinValue, 0) + "g");
                }
                else if (!string.IsNullOrWhiteSpace(protein.ToString()))
                {
                    parts.Add("Protein: " + protein + "g");
                }
            }

            if (fat != null)
            {
                if (decimal.TryParse(fat.ToString(), out decimal fatValue))
                {
                    parts.Add("Fat: " + Math.Round(fatValue, 0) + "g");
                }
                else if (!string.IsNullOrWhiteSpace(fat.ToString()))
                {
                    parts.Add("Fat: " + fat + "g");
                }
            }

            if (carbs != null)
            {
                if (decimal.TryParse(carbs.ToString(), out decimal carbsValue))
                {
                    parts.Add("Carbs: " + Math.Round(carbsValue, 0) + "g");
                }
                else if (!string.IsNullOrWhiteSpace(carbs.ToString()))
                {
                    parts.Add("Carbs: " + carbs + "g");
                }
            }

            if (sodium != null)
            {
                if (decimal.TryParse(sodium.ToString(), out decimal sodiumValue))
                {
                    parts.Add("Sodium: " + Math.Round(sodiumValue, 0) + "mg");
                }
                else if (!string.IsNullOrWhiteSpace(sodium.ToString()))
                {
                    parts.Add("Sodium: " + sodium + "mg");
                }
            }

            if (parts.Count > 0)
            {
                return $"<span class='text-muted' style='margin-bottom:10px;'>{string.Join(" &nbsp;|&nbsp; ", parts)}</span>";
            }
            return string.Empty;
        }


        // New helper method for displaying attributes
        public string GetMenuItemAttributesDisplay(List<MenuItemAttribute> attributes)
        {
            if (attributes == null || !attributes.Any())
            {
                return string.Empty;
            }

            var sb = new StringBuilder("<span class=\"menu-item-attributes\">");
            foreach (var attr in attributes.Where(a => a.IsActive)) // Only display active attributes
            {
                // Basic icon style, you might want to make this more sophisticated
                // Consider creating a CSS class for this
                string iconStyle = $"display: inline-block; background-color: {attr.AttributeColor ?? "#ccc"}; color: white; padding: 2px 5px; margin-right: 5px; border-radius: 3px; font-size: 0.8em;";
                sb.AppendFormat("<span style='{0}' title='{1}'>{2}</span> ",
                                iconStyle,
                                System.Web.HttpUtility.HtmlEncode(attr.AttDescription),
                                System.Web.HttpUtility.HtmlEncode(attr.AttributeCode));
            }
            sb.Append("</span>");
            return sb.ToString();
        }



        public string GetMenuOptionsDisplay(List<MenuOption> options)
        {
            if (options == null || !options.Any())
            {
                return string.Empty;
            }

            //  var sb = new StringBuilder("<div class=\"menu-item-options\"><strong>Options:</strong><ul>");
            var sb = new StringBuilder("<div class=\"menu-item-options\"><ul>");
            foreach (var opt in options.Where(o => o.IsActive)) // Assuming MenuOption has IsActive
            {
                sb.AppendFormat("<li>{0}", System.Web.HttpUtility.HtmlEncode(opt.OptionName));
                if (opt.OptionPrice.HasValue && opt.OptionPrice.Value > 0)
                {
                    sb.AppendFormat(" (+{0:C})", opt.OptionPrice.Value);
                }

                // Add nutritional information for the option
                string nutritionInfo = GetNutritionInfo(opt.MOCalories, opt.MOProtein, opt.MOFat, opt.MOCarbohydrates, opt.MOSodium);
                if (!string.IsNullOrEmpty(nutritionInfo))
                {
                    // Added a class for styling option nutrition info
                    sb.AppendFormat("<br /><span class=\"menu-option-nutrition text-muted\">{0}</span>", nutritionInfo);
                }
                sb.Append("</li>");
            }
            sb.Append("</ul></div>");
            return sb.ToString();
        }

        public string FormatPrice(object priceObj)
        {
            if (priceObj == null || priceObj == DBNull.Value)
            {
                return Localization.GetString("ZeroPrice.Text", LocalResourceFile);    //  "Mkt Price"; // Or string.Empty, or some other default
            }

            if (decimal.TryParse(priceObj.ToString(), out decimal priceValue))
            {
                if (priceValue == 0)
                {
                    return Localization.GetString("ZeroPrice.Text", LocalResourceFile); // "Mkt Price"; // Or string.Empty, or some other default
                }
                // Using CurrentCulture for currency formatting. You might want to specify a culture.
                return priceValue.ToString("C", CultureInfo.CurrentCulture);
            }
            // Fallback if parsing fails, though Price should be decimal
            return priceObj.ToString();
        }

        private void BindAllMenuItemsForType(int menuTypeId)
        {
            var rawMenuItems = _menuItemRepository.GetMenuItems(ModuleId, menuTypeId, null, true);

            List<MenuItemViewModel> menuItems = rawMenuItems
                .Select(mi =>
                {
                    MenuCategory category = _menuCategoryRepository.GetCategory(mi.CategoryID, ModuleId);
                    List<MenuItemAttribute> itemAttributes = new List<MenuItemAttribute>();
                    List<MenuOption> itemOptions = new List<MenuOption>(); // Initialize

                    if (mi.ItemID > 0)
                    {
                        itemAttributes = MenuItemAttributeController.GetMenuItemAttributesByMenuItemID(mi.ItemID, ModuleId);
                        itemOptions = MenuOptionController.GetMenuOptionsByItemID(mi.ItemID); // Fetch options
                    }

                    var viewModel = new MenuItemViewModel
                    {
                        // ... (map all properties from mi to viewModel as before) ...
                        ItemID = mi.ItemID,
                        ModuleID = mi.ModuleID,
                        ItemName = mi.ItemName,
                        ItemDescription = mi.ItemDescription,
                        Price = mi.Price,
                        SortOrder = mi.SortOrder,
                        IsActive = mi.IsActive,
                        MenuTypeID = mi.MenuTypeID,
                        CategoryID = mi.CategoryID,
                        PriceNote = mi.PriceNote,
                        ItemImage = mi.ItemImage,
                        Calories = mi.Calories,
                        Protein = mi.Protein,
                        Fat = mi.Fat,
                        Carbohydrates = mi.Carbohydrates,
                        Sodium = mi.Sodium,
                        IsNewItem = mi.IsNewItem,
                        CreatedByUserID = mi.CreatedByUserID,
                        CreatedOnDate = mi.CreatedOnDate,
                        LastModifiedByUserID = mi.LastModifiedByUserID,
                        LastModifiedOnDate = mi.LastModifiedOnDate,

                        CategoryName = category?.CategoryName ?? string.Empty,
                        CategoryDescription = category?.CategoryDescription ?? string.Empty,
                        MenuTypeName = this.MenuTypeName,
                        Attributes = itemAttributes,
                        Options = itemOptions // Assign fetched options
                    };
                    return viewModel;
                }).ToList();

            // ... (rest of grouping and binding logic for rptMenuItems) ...
            List<MenuCategory> categories = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId, true)
                .OrderBy(c => c.SortOrder)
                .ToList();

            var groupedMenuItems = menuItems.GroupBy(mi => mi.CategoryID)
                .Select(group => new
                {
                    CategoryID = group.Key,
                    CategoryName = group.First().CategoryName,
                    CategoryDescription = group.First().CategoryDescription,
                    MenuItems = group.OrderBy(mi => mi.SortOrder).ToList()
                })
                .OrderBy(g => {
                    var category = categories.FirstOrDefault(c => c.CategoryID == g.CategoryID);
                    return category != null ? category.SortOrder : int.MaxValue;
                })
                .ToList();

            rptMenuItems.DataSource = groupedMenuItems;
            rptMenuItems.DataBind();
            rptMenuItems.Visible = true;
        }


       

      

        private void BindMenuItems(int menuTypeId, string categoryName)
        {
            MenuCategory category = _menuCategoryRepository.GetMenuCategories(ModuleId, menuTypeId, true)
                .FirstOrDefault(c => c.CategoryName.Replace(" ", "-").Equals(categoryName, StringComparison.OrdinalIgnoreCase));

            if (category != null)
            {
                var rawMenuItems = _menuItemRepository.GetMenuItems(ModuleId, null, category.CategoryID, true);
                List<MenuItemViewModel> menuItems = rawMenuItems
                    .Select(mi =>
                    {
                        List<MenuItemAttribute> itemAttributes = new List<MenuItemAttribute>();
                        List<MenuOption> itemOptions = new List<MenuOption>(); // Initialize

                        if (mi.ItemID > 0)
                        {
                            itemAttributes = MenuItemAttributeController.GetMenuItemAttributesByMenuItemID(mi.ItemID, ModuleId);
                            itemOptions = MenuOptionController.GetMenuOptionsByItemID(mi.ItemID); // Fetch options
                        }

                        var viewModel = new MenuItemViewModel
                        {
                            // ... (map all properties from mi to viewModel as before) ...
                            ItemID = mi.ItemID,
                            ModuleID = mi.ModuleID,
                            ItemName = mi.ItemName,
                            ItemDescription = mi.ItemDescription,
                            Price = mi.Price,
                            SortOrder = mi.SortOrder,
                            IsActive = mi.IsActive,
                            MenuTypeID = mi.MenuTypeID,
                            CategoryID = mi.CategoryID,
                            PriceNote = mi.PriceNote,
                            ItemImage = mi.ItemImage,
                            Calories = mi.Calories,
                            Protein = mi.Protein,
                            Fat = mi.Fat,
                            Carbohydrates = mi.Carbohydrates,
                            Sodium = mi.Sodium,
                            IsNewItem = mi.IsNewItem,
                            CreatedByUserID = mi.CreatedByUserID,
                            CreatedOnDate = mi.CreatedOnDate,
                            LastModifiedByUserID = mi.LastModifiedByUserID,
                            LastModifiedOnDate = mi.LastModifiedOnDate,

                            CategoryName = category.CategoryName,
                            CategoryDescription = category.CategoryDescription,
                            MenuTypeName = this.MenuTypeName,
                            Attributes = itemAttributes,
                            Options = itemOptions // Assign fetched options
                        };
                        return viewModel;
                    }).ToList();

                CatDescription = category.CategoryDescription;
                CatName = category.CategoryName;

                var tp = (CDefault)Page;
                tp.Title = CatDescription.ToString() + " - " + CatName.ToString() + " - " + PortalSettings.PortalName;
                tp.Description = PortalSettings.PortalName + " " + CatName.ToString() + " - " + CatDescription.ToString() + " - " + MenuTypeName.ToString();

                rptMenuItemsForCategory.DataSource = menuItems;
                rptMenuItemsForCategory.DataBind();
                rptMenuItemsForCategory.Visible = true;
                rptMenuItems.Visible = false;
            }
            else
            {
                rptMenuItemsForCategory.Visible = false;
            }
        }



        private void CheckAndDisplayManageCategoriesLink()
        {
            bool isSuperUser;
            bool hasAccess = HasUserAccess(out isSuperUser);

            if (hasAccess)
            {
                managementLinks.Visible = true;
            }
            else
            {
                managementLinks.Visible = false;
            }
        }

        public bool IsEditLinkVisible()
        {
            bool isSuperUser;
            return HasUserAccess(out isSuperUser);
        }

        private bool HasUserAccess(out bool isSuperUser)
        {
            var moduleController = new ModuleController();
            var moduleInfo = moduleController.GetModule(ModuleId);
            var settings = moduleInfo.ModuleSettings;
            string allowedRoleIdsSetting = settings.ContainsKey("CategoryManageRoles") ? settings["CategoryManageRoles"].ToString() : "";

            if (string.IsNullOrEmpty(allowedRoleIdsSetting))
            {
                isSuperUser = false;
                return false;
            }

            var allowedRoleIds = new HashSet<int>(allowedRoleIdsSetting.Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).Select(int.Parse));

            UserInfo currentUser = UserController.Instance.GetCurrentUserInfo();

            isSuperUser = currentUser.IsSuperUser;
            if (isSuperUser)
            {
                return true;
            }

            bool userHasAccess = false;
            foreach (var userRole in currentUser.Roles)
            {
                var roleInfo = RoleController.Instance.GetRoleByName(PortalId, userRole);
                if (roleInfo != null && allowedRoleIds.Contains(roleInfo.RoleID))
                {
                    userHasAccess = true;
                    break;
                }
            }

            return userHasAccess;
        }


        public string GetEditLink(object itemID)
        {
            // Assuming you have a MenuItemManager module page
            // and you want to pass the ItemID in the querystring
            // Get the current URL
            //string returnURL = HttpContext.Current.Request.RawUrl;
            var returnURL = _navigationManager.NavigateURL(this.TabId, this.Request.QueryString["ctl"], UrlUtils.GetQSParamsForNavigateURL());


            // Encode the returnURL for use in the querystring
            string encodedReturnURL = HttpUtility.UrlEncode(returnURL);

            // Construct the edit URL with the encoded returnURL
            return _navigationManager.NavigateURL(this.TabId, "MenuItemManager", "mid=" + this.ModuleId, "menuItemId=" + itemID.ToString(), "returnURL=" + encodedReturnURL);
        }


        // NEW: Event handler for the "Manage Categories" LinkButton
        protected void lnkManageCategories_Click(object sender, EventArgs e)
        {
            const string CategoryManagerControlKey = "CategoryManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, CategoryManagerControlKey, "mid=" + ModuleId);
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

        //cmdMenuTypeManager_Click
        protected void cmdMenuTypeManager_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuTypeManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }


        // NEW: Event handler for the "Add New Category (Test)" LinkButton
        protected void cmdAddCategory_Click(object sender, EventArgs e)
        {
            // This is where you would typically navigate to your module's "Edit" view
            // to add a new category. The CommandName="Edit" and CommandArgument="-1"
            // are conventions often used with EditUrl method in DNN modules.
            // Example if your base class has an EditUrl method:
            // Response.Redirect(EditUrl("ItemID", "-1"));
            //
            // If you have a specific Edit control named "CategoryEdit":
            const string CategoryEditControlKey = "Edit";
            string navigateUrl = _navigationManager.NavigateURL(TabId, CategoryEditControlKey, "mid=" + ModuleId.ToString());
            Response.Redirect(navigateUrl);

            // For now, if you just want to see it work, you can temporarily put a simple redirect
            // or a message. You'll refine this when you build the "CategoryEdit" functionality.
            // Example:
            // Response.Redirect(DotNetNuke.Common.Globals.NavigateURL(TabId, "Edit", "mid=" + ModuleId, "Itemid=-1")); // 'Edit' is a common default edit control
        }

        protected void lnkManageMenuItems_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuItemManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId);
            Response.Redirect(navigateUrl);
        }

        protected void lnkAddNewMenuItem_Click(object sender, EventArgs e)
        {
            // Redirect to the MenuItemAttributeManager control
            //   Response.Redirect(EditUrl("MenuItemAttributeManager"));
            const string ControlKey = "MenuItemManager"; // This will be the control key for your new page
            string navigateUrl = _navigationManager.NavigateURL(TabId, ControlKey, "mid=" + ModuleId, "cmd=new");
            Response.Redirect(navigateUrl);
        }
    }
}