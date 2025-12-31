<%@ Page Title="Consultas -> Movimientos" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="MovimientosNew2.aspx.vb" Inherits="Districell.MovimientosNew2" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandMovimientos" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Movimientos de Sellout
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelMovimientos" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="170px" Wrap="False">
            <table style="width: 100%; height: 140px;">
                <tr>
                    <td>
                        <asp:Label ID="lblKeyword1" runat="server" Text="Desde"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                            </asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:Label ID="lblKeyword2" runat="server" Text="Hasta"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                            </asp:CalendarExtender>
                    </td>
                    <td style="width: 81px">
                        <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                    </td>
                    <td style="width: 29px">
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td rowspan="3" style="width: 63px">
                        <asp:Panel ID="PanelConceptos" runat="server" Height="120px" Width="192px" style="text-align: left" GroupingText="Concepto">
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chk1" runat="server" AutoPostBack="True" CausesValidation="True"  Checked="false" GroupName="Concepto" Text="1-Venta Caminante" ValidationGroup="Concepto" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chk4" runat="server" AutoPostBack="True" CausesValidation="True"  Checked="false" GroupName="Concepto" Text="4-Pago" ValidationGroup="Concepto" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chk9" runat="server" AutoPostBack="True" CausesValidation="True"  Checked="false" GroupName="Concepto" Text="9-Visita sin cobranza" ValidationGroup="Concepto" />
                                        </td>
                                    </tr>
                                     <tr>
                                        <td>
                                            <asp:RadioButton ID="rb6" runat="server" AutoPostBack="True" CausesValidation="True" Checked="false" GroupName="Concepto" Text="6-Venta PSR" ValidationGroup="Concepto" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBuscarMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                    <td style="text-align: center">
                        <asp:Label ID="Label4" runat="server" Text="Total"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CheckBox ID="chkDetallado" runat="server" Text="Detallado" AutoPostBack="True" />
                    </td>
                    <td colspan="2" style="text-align:right">
                        <asp:Label ID="lblKeyword3" runat="server" Text="PSR"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPSR" runat="server" Width="170px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar"></asp:TextBox>
                    </td>
                    <td style="width: 29px">
                        <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText="" ></asp:ListSearchExtender>
                        <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="idPSR" Width="250px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>                       
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBTodosMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Todos" Width="20px" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalConsultaMovimientos" runat="server" Enabled="False" Width="35px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td colspan="2" style="text-align:right">
                        <asp:Label ID="Label1" runat="server" Text="NIM"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtNIM" runat="server" Width="170px" AutoPostBack="True" ToolTip="NIM a Buscar" Enabled="False"></asp:TextBox>
                    </td>
                    <td style="width: 29px">
                        <asp:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText="" ></asp:ListSearchExtender>
                    </td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>  
            <table style="width: 100%;">
                <tr>
                    <td style="height: 23px">
                        <asp:Label ID="labelMessageMovimientos" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
            </table>                  
            </asp:Panel> 
            <asp:Panel ID="PanelResultados" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px">                               
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align: right; width: 745px">
                            <asp:Label ID="Label23" runat="server" Text="Conceptos 1 = $ "></asp:Label>
                        </td>
                        <td style="text-align: left; width: 687px">
                            <asp:TextBox ID="txtSumaConceptos1" runat="server" Enabled="False" Width="120px">0</asp:TextBox>
                        </td>
                        <td style="text-align: right; width: 745px">
                            <asp:Label ID="Label22" runat="server" Text="Conceptos 4 = $ "></asp:Label>
                        </td>
                        <td style="text-align: left; width: 703px">
                            <asp:TextBox ID="txtSumaConceptos4" runat="server" Enabled="False" Width="120px">0</asp:TextBox>
                        </td>
                        <td style="text-align: right; width: 745px">
                            <asp:Label ID="Label24" runat="server" Text="Conceptos 6 = $ "></asp:Label>
                        </td>
                        <td style="text-align: left; width: 674px">
                            <asp:TextBox ID="txtSumaConceptos6" runat="server" Enabled="False" Width="120px">0</asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="PanelGrillaMovimientos" runat="server" Height="273px" 
                                Width="911px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Visible="False">
                                <asp:GridView ID="GridViewDatosMovimientos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientos" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idSelloutMovimiento" HorizontalAlign="Left" Visible="false" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" SortExpression="idSelloutMovimiento" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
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
                                        <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Dep." SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Transaccion" HeaderText="Trans." SortExpression="Transaccion" />
                                        <asp:BoundField DataField="MontoDeposito" HeaderText="Depositado" SortExpression="MontoDeposito" />
                                        <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" />
                                        <asp:BoundField DataField="Confirmado" HeaderText="Conf." SortExpression="Confirmado" />
                                        <asp:BoundField DataField="FechaConfirmacion" HeaderText="Fecha Conf." SortExpression="FechaConfirmacion" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="UsuarioConfirmacion" HeaderText="Usuario Conf." SortExpression="UsuarioConfirmacion" />
                                        <asp:BoundField DataField="MontoConfirmacion" HeaderText="Monto Conf." SortExpression="MontoConfirmacion" />
                                        <asp:BoundField DataField="ObservacionesConfirmacion" HeaderText="Obs. Conf." SortExpression="ObservacionesConfirmacion" />
                                        <asp:TemplateField HeaderText="Imagen">
                                            <ItemTemplate>
                                                <input type="button"
                                                    class="btInGrid" value='Imagen'
                                                    <%# GetButtonAttributes(Eval("Ticket").ToString()) %>
                                                    onclick='javascript: window.open("/Sellout/FotoTransferencia.aspx?Indice=<%# Eval("idDepositoTicket") %>", "Imagen Transferencia","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                                <asp:GridView ID="GridViewDatosMov6" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientos6" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idSelloutMovimiento6" HorizontalAlign="Left" Visible="false" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimiento6" HeaderText="idSelloutMovimiento6" SortExpression="idSelloutMovimiento6" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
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
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel> 
            <asp:Panel ID="PanelGrillaMovimientos6" runat="server" Height="273px" 
                                Width="911px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Visible="False">
                                <asp:GridView ID="GridViewDatosMovimientos6" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientos6" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="Caminante" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="CelCaminante" HeaderText="Cel.Caminante" SortExpression="CelCaminante" />
                                        <asp:BoundField DataField="VentaPSR" HeaderText="Venta PSR" SortExpression="VentaPSR" />
                                        <asp:BoundField DataField="VentaPSRSubAgentes" HeaderText="Venta SubAgentes" SortExpression="VentaPSRSubAgentes" />
                                        <asp:BoundField DataField="VentaTotal" HeaderText="Total" SortExpression="VentaTotal" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel>            
            <input id="hideCampo" runat="server" type="hidden" />    
            <input id="hideConsulta" runat="server" type="hidden" /> 
            <input id="hideidCaminanteFiltro" runat="server" type="hidden" />
            <input id="hideidPSRFiltro" runat="server" type="hidden" />
            <input id="hideConceptoFiltro" runat="server" type="hidden" />  
            <input id="hideold" runat="server" type="hidden" />
            <input id="hideanio" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelConsolidado" runat="server" Visible="false" Width="911px" ScrollBars="auto">
                <rsweb:ReportViewer ID="ReportViewer2" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                    <LocalReport EnableExternalImages="True">
                    </LocalReport>                                       
                 </rsweb:ReportViewer>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server" Visible="false">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeSelloutMovimientos" runat="server" cssclass="button" Text="Informe Movimientos de Sellout" Width="900px" Enabled="False" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Width="911px" ScrollBars="auto">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosConceptosFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT Concepto, Descripcion FROM [Vista_SelloutConceptos] ORDER BY Concepto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
<%--    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>--%>
    <asp:SqlDataSource ID="SqlDataSourceDatosMovimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosMovimientos6" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
