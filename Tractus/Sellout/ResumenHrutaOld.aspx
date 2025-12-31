<%@ Page Title="Consultas -> Resumen H.Ruta" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="ResumenHrutaOld.aspx.vb" Inherits="Districell.ResumenHrutaOld" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>   
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td style="width: 177px">Resumen Hojas de Ruta
                            </td>
                            <td style="width: 52px">Fecha
                                </td>
                            <td style="width: 88px">
                                <asp:TextBox ID="txtFecha" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                            </td>
                            <td style="width: 99px">
                                <asp:Button ID="cmdActualizar" runat="server" cssclass="button" Height="30px" OnClientClick="this.disabled=true" Text="Actualizar" UseSubmitBehavior="false" Width="92px" />
                            </td>
                            <td>
                                <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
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
                                    DataSourceID="SqlDataSourceDatosResumen" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idHruta" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idHruta" HeaderText="idHruta" SortExpression="idHruta" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Semaforo">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="Hruta" HeaderText="Hoja de Ruta" SortExpression="Hruta" />
                                        <asp:BoundField DataField="Estado" HeaderText="Estado" SortExpression="Estado" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="TotalPSR" HeaderText="PSR" SortExpression="TotalPSR" />
                                        <asp:BoundField DataField="Visitados" HeaderText="Visitados" SortExpression="Visitados" />
                                        <asp:BoundField DataField="Fueraruta" HeaderText="Fuera Ruta" SortExpression="Fueraruta" />
                                        <asp:BoundField DataField="PorVisitar" HeaderText="A Visitar" SortExpression="PorVisitar" />
                                        <asp:BoundField DataField="PorVisitados" HeaderText="%Visitados" SortExpression="PorVisitados" />
                                        <asp:BoundField DataField="PorCobrar" HeaderText="$Cobrar" SortExpression="PorCobrar" />
                                        <asp:BoundField DataField="Cobrado" HeaderText="$Cobrado" SortExpression="Cobrado" />
                                        <asp:BoundField DataField="PorCobrado" HeaderText="%Cobrado" SortExpression="PorCobrado" />
                                        <asp:BoundField DataField="ACobrar" HeaderText="$A Cobrar" SortExpression="ACobrar" />
                                        <asp:BoundField DataField="NoPagaPSR" HeaderText="No Paga PSR" SortExpression="NoPagaPSR" />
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
            <asp:Panel ID="PanelViernes" runat="server" Width="911px" BorderStyle="None" BorderWidth="1" Enabled="False" Visible="False" GroupingText="Viernes / Sábado">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="Viernes"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPSRViernes" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label8" runat="server" Text="$Viernes"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCobradoViernes" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label9" runat="server" Text="Sábado"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPSRSabado" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label10" runat="server" Text="$Sábado"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCobradoSabado" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="Fuera Ruta"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPSRFueraRuta" runat="server" Width="65px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label15" runat="server" Text="$Fuera Ruta" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCobradoFueraRuta" runat="server" Width="65px" Visible="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel> 
            <asp:Panel ID="PanelSabado" runat="server" Width="911px" BorderStyle="None" BorderWidth="1" Enabled="False" Visible="False" GroupingText="Sábado">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="PSR"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPSRSab" runat="server" Width="35px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Visitados"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtVisitadosSabado" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="Fuera Ruta"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFueraRutaSabado" runat="server" Width="63px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="A Visitar"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAVisitarSabado" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label5" runat="server" Text="%Visitados"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPorVisitadosSabado" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="$Cobrado"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCobradoSab" runat="server" Width="65px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label14" runat="server" Text="No Paga PSR"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNoPagaSabado" runat="server" Width="35px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hideidhruta" runat="server" type="hidden" />
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandDepositosConfirmados" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="auto-style47" style="height: 24px">Detalle Hoja de Ruta Seleccionada
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelHruta" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" Wrap="False">            
                <table style="width: 100%; height: 300px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaHruta" runat="server" 
                                Width="896px" Height="300px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto">
                                <asp:GridView ID="GridViewHruta" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosHruta" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idHruta" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" />
                                        <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />
                                        <asp:BoundField DataField="Dias" HeaderText="Días" SortExpression="Dias" />
                                        <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="FueraRuta" HeaderText="Fuera Ruta" SortExpression="FueraRuta" />
                                        <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                        <asp:BoundField DataField="Motivo" HeaderText="Motivo" SortExpression="Motivo" />
                                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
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
    <asp:SqlDataSource ID="SqlDataSourceDatosResumen" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
