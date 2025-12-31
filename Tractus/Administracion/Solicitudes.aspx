<%@ Page Title="Operaciones -> Solicitudes" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Solicitudes.aspx.vb" Inherits="Districell.Solicitudes" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    
    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandSolicitudes" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Solicitudes de Caminantes
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelSolicitudes" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px" 
                Height="268px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Caminante "></asp:Label>
            <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="idPersonal" Width="300px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
            &nbsp;<asp:ImageButton ID="ImgBBuscarSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;&nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaSolicitud" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            &nbsp;&nbsp;<br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaSolicitud" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="None" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosSolicitud" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosSolicitud" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idSolicitud" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idSolicitud" HeaderText="idSolicitud" SortExpression="idSolicitud" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Semaforo">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="EstadoSolicitud" HeaderText="Estado" SortExpression="EstadoSolicitud" />
                                        <asp:BoundField DataField="FechaSolicitud" HeaderText="Fecha Solicitud" SortExpression="FechaSolicitud" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Solicitud" HeaderText="Solicitud" SortExpression="Solicitud" /> 
                                        <asp:BoundField DataField="TipoSolicitud" HeaderText="Tipo" SortExpression="TipoSolicitud" /> 
                                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="Cantidad" />
                                        <asp:BoundField DataField="Detalle" HeaderText="Detalle" SortExpression="Detalle" />
                                        <asp:BoundField DataField="FechaEnvio" HeaderText="Fecha Envío" SortExpression="FechaEnvio" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" /> 
                                        <asp:BoundField DataField="Empresa" HeaderText="Empresa" SortExpression="Empresa" />
                                        <asp:BoundField DataField="Guia" HeaderText="Guía" SortExpression="Guia" />    
                                        <asp:BoundField DataField="FechaRecepcion" HeaderText="Fecha Recepción" SortExpression="FechaRecepcion" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="CantidadEnviada" HeaderText="Cant.Enviada" SortExpression="CantidadEnviada" /> 
                                        <asp:BoundField DataField="DetalleEnvio" HeaderText="Detalle" SortExpression="DetalleEnvio" />
                                        <asp:BoundField DataField="Cancelada" HeaderText="Cancelada" SortExpression="Cancelada" />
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
    <br />
    <strong>Despachar Solicitud - Para Cancelar coloque en Cantidad Enviada 0</strong>
    <asp:UpdatePanel ID="UpdatePanelPrincipal" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px" Enabled ="false">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            &nbsp;&nbsp;<asp:ImageButton ID="ImgBModificarSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBGuardarSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBCancelarSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar Edición" Width="20px" Enabled="False" />  
                        </td>
                        <td>
                            <asp:Label ID="labelMessageSolicitud" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>                              
                            </asp:Panel>
            <asp:Panel ID="PanelABMSolicitud" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label8" runat="server" Text="Solicitud"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtSolicitud" runat="server" Width="200px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label1" runat="server" Text="Fecha Solicitud"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaSolicitud" runat="server" Width="80px" AutoPostBack="True" Height="15px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaSolicitud_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaSolicitud" />
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label10" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtCaminante" runat="server" Width="250px"></asp:TextBox>
                        </td>                       
                    </tr>                  
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td style="height: 29px">
                            <asp:Label ID="Label2" runat="server" Text="Tipo"></asp:Label>
                        </td>
                        <td style="height: 29px">
                            <asp:TextBox ID="txtTipo" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td style="height: 29px">
                            <asp:Label ID="Label3" runat="server" Text="Cantidad"></asp:Label>
                        </td>
                        <td style="height: 29px">
                            <asp:TextBox ID="txtCantidad" runat="server" Width="30px"></asp:TextBox>
                        </td>
                        <td style="height: 29px">
                            <asp:Label ID="Label5" runat="server" Text="Detalle"></asp:Label>
                        </td>
                        <td style="height: 29px">
                            <asp:TextBox ID="txtDetalle" runat="server" Width="480px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>            
            <asp:Panel ID="PanelDespacharSolicitud" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Fecha Envío"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFechaEnvio" runat="server" Width="80px" AutoPostBack="True" Height="15px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaEnvio_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaEnvio" />
                        </td>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="Empresa"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtEmpresa" runat="server" Width="300"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label9" runat="server" Text="Guía"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtGuia" runat="server" Width="150px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="Cantidad Enviada"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCantidadEnviada" runat="server" Width="30"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCantidadEnviada_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCantidadEnviada">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="Detalle Envío"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDetalleEnvio" runat="server" Width="600px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <input id="hideidSolicitud" runat="server" type="hidden" />
            <input id="hideSolicitud" runat="server" type="hidden" />
            <input id="hideidCaminanteFiltro" runat="server" type="hidden" />
            <input id="hideCajasPendientes" runat="server" type="hidden" />
            <input id="hideNewCajasPendientes" runat="server" type="hidden" />
            <input id="hideCantidad" runat="server" type="hidden" />
            <input id="hidemodificarSolicitud" runat="server" type="hidden" />
            <input id="hideidProducto" runat="server" type="hidden" />
            <input id="hideUnidadLogistica" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSolicitud" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Solicitudes] WHERE Estado = '2' ORDER BY FechaSolicitud"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosProducto" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Productos] ORDER BY CodigoProducto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
