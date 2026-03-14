<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="View.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.View" %>
<%@ Import Namespace="GIBS.Modules.GIBS_Menu.Components" %> <%-- Add this line --%>
<%@ Import Namespace="System.Collections.Generic" %> <%-- Ensure this is also present for List<> --%>

<%-- You will no longer need the dnn:ActionLink registration if this is the only dnn: control used here --%>
<%-- If you had this, you might be able to remove it if no other dnn: controls are used in View.ascx: --%>
<%-- <%@ Register TagPrefix="dnn" Assembly="DotNetNuke.Web" Namespace="DotNetNuke.Web.UI.WebControls" %> --%>

<style>

    .newitemtext {
        color:red;
        margin-right: 10px;
        text-transform: none;
       text-shadow: 2px 2px 0px rgba(0,0,0,0.2);

    }
    .menu-item-container hr {
    height: 1px;
    color: #ed1d61;
    background: lightslategray;
    font-size: 0;
    border: 0;
}
    .menu-types-container {
        width:100%;
        text-align:center;
    }

    .menu-category-container {
        width:100%;
        text-align:center;
    }

    .managementLinks {
        width:100%;
        text-align:center;
    }
        .managementLinks h5 {
        width:100%;
        text-align:center;
        font-size:small;
    }
    .itemName{
        font-size:1.5em;
        text-transform: uppercase;
        }
     .itemPrice{
     font-size:1.3em;
     }
     .menu-item-options {
         margin-left: 50px;
     }
     .menu-option-nutrition {
        
     }
     .menuFooter {
        
         text-align: center;
     }

     .text-muted {
         font-size:0.9em !important;
         margin-left:20px;
     }

    .mb-3 {
        margin-bottom: 25px;
    }

  .catbutton, .catbutton:link, .catbutton:visited, .catbutton:hover, .catbutton:active {
    display: inline-block; /* Allow buttons to wrap and respect margins */
    color: white;
    background: lightslategray;
    padding: 8px 12px; /* Consistent padding */
    border-radius: 5px;
    text-decoration: none;
    margin: 5px; /* Add spacing around buttons */
    vertical-align: top; /* Align buttons nicely if they have different text lengths */
}

/* Media query should be at the top level, not nested in .catbutton rule */
@media (max-width: 480px) {
    .menu-item-container [style*="display:flex"] {
        display: block !important;
    }
    .itemPrice {
        float: right;
        margin-top: -1.5em;
    }
    /* Optional: If buttons still crowd, make them stack on very small screens */
 .catbutton, .catbutton:link, .catbutton:visited, .catbutton:hover, .catbutton:active {
     /* display: block; */ /* Uncomment to stack */
     /* width: 90%; */  /* Adjust width as needed if stacking */
     /* margin-left: auto; */
     /* margin-right: auto; */
 }
}
</style>



<asp:Label ID="lblMessage" runat="server" EnableViewState="false" />


<asp:Repeater ID="rptMenuTypes" runat="server">
    <HeaderTemplate>
        <div class="menu-types-container">
    </HeaderTemplate>
    <ItemTemplate>
        <span class="menu-type-item"><nobr>
              <asp:HyperLink ID="lnkMenuType" runat="server"
    Text='<%# Eval("MenuTypeName") %>'
    NavigateUrl='<%# GetMenuTypeUrl(Eval("MenuTypeName"), Eval("MenuTypeID")) %>'
    CssClass="btn btn-lg btn-outline-primary"></asp:HyperLink></nobr>      
        </span> &nbsp; 
    </ItemTemplate>
    <FooterTemplate>
        </div>
    </FooterTemplate>
</asp:Repeater>
<br />
<asp:Repeater ID="rptCategoriesForType" runat="server" Visible="false">
    <HeaderTemplate>
        <h2 class="text-center"><%# MenuTypeDescription %></h2>
        <p class="text-center"><asp:Image ID="imgMenuType" runat="server" ImageUrl='<%# MenuTypeImageUrl %>' 
            Visible='<%# !string.IsNullOrEmpty(MenuTypeImageUrl) %>' /><%# MenuTypeHoursServed %></p>
        <div class="menu-category-container">
    </HeaderTemplate>
    <ItemTemplate>
        <nobr><asp:HyperLink ID="lnkCategory" runat="server"
     Text='<%# Eval("CategoryName") %>'
     NavigateUrl='<%# GetCategoryUrl(MenuTypeName, Eval("CategoryName")) %>'
     CssClass="catbutton"></asp:HyperLink></nobr>


    </ItemTemplate>
    <FooterTemplate>
        </div>
        
    
    </FooterTemplate>
</asp:Repeater>

<asp:Repeater ID="rptMenuItems" runat="server" Visible="false">
    <HeaderTemplate>
        <div class="menu-item-container">
    </HeaderTemplate>
    <ItemTemplate>
        <h3 class="text-center"><%# Eval("CategoryName") %></h3>
        <p class="text-center"><%# Eval("CategoryDescription") %></p>
        <%-- Access the MenuItems property of the current group --%>
        <asp:Repeater ID="rptMenuItemsInCategory" runat="server" DataSource='<%# Eval("MenuItems") %>'>
            <ItemTemplate>
                <div class="row mb-3">
                    <div class="col-md-8 offset-md-2">
                        <div style="display:flex;justify-content:space-between;align-items:baseline;">
                            <h4 class="itemName" style="margin-bottom:0;">
                                <asp:HyperLink ID="lnkEditItem" runat="server"
                                    NavigateUrl='<%# GetEditLink(Eval("ItemID")) %>'
                                    Visible='<%# IsEditLinkVisible() %>'
                                    ToolTip="Edit">
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_16X16_Standard.png" CssClass="" />
                                </asp:HyperLink>
                                 <%# FormatItemName(Eval("ItemName"), Eval("IsNewItem")) %>  
                            </h4>
                            <span class="itemPrice"><%# FormatPrice(Eval("Price")) %></span>
                        </div>
                        <p style="margin-bottom:0;"><%# Eval("ItemDescription") %></p>
                     <%# GetNutritionInfo(Eval("Calories"), Eval("Protein"), Eval("Fat"), Eval("Carbohydrates"), Eval("Sodium")) %>
                    <div><%# GetMenuItemAttributesDisplay((List<MenuItemAttribute>)Eval("Attributes")) %></div>     
   <%-- Display Menu Item Options --%>
  <%# GetMenuOptionsDisplay((List<MenuOption>)Eval("Options")) %>

                    </div>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                <div class="row">
                    <div class="col-md-8 offset-md-2">
                        <hr class="w-80 mx-auto text-primary" style="opacity: 1;width:100%">
                    </div>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </ItemTemplate>
    <FooterTemplate>
        </div>
    </FooterTemplate>
</asp:Repeater>


<asp:Repeater ID="rptMenuItemsForCategory" runat="server" Visible="false" >
    <HeaderTemplate>
        <h3 class="text-center"><%= CatName %></h3>
        <p class="text-center"><%= CatDescription %></p>
        <div class="menu-item-container">
    </HeaderTemplate>
    <ItemTemplate>
        <div class="row mb-3">
            <div class="col-md-8 offset-md-2">
                <div style="display:flex;justify-content:space-between;align-items:baseline;">
                    <h4 class="itemName" style="margin-bottom:0;">
                        <asp:HyperLink ID="lnkEditItem" runat="server"
                            NavigateUrl='<%# GetEditLink(Eval("ItemID")) %>'
                            Visible='<%# IsEditLinkVisible() %>'
                            ToolTip="Edit">
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_16X16_Standard.png" CssClass="" />
                        </asp:HyperLink>
                         <%# FormatItemName(Eval("ItemName"), Eval("IsNewItem")) %> 
                    </h4>
                    <span class="itemPrice"><%# FormatPrice(Eval("Price")) %></span>
                </div>
                <p style="margin-bottom:0;"><%# Eval("ItemDescription") %></p>
     <%# GetNutritionInfo(Eval("Calories"), Eval("Protein"), Eval("Fat"), Eval("Carbohydrates"), Eval("Sodium")) %>
<div><%# GetMenuItemAttributesDisplay((List<MenuItemAttribute>)Eval("Attributes")) %></div> 

  <%-- Display Menu Item Options --%>
  <%# GetMenuOptionsDisplay((List<MenuOption>)Eval("Options")) %>
            </div>
        </div>
    </ItemTemplate>
    <FooterTemplate>
        </div>
    </FooterTemplate>
</asp:Repeater>




<div class="row">
    <div class="col-md-8 offset-md-2">
<div class="menuFooter">
    <asp:Literal ID="LiteralMenuFooter" runat="server"></asp:Literal>
</div>
        </div>
    </div>

<div class="managementLinks" id="managementLinks" runat="server">
<br />&nbsp;
<br />&nbsp;

                <h5 class="text-center" data-bs-toggle="collapse" data-bs-target="#mgtLinks" style="cursor: pointer;">
    Manage Menu &nbsp; &#43; <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#3b3b3b" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="lucide lucide-arrow-down-from-line-icon lucide-arrow-down-from-line"><path d="M19 3H5"/><path d="M12 21V7"/><path d="m6 15 6 6 6-6"/></svg>
</h5>
<div id="mgtLinks" class="collapse">
    <br />&nbsp;
<%-- NEW: Manage Menu Items Link - now asp:LinkButton --%>
<asp:LinkButton ID="lnkManageMenuItems" runat="server"
    CssClass="btn btn-primary" Text="Manage Menu Items"
    OnClick="lnkManageMenuItems_Click" />	

<asp:LinkButton ID="lnkAddNewMenuItem" runat="server"
    CssClass="btn btn-outline-primary" Text="Add New Menu Item" OnClick="lnkAddNewMenuItem_Click"
     />	

    <%-- Existing Add New Item link - now asp:LinkButton --%>
<asp:LinkButton ID="cmdMenuTypeManager" runat="server"
    CommandName="MenuTypeManager" CommandArgument="-1"
    Text="Manage Menu Types" CssClass="btn btn-primary"
     OnClick="cmdMenuTypeManager_Click" />

    <%-- Existing Add New Item link - now asp:LinkButton --%>
    <asp:LinkButton ID="cmdAddCategory" runat="server"
        CommandName="Edit" CommandArgument="-1"
        Text="Add New Category" CssClass="btn btn-outline-primary"
         OnClick="cmdAddCategory_Click" />
    
    <%-- NEW: Manage Categories Link - now asp:LinkButton --%>
    <asp:LinkButton ID="lnkManageCategories" runat="server"
        CssClass="btn btn-primary" Text="Manage Categories"
         OnClick="lnkManageCategories_Click" />

     <asp:LinkButton ID="lnkMenuItemAttribute" runat="server"
     CssClass="btn btn-primary" Text="Manage Attributes"
      OnClick="lnkMenuItemAttribute_Click" />
    </div>
</div>