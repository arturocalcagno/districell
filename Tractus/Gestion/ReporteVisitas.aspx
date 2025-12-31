<%@ Page Title="Consultas -> Supervisión Visitas" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ReporteVisitas.aspx.vb" Inherits="Districell.ReporteVisitas" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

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
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Reporte Ventas (Recarga de Saldo Virtual) por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="98%" BorderStyle="Groove" BorderWidth="1px" 
                Height="415px" Wrap="False">  
                <table style="width: 100%;">    
                      <tr>
                        <td style="width: 31px">
                            <asp:Label ID="Label1" runat="server" Text="Año"></asp:Label>
                        </td>   
                          <td style="width: 102px">
                              <asp:DropDownList ID="DropDownListAnio" runat="server">
                              </asp:DropDownList>
                          </td>
                          <td style="width: 42px">
                              <asp:Label ID="Label2" runat="server" Text="Mes"></asp:Label>
                          </td>
                          <td style="width: 93px">
                              <asp:DropDownList ID="DropDownListMes" runat="server" Width="95px">
                                  <asp:ListItem Value="1">Enero</asp:ListItem>
                                  <asp:ListItem Value="2">Febrero</asp:ListItem>
                                  <asp:ListItem Value="3">Marzo</asp:ListItem>
                                  <asp:ListItem Value="4">Abril</asp:ListItem>
                                  <asp:ListItem Value="5">Mayo</asp:ListItem>
                                  <asp:ListItem Value="6">Junio</asp:ListItem>
                                  <asp:ListItem Value="7">Julio</asp:ListItem>
                                  <asp:ListItem Value="8">Agosto</asp:ListItem>
                                  <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                  <asp:ListItem Value="10">Octubre</asp:ListItem>
                                  <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                  <asp:ListItem Value="12">Diciembre</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td style="width: 31px">
                              <asp:Label ID="Label21" runat="server" Text="Caminante/PSR"></asp:Label>
                          </td>
                          <td style="width: 31px">
                              <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="200px">
                                  <asp:ListItem>Todos</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td colspan="2">
                                <asp:TextBox ID="txtPSR" runat="server" Width="100px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar" Visible ="false"></asp:TextBox>
                            </td>
                            <td style="width: 29px">
                                <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText="" ></asp:ListSearchExtender>
                                <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="idPSR" Width="350px">
                                    <asp:ListItem>Todos</asp:ListItem>
                                </asp:DropDownList>                       
                            </td>
                          <td style="width: 31px">
                              <asp:ImageButton ID="ImgBConsulta" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar Todas" Width="20px" />
                          </td>
                      </tr>
                </table>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
                <table style="width: 100%; height: 374px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaResumen" runat="server" Height="372px" 
                                Width="98%" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" Visible="False">
                                <asp:GridView ID="GridViewDatosResumen" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosResumen" GridLines="Vertical" 
                                    PageSize="6" Width="98%" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPSR" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left"  AllowSorting="True">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPSR" HeaderText="idPSR" SortExpression="idPSR" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Año" HeaderText="Año" SortExpression="Año" />
                                        <asp:BoundField DataField="Mes" HeaderText="Mes" SortExpression="Mes" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="DetallePSR" HeaderText="Detalle PSR" SortExpression="DetallePSR" />      
                                        <asp:BoundField DataField="NoVisitas" HeaderText="No Visitas" SortExpression="NoVisitas" />
                                        <asp:BoundField DataField="UltVisitaFecha" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Últ.Visita" SortExpression="UltVisitaFecha" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                              </asp:Panel>  
                        </td>
                    </tr>
                </table>  
            </asp:Panel>   
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hideidPSRGrilla" runat="server" type="hidden" />
            </ContentTemplate>            
    </asp:UpdatePanel> 
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>
    <asp:Panel ID="PanelGrillaHruta" runat="server" BorderStyle="Groove" BorderWidth="1px" Height="360px" ScrollBars="Auto" Width="98%" Wrap="False" Visible="False">
    <asp:GridView ID="GridViewHruta" runat="server" AutoGenerateColumns="False" CaptionAlign="Top" cssclass="gridView" DataKeyNames="idSelloutMovimiento" DataSourceID="SqlDataSourceDatosHruta" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="68px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="98%">
        <Columns>
            <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" InsertVisible="False" ReadOnly="True" SortExpression="idSelloutMovimiento" Visible="False" />
            <asp:BoundField DataField="Fecha" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha" SortExpression="Fecha" />
            <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" />
            <asp:BoundField DataField="HRuta" HeaderText="H.Ruta" SortExpression="HRuta" />
            <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />
            <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
            <asp:BoundField DataField="Dias" HeaderText="Días" SortExpression="Dias" />
            <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
            <asp:BoundField DataField="FueraRuta" HeaderText="Fuera Ruta" SortExpression="FueraRuta" />
            <asp:BoundField DataField="FueraCliente" HeaderText="Fuera Cliente" SortExpression="FueraCliente" />
            <asp:BoundField DataField="Distancia" HeaderText="Dist.(m)" SortExpression="Distancia" />
            <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
            <asp:BoundField DataField="Motivo" HeaderText="Motivo" SortExpression="Motivo" />
            <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
        </Columns>
        <SelectedRowStyle cssclass="gridViewSelectedRow" />
        <HeaderStyle CssClass="gridviewHeader" />
        <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White" />
        <SortedAscendingCellStyle BackColor="LightBlue" />
        <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
        <SortedDescendingCellStyle BackColor="LightGreen" />
    </asp:GridView>
    </asp:Panel>
    </ContentTemplate>
    </asp:UpdatePanel>

    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
<asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
    SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosResumen" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
