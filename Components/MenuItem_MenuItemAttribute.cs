using DotNetNuke.ComponentModel.DataAnnotations; // Essential for DAL2 attributes
using DotNetNuke.Services.Tokens;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIBS.Modules.GIBS_Menu.Components
{
    // These attributes tell DNN's DAL2 how to map this class to your database table
    [TableName("MenuItem_MenuItemAttribute")]
    [PrimaryKey("MenuItemID", "AttributeID", AutoIncrement = false)] // AutoIncrement = false
   
    public class MenuItem_MenuItemAttribute
    {
        [Column]
        public int MenuItemID { get; set; }
        [Column]
        public int AttributeID { get; set; }
    }
}