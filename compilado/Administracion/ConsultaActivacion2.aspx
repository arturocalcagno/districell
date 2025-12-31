<%@ Page Title="Consultas -> Activaciones" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="ConsultaActivacion2.aspx.vb" Inherits="Districell.ConsultaActivacion2" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelConsultaActivaciones" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="900px" Height="366px">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Pedidos"></asp:Label>
                        </td>
                        <td class="auto-style23">
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" PromptText="" TargetControlID="DropDownListPedidos">
                            </asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListPedidos" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPedidos" DataTextField="Pedido" DataValueField="idPedido" Width="150px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="ó Remitos Ingreso"></asp:Label>
                        </td>
                        <td>
                        <asp:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="DropDownListRemitosIngreso" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListRemitosIngreso" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosRemitosIngreso" DataTextField="Remito" DataValueField="idRemitoIngreso" Width="150px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="ó Productos"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListProducto" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosProducto" DataTextField="CodigoProducto" DataValueField="idProducto" Width="150px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>    
                <table style="width: 100%;">
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="DropDownListProducto" PromptText=""></asp:ListSearchExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label12" runat="server" Text="Cajas"></asp:Label>
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="DropDownListCaja" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListCaja" runat="server" DataSourceID="SqlDataSourceDatosCaja" DataTextField="Caja" DataValueField="idCaja" Width="150px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Todas</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="NSE"></asp:Label>
                        </td>
                        <td>                           
                            <asp:RadioButton ID="rbNSETodos" runat="server" AutoPostBack="True" Checked="True" GroupName="NSE" Text="Todos" ValidationGroup="NSE" />
                            <asp:RadioButton ID="rbNSESinActivar" runat="server" AutoPostBack="True" GroupName="NSE" Text="Sin Activar" ValidationGroup="NSE" />
                            <asp:RadioButton ID="rbNSEActivados" runat="server" AutoPostBack="True" GroupName="NSE" Text="Activados" ValidationGroup="NSE" />
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender10" runat="server" TargetControlID="DropDownListNSE" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListNSE" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosNSE" DataTextField="NSE" DataValueField="idNSE" Width="150px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table> 
                <asp:Panel ID="PanelNIM" runat="server">        
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="NIM"></asp:Label>
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender6" runat="server" TargetControlID="DropDownListNIM" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListNIM" runat="server" DataSourceID="SqlDataSourceDatosNIM" DataTextField="NIM" DataValueField="idNIM" Width="130px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label5" runat="server" Text="Área/Bloque"></asp:Label>
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender7" runat="server" TargetControlID="DropDownListBloque" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListBloque" runat="server" DataSourceID="SqlDataSourceDatosBloque" DataTextField="DetalleBloque" DataValueField="idBloque" Width="130px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                        
                            <asp:Label ID="Label14" runat="server" Text="Rtos.Caminantes"></asp:Label>
                        
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender8" runat="server" TargetControlID="DropDownListRemitosCaminantes" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListRemitosCaminantes" runat="server" DataSourceID="SqlDataSourceDatosRemitosCaminantes" DataTextField="RemitoCaminante" DataValueField="idRemitoCaminante" Width="130px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>                       
                            <asp:Label ID="Label15" runat="server" Text="Caminantes"></asp:Label>                       
                        </td>
                        <td>
                            <asp:ListSearchExtender ID="ListSearchExtender9" runat="server" TargetControlID="DropDownListCaminantes" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="150px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Fechas"></asp:Label>
                            </td>
                            <td>
                                <asp:RadioButton ID="rbFechasTodas" runat="server" AutoPostBack="True" Checked="True" GroupName="Fechas" Text="Todas" ValidationGroup="Fechas" />
                                <asp:RadioButton ID="rbFechasRango" runat="server" AutoPostBack="True" GroupName="Fechas" Text="Rango" ValidationGroup="Fechas" />
                            </td>
                            <td>
                                <asp:Panel ID="PanelFechas" runat="server" Enabled="False">
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label9" runat="server" Text="Desde"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                            </asp:CalendarExtender>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" Text="Hasta"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                            </asp:CalendarExtender>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>  
                <table style="width: 100%;">
                    <tr>
                        <td colspan="2" style="text-align: center">
                            <asp:Label ID="labelMessageConsulta" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style8">
                            <asp:Button ID="cmdBuscarVencimientos" runat="server" CSSCLASS="button" Text="Buscar Datos" Width="445px" />
                        </td>
                        <td class="auto-style6">
                            <asp:Button ID="cmdLimpiarSeleccion" runat="server" cssclass="button" Text="Limpiar Selección" Width="445px" />
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style22">
                            <asp:Panel ID="PanelGrillaVencimientos" runat="server" Height="250px" ScrollBars="Auto">
                <asp:GridView ID="GridViewDatosVencimientos" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idVencimiento" DataSourceID="SqlDataSourceDatosVencimientos" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="123px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="792px">
                    <Columns>
                        <asp:ImageField DataImageUrlField="Semaforo" ShowHeader="False"></asp:ImageField>
                        <asp:BoundField DataField="FechaVencimiento" HeaderText="Fecha Vto." SortExpression="FechaVencimiento" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Categoria" HeaderText="Categoría" SortExpression="Categoria" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" SortExpression="Descripcion" />
                        <asp:BoundField DataField="Detalle" HeaderText="Detalle" SortExpression="Detalle" />
                        <asp:BoundField DataField="UnicaVez" HeaderText="Única vez" SortExpression="UnicaVez" />
                        <asp:BoundField DataField="Vigencia" HeaderText="Vigencia (días)" SortExpression="Vigencia" />
                        <asp:BoundField DataField="Obligatorio" HeaderText="Obligatorio" SortExpression="Obligatorio" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <input id="hideidPedido" type="hidden" runat="server" />
            <input id="hideidRemitoIngreso" type="hidden" runat="server" />
            <input id="hideidProducto" runat="server" type="hidden" />
            <input id="hideidCaja" runat="server" type="hidden" />
            <input id="hideidNSE" runat="server" type="hidden" />
            <input id="hideidNIM" runat="server" type="hidden" />
            <input id="hideidBloque" runat="server" type="hidden" />
            <input id="hideidRemitoCaminante" runat="server" type="hidden" />
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hidedatos" type="hidden" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
               <asp:Panel ID="PanelInformeVencimientos" runat="server" Width="900px">
                    <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeVencimientos" runat="server" cssclass="button" Text="Informe Vencimientos" Width="900px" Enabled="False" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel> 
            <asp:Panel ID="PanelReport" runat="server">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server"
                    Font-Names="Verdana" Font-Size="8pt"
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
    <asp:SqlDataSource ID="SqlDataSourceDatosPedidos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPedido, Pedido FROM [Pedidos] ORDER BY Pedido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemitosIngreso" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idRemitoIngreso, Remito FROM [RemitosIngreso] ORDER BY Remito"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosProducto" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idProducto, CodigoProducto FROM [Productos] ORDER BY CodigoProducto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaja" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idCaja, Caja FROM [Cajas] ORDER BY Caja"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNSE" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idNSE, NSE FROM [NSE] ORDER BY NSE"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNIM" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idNIM, NIM FROM [NIM] ORDER BY NIM"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBloque" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idBloque, DetalleBloque FROM [Vista_Bloques] ORDER BY DetalleBloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemitosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idRemitoCaminante, RemitoCaminante FROM [RemitosCaminantes] ORDER BY RemitoCaminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] ORDER BY Caminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosVencimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
