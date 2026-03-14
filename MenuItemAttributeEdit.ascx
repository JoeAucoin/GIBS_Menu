<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuItemAttributeEdit.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.MenuItemAttributeEdit" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.UI.WebControls" Assembly="DotNetNuke.Web.Client" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.Client.ClientResourceManagement" Assembly="DotNetNuke.Web.Client" %>
<%@ Register TagName="label" TagPrefix="dnn" Src="~/controls/labelcontrol.ascx" %>
<style>
    .colorml {
        margin-left: 30px;
    }
</style>
<asp:Panel runat="server" ID="pnlMenuItemAttributeEdit">
<div class="dnnForm">
    <fieldset>    
    <div class="dnnFormItem"><dnn:Label ID="lblAttributeName" runat="server" Text="Attribute Name" Suffix=":" />
        <asp:TextBox ID="txtAttributeName" runat="server" CssClass="dnnFormInput" MaxLength="255" /><asp:RequiredFieldValidator ID="rfvAttributeName" runat="server" ControlToValidate="txtAttributeName"
            ErrorMessage="Attribute Name is required." Display="Dynamic" CssClass="dnnFormMessage dnnFormError"></asp:RequiredFieldValidator>
    </div>

    <div class="dnnFormItem"><dnn:Label ID="lblAttDescription" runat="server" Text="Description" Suffix=":" />
        <asp:TextBox ID="txtAttDescription" runat="server" CssClass="dnnFormInput" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
    </div>
<div class="dnnFormItem"><dnn:Label ID="lblAttributeCode" runat="server" Text="Attribute Code" Suffix=":" />
	<asp:TextBox ID="txtAttributeCode" runat="server" CssClass="colorml dnnFormInput" MaxLength="2" />
</div>
    <div class="dnnFormItem"><dnn:Label ID="lblAttributeColor" runat="server" CssClass="dnnFormInput" Text="Icon Color" Suffix=":" />
<asp:TextBox ID="txtAttributeColor" runat="server" CssClass="colorml" Text="#FDFF80"  MaxLength="7" type="color" />

</div>
    <div class="dnnFormItem"><dnn:Label ID="lblAttributeIcon" runat="server" Text="Icon" Suffix=":" />
        <asp:TextBox ID="txtAttributeIcon" runat="server" CssClass="dnnFormInput" MaxLength="1500"></asp:TextBox>
        <asp:Image ID="imgPreviewIcon" runat="server" Height="32px" Width="32px" Visible="false" Style="margin-top: 5px; border: 1px solid #ccc; padding: 2px;" />
        <asp:Literal ID="LiteralPreviewIcon" runat="server" Visible="false"></asp:Literal>
    </div>

    <div class="dnnFormItem"><dnn:Label ID="lblSortOrder" runat="server" Text="Sort Order" Suffix=":" />
        <asp:TextBox ID="txtSortOrder" runat="server" CssClass="dnnFormInput" Text="0"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvSortOrder" runat="server" ControlToValidate="txtSortOrder"
            ErrorMessage="Sort Order is required." Display="Dynamic" CssClass="dnnFormMessage dnnFormError"></asp:RequiredFieldValidator>
        <asp:CompareValidator ID="cmpSortOrder" runat="server" ControlToValidate="txtSortOrder"
            Operator="DataTypeCheck" Type="Integer" ErrorMessage="Sort Order must be a number." Display="Dynamic" CssClass="dnnFormMessage dnnFormError"></asp:CompareValidator>
    </div>

    <div class="dnnFormItem"><dnn:Label ID="lblIsActive" runat="server" Text="Is Active" Suffix=":" />
        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
    </div>
        </fieldset>
    <ul class="dnnActions dnnClear">
        <li><asp:LinkButton ID="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="cmdSave_Click" /></li>
        <li><asp:LinkButton ID="cmdCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-primary" OnClick="cmdCancel_Click" CausesValidation="false" /></li>
    </ul>
</div>

    <asp:HiddenField ID="hdnAttributeID" runat="server" Value="-1" />
   
</asp:Panel>