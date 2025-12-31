<%@ Page Title="Consultas -> Movimientos" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="Movimientos.aspx.vb" Inherits="Districell.Movimientos" %>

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
                Height="386px" Wrap="False">
            <table style="width: 100%; height: 23px;">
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
                    <td colspan="3">
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="idPersonal" Width="470px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBuscarMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                    <td style="text-align: center">
                        <asp:Label ID="Label4" runat="server" Text="Total"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:Label ID="lblKeyword3" runat="server" Text="PSR"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPSR" runat="server" Width="170px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar"></asp:TextBox>
                    </td>
                    <td>
                        <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText="" ></asp:ListSearchExtender>
                        <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="idPSR" Width="250px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>                       
                    </td>
                    <td>
                        <asp:Label ID="lblKeyword4" runat="server" Text="Concepto"></asp:Label>
                    </td>
                    <td style="width: 170px">
                        <asp:DropDownList ID="DropDownListConceptosFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosConceptosFiltro" DataTextField="Descripcion" DataValueField="Concepto" Width="160px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBTodosMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Todos" Width="20px" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalConsultaMovimientos" runat="server" Enabled="False" Width="50px"></asp:TextBox>
                    </td>
                </tr>
            </table>  
            <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Label ID="labelMessageMovimientos" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
            </table>
                <table style="width: 100%; height: 289px;">
                    <tr>
                        <td class="auto-style19" colspan="2">
                            <asp:Panel ID="PanelGrillaMovimientos" runat="server" Height="273px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosMovimientos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientos" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idSelloutMovimiento" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" SortExpression="idSelloutMovimiento" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" /> 
                                        <asp:BoundField DataField="Concepto" HeaderText="Concepto" SortExpression="Concepto" />                        
                                        <asp:BoundField DataField="SelloutConcepto" HeaderText="Detalle" SortExpression="Detalle" />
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
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right; width: 745px">

                            <asp:Label ID="Label22" runat="server" Text="Sumatoria de Importes = $ "></asp:Label>

                        </td>
                        <td>
                            <asp:TextBox ID="txtSumatoriaImportes" runat="server" Width="100px" Enabled="False">0</asp:TextBox>
                        </td>
                    </tr>
                </table>  
            </asp:Panel>   
            <input id="hideCampo" runat="server" type="hidden" />    
            <input id="hideConsulta" runat="server" type="hidden" /> 
            <input id="hideidCaminanteFiltro" runat="server" type="hidden" />
            <input id="hideidPSRFiltro" runat="server" type="hidden" />
            <input id="hideConceptoFiltro" runat="server" type="hidden" />       
            </ContentTemplate>
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeSelloutMovimientos" runat="server" cssclass="button" Text="Informe Movimientos de Sellout" Width="900px" Enabled="False" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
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
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosMovimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
