<%@ Page Title="Principal" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="Coollogistics._Default" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content runat="server" ID="FeaturedContent" ContentPlaceHolderID="FeaturedContent">
    <section class="featured">
        <div class="content-wrapper">
            <hgroup class="title">
                <h1><%: Page.Title %></h1>
            </hgroup>
        </div>
    </section>
</asp:Content>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <h3>Para trabajar en el Sistema de Gestión Logística de Cool Logistics S.A. deberá seguir los 
        siguientes pasos:</h3>

    <ol class="round">
        <li class="one">
            <h5>Contar con un acceso autorizado</h5>
            A partir de un usuario y contraseña debidamente habilitados podrá acceder a los diferentes módulos de la Aplicación.
        </li>
        <li class="two">
            <h5>Ingresar Parámetros de Operación</h5>
            Los parámetros de operación son la base de sustento del sistema y facilitan las tareas cotidianas (por ej. tablas de orígenes y destinos de transporte, 
            depósitos, artículos, clientes, tractores, semis, choferes).
        </li>
        <li class="three">
            <h5>Operar el Sistema</h5>
            Las diferentes páginas autorizadas permitirán ingresar movimientos de pallets, controlar los 
            traslados, y la gestión de información de la Empresa.
        </li>
    </ol>

    <section class="features">
        <section class="feature">
            <img runat="server" src="~/Images/aspNetHome.png" alt="" />
        </section>
        <section class="feature">
            <img runat="server" src="~/Images/NuGetGallery.png" alt="" />
        </section>
        <section class="feature">
            <img runat="server" src="~/Images/findHosting.png" alt="" />
        </section>
    </section>
</asp:Content>