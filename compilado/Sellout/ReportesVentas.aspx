<%@ Page Title="Consultas -> Reporte Ventas" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="ReportesVentas.aspx.vb" Inherits="Districell.ReportesVentas" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>     
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function fnLoadNewWindow(strUrl) {
            window.open('/ventas.pdf');
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Reporte Ventas (Recarga de Saldo Virtual) por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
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
                              <asp:Label ID="Label2" runat="server" Text="Desde"></asp:Label>
                          </td>
                          <td style="width: 93px">
                              <asp:DropDownList ID="DropDownListMesDesde" runat="server" Width="120px">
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
                              <asp:Label ID="Label22" runat="server" Text="Hasta"></asp:Label>
                          </td>
                          <td style="width: 31px">
                              <asp:DropDownList ID="DropDownListMesHasta" runat="server" Width="120px">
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
                              <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                          </td>
                          <td style="width: 31px">
                              <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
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
                                Width="900px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" Visible="False">
                                <asp:GridView ID="GridViewDatosResumen" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosResumen" GridLines="Vertical" 
                                    PageSize="6" Width="900px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPersonal" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left"  AllowSorting="True">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Anio" HeaderText="Año" SortExpression="Anio" />
                                        <asp:BoundField DataField="MesNombre" HeaderText="Mes" SortExpression="MesNombre" />
                                        <asp:BoundField DataField="Ventas" HeaderText="Ventas" SortExpression="Ventas" />
                                        <asp:BoundField DataField="Valor" HeaderText="Total" SortExpression="Valor" />                       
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
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeRecargaVirtual" runat="server" cssclass="button" Text="Reporte Recarga de Saldo Virtual" Width="911px" Enabled="False" Height="32px" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Width="911px">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="911px" KeepSessionAlive="True" ShowPageNavigationControls="True">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
<asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosResumen" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
