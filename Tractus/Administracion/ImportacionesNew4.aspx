<%@ Page Title="Administración -> Importaciones" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="ImportacionesNew4.aspx.vb" Inherits="Districell.ImportacionesNew4" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>    
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelImportacion" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="None" Width="911px" Height="389px">
                <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Label ID="labelMessage" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                </table>
                <table style="width: 100%;">
                <tr>
                    <td style="width: 173px; text-align: center;">
                        <asp:Label ID="Label47" runat="server" Text="Importación" Font-Bold="True"></asp:Label>
                    </td>
                    <td style="width: 72px; text-align: center;">
                        <asp:Label ID="Label48" runat="server" Text="Desde" Font-Bold="True"></asp:Label>
                    </td>
                    <td style="width: 72px; text-align: center;">
                        <asp:Label ID="Label49" runat="server" Text="Hasta" Font-Bold="True"></asp:Label>
                    </td>
                    <td style="width: 72px; text-align: center;">&nbsp;</td>
                    <td style="width: 302px; text-align: center">
                        <asp:Label ID="Label44" runat="server" Text="Última Importación" Font-Bold="True"></asp:Label>
                    </td>
                    <td style="text-align: center; width: 72px;">
                        <asp:Label ID="Label45" runat="server" Text="Actualizados" Font-Bold="True"></asp:Label>
                    </td>
                    <td style="text-align: center; width: 72px;">
                        <asp:Label ID="Label46" runat="server" Text="Agregados" Font-Bold="True"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 173px">
                        <asp:Label ID="Label50" runat="server" Text="ITEC - PSR Agencia"></asp:Label>
                    </td>
                    <td style="width: 72px">&nbsp;</td>
                    <td style="width: 72px">&nbsp;</td>
                    <td style="width: 72px; text-align: center;">
                        <asp:Button ID="cmdITECPSRAgencia" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                    </td>
                    <td style="width: 302px; text-align: center">
                        <asp:TextBox ID="txtUltimaImpPSRAgencia" runat="server" Enabled="False" Width="300px"></asp:TextBox>
                    </td>
                    <td style="text-align: center; width: 72px;">
                        <asp:TextBox ID="txtRegActualPSRAgencia" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                    </td>
                    <td style="text-align: center; width: 72px;">
                        <asp:TextBox ID="txtRegAgregPSRAgencia" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                    </td>
                </tr>
                    <tr>
                        <td style="width: 173px">&nbsp;</td>
                        <td style="width: 72px">&nbsp;</td>
                        <td style="width: 72px">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoPSRAgencia" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label51" runat="server" Text="ITEC - Primera Recarga"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdePrimeraRecarga" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtDesdePrimeraRecarga_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdePrimeraRecarga">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center; margin-left: 40px;">
                            <asp:TextBox ID="txtHastaPrimeraRecarga" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtHastaPrimeraRecarga_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaPrimeraRecarga">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdITECPrimeraRecarga" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td style="width: 302px; text-align: center">
                            <asp:TextBox ID="txtUltimaImpPrimeraRecarga" runat="server" Enabled="False" Width="300px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegActualPrimeraRecarga" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegAgregPrimeraRecarga" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdProyecciones" runat="server" cssclass="button" Height="30px" Text="Proyec" Width="70px" Visible="False" />
                        </td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoPrimeraCarga" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>                                      
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label53" runat="server" Text="ITEC - PSR Frecuencia"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            &nbsp;</td>
                        <td style="width: 72px; text-align: center;">
                            &nbsp;</td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdITECPSRFrecuencia" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td style="width: 302px; text-align: center">
                            <asp:TextBox ID="txtUltimaImpPSRFrecuencia" runat="server" Enabled="False" Width="300px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegActualPSRFrecuencia" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegAgregPSRFrecuencia" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoPSRFrecuencia" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label3" runat="server" Text="ITEC - Productos Vendidos"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdeProdVendidos" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdeProdVendidos">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center; margin-left: 40px;">
                            <asp:TextBox ID="txtHastaProdVendidos" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaProdVendidos">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdITECProdVendidos" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td style="width: 302px; text-align: center">
                            <asp:TextBox ID="txtUltimaImpProdVendidos" runat="server" Enabled="False" Width="300px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegActualProdVendidos" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegAgregProdVendidos" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoProdVendidos" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>                                                          
                </table>                          
           </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosImportacionITECProdVendidos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosImportacionVentasORGA" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSaldosPSRORGA" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
