using DotNetNuke.ComponentModel.DataAnnotations;
using System;
using System.Web.Caching; // <-- MAKE SURE THIS LINE IS PRESENT AND UNCOMMENTED

namespace GIBS.Modules.GIBS_Menu.Components
{
    [TableName("MenuItemAttribute")] // Matches your table name exactly
    [PrimaryKey("AttributeID", AutoIncrement = true)]
    [Cacheable("MenuItemAttributesCache", CacheItemPriority.Default, 20)]
    [Scope("ModuleId")]
    public class MenuItemAttribute
    {
        public int AttributeID { get; set; }
        public string AttributeName { get; set; }
        public string AttDescription { get; set; }
        public string AttributeIcon { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public int ModuleId { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
        public int LastModifiedByUserID { get; set; }
        // New fields
        public string AttributeCode { get; set; }
        public string AttributeColor { get; set; }
    }
}