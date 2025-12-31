<%@ Page Title="Consultas -> Resumen Categorías" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ResumenCategorias.aspx.vb" Inherits="Districell.ResumenCategorias" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>     
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Resumen Categorías por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="415px" Wrap="False">  
                <table style="width: 100%;">    
                      <tr>
                        <td style="width: 55px">
                            <asp:Label ID="Label9" runat="server" Text="Desde"></asp:Label>
                        </td>   
                          <td style="width: 102px">
                              <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                              <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                              </asp:CalendarExtender>
                          </td>
                          <td style="width: 46px">
                              <asp:Label ID="Label10" runat="server" Text="Hasta"></asp:Label>
                          </td>
                          <td style="width: 93px">
                              <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                              <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                              </asp:CalendarExtender>
                          </td>
                          <td style="width: 31px">
                              <asp:ImageButton ID="ImgBConsulta" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar Todas" Width="20px" />
                          </td>
                          <td>
                              <asp:Button ID="cmdTodosPSR" runat="server" cssclass="button" Enabled="True" Height="32px" Text="Todos PSR" Width="120px" OnClientClick="this.disabled=true"  UseSubmitBehavior="false" />                              
                          </td>
                          <td>
                              <asp:Label ID="lblResultadoConsulta" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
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
                                    DataSourceID="SqlDataSourceDatosCaminantesCategorias" GridLines="Vertical" 
                                    PageSize="6" Width="900px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPersonal" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left"  AllowSorting="True">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="PSR" HeaderText="Total PSR" SortExpression="PSR" />
                                        <asp:BoundField DataField="NINGUNA" HeaderText="Sin Actividad" SortExpression="NINGUNA" />
                                        <asp:BoundField DataField="ICB" HeaderText="SIM" SortExpression="ICB" />
                                        <asp:BoundField DataField="SELLOUT" HeaderText="Sellout" SortExpression="SELLOUT" /> 
                                        <asp:BoundField DataField="AMBAS" HeaderText="Ambos" SortExpression="AMBAS" /> 
                                        <asp:BoundField DataField="VENTAS" HeaderText="Ventas" SortExpression="VENTAS" />                       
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
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hidemodificarDeposito" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hidecelcaminante" runat="server" type="hidden" />
            <input id="hidenropos" runat="server" type="hidden" />
            <input id="hideindice" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento8" runat="server" type="hidden" />
            <input id="hideidSelloutDeposito" runat="server" type="hidden" />
            <input id="hideold" runat="server" type="hidden" />
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandCategoriasPSR" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Detalle de Categorías por PSR del Caminante Seleccionado
                                            <asp:Label ID="LabelCategoriasPSR" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                        </asp:Panel>           
        <asp:Panel ID="PanelPSRCategorias" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" Wrap="False" Height="410px" Visible="false">            
                <table style="width: 911px;">
                    <tr>
                        <td>
                            <asp:Panel ID="PanelGrillaCategorias" runat="server" Height="400px" Width="900px" Wrap="false" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                             <table style="width: 900px;">
                               <tr>
                                <td>
                                <asp:GridView ID="GridViewPSRCategorias" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosPSRCategorias" GridLines="Vertical" 
                                    PageSize="6" Width="900px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPSR" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idPSR" HeaderText="idPSR" SortExpression="idPSR" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Semaforo">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />
                                        <asp:BoundField DataField="Activo" HeaderText="Activo" SortExpression="Activo" />
                                        <asp:BoundField DataField="Dias" HeaderText="Visita" SortExpression="Dias" />
                                        <asp:BoundField DataField="ACTIVIDAD" HeaderText="Categoría" SortExpression="ACTIVIDAD" />
                                        <asp:BoundField DataField="ICB" HeaderText="ICB" SortExpression="ICB" />
                                        <asp:BoundField DataField="CatICB" HeaderText="Cat.SIM" SortExpression="CatICB" />  
                                        <asp:BoundField DataField="Compras" HeaderText="$ Compras" SortExpression="Compras" />  
                                        <asp:BoundField DataField="Ventas" HeaderText="$ Ventas" SortExpression="Ventas" />                                     
                                        <asp:BoundField DataField="CatSellout" HeaderText="Cat.Sellout" SortExpression="CatSellout" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView> 
                            </td>
                            </tr>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>  
            </asp:Panel> 
            <%--<asp:CollapsiblePanelExtender ID="CollapsiblePanelCategoriasPSR" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelPSRCategorias" CollapseControlID="panelExpandCategoriasPSR" 
                Collapsed="True" ExpandControlID="panelExpandCategoriasPSR" 
                ExpandedSize="400" BehaviorID="cpe2" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1CategoriasPSR" TextLabelID="textLabelCategoriasPSR">
            </asp:CollapsiblePanelExtender>--%>             
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInformeCategoriasPSR" runat="server" cssclass="button" Text="Informe Categorías PSR" Width="911px" Enabled="False" Height="32px" />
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
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesCategorias" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRCategorias" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
