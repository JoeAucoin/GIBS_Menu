using DotNetNuke.ComponentModel.DataAnnotations;
using System;
using System.Web.Caching; // Required for CacheExpiration and CacheItemPriority

namespace GIBS.Modules.GIBS_Menu.Components
{
    [TableName("GIBS_Menu_MenuTypes")] // Define the SQL table name
    [PrimaryKey("MenuTypeID", AutoIncrement = true)] // Setup the primary key
    // CORRECTED LINE: Provide a string for the cache group name as the first argument
    [Cacheable("MenuTypesCache", CacheItemPriority.Default, 20)] // Cache for 20 minutes
    //                       ^ String Cache Group Name  ^ Cache Priority  ^ Time in Minutes
    [Scope("ModuleId")] // Scope cache to ModuleId
    public class MenuType
    {
        // Primary Key
        public int MenuTypeID { get; set; }

        // Foreign Key to the DNN Module instance
        public int ModuleId { get; set; }

        // The name of the menu type (e.g., "Breakfast", "Lunch", "Catering")
        public string MenuTypeName { get; set; }

        // A detailed description for the menu type
        public string Description { get; set; }

        // URL or path to an image/icon representing this menu type
        public string ImageURL { get; set; }

        // A textual description of hours served (e.g., "7:00 AM - 11:00 AM")
        public string HoursServed { get; set; }

        // To enable/disable the menu type without deleting it
        public bool IsActive { get; set; }

        // For ordering the menu types in lists or displays
        public int SortOrder { get; set; }

        // Standard DNN Audit Fields
        public int CreatedByUserID { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public int LastModifiedByUserID { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
    }
}