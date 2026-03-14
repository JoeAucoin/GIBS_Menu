<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuItemManager.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.MenuItemManager" %>
<%@ Register TagPrefix="dnn" TagName="Label" Src="~/Controls/LabelControl.ascx" %>
<%@ Register TagPrefix="dnn" TagName="TextEditor" Src="~/controls/TextEditor.ascx" %>
<%@ Register TagPrefix="dnn" TagName="SectionHead" Src="~/Controls/SectionHeadControl.ascx" %>

<asp:Panel ID="PanelGrid" runat="server">
    <div class="dnnForm">
        <fieldset>
            <div class="dnnFormItem">
                <dnn:Label ID="lblMenuTypeFilter" runat="server" Text="Filter by Menu" ControlName="ddlMenuTypeFilter" Suffix=":" />
                <asp:DropDownList ID="ddlMenuTypeFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMenuTypeFilter_SelectedIndexChanged" CssClass="dnnFormInput" />
                <asp:Literal ID="litSelectedMenuType" runat="server" Visible="false" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblCategoryFilter" runat="server" Text="Filter by Section" ControlName="ddlCategoryFilter" Suffix=":" />
                <asp:DropDownList ID="ddlCategoryFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryFilter_SelectedIndexChanged" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <asp:CheckBox ID="chkShowInactive" runat="server" Text="Show Inactive Items" AutoPostBack="true" OnCheckedChanged="chkShowInactive_CheckedChanged" />
            </div>

            <div class="dnnFormItem">
                <asp:LinkButton ID="cmdNewItem" runat="server" Text="Add New Menu Item" CssClass="btn btn-primary" OnClick="cmdNewItem_Click"></asp:LinkButton>
            </div>
            <br />
            <div class="table-responsive">
            <asp:GridView ID="gvMenuItems" runat="server"
                AutoGenerateColumns="False"
                AllowSorting="True"
                CssClass="dnnGrid"
                AllowPaging="True"
                PageSize="10" 
                 OnPageIndexChanging="gvMenuItems_PageIndexChanging"
                HeaderStyle-CssClass="dnnGridHeader"
                RowStyle-CssClass="dnnGridItem"
                AlternatingRowStyle-CssClass="dnnGridAltItem" 
                PagerStyle-CssClass="pagination-ys"
                HorizontalAlign="Center"
                OnRowCommand="gvMenuItems_RowCommand"
                OnSorting="gvMenuItems_Sorting">
                <Columns>

                   <asp:TemplateField HeaderText="Actions" ShowHeader="False" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="90px" HeaderStyle-Width="90px">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="CustomEdit" CommandArgument='<%# Eval("ItemID") %>'>
                                <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_32X32_Standard.png" /> </asp:LinkButton>
                            <asp:Literal ID="Literal1" runat="server" Text="&nbsp;"></asp:Literal>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("ItemID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this menu item?');">
                                <asp:Image ID="Image4" runat="server" ImageUrl="~/Icons/Sigma/Delete_32X32_Standard.png" /></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>


                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" SortExpression="ItemName" />
                    <asp:BoundField DataField="Price" HeaderText="Price" SortExpression="Price" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="PriceNote" HeaderText="Price Note" HtmlEncode="false"  />
                                     
                    <asp:BoundField DataField="MenuTypeName" HeaderText="Menu" SortExpression="MenuTypeName" />
                   
                    <asp:BoundField DataField="CategoryName" HeaderText="Section" SortExpression="CategoryName" />
                   
                    <asp:BoundField DataField="MenuTypeID" HeaderText="Type ID" SortExpression="MenuTypeID" ItemStyle-Width="60px" Visible="false" />

                    <asp:TemplateField HeaderText="Active" ItemStyle-CssClass="text-center" SortExpression="IsActive">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkActive" runat="server" Enabled="false" Checked='<%# Eval("IsActive") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="New" ItemStyle-CssClass="text-center" SortExpression="IsNewItem">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkNewItem" runat="server" Enabled="false" Checked='<%# Eval("IsNewItem") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="SortOrder" HeaderText="Order" SortExpression="SortOrder" ItemStyle-HorizontalAlign="Center" />


                   <asp:TemplateField HeaderText="Sort" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" ItemStyle-Width="90px" HeaderStyle-Width="90px">
    <ItemTemplate>
        <asp:LinkButton ID="cmdMoveUp" runat="server" CommandName="MoveUp" CommandArgument='<%# Eval("ItemID") %>' ToolTip="Move Up"
            Enabled='<%# !(gvMenuItems.PageIndex == 0 && Container.DataItemIndex == 0) %>'>
            <asp:Image ID="Image1" ImageUrl="~/Icons/Sigma/Up_32X32_Standard.png" runat="server" />
        </asp:LinkButton><asp:Literal ID="LiteralSpace" runat="server" Text="&nbsp;"></asp:Literal>
        <asp:LinkButton ID="cmdMoveDown" runat="server" CommandName="MoveDown" CommandArgument='<%# Eval("ItemID") %>' ToolTip="Move Down"
             Enabled='<%# !(gvMenuItems.PageIndex == (gvMenuItems.PageCount - 1) && Container.DataItemIndex == (gvMenuItems.PageSize - 1) || Container.DataItemIndex == ((ICollection)gvMenuItems.DataSource).Count - 1) %>'>
            <asp:Image ID="Image2" ImageUrl="~/Icons/Sigma/Dn_32X32_Standard.png" runat="server" />
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

                </Columns>
            </asp:GridView>
            </div>
        </fieldset>

         <ul class="dnnActions dnnClear">
            <li><asp:LinkButton ID="cmdMenuTypeManager" runat="server" Text="Manage Menu Types" CssClass="btn btn-primary"
             OnClick="cmdMenuTypeManager_Click" /></li>
             <li><asp:LinkButton ID="lnkManageCategories" runat="server"
             CssClass="btn btn-primary" Text="Manage Categories"
              OnClick="lnkManageCategories_Click" /></li>
             
             <li><asp:LinkButton ID="lnkMenuItemAttribute" runat="server"
     CssClass="btn btn-primary" Text="Manage Attributes"
      OnClick="lnkMenuItemAttribute_Click" /></li>
             <li> <asp:LinkButton ID="btnReturn" runat="server" Text="Return" CssClass="btn btn-outline-primary" OnClick="btnReturn_Click" CausesValidation="false" /></li>
        </ul>

    </div>
</asp:Panel>

<asp:Panel ID="pnlEditMenuItem" runat="server" Visible="false">
    <div class="dnnForm">
        <fieldset>
            <legend>Edit/Add Menu Item</legend>
            <asp:HiddenField ID="hidItemID" Value="-1" runat="server" />

            <div class="dnnFormItem">
                <dnn:Label ID="lblMenuType" runat="server" Text="Menu Type" ControlName="ddlMenuType" Suffix=":" />
                <asp:DropDownList ID="ddlMenuType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMenuType_SelectedIndexChanged" CssClass="dnnFormInput" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlMenuType" InitialValue="-1" Text="Menu Type is required" CssClass="dnnFormMessage dnnFormError" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Save"></asp:RequiredFieldValidator>

            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblCategory" runat="server" Text="Category (Menu Section)" ControlName="ddlCategory" Suffix=":" />
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="dnnFormInput" />
                  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlCategory" InitialValue="-1" Text="Category is required" CssClass="dnnFormMessage dnnFormError" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblItemName" runat="server" Text="Item Name" ControlName="txtItemName" Suffix=":" />
                <asp:TextBox ID="txtItemName" runat="server" CssClass="dnnFormInput" MaxLength="250" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtItemName" Text="Item Name is required" CssClass="dnnFormMessage dnnFormError" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblItemDescription" runat="server" Text="Item Description" ControlName="txtItemDescription" Suffix=":" />
                <asp:TextBox ID="txtItemDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblPrice" runat="server" Text="Price" ControlName="txtPrice" Suffix=":" />
                <asp:TextBox ID="txtPrice" runat="server" CssClass="dnnFormInput" />
                   
    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtPrice" ValidationExpression="^\d+(\.\d{1,2})?$" Text="Price must be a valid number" CssClass="dnnFormMessage dnnFormError" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Save"></asp:RegularExpressionValidator>

            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblPriceNote" runat="server" Text="Price Note" ControlName="txtPriceNote" Suffix=":" />
                <asp:TextBox ID="txtPriceNote" runat="server" CssClass="dnnFormInput" MaxLength="100" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblItemImage" runat="server" Text="Item Image URL" ControlName="txtItemImage" Suffix=":"  />
                <asp:TextBox ID="txtItemImage" runat="server" CssClass="dnnFormInput" MaxLength="255" />
            </div>


   <div class="dnnFormItem">
                <dnn:Label ID="lblIsNewItem" runat="server" Text="New Item" ControlName="chkIsNewItem" Suffix=":" />
                <asp:CheckBox ID="chkIsNewItem" runat="server" Text="Is New Item"  />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblIsActive" runat="server" Text="Is Active" ControlName="chkIsActive" Suffix=":" />
                <asp:CheckBox ID="chkIsActive" runat="server" Text="Is Active" Checked="true"  />
            </div>

            <div class="dnnFormItem">
<dnn:label id="lblSortOrder" runat="server" controlname="txtSortOrder" text="Sort Order" Suffix=":" />
<asp:TextBox ID="txtSortOrder" runat="server" CssClass="dnnFormInput" MaxLength="10" />
</div>

<div class="dnnForm dnnSection">
            <h5 class="text-center" data-bs-toggle="collapse" data-bs-target="#nutritionalInfo" style="cursor: pointer;">
    Nutritional Information &nbsp; &#43; 
</h5>
<div id="nutritionalInfo" class="collapse">
            <div class="dnnFormItem">
                <dnn:Label ID="lblCalories" runat="server" Text="Calories" ControlName="txtCalories" Suffix=":" />
                <asp:TextBox ID="txtCalories" runat="server" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblProtein" runat="server" Text="Protein (g)" ControlName="txtProtein" Suffix=":" />
                <asp:TextBox ID="txtProtein" runat="server" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblFat" runat="server" Text="Fat (g)" ControlName="txtFat" Suffix=":" />
                <asp:TextBox ID="txtFat" runat="server" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblCarbohydrates" runat="server" Text="Carbohydrates (g)" ControlName="txtCarbohydrates" Suffix=":" />
                <asp:TextBox ID="txtCarbohydrates" runat="server" CssClass="dnnFormInput" />
            </div>

            <div class="dnnFormItem">
                <dnn:Label ID="lblSodium" runat="server" Text="Sodium (mg)" ControlName="txtSodium" Suffix=":" />
                <asp:TextBox ID="txtSodium" runat="server" CssClass="dnnFormInput" />
            </div>
    </div>
</div>
  
             <%-- NEW SECTION FOR MENU ITEM ATTRIBUTES --%>
            <div class="dnnForm dnnSection">
                <h5 class="text-center" data-bs-toggle="collapse" data-bs-target="#menuAttributes" style="cursor: pointer;">Dietary Restrictions &nbsp; &#43; </h5>
               <div id="menuAttributes" class="collapse">
                <div class="dnnFormItem">
                    <dnn:Label ID="lblMenuItemAttributes" runat="server" Text="Select Attributes" ControlName="cblMenuItemAttributes" Suffix=":" />
                    <span class="dnnFormInput"><asp:CheckBoxList ID="cblMenuItemAttributes" runat="server" CssClass="table table-striped table-bordered table-list" RepeatLayout="table" RepeatColumns="1" /></span>
                </div>
              </div>
            </div>        
            

  <%-- NEW SECTION FOR MENU ITEM OPTIONS --%>
  <div class="dnnForm dnnSection" id="menuuOptionSection" runat="server" Visible="false">
      <h5 class="text-center" data-bs-toggle="collapse" data-bs-target="#menuOptions" style="cursor: pointer;">Menu Item Options &nbsp; &#43; </h5>
      <div id="menuOptions" class="collapse <%# menuuOptionSection.Visible ? "show" : "" %>">
      <p class="text-center">Add options for this menu item (e.g., "Add Grilled Chicken").</p>

      <!-- Add controls for managing options here (e.g., GridView, TextBox, Buttons) -->
      <!-- Example: -->
      <asp:GridView ID="gvMenuOptions" runat="server"  AutoGenerateColumns="False" HorizontalAlign="Center"
 AllowSorting="False"
 CssClass="dnnGrid"
 HeaderStyle-CssClass="dnnGridHeader"
 RowStyle-CssClass="dnnGridItem"
 AlternatingRowStyle-CssClass="dnnGridAltItem" OnRowCommand="gvMenuOptions_RowCommand">
          <Columns>
<asp:TemplateField HeaderText="Actions" ShowHeader="False" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
     <ItemTemplate>
         <asp:LinkButton ID="btnEdit" runat="server" CommandName="CustomEdit" CommandArgument='<%# Eval("OptionID") %>'>
             <asp:Image ID="Image3" runat="server" ImageUrl="~/Icons/Sigma/Edit_32X32_Standard.png" /> </asp:LinkButton>
         <asp:Literal ID="Literal1" runat="server" Text="&nbsp;"></asp:Literal>
         <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("OptionID") %>'
             OnClientClick="return confirm('Are you sure you want to delete this menu item?');">
             <asp:Image ID="Image4" runat="server" ImageUrl="~/Icons/Sigma/Delete_32X32_Standard.png" /></asp:LinkButton>
     </ItemTemplate>
 </asp:TemplateField>

              <asp:BoundField DataField="OptionName" HeaderText="Option Name" />
              <asp:BoundField DataField="OptionPrice" HeaderText="Price" DataFormatString="{0:C}" />
               <asp:BoundField DataField="OptionImage" HeaderText="Image URL" />
  <asp:BoundField DataField="MOCalories" HeaderText="Calories" />
  <asp:BoundField DataField="MOProtein" HeaderText="Protein (g)" />
  <asp:BoundField DataField="MOFat" HeaderText="Fat (g)" />
  <asp:BoundField DataField="MOCarbohydrates" HeaderText="Carbs (g)" />
  <asp:BoundField DataField="MOSodium" HeaderText="Sodium (mg)" />
   <asp:TemplateField HeaderText="Active" SortExpression="IsActive">
     <ItemTemplate>
         <asp:CheckBox ID="chkActive" runat="server" Enabled="false" Checked='<%# Eval("IsActive") %>' />
     </ItemTemplate>
 </asp:TemplateField>
             
          </Columns>
      </asp:GridView>
          <asp:HiddenField ID="hidOptionID" Value="-1" runat="server" />
      <div class="dnnFormItem">
          <dnn:Label ID="lblNewOptionName" runat="server" Text="Option Name" ControlName="txtNewOptionName" Suffix=":" />
          <asp:TextBox ID="txtOptionName" runat="server" CssClass="dnnFormInput" placeholder="Option Name" />
          </div>
       <div class="dnnFormItem">
<dnn:Label ID="lblNewOptionPrice" runat="server" Text="Option Price" ControlName="txtNewOptionPrice" Suffix=":" />
      <asp:TextBox ID="txtOptionPrice" runat="server" CssClass="dnnFormInput" placeholder="Price" />
           </div>

            <div class="dnnFormItem">
    <dnn:Label ID="lblOptionImage" runat="server" Text="Option Image URL" ControlName="txtOptionImage" Suffix=":" />
    <asp:TextBox ID="txtOptionImage" runat="server" CssClass="dnnFormInput" MaxLength="255" />
</div>

   <div class="dnnFormItem">
    <dnn:Label ID="lblOptionCalories" runat="server" Text="Calories" ControlName="txtOptionCalories" Suffix=":" />
    <asp:TextBox ID="txtOptionCalories" runat="server" CssClass="dnnFormInput" />
</div>

       <div class="dnnFormItem">
     <dnn:Label ID="lblOptionProtein" runat="server" Text="Protein (g)" ControlName="txtOptionProtein" Suffix=":" />
     <asp:TextBox ID="txtOptionProtein" runat="server" CssClass="dnnFormInput" />
 </div>

 <div class="dnnFormItem">
     <dnn:Label ID="lblOptionFat" runat="server" Text="Fat (g)" ControlName="txtOptionFat" Suffix=":" />
     <asp:TextBox ID="txtOptionFat" runat="server" CssClass="dnnFormInput" />
 </div>

 <div class="dnnFormItem">
     <dnn:Label ID="lblOptionCarbs" runat="server" Text="Carbohydrates (g)" ControlName="txtOptionCarbs" Suffix=":" />
     <asp:TextBox ID="txtOptionCarbs" runat="server" CssClass="dnnFormInput" />
 </div>

 <div class="dnnFormItem">
     <dnn:Label ID="lblOptionSodium" runat="server" Text="Sodium (mg)" ControlName="txtOptionSodium" Suffix=":" />
     <asp:TextBox ID="txtOptionSodium" runat="server" CssClass="dnnFormInput" />
 </div>

 <div class="dnnFormItem">
     <dnn:Label ID="lblOptionIsActive" runat="server" Text="Is Active" ControlName="chkOptionIsActive" Suffix=":" />
     <asp:CheckBox ID="chkOptionIsActive" runat="server" Checked="true" />
     
 </div>
          <div style="width:100%;" class="text-center">
<asp:Button ID="btnAddOption" runat="server" Text="Add Option" OnClick="btnAddOption_Click" CssClass="btn btn-info" />
          </div>


  </div>
</div>


           <ul class="dnnActions dnnClear">
                <li><asp:LinkButton ID="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" ValidationGroup="Save" OnClick="cmdSave_Click"></asp:LinkButton></li>
                <li><asp:LinkButton ID="cmdSaveAndAddOptions" runat="server" Text="Save and Add Options" ValidationGroup="Save" CssClass="btn btn-primary" OnClick="cmdSaveAndAddOptions_Click"></asp:LinkButton></li> 
               <li><asp:LinkButton ID="cmdCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-primary" OnClick="cmdCancel_Click" CausesValidation="false"></asp:LinkButton></li>
            </ul>
        </fieldset>
    </div>
</asp:Panel>