<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuTypeManager.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.MenuTypeManager" %>
<%-- Register the dnn:label control --%>
<%@ Register TagName="label" TagPrefix="dnn" Src="~/controls/labelcontrol.ascx" %>
<%-- Register DotNetNuke.Web.UI.WebControls for dnn:CommandButton and dnn:DnnGrid --%>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.UI.WebControls" Assembly="DotNetNuke.Web.Client" %>


    <%-- SECTION FOR ADDING/EDITING A SINGLE MENU TYPE --%>
    <asp:Panel ID="pnlEditMenuType" runat="server" CssClass="dnnFormItem" Visible="false">
       
     <div id="form-edit-menutype" class="dnnForm">
        <div class="dnnFormItem">
            <dnn:label ID="plMenuTypeName" runat="server" Text="Menu Type Name:" ControlName="txtMenuTypeName" HelpText="Enter the name for this menu type (e.g., Breakfast, Lunch)."></dnn:label>
            <asp:TextBox ID="txtMenuTypeName" runat="server" CssClass="dnnFormInput" MaxLength="255"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvMenuTypeName" runat="server" ControlToValidate="txtMenuTypeName"
                ErrorMessage="Menu Type Name is required." Display="Dynamic" CssClass="dnnFormMessage dnnFormError" ValidationGroup="MenuTypeValidation"></asp:RequiredFieldValidator>
        </div>

        <div class="dnnFormItem">
            <dnn:label ID="plDescription" runat="server" Text="Description:" ControlName="txtDescription" HelpText="Provide a brief description for this menu type."></dnn:label>
            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="dnnFormInput" MaxLength="500"></asp:TextBox>
        </div>

        <div class="dnnFormItem">
            <dnn:label ID="plImageURL" runat="server" Text="Image URL:" ControlName="txtImageURL"></dnn:label>
            <asp:TextBox ID="txtImageURL" runat="server" CssClass="dnnFormInput" MaxLength="500"></asp:TextBox>
           
            <asp:Image ID="imgPreviewIcon" runat="server" Height="32px" Width="32px" Visible="false" Style="margin-top: 5px; border: 1px solid #ccc; padding: 2px;" />
        </div>

        <div class="dnnFormItem">
            <dnn:label ID="plHoursServed" runat="server" Text="Hours Served:" ControlName="txtHoursServed" HelpText="Textual description of hours (e.g., 7:00 AM - 11:00 AM)."></dnn:label>
            <asp:TextBox ID="txtHoursServed" runat="server" CssClass="dnnFormInput" MaxLength="100"></asp:TextBox>
        </div>

        <div class="dnnFormItem">
            <dnn:label ID="plSortOrder" runat="server" Text="Sort Order:" ControlName="txtSortOrder" HelpText="Numerical order for display in lists."></dnn:label>
            <asp:TextBox ID="txtSortOrder" runat="server" CssClass="dnnFormInput" TextMode="Number" Text="0"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvSortOrder" runat="server" ControlToValidate="txtSortOrder"
                ErrorMessage="Sort Order is required." Display="Dynamic" CssClass="dnnFormMessage dnnFormError" ValidationGroup="MenuTypeValidation"></asp:RequiredFieldValidator>
            <asp:CompareValidator ID="cmpSortOrder" runat="server" ControlToValidate="txtSortOrder"
                Operator="DataTypeCheck" Type="Integer" ErrorMessage="Sort Order must be a number." Display="Dynamic" CssClass="dnnFormMessage dnnFormError" ValidationGroup="MenuTypeValidation"></asp:CompareValidator>
        </div>

        <div class="dnnFormItem">
            <dnn:label ID="plIsActive" runat="server" Text="Is Active:" ControlName="chkIsActive" HelpText="Check to make this menu type active and visible."></dnn:label>
            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
        </div>

        <%-- Hidden field to store MenuTypeID for editing existing items --%>
        <asp:HiddenField ID="hdnMenuTypeID" runat="server" Value="-1" />

         <ul class="dnnActions dnnClear">
            <li><asp:LinkButton ID="cmdSave" runat="server" Text="Save" CssClass="dnnPrimaryAction" OnClick="cmdSave_Click" ValidationGroup="MenuTypeValidation" /></li>
            <li><asp:LinkButton ID="cmdCancelEdit" runat="server" Text="Cancel" CssClass="dnnSecondaryAction" OnClick="cmdCancelEdit_Click" CausesValidation="false" /></li>
        </ul>

</div>
    </asp:Panel>

<asp:Panel ID="PanelGrid" runat="server">
    <div id="form-grid" class="dnnForm">

  <div class="dnnFormItem">
      <%-- NEW: CheckBox for showing inactive records --%>
      <asp:CheckBox ID="chkShowInactive" runat="server" Text="&nbsp; Show Inactive Categories" Checked="true"
           AutoPostBack="true" OnCheckedChanged="chkShowInactive_CheckedChanged" />
  </div>

        <ul class="dnnActions dnnClear">
   <li><asp:LinkButton ID="cmdAddNewMenuType" runat="server" Text="Add New Menu Type" CssClass="btn btn-primary" OnClick="cmdAddNewMenuType_Click" CausesValidation="false" /></li>
            </ul>

    <div class="dnnFormItem">
        <div class="table-responsive">
        <%-- Using standard asp:GridView --%>
        <asp:GridView ID="gvMenuTypes" runat="server" AutoGenerateColumns="false"
             CssClass="dnnGrid"
 HeaderStyle-CssClass="dnnGridHeader"
 RowStyle-CssClass="dnnGridItem"
 AlternatingRowStyle-CssClass="dnnGridAltItem" GridLines="None" AllowPaging="false" AllowSorting="true" HorizontalAlign="Center"
            OnRowCommand="gvMenuTypes_RowCommand"
            OnSorting="gvMenuTypes_Sorting"> 
            <Columns>


            <asp:TemplateField HeaderText="Actions" ShowHeader="False" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                <ItemTemplate>
                   
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="CustomEdit" CommandArgument='<%# Eval("MenuTypeID") %>'>
                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_32X32_Standard.png" /> </asp:LinkButton>
                    <asp:Literal ID="Literal1" runat="server" Text="&nbsp;"></asp:Literal>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("MenuTypeID") %>' 
                        OnClientClick="return confirm('Are you sure you want to delete this menu type?');">
                        <asp:Image ID="Image4" runat="server" ImageUrl="~/Icons/Sigma/Delete_32X32_Standard.png" /></asp:LinkButton>
                </ItemTemplate>
               
            </asp:TemplateField>

                <asp:BoundField DataField="MenuTypeName" HeaderText="Name" SortExpression="MenuTypeName" />
                <asp:BoundField DataField="HoursServed" HeaderText="Hours" SortExpression="HoursServed" />
                <asp:TemplateField HeaderText="Active" SortExpression="IsActive">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkIsActiveGrid" runat="server" Checked='<%# Eval("IsActive") %>' Enabled="false" />
                    </ItemTemplate>
                    <HeaderStyle Width="70px" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:BoundField DataField="SortOrder" HeaderText="Order" SortExpression="SortOrder" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" />
              
            <asp:TemplateField HeaderText="Sort" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                <ItemTemplate>
                    <asp:LinkButton ID="cmdMoveUp" runat="server" CommandName="MoveUp"
                        CommandArgument='<%# Eval("MenuTypeID") %>' ToolTip="Move Up" 
                        Enabled='<%# !(gvMenuTypes.PageIndex == 0 && Container.DataItemIndex == 0) %>'>
                <asp:Image ID="Image1" ImageUrl="~/Icons/Sigma/Up_32X32_Standard.png" runat="server" /> 
                    </asp:LinkButton><asp:Literal ID="LiteralSpace" runat="server" Text="&nbsp;"></asp:Literal>
                    <asp:LinkButton ID="cmdMoveDown" runat="server" CommandName="MoveDown" CommandArgument='<%# Eval("MenuTypeID") %>' ToolTip="Move Down" 
                        Enabled='<%# !(gvMenuTypes.PageIndex == (gvMenuTypes.PageCount - 1) && Container.DataItemIndex == gvMenuTypes.PageSize - 1) %>'><asp:Image ID="Image2" ImageUrl="~/Icons/Sigma/Dn_32X32_Standard.png" runat="server" /></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>

            </Columns>
            <HeaderStyle CssClass="dnnGridHeader" />
            <RowStyle CssClass="dnnGridItem" />
            <AlternatingRowStyle CssClass="dnnGridAltItem" />
            <PagerStyle CssClass="dnnGridPager" />
        </asp:GridView>
        </div>
        </div>
    <%-- SECTION FOR LISTING MENU TYPES --%>
    
         <ul class="dnnActions dnnClear">
           
            <li><asp:LinkButton ID="cmdBackToCategories" runat="server" Text="Manage Categories" CssClass="btn btn-primary" OnClick="cmdBackToCategories_Click" CausesValidation="false" /></li>
             
             <li><asp:LinkButton ID="lnkManageMenuItems" runat="server"
    CssClass="btn btn-primary" Text="Manage Menu Items"
    OnClick="lnkManageMenuItems_Click" />	</li>
             <li> <asp:LinkButton ID="btnReturn" runat="server" Text="Return" CssClass="btn btn-outline-primary" OnClick="btnReturn_Click" CausesValidation="false" /></li>
        </ul>


        </div>
</asp:Panel>
<div id="form-grid" class="dnnForm">
</div>