<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuItemAttributeManager.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.MenuItemAttributeManager" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.UI.WebControls" Assembly="DotNetNuke.Web.Client" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.Client.ClientResourceManagement" Assembly="DotNetNuke.Web.Client" %>

<asp:Panel runat="server" ID="pnlMenuItemAttributeManager">
 
    
    <div class="dnnFormItem">
        <asp:CheckBox ID="chkShowInactive" runat="server" Text="&nbsp;Show Inactive Attributes" 
             AutoPostBack="true" OnCheckedChanged="chkShowInactive_CheckedChanged" />
    </div>
    
 <ul class="dnnActions dnnClear">
 <li><asp:LinkButton ID="btnAddAttribute" runat="server" Text="Add New Attribute" CssClass="btn btn-primary" OnClick="btnAddAttribute_Click" /></li>

</ul>
    <div class="table-responsive">
    <asp:GridView ID="gvMenuItemAttributes" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="AttributeID"
        AllowPaging="True"
        PageSize="10"
        AllowCustomPaging="False"
        CssClass="dnnGrid"
        HeaderStyle-CssClass="dnnGridHeader"
         HorizontalAlign="Center"
        RowStyle-CssClass="dnnGridItem"
        AlternatingRowStyle-CssClass="dnnGridAltItem"
        OnPageIndexChanging="gvMenuItemAttributes_PageIndexChanging"
        OnRowCommand="gvMenuItemAttributes_RowCommand"   
        OnRowDeleting="gvMenuItemAttributes_RowDeleting">
        <Columns>

            <%-- Actions Column --%>
            <asp:TemplateField HeaderText="Actions" ShowHeader="False" HeaderStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditAttribute" CommandArgument='<%# Eval("AttributeID") %>'>
                        <asp:Image ID="ImageEdit" runat="server" ImageUrl="~/Icons/Sigma/Edit_32X32_Standard.png" />
                    </asp:LinkButton>
                    <asp:Literal ID="Literal1" runat="server" Text="&nbsp;"></asp:Literal>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                        OnClientClick="return confirm('Are you sure you want to delete this attribute?');">
                        <asp:Image ID="ImageDelete" runat="server" ImageUrl="~/Icons/Sigma/Delete_32X32_Standard.png" />
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>

            <%-- Data Fields --%>
            <asp:BoundField DataField="AttributeID" HeaderText="ID" Visible="false" ReadOnly="True" SortExpression="AttributeID" />
            <asp:BoundField DataField="AttributeName" HeaderText="Attribute Name" SortExpression="AttributeName" />
            <asp:BoundField DataField="AttDescription" HeaderText="Description" SortExpression="AttDescription" />
             <asp:BoundField DataField="AttributeCode" HeaderText="Code" ItemStyle-HorizontalAlign="Center" />
           
             <asp:TemplateField HeaderText="Color" ItemStyle-HorizontalAlign="Center">
     <ItemTemplate>
         <asp:TextBox ID="txtAttributeColor" runat="server" CssClass="dnnFormInput" ReadOnly="true" Text='<%# Eval("AttributeColor") %>' type="color" />
     </ItemTemplate>
 </asp:TemplateField>
            <asp:TemplateField HeaderText="Icon" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:Image ID="imgAttributeIcon" runat="server" 
              ImageUrl='<%# Eval("AttributeIcon") %>' 
              Width="24px" Height="24px" 
              Visible='<%# Eval("AttributeIcon") != null && !Eval("AttributeIcon").ToString().StartsWith("<") %>' />
                    <asp:Literal ID="LiteralSVCIcon" Text='<%# Eval("AttributeIcon") %>' runat="server" 
              Visible='<%# Eval("AttributeIcon") != null && Eval("AttributeIcon").ToString().StartsWith("<") %>' />
                </ItemTemplate>
            </asp:TemplateField>
      
            
            <asp:BoundField DataField="SortOrder" HeaderText="Sort Order" SortExpression="SortOrder" ItemStyle-HorizontalAlign="Center" />
            <asp:TemplateField HeaderText="Active" SortExpression="IsActive" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsActive" runat="server" Enabled="false" Checked='<%# Eval("IsActive") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ModuleId" HeaderText="Module ID" ReadOnly="True" Visible="false" SortExpression="ModuleId" />
            
            <%-- Sort Order Management Column (Optional, but recommended for consistency) --%>
            <asp:TemplateField HeaderText="Sort" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:LinkButton ID="cmdMoveUp" runat="server" CommandName="MoveUp"
                        CommandArgument='<%# Eval("AttributeID") %>' ToolTip="Move Up"><asp:Image ID="ImageUp" ImageUrl="~/Icons/Sigma/Up_32X32_Standard.png" runat="server" /> 
                    </asp:LinkButton><asp:Literal ID="LiteralSpace" runat="server" Text="&nbsp;"></asp:Literal><asp:LinkButton ID="cmdMoveDown" runat="server" CommandName="MoveDown" CommandArgument='<%# Eval("AttributeID") %>' ToolTip="Move Down">
                        <asp:Image ID="ImageDown" ImageUrl="~/Icons/Sigma/Dn_32X32_Standard.png" runat="server" />
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    </div>
    <br />
 <ul class="dnnActions dnnClear">
   <li><asp:LinkButton ID="lnkManageMenuItems" runat="server"
        CssClass="btn btn-primary" Text="Manage Menu Items"
        OnClick="lnkManageMenuItems_Click" />	</li>
   <li><asp:LinkButton ID="cmdMenuTypeManager" runat="server" Text="Manage Menu Types" CssClass="btn btn-primary"
        OnClick="cmdMenuTypeManager_Click" /></li>
   <li><asp:LinkButton ID="lnkManageCategories" runat="server"
      CssClass="btn btn-primary" Text="Manage Categories"
       OnClick="lnkManageCategories_Click" /></li>
    
    <li> <asp:LinkButton ID="btnReturn" runat="server" Text="Return" CssClass="btn btn-outline-primary" OnClick="btnReturn_Click" /></li>
        </ul>
</asp:Panel>