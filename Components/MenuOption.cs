using DotNetNuke.ComponentModel.DataAnnotations; // Essential for DAL2 attributes
using System; // Not strictly needed for this DTO unless you add DateTime fields later, but good practice

namespace GIBS.Modules.GIBS_Menu.Components
{
    // These attributes tell DNN's DAL2 how to map this class to your database table
    [TableName("MenuOption")]
    [PrimaryKey("OptionID", AutoIncrement = true)]
    public class MenuOption
    {
        // Matches your SQL Server MenuOption table columns
        public int OptionID { get; set; }
        public string OptionName { get; set; }
        public decimal? OptionPrice { get; set; } // Nullable as per your SQL script
        public string OptionImage { get; set; }

        // Nutritional Information (with MO prefix for clarity)
        public int? MOCalories { get; set; }
        public decimal? MOProtein { get; set; }
        public decimal? MOFat { get; set; }
        public decimal? MOCarbohydrates { get; set; }
        public decimal? MOSodium { get; set; }

        // Foreign Key to your MenuItem table
        public int ItemID { get; set; }

        public bool IsActive { get; set; }
    }
}