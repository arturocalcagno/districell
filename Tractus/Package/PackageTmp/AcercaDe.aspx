<%@ Page Title="Acerca de" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AcercaDe.aspx.vb" Inherits="Coollogistics.About" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <hgroup class="title">
        <h1><%: Page.Title %>.</h1>
    </hgroup>

    <article>
        <p>
            Cool Logistics S.A. es una Empresa de Transporte y Almacenamiento ubicada en Mendoza - Argentina. La presente aplicación es de uso exclusivo de la misma y su personal por lo que está prohibido el acceso a personas no autorizadas.
        </p>

       
    </article>

    <aside>
        <ul>
            <li><a runat="server" href="~/">Principal</a></li>
            <li><a runat="server" href="~/AcercaDe.aspx">Acerca De</a></li>
            <li><a runat="server" href="~/Contacto.aspx">Contacto</a></li>
        </ul>
    </aside>
</asp:Content>