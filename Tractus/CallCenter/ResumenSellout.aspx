<%@ Page Title="Consultas -> Resumen de Cta. Cte." Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteCallCenter.Master" CodeBehind="ResumenSellout.aspx.vb" Inherits="Districell.ResumenSellout" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>   
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelEncabezadoFinanzas" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Resumen datos Financieros
                            </td>
                        </tr>
                    </table>
            </asp:Panel> 
            <asp:Panel ID="PanelFinanzas" runat="server" Width="911px" BorderStyle="Solid" BorderWidth="1" Enabled="False">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="K Trabajo Total =" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtKTrabajoTotal" runat="server" Width="60px" Visible="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Disponible Dist. =" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDisponibleCompra" runat="server" Width="60px" Visible="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="Ctas. Corrientes ="></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCtasCtes" runat="server" Width="120px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="No Depositado ="></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNoDepositado" runat="server" Width="120px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label5" runat="server" Text="Sin Distribuir =" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtSinDistribuir" runat="server" Width="60px" Visible="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>  
    <br />     
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46" style="width: 498px">Resumen Sellout por Caminante
                            </td>
                            <td style="width: 93px">
                                <asp:Button ID="cmdActualizar" runat="server" cssclass="button" Height="30px" OnClientClick="this.disabled=true" UseSubmitBehavior="false" Text="Actualizar" Width="92px" />
                            </td>
                            <td style="width: 149px">Última Actualización
                            </td>
                            <td>
                                <asp:TextBox ID="txtUltimaActualizacion" runat="server" Width="140px" Enabled="False"></asp:TextBox>                       
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="384px" Wrap="False">           
                <table style="width: 100%; height: 374px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaResumen" runat="server" Height="372px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto">
                                <asp:GridView ID="GridViewDatosResumen" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosSelloutCaminantes" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPersonal" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left"  AllowSorting="True">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Semaforo">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="TotalPSR" HeaderText="Total PSR" SortExpression="TotalPSR" />
                                        <asp:BoundField DataField="ADepositar" HeaderText="A Depositar" SortExpression="ADepositar" />
                                        <asp:BoundField DataField="AConfirmar" HeaderText="Dep. a Confirmar" SortExpression="AConfirmar" />
                                        <asp:BoundField DataField="DeudaTotal" HeaderText="Deuda Total" SortExpression="DeudaTotal" />
                                        <asp:BoundField DataField="DeudaNoVencida" HeaderText="No Vencido" SortExpression="DeudaNoVencida" /> 
                                        <asp:BoundField DataField="DeudaVencida" HeaderText="Vencido" SortExpression="DeudaVencida" />   
                                        <asp:BoundField DataField="PorcentajeAtrasada" HeaderText="% Atrasada" SortExpression="PorcentajeAtrasada" />                     
                                        <asp:BoundField DataField="SinDistribuir" HeaderText="Sin Distribuir" SortExpression="SinDistribuir" Visible="false"/>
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
            <asp:Panel ID="PanelSumatorias" runat="server" Width="911px" BorderStyle="Solid" BorderWidth="1" Enabled="False">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Total PSR"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalPSR" runat="server" Width="35px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="A Depositar"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalADepositar" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label8" runat="server" Text="Dep.a Confirmar"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalDepaConfirmar" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label9" runat="server" Text="Deuda Total"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalDeudaTotal" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label10" runat="server" Text="No Vencido"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalNoVencido" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="Vencido"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalVencido" runat="server" Width="65px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label12" runat="server" Text="%Atrasada"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotalAtrasada" runat="server" Width="35px"></asp:TextBox>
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
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandDepositosConfirmados" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Deuda por PSR para el Caminante Seleccionado
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelDepositosConfirmados" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" Wrap="False">            
                <table style="width: 100%; height: 118px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaSelloutPSR" runat="server" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" Visible="False">
                                <asp:GridView ID="GridViewSelloutDepositos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosSelloutPSR" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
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
                                        <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                        <asp:BoundField DataField="DeudaTotal" HeaderText="Deuda Total" SortExpression="DeudaTotal" />
                                        <asp:BoundField DataField="DeudaNoVencida" HeaderText="No Vencido" SortExpression="DeudaNoVencida" />
                                        <asp:BoundField DataField="DeudaVencida" HeaderText="Vencido" SortExpression="DeudaVencida" />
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    </asp:Content>
