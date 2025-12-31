<%@ Page Title="Ingresar" Language="VB" MasterPageFile="~/SiteUsers.Master" AutoEventWireup="true" CodeBehind="Login.aspx.vb" Inherits="Districell.Login" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <hgroup class="title">
        <h1><%:Page.Title %>.</h1>
        <h2>Ingrese su nombre de usuario y contraseña</h2>
    </hgroup>
    
    <asp:Login runat="server" ViewStateMode="Disabled" RenderOuterTable="false">
        <LayoutTemplate>
            <p class="validation-summary-errors">
                <asp:Literal runat="server" ID="FailureText" />
            </p>
            <fieldset>
                <legend>Ingresar</legend>
                <ol>
                    <li>
                        <asp:Label runat="server" AssociatedControlID="UserName">Usuario</asp:Label>
                        <asp:TextBox runat="server" ID="UserName" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="UserName"
                             CssClass="field-validation-error" 
                            ErrorMessage="El nombre de usuario es obligatorio." />
                    </li>
                    <li>
                        <asp:Label runat="server" AssociatedControlID="Password">Contraseña</asp:Label>
                        <asp:TextBox runat="server" ID="Password" TextMode="Password" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                             CssClass="field-validation-error" 
                            ErrorMessage="La contraseña es obligatoria." />
                    </li>
                    <li>
                        <asp:CheckBox runat="server" ID="RememberMe" />
                        <asp:Label runat="server" AssociatedControlID="RememberMe" CssClass="checkbox">Recordarme</asp:Label>
                    </li>
                </ol>
                <asp:Button runat="server" CommandName="Login" Text="Ingresar" 
                    OnClick="Unnamed6_Click" />
            </fieldset>
        </LayoutTemplate>        
    </asp:Login>
    <input id="hideOrigen" runat="server" type="hidden" />
</asp:Content>