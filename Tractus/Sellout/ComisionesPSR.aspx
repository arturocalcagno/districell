<%@ Page Title="Consultas -> Comisiones PSR" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="ComisionesPSR.aspx.vb" Inherits="Districell.ComisionesPSR" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>     
    <script type="text/javascript">
        function fnLoadNewWindow(strUrl) {
            window.open('/Sellout/comisiones.pdf');
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="100%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Reporte Ventas (Recarga de Saldo Virtual) por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="100%" BorderStyle="Groove" BorderWidth="1px" 
                Height="415px" Wrap="False">  
                <table style="width: 100%;">    
                      <tr>
                        <td>                           
                            <asp:Label ID="Label2" runat="server" Text="Desde"></asp:Label>                       
                        </td>   
                          <td>
                              <asp:DropDownList ID="DropDownListAnio" runat="server" Width="60px">
                              </asp:DropDownList>
                          </td>                         
                          <td>
                              <asp:DropDownList ID="DropDownListMesDesde" runat="server" Width="90px">
                                  <asp:ListItem Value="01">Enero</asp:ListItem>
                                  <asp:ListItem Value="02">Febrero</asp:ListItem>
                                  <asp:ListItem Value="03">Marzo</asp:ListItem>
                                  <asp:ListItem Value="04">Abril</asp:ListItem>
                                  <asp:ListItem Value="05">Mayo</asp:ListItem>
                                  <asp:ListItem Value="06">Junio</asp:ListItem>
                                  <asp:ListItem Value="07">Julio</asp:ListItem>
                                  <asp:ListItem Value="08">Agosto</asp:ListItem>
                                  <asp:ListItem Value="09">Septiembre</asp:ListItem>
                                  <asp:ListItem Value="10">Octubre</asp:ListItem>
                                  <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                  <asp:ListItem Value="12">Diciembre</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td>
                              <asp:Label ID="Label22" runat="server" Text="Hasta"></asp:Label>
                          </td>
                           <td>
                                <asp:DropDownList ID="DropDownListAnioHasta" runat="server" Width="60px">
                                </asp:DropDownList>
                            </td> 
                          <td>
                              <asp:DropDownList ID="DropDownListMesHasta" runat="server" Width="90px">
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
                          <td>
                              <asp:Label ID="Label23" runat="server" Text="Día"></asp:Label>
                          </td>
                          <td>
                              <asp:DropDownList ID="DropDownListDia" runat="server" Width="70px" OnSelectedIndexChanged="DropDownListDia_SelectedIndexChanged">
                                  <asp:ListItem Value="Todos">Todos</asp:ListItem>
                                  <asp:ListItem Value="LUN">LUN</asp:ListItem>
                                  <asp:ListItem Value="MAR">MAR</asp:ListItem>
                                  <asp:ListItem Value="MIE">MIE</asp:ListItem>
                                  <asp:ListItem Value="JUE">JUE</asp:ListItem>
                                  <asp:ListItem Value="VIE">VIE</asp:ListItem>
                                  <asp:ListItem Value="SAB">SAB</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td>
                              <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                          </td>
                          <td>
                              <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="160px">
                                  <asp:ListItem>Todos</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td style="width: 42px">
                                <asp:Label ID="Label1" runat="server" Text="Actividad"></asp:Label>
                          </td>
                          <td>
                                <asp:DropDownList ID="DropDownListActividad" runat="server" Width="120px" >
                                    <asp:ListItem Value="Todas">Todas</asp:ListItem>
                                    <asp:ListItem Value="SELLOUT">SELLOUT</asp:ListItem>
                                    <asp:ListItem Value="COMPLETO">COMPLETO</asp:ListItem>
                                    <asp:ListItem Value="ICB">ICB</asp:ListItem>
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
                                Width="100%" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" Visible="False">
                                <asp:GridView ID="GridViewDatosResumen" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosResumen" GridLines="Vertical" DataKeyNames="idPSR" 
                                    PageSize="6" Width="100%" 
                                    CaptionAlign="Top" Height="68px" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Visita" HeaderText="Día" SortExpression="Visita" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" />
                                        <asp:BoundField DataField="Actividad" HeaderText="Actividad" SortExpression="Actividad" />
                                        <asp:BoundField DataField="Anio" HeaderText="Año" SortExpression="Anio" />
                                        <asp:BoundField DataField="NombreMes" HeaderText="Mes" SortExpression="NombreMes" />
                                        <asp:BoundField DataField="ComprasBrutas" HeaderText="Compras Brutas" SortExpression="ComprasBrutas" />
                                        <asp:BoundField DataField="ComprasNetas" HeaderText="Compras Netas" SortExpression="ComprasNetas" />
                                        <asp:BoundField DataField="Comision" HeaderText="Comisión" SortExpression="Comision" />                       
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel>  
                        </td>
                    </tr>
                </table>  
            </asp:Panel>   
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideanio" runat="server" type="hidden" />
            <input id="hideaniohasta" runat="server" type="hidden" />
            <input id="hidedesde" runat="server" type="hidden" />
            <input id="hidehasta" runat="server" type="hidden" />
            <input id="hideconsulta" runat="server" type="hidden" />
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeComisiones" runat="server" cssclass="button" Text="Reporte Liquidación de Comisiones" Enabled="False" Height="32px" Width="1000px"/>
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Width="100%">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
<asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') AND Situacion = 'Activo' ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosResumen" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
