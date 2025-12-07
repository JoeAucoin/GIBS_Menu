<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Settings.ascx.cs" Inherits="GIBS.Modules.GIBS_Menu.Settings" %>

<%-- MAKE SURE THIS IS PRESENT --%>
<%@ Register TagName="label" TagPrefix="dnn" Src="~/controls/labelcontrol.ascx" %>

<h2 id="settings-header">GIBS_Menu Module Settings</h2>

<div class="dnnForm dnnFormEdit dnnClear">
    <%-- Corrected: Changed dnn:Label to dnn:label (lowercase 'l') --%>
    <div class="dnnFormItem">
        <dnn:label ID="plCategoryManageRoles" runat="server" Text="Roles to manage Categories" ControlName="lstCategoryManageRoles" HelpText="Select roles that can access the 'Manage Categories' page." />
        <asp:ListBox ID="lstCategoryManageRoles" runat="server"
            SelectionMode="Multiple" DataTextField="RoleName" DataValueField="RoleID"
            Rows="5" Width="300px" CssClass="dnnFormInput" />
    </div>
    <div class="dnnFormItem">
        <dnn:label ID="labelDefaultMenu" runat="server" Text="Default Menu" ControlName="ddlDefaultMenu" HelpText="Select the default menu." />
        <asp:DropDownList ID="ddlDefaultMenu" runat="server"></asp:DropDownList>
    </div>

    <div class="dnnFormItem"><dnn:Label ID="lblMenuFooter" runat="server" Text="Menu Footer" Suffix=":" />
	<asp:TextBox ID="txtMenuFooter" runat="server" CssClass="dnnFormInput" TextMode="MultiLine" MaxLength="255" />
</div>

</div>