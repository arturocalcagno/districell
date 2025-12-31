<%@ Page Title="Consultas -> Actividad PSR" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ConsultaPSR.aspx.vb" Inherits="Districell.ConsultaPSR" %>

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
                                        <td align="left" class="auto-style47" style="height: 24px">PSR - Actividad de Sellout
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelMovimientos" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="362px" Wrap="False">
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
                        <asp:Label ID="lblKeyword4" runat="server" Text="Hasta"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                        </asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:Label ID="lblKeyword2" runat="server" Text="Meses"></asp:Label>
                    </td>
                    <td style="width: 213px">
                        <asp:RadioButton ID="rbSinActividad" runat="server" AutoPostBack="True" Checked="True" GroupName="Actividad" Text="Sin Actividad" ValidationGroup="Actividad" />
                        &nbsp;<asp:RadioButton ID="rbConActividad" runat="server" AutoPostBack="True" GroupName="Actividad" Text="Con Actividad" ValidationGroup="Actividad" />
                    </td>
                    <td style="width: 81px">
                        <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="idPersonal" Width="200px">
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
                    <td>
                        <asp:TextBox ID="txtMeses" runat="server" Width="30px" Visible="False">6</asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:Label ID="lblKeyword3" runat="server" Text="PSR"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPSR" runat="server" Width="270px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar"></asp:TextBox>
                    </td>
                    <td>
                        <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText="" ></asp:ListSearchExtender>
                        <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="idPSR" Width="200px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>                       
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBorrarMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalConsultaMovimientos" runat="server" Enabled="False" Width="50px"></asp:TextBox>
                    </td>
                </tr>
            </table>              
                <table style="width: 100%; height: 289px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaMovimientos" runat="server" Height="273px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosMovimientos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMovimientos" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idPSR" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idPSR" HeaderText="idPSR" SortExpression="idPSR" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />
                                        <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" /> 
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Ventas" HeaderText="Ventas" SortExpression="Ventas" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel>  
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
            <asp:Panel ID="PanelInforme" runat="server" Visible="False">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeSelloutMovimientos" runat="server" cssclass="button" Text="Informe Movimientos de Sellout" Width="900px" Enabled="False" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Visible="false">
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
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandSIM" runat="server" Width="911px" CssClass="panel" Visible="False">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">SIMs - Actividad
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel> 
        <asp:Panel ID="PanelSIM" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="362px" Wrap="False" Visible="False">      
            <table style="width: 100%; height: 23px;">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Desde"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaDesdeSIM" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesdeSIM">
                        </asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Hasta"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaHastaSIM" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHastaSIM">
                        </asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="Meses"></asp:Label>
                    </td>
                    <td style="width: 213px">
                        <asp:RadioButton ID="rbSinActividadSIM" runat="server" AutoPostBack="True" Checked="True" GroupName="ActividadSIM" Text="Sin Actividad" ValidationGroup="Actividad" />
                        &nbsp;<asp:RadioButton ID="rbConActividadSIM" runat="server" AutoPostBack="True" GroupName="ActividadSIM" Text="Con Actividad" ValidationGroup="Actividad" />
                    </td>
                    <td style="width: 81px">
                        <asp:Label ID="Label5" runat="server" Text="Caminante"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListCaminantesFiltroSIM" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltroSIM" DataTextField="Caminante" DataValueField="idPersonal" Width="200px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBuscarMovimientosSIM" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                    <td style="text-align: center">
                        <asp:Label ID="Label6" runat="server" Text="Total"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:Label ID="Label7" runat="server" Text="PSR"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPSRSIM" runat="server" Width="270px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar"></asp:TextBox>
                    </td>
                    <td>
                        <asp:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="DropDownListPSRFiltroSIM" PromptText="" ></asp:ListSearchExtender>
                        <asp:DropDownList ID="DropDownListPSRFiltroSIM" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltroSIM" DataTextField="DetallePSR" DataValueField="idPSR" Width="200px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>                       
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBorrarMovimientosSIM" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalConsultaMovimientosSIM" runat="server" Enabled="False" Width="50px"></asp:TextBox>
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
        <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltroSIM" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosConceptosFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT Concepto, Descripcion FROM [Vista_SelloutConceptos] ORDER BY Concepto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltroSIM" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosMovimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
