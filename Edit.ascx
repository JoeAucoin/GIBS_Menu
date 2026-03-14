<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Edit.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.Edit" %>

<%-- Register the dnn:label control --%>
<%@ Register TagName="label" TagPrefix="dnn" Src="~/controls/labelcontrol.ascx" %>


<div id="form-demo" class="dnnForm">

 

    <div class="dnnFormItem">
        <dnn:label ID="plCategoryName" runat="server" Text="Category Name" ControlName="txtCategoryName" HelpText="Enter the name of the menu category." />
        <asp:TextBox ID="txtCategoryName" runat="server" CssClass="dnnFormInput" />
    </div>

    <div class="dnnFormItem">
        <dnn:label ID="plCatDescription" runat="server" Text="Description" ControlName="txtCatDescription" HelpText="Provide a brief description for the category." />
        <asp:TextBox ID="txtCatDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="dnnFormInput" />
    </div>

    <div class="dnnFormItem">
        <dnn:label ID="plCategoryImage" runat="server" Text="Image URL" ControlName="txtCategoryImage" HelpText="Enter the URL for the category image." />
        <asp:TextBox ID="txtCategoryImage" runat="server" CssClass="dnnFormInput" />
    </div>


    <div class="dnnFormItem">
        <dnn:label ID="plMenuType" runat="server" Text="Menu Type:" ControlName="ddlMenuType" HelpText="Select the type of menu this category belongs to (e.g., Breakfast, Lunch)."></dnn:label>
        <asp:DropDownList ID="ddlMenuType" runat="server" CssClass="dnnFormInput"></asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvMenuType" runat="server" ControlToValidate="ddlMenuType" InitialValue="0"
            ErrorMessage="Menu Type is required." ForeColor="Red" Display="Dynamic" ValidationGroup="CategoryValidationGroup"></asp:RequiredFieldValidator>
        <%-- InitialValue="0" is important because the database defaults new categories to MenuTypeID = 0 --%>
    </div>

<div class="dnnFormItem">
    <dnn:label ID="plSortOrder" runat="server" Text="Sort Order:" ControlName="txtSortOrder" HelpText="Enter a numerical order for display." />
    <asp:TextBox ID="txtSortOrder" runat="server" CssClass="dnnFormInput" TextMode="Number" />
    <asp:CompareValidator ID="cvSortOrder" runat="server" ControlToValidate="txtSortOrder"
        Type="Integer" Operator="DataTypeCheck" ErrorMessage="Sort Order must be a valid number." ForeColor="Red" Display="Dynamic" ValidationGroup="CategoryValidationGroup" />
    <asp:RangeValidator ID="rvSortOrder" runat="server" ControlToValidate="txtSortOrder"
        Type="Integer" MinimumValue="0" MaximumValue="9999" ErrorMessage="Sort Order must be between 0 and 9999." ForeColor="Red" Display="Dynamic" ValidationGroup="CategoryValidationGroup" />
</div>

<div class="dnnFormItem">
    <dnn:label ID="plIsActive" runat="server" Text="Is Active:" ControlName="chkIsActive" HelpText="Check to make this category active and visible." />
    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" /> <%-- No 'Text' attribute needed here if dnn:label provides it --%>
</div>



    <%-- Hidden field to store CategoryID for editing existing items --%>
    <asp:HiddenField ID="hdnCategoryID" runat="server" Value="-1" />

    <ul class="dnnActions dnnClear">
        <li><asp:LinkButton ID="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="cmdSave_Click" ValidationGroup="CategoryValidationGroup" /></li>
        <li><asp:LinkButton ID="cmdCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-primary" OnClick="cmdCancel_Click" CausesValidation="false" /></li>
    </ul>
</div>