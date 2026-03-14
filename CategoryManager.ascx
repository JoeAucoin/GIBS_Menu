<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CategoryManager.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.CategoryManager" %>
<%@ Register TagPrefix="dnn" TagName="Label" Src="~/Controls/LabelControl.ascx" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.UI.WebControls" Assembly="DotNetNuke.Web.Client" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.Client.ClientResourceManagement" Assembly="DotNetNuke.Web.Client" %>

<asp:Panel runat="server" ID="pnlCategoryManager">
    
    <div id="form-demo" class="dnnForm">

 
   
 <div class="dnnFormItem">
     <dnn:Label ID="lblMenuTypeFilter" runat="server" Text="Filter by Menu" ControlName="ddlMenuTypeFilter" />
     <asp:DropDownList ID="ddlMenuTypeFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMenuTypeFilter_SelectedIndexChanged" CssClass="dnnFormInput" />
     <asp:Literal ID="litSelectedMenuType" runat="server" Visible="false" />
 </div>

    <div class="dnnFormItem">
        <%-- NEW: CheckBox for showing inactive records --%>

        <asp:CheckBox ID="chkShowInactive" runat="server" Text="&nbsp; Show Inactive Categories" Checked="true"
             AutoPostBack="true" OnCheckedChanged="chkShowInactive_CheckedChanged" />
    </div>
    
    <ul class="dnnActions dnnClear">
        <li> <asp:LinkButton ID="btnAddCategory" runat="server" Text="Add New Category" CssClass="btn btn-primary" OnClick="btnAddCategory_Click" /></li>
    </ul>
        <br />
<div class="table-responsive">
    <asp:GridView ID="gvCategories" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="CategoryID"
        AllowPaging="True"
        PageSize="10"
        AllowCustomPaging="False"
        CssClass="dnnGrid"
        HeaderStyle-CssClass="dnnGridHeader"
        RowStyle-CssClass="dnnGridItem" 
        HorizontalAlign="Center"
        AlternatingRowStyle-CssClass="dnnGridAltItem" 
        PagerStyle-CssClass="pagination-ys"
        OnPageIndexChanging="gvCategories_PageIndexChanging"
        OnRowCommand="gvCategories_RowCommand"    
        OnRowDeleting="gvCategories_RowDeleting">
        <Columns>

            <asp:TemplateField HeaderText="Actions" ShowHeader="False" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="90px">
                <ItemTemplate>
                   
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditCategory" CommandArgument='<%# Eval("CategoryID") %>'>
                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_32X32_Standard.png" /> </asp:LinkButton>
                    <asp:Literal ID="Literal1" runat="server" Text="&nbsp;"></asp:Literal>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                        OnClientClick="return confirm('Are you sure you want to delete this category?');">
                        <asp:Image ID="Image4" runat="server" ImageUrl="~/Icons/Sigma/Delete_32X32_Standard.png" /></asp:LinkButton>
                </ItemTemplate>
               
            </asp:TemplateField>
            <asp:BoundField DataField="CategoryID" HeaderText="ID" Visible="false" ReadOnly="True" SortExpression="CategoryID" />
            <asp:BoundField DataField="CategoryName" HeaderText="Category Name" SortExpression="CategoryName" />
            <asp:BoundField DataField="MenuTypeName" HeaderText="Meal" SortExpression="MenuTypeName" />
            <asp:BoundField DataField="CategoryDescription" HeaderText="Description" SortExpression="CategoryDescription" />
            <asp:BoundField DataField="SortOrder" HeaderText="Sort Order" SortExpression="SortOrder" ItemStyle-HorizontalAlign="Center" />
            <asp:TemplateField HeaderText="Active" SortExpression="IsActive" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsActive" runat="server" Enabled="false" Checked='<%# Eval("IsActive") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ModuleId" HeaderText="Module ID" ReadOnly="True" Visible="false" SortExpression="ModuleId" />
            
            <asp:TemplateField HeaderText="Sort" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" ItemStyle-Width="90px">
                <ItemTemplate>
                    <asp:LinkButton ID="cmdMoveUp" runat="server" CommandName="MoveUp"
                        CommandArgument='<%# Eval("CategoryID") %>' ToolTip="Move Up" 
                        Enabled='<%# !(gvCategories.PageIndex == 0 && Container.DataItemIndex == 0) %>'>
                <asp:Image ID="Image1" ImageUrl="~/Icons/Sigma/Up_32X32_Standard.png" runat="server" /> 
                    </asp:LinkButton><asp:Literal ID="LiteralSpace" runat="server" Text="&nbsp;"></asp:Literal>
                    <asp:LinkButton ID="cmdMoveDown" runat="server" CommandName="MoveDown" CommandArgument='<%# Eval("CategoryID") %>' ToolTip="Move Down" 
                        Enabled='<%# !(gvCategories.PageIndex == (gvCategories.PageCount - 1) && Container.DataItemIndex == gvCategories.PageSize - 1) %>'><asp:Image ID="Image2" ImageUrl="~/Icons/Sigma/Dn_32X32_Standard.png" runat="server" /></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>

           

        </Columns>
    </asp:GridView>
</div>
   <ul class="dnnActions dnnClear">
    <li><asp:LinkButton ID="lnkManageMenuItems" runat="server"
     CssClass="btn btn-primary" Text="Manage Menu Items"
     OnClick="lnkManageMenuItems_Click" />	</li>
<li><asp:LinkButton ID="cmdMenuTypeManager" runat="server" Text="Manage Menu Types" CssClass="btn btn-primary"
     OnClick="cmdMenuTypeManager_Click" /></li>
 <li>
<asp:LinkButton ID="lnkMenuItemAttribute" runat="server"
CssClass="btn btn-primary" Text="Manage Attributes"
 OnClick="lnkMenuItemAttribute_Click" /></li>
       <li> <asp:LinkButton ID="btnReturn" runat="server" Text="Return" CssClass="btn btn-outline-primary" OnClick="btnReturn_Click" /></li>
       </ul>
</div>
</asp:Panel>