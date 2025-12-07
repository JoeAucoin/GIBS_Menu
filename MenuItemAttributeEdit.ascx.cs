using DotNetNuke.Entities.Modules;
using DotNetNuke.Services.Exceptions;
using GIBS.Modules.GIBS_Menu.Components;
using System;
using DotNetNuke.Framework; // For ServiceLocator pattern
using DotNetNuke.Services.Localization; // Added for Localization.GetString
using DotNetNuke.UI.Skins.Controls; // Added for ModuleMessage.ModuleMessageType

namespace GIBS.Modules.GIBS_Menu
{
    public partial class MenuItemAttributeEdit : PortalModuleBase
    {
        private readonly IMenuItemAttributeRepository _repository;
        // Using a private field for AttributeId (as previously discussed for CategoryId) is often safer
        private int _attributeId = -1;

        public MenuItemAttributeEdit()
        {
            _repository = MenuItemAttributeRepository.Instance; // Get the singleton instance
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ServicesFramework.Instance.RequestAjaxScriptSupport();

                //// Retrieve the attributeId from the URL (passed from Manager page)
                //if (Request.QueryString["attributeId"] != null)
                //{
                //    int.TryParse(Request.QueryString["attributeId"], out _attributeId);
                //}
                //else
                //{
                //    _attributeId = -1; // Indicates adding a new attribute
                //}

                //if (!IsPostBack)
                //{
                //    if (_attributeId > 0) // Editing existing attribute
                //    {
                //      //  litHeader.Text = Localization.GetString("EditAttributeTitle.Text", LocalResourceFile); // Localize header
                //        LoadAttributeData();
                //    }
                //    else // Adding new attribute
                //    {
                //    //    litHeader.Text = Localization.GetString("AddAttributeTitle.Text", LocalResourceFile); // Localize header
                //        InitializeNewAttributeForm(); // Call new init method
                //    }
                //}

                if (!IsPostBack)
                {
                    
                    // Check if a categoryId is present in the query string (for editing)
                    if (Request.QueryString["attributeId"] != null)
                    {
                        if (int.TryParse(Request.QueryString["attributeId"], out _attributeId))
                        {
                            hdnAttributeID.Value = _attributeId.ToString();
                            LoadAttributeData();
                        }
                    }
                    else // No categoryId, so it's a new category
                    {
                        // Ensure it's -1 for new items
                        hdnAttributeID.Value = _attributeId.ToString();
                        InitializeNewAttributeForm();
                        // Optionally, you might want to pre-select a default MenuType if adding a new category

                    }
                }
                else
                {
                    // On postback, retrieve _categoryId from hidden field
                    if (int.TryParse(hdnAttributeID.Value, out _attributeId)) 
                    {
                    
                    }
                }

            }
            catch (Exception exc)
            {
                Exceptions.ProcessModuleLoadException(this, exc);
            }
        }

        /// <summary>
        /// Initializes form fields for adding a new attribute and displays an initial message.
        /// </summary>
        private void InitializeNewAttributeForm()
        {
            txtAttributeName.Text = "";
            txtAttDescription.Text = "";
            txtAttributeIcon.Text = "";
            txtAttributeCode.Text = ""; // Initialize
            txtAttributeColor.Text = "#FDFF80"; // Default or last used color
            txtSortOrder.Text = "";
            chkIsActive.Checked = true;

            imgPreviewIcon.Visible = false;
            LiteralPreviewIcon.Visible = false;

            int maxSortOrder = 0;
            try
            {
                maxSortOrder = _repository.GetMaxSortOrder(ModuleId);
            }
            catch (NotImplementedException)
            {
                // Handle case where GetMaxSortOrder might not be implemented or fails
                // Or log this, for now, we'll default to 0 if it fails.
            }
            txtSortOrder.Text = (maxSortOrder + 10).ToString();

            DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("ReadyToAddAttribute.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);
        }

        private void LoadAttributeData()
        {
            MenuItemAttribute attribute = _repository.GetMenuItemAttribute(_attributeId, ModuleId);

            if (attribute != null)
            {
                txtAttributeName.Text = attribute.AttributeName;
                txtAttDescription.Text = attribute.AttDescription;
                txtAttributeIcon.Text = attribute.AttributeIcon;
                txtSortOrder.Text = attribute.SortOrder.ToString();
                chkIsActive.Checked = attribute.IsActive;
                // Add these lines
                txtAttributeCode.Text = attribute.AttributeCode;
                txtAttributeColor.Text = attribute.AttributeColor;
                hdnAttributeID.Value = attribute.AttributeID.ToString(); // Store ID in hidden field
                // Display icon preview if URL is available
                //if (!string.IsNullOrEmpty(attribute.AttributeIcon))
                //{
                //    imgPreviewIcon.ImageUrl = attribute.AttributeIcon;
                //    imgPreviewIcon.Visible = true;
                //}
                UpdateIconPreview(attribute.AttributeIcon); // Call helper to set preview

                // Message after loading existing data
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AttributeLoaded.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.BlueInfo);
            }
            else
            {
                // Message if attribute not found, then redirect
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AttributeNotFound.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
                Response.Redirect(EditUrl("MenuItemAttributeManager"));
            }
        }

        private void UpdateIconPreview(string iconValue)
        {
            imgPreviewIcon.Visible = false;
            LiteralPreviewIcon.Visible = false;

            if (!string.IsNullOrEmpty(iconValue))
            {
                if (iconValue.Trim().StartsWith("<"))
                {
                    LiteralPreviewIcon.Text = iconValue; // Directly assign SVG/HTML
                    LiteralPreviewIcon.Visible = true;
                }
                else
                {
                    // Assume it's an image URL
                    // Basic validation for common image extensions or starting with http/https/~/
                    if (iconValue.StartsWith("~") || iconValue.StartsWith("/") || iconValue.StartsWith("http", StringComparison.OrdinalIgnoreCase) ||
                        iconValue.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        iconValue.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        iconValue.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        iconValue.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) ||
                        iconValue.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) // Allow .svg as URL too
                    {
                        imgPreviewIcon.ImageUrl = ResolveUrl(iconValue); // Use ResolveUrl for server paths like ~/
                        imgPreviewIcon.Visible = true;
                    }
                    else
                    {
                        // Not a recognized image URL or SVG markup, maybe show a placeholder or nothing
                        // For now, keeping both hidden if not clearly an image URL or SVG
                    }
                }
            }
        }
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            // Assuming you'll add ValidationGroup="AttributeValidationGroup" to your validators
            Page.Validate("AttributeValidationGroup");
            if (!Page.IsValid)
            {
                return; // Exit if validation fails
            }

            try
            {
                MenuItemAttribute attribute;

                if (_attributeId > 0) // Updating existing attribute
                {
                    attribute = _repository.GetMenuItemAttribute(_attributeId, ModuleId);
                    if (attribute == null)
                    {
                        DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AttributeToUpdateNotFound.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.RedError);
                        return;
                    }
                    attribute.LastModifiedByUserID = UserId;
                }
                else // Adding new attribute
                {
                    attribute = new MenuItemAttribute();
                    attribute.ModuleId = ModuleId;
                    attribute.CreatedByUserID = UserId;
                    attribute.CreatedOnDate = DateTime.Now;
                }

                // Populate attribute object from form fields
                attribute.AttributeName = txtAttributeName.Text.Trim();
                attribute.AttDescription = txtAttDescription.Text.Trim();
                attribute.AttributeIcon = txtAttributeIcon.Text.Trim();
                attribute.SortOrder = int.Parse(txtSortOrder.Text.Trim());
                attribute.IsActive = chkIsActive.Checked;
                attribute.LastModifiedOnDate = DateTime.Now;
                // Add these lines
                attribute.AttributeCode = txtAttributeCode.Text.Trim();
                attribute.AttributeColor = txtAttributeColor.Text.Trim();

                if (_attributeId > 0)
                {
                    _repository.UpdateMenuItemAttribute(attribute);
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AttributeUpdated.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.GreenSuccess);
                }
                else
                {
                    _repository.AddMenuItemAttribute(attribute);
                    // Update _attributeId in case user wants to continue editing the newly added item
                    _attributeId = attribute.AttributeID;
                    DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("AttributeAdded.Text", LocalResourceFile), ModuleMessage.ModuleMessageType.GreenSuccess);
                }

                // If you want to redirect back to the manager page after save:
                Response.Redirect(EditUrl("MenuItemAttributeManager"));
            }
            catch (Exception ex)
            {
                Exceptions.ProcessModuleLoadException(this, ex);
                DotNetNuke.UI.Skins.Skin.AddModuleMessage(this, Localization.GetString("SaveErrorAttribute.Text", LocalResourceFile) + " " + ex.Message, ModuleMessage.ModuleMessageType.RedError);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(EditUrl("MenuItemAttributeManager"));
        }
    }
}