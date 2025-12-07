// Components/MenuItem.cs
using DotNetNuke.ComponentModel.DataAnnotations;
using DotNetNuke.Services.Tokens;
using System;
using System.Web.Caching;

namespace GIBS.Modules.GIBS_Menu.Components
{
    [TableName("MenuItem")] // <<-- VERIFY THIS MATCHES YOUR DB TABLE NAME
    [PrimaryKey("ItemID", AutoIncrement = true)]
    [Cacheable] // Changed from CacheLevel.Module to CacheLevel.ModuleID
    [Scope("ModuleID")]
    public class MenuItem
    {
        public int ItemID { get; set; }
        public int ModuleID { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public decimal Price { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }

        public int MenuTypeID { get; set; }
        public int CategoryID { get; set; }

        public string PriceNote { get; set; }
        public string ItemImage { get; set; }
        public int? Calories { get; set; }
        public decimal? Protein { get; set; }
        public decimal? Fat { get; set; }
        public decimal? Carbohydrates { get; set; }
        public decimal? Sodium { get; set; }
        public bool IsNewItem { get; set; }

        public int CreatedByUserID { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public int LastModifiedByUserID { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
    }
}