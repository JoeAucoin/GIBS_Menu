using DotNetNuke.ComponentModel.DataAnnotations;
using System;
using System.Web.Caching; // Required for CacheExpiration

namespace GIBS.Modules.GIBS_Menu.Components
{
    [TableName("MenuCategory")] // Ensure this matches your actual table name
    [PrimaryKey("CategoryID", AutoIncrement = true)]
    [Cacheable("GIBS_CategoriesCache", CacheItemPriority.Default, 20)] // Your existing Cacheable attribute
    [Scope("ModuleId")]
    public class MenuCategory
    {
        // Primary Key
        public int CategoryID { get; set; }

        // Foreign Key to the DNN Module instance
        public int ModuleId { get; set; }

        // The name of the category (e.g., "Appetizers", "Entrees")
        public string CategoryName { get; set; }

        // Description of the category
        public string CategoryDescription { get; set; }

        // URL or path to an image/icon for the category
        public string CategoryIcon { get; set; }

        // Whether the category is active/visible
        public bool IsActive { get; set; }

        // For ordering categories in lists or displays
        public int SortOrder { get; set; }

        // NEW COLUMN: Foreign Key to MenuType
        public int MenuTypeID { get; set; }

        // Standard DNN Audit Fields
        public int CreatedByUserID { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public int LastModifiedByUserID { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
    }
}