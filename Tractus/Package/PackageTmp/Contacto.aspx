<%@ Page Title="Contacto" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contacto.aspx.vb" Inherits="Coollogistics.Contact" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <section class="contact">
        <header>
            <h3>Teléfono:</h3>
        </header>
        <p>
            <span class="label">Celular (Arturo Calcagno):</span>
            <span>02615443966</span>
        </p>
    </section>

    <section class="contact">
        <header>
            <h3>Email:</h3>
        </header>
        <p>
            <span class="label">Soporte Arce Soluciones:</span>
            <span><a href="mailto:info@arcesoluciones.com.ar">info@arcesoluciones.com.ar</a></span>
        </p>
    </section>

</asp:Content>