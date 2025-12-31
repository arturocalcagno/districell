<%@ Page Title="Administración -> Importaciones" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="ImportacionesNewOld.aspx.vb" Inherits="Districell.ImportacionesNewOld" %>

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
            <asp:Panel ID="PanelImportacion" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="None" Width="911px" Height="947px">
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
                        <td style="width: 72px; text-align: center;">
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
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoPrimeraCarga" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label52" runat="server" Text="ITEC - Productos Vendidos"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdeProdVendidos" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtDesdeProdVendidos_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdeProdVendidos">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtHastaProdVendidos" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtHastaProdVendidos_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaProdVendidos">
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
                            <asp:TextBox ID="txtResultadoProductosVendidos" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label53" runat="server" Text="ITEC - PSR No Visitados"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdePSRNoVisitados" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtDesdePSRNoVisitados_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdePSRNoVisitados">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtHastaPSRNoVisitados" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtHastaPSRNoVisitados_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaPSRNoVisitados">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdITECPSRNoVisitados" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td style="width: 302px; text-align: center">
                            <asp:TextBox ID="txtUltimaImpPSRNoVisitados" runat="server" Enabled="False" Width="300px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegActualPSRNoVisitados" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                        <td style="text-align: center; width: 72px;">
                            <asp:TextBox ID="txtRegAgregPSRNoVisitados" runat="server" Enabled="False" Width="70px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td style="width: 72px; text-align: center;">&nbsp;</td>
                        <td colspan="3" style="text-align: center">
                            <asp:TextBox ID="txtResultadoPSRNoVisitados" runat="server" style="resize:none;" TextMode="MultiLine" Width="450px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label54" runat="server" Text="ORGA - Ventas de PSR"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdeVentasPSRORGA" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtDesdeVentasPSRORGA_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdeVentasPSRORGA">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtHastaVentasPSRORGA" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtHastaVentasPSRORGA_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaVentasPSRORGA">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdORGAVentasPSR" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td style="text-align: center" colspan="3">
                            
                            &nbsp;</td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Panel ID="PanelGrillaPSROrga" runat="server" Width="911px" Height="260px" ScrollBars="Auto">
                                <asp:GridView ID="GridViewDatosPSROrga" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosImportacionVentasORGA" GridLines="Vertical"
                                    DataKeyNames="idImportacionORGA" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idImportacionORGA" HeaderText="idImportacionORGA" SortExpression="idImportacionORGA" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
                                        <asp:BoundField DataField="Registros" HeaderText="Registros" SortExpression="Registros" />                        
                                        <asp:BoundField DataField="Agregados" HeaderText="Agregados" SortExpression="Agregados" />
                                        <asp:BoundField DataField="Desde" HeaderText="Desde" SortExpression="Desde" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hasta" HeaderText="Hasta" SortExpression="Hasta" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Resultado" HeaderText="Resultado" SortExpression="Resultado" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 173px">
                            <asp:Label ID="Label1" runat="server" Text="ORGA - Productos Vendidos"></asp:Label>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtDesdeProdVendidosORGA" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtDesdeProdVendidosORGA_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtDesdeProdVendidosORGA">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:TextBox ID="txtHastaProdVendidosORGA" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtHastaProdVendidosORGA_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtHastaProdVendidosORGA">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 72px; text-align: center;">
                            <asp:Button ID="cmdORGAProdVendidos" runat="server" cssclass="button" Height="30px" Text="Importar" Width="70px" />
                        </td>
                        <td colspan="3" style="text-align: center"></td>
                    </tr>
            </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Panel ID="PanelGrillaOrga" runat="server" Width="911px" Height="260px" ScrollBars="Auto">
                                <asp:GridView ID="GridViewDatosImportacionORGA" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosImportacionORGA" GridLines="Vertical"
                                    DataKeyNames="idImportacionORGA" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idImportacionORGA" HeaderText="idImportacionORGA" SortExpression="idImportacionORGA" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
                                        <asp:BoundField DataField="Registros" HeaderText="Registros" SortExpression="Registros" />                        
                                        <asp:BoundField DataField="Agregados" HeaderText="Agregados" SortExpression="Agregados" />
                                        <asp:BoundField DataField="Desde" HeaderText="Desde" SortExpression="Desde" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hasta" HeaderText="Hasta" SortExpression="Hasta" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Resultado" HeaderText="Resultado" SortExpression="Resultado" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                            </asp:Panel>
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
    <asp:SqlDataSource ID="SqlDataSourceDatosImportacionORGA" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosImportacionVentasORGA" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
