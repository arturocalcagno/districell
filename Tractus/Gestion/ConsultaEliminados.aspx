<%@ Page Title="Consultas -> Movimientos Eliminados" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ConsultaEliminados.aspx.vb" Inherits="Districell.ConsultaEliminados" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanelMovimientosSellout" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandMovimientosSellout" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Movimientos de Sellout Eliminados
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
            <asp:Panel ID="PanelGrillaMovimientosSellout" runat="server" Height="273px" 
                                Width="911px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" >
                                <asp:GridView ID="GridViewDatosMovimientosSellout" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientosSellout" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idSelloutMovimientoEliminado" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimientoEliminado" HeaderText="idSelloutMovimientoEliminado" SortExpression="idSelloutMovimientoEliminado" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="FechaElimina" HeaderText="Eliminado" SortExpression="FechaElimina" DataFormatString="{0:dd/MM/yyyy HH:MM}" />
                                        <asp:BoundField DataField="UsuarioElimina" HeaderText="Elimina" SortExpression="UsuarioElimina" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" />                       
                                        <asp:BoundField DataField="Descripcion" HeaderText="Detalle" SortExpression="Descripcion" />
                                        <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="CelCaminante" HeaderText="Cel.Caminante" SortExpression="CelCaminante" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" />
                                        <asp:BoundField DataField="NroPosPSR" HeaderText="Pos PSR" SortExpression="NroPosPSR" />
                                        <asp:BoundField DataField="NIM" HeaderText="NIM" SortExpression="NIM" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel> 
            </ContentTemplate>
    </asp:UpdatePanel>   
    <br />
        <asp:UpdatePanel ID="UpdatePanelDepositos" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panel1" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Depósitos Eliminados
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
            <asp:Panel ID="PanelDepositos" runat="server" Height="273px" 
                                Width="911px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" >
                                <asp:GridView ID="GridViewDatosDepositos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosDepositos" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idDeposito" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idDeposito" HeaderText="idDeposito" SortExpression="idDeposito" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="FechaElimina" HeaderText="Eliminado" SortExpression="FechaElimina" DataFormatString="{0:dd/MM/yyyy HH:MM}" />
                                        <asp:BoundField DataField="UsuarioElimina" HeaderText="Elimina" SortExpression="UsuarioElimina" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Registro" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />                    
                                        <asp:BoundField DataField="Hruta" HeaderText="H.Ruta" SortExpression="Hruta" />
                                        <asp:BoundField DataField="FechaHruta" HeaderText="F.Hruta" SortExpression="FechaHruta" />   
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel> 
            </ContentTemplate>
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanelTickets" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panel2" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Tickets Depósitos Eliminados
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
            <asp:Panel ID="PanelTickets" runat="server" Height="273px" 
                                Width="911px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" >
                                <asp:GridView ID="GridViewDatosTickets" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosTickets" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idDeposito" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idDeposito" HeaderText="idDeposito" SortExpression="idDeposito" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="FechaElimina" HeaderText="Eliminado" SortExpression="FechaElimina" DataFormatString="{0:dd/MM/yyyy HH:MM}" />
                                        <asp:BoundField DataField="UsuarioElimina" HeaderText="Elimina" SortExpression="UsuarioElimina" />
                                        <asp:BoundField DataField="FechaDeposito" HeaderText="Registro" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />                    
                                        <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />
                                        <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" />   
                                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel> 
            </ContentTemplate>
    </asp:UpdatePanel>   
    <asp:SqlDataSource ID="SqlDataSourceDatosMovimientosSellout" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDepositos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTickets" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
