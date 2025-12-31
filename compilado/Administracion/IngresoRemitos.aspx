<%@ Page Title="Operaciones -> Ingreso Remitos" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="IngresoRemitos.aspx.vb" Inherits="Districell.IngresoRemitos" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            var button = $get("<%=cmdAgregarCaja.ClientID%>");
            if (button) {
        button.focus();
    }
}
    </script>
    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>

        <asp:Panel ID="PanelRemito" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px" 
                Height="268px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Pedido a buscar "></asp:Label>
            <asp:TextBox ID="txtBuscarPedido" runat="server" Width="150px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaRemito" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            &nbsp;<asp:Label ID="Label2" runat="server" Text="Totales: "></asp:Label>
            &nbsp;<asp:TextBox ID="txtTotales" runat="server" Enabled="False" Width="350px"></asp:TextBox>
            <br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaRemito" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="None" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosRemito" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosRemito" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idRemitoIngreso" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idRemitoIngreso" HeaderText="idRemitoIngreso" SortExpression="idRemitoIngreso" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Remito" HeaderText="Remito" SortExpression="Remito" />
                                        <asp:BoundField DataField="FechaRemito" HeaderText="Fecha Remito" SortExpression="FechaRemito" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="FechaRecepcion" HeaderText="Fecha Recepción" SortExpression="FechaRecepcion" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Pedido" HeaderText="Pedido" SortExpression="Pedido" /> 
                                        <asp:BoundField DataField="CodigoProducto" HeaderText="Cód.Producto" SortExpression="CodigoProducto" /> 
                                        <asp:BoundField DataField="Cajas" HeaderText="Cajas" SortExpression="Cajas" />                     
                                        <asp:BoundField DataField="CajasPendientes" HeaderText="Pendientes" SortExpression="CajasPendientes" />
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
    <strong>Remito</strong>
    <asp:UpdatePanel ID="UpdatePanelPrincipal" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Remito seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarRemito" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" Visible="False" />
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="labelMessageRemito" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>                              
                            </asp:Panel>
            <asp:Panel ID="PanelABMRemito" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <asp:Panel ID="PanelEncabezadoRemito" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label16" runat="server" Text="Fecha Recepción"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaIngreso" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaIngreso_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaIngreso">
                            </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label1" runat="server" Text="Fecha Remito"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaRemito" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaRemito_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaRemito">
                            </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Remito"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtRemito" runat="server" Width="200px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label10" runat="server" Text="Pedido"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPedidosPendientes" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListPedidosPendientes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPedidosPendientes" DataTextField="Pedido" DataValueField="idPedido" Width="150px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>

                        </td>
                    </tr>                  
                </table>
                </asp:Panel> 
                <asp:Panel ID="PanelPedido" runat="server" Enabled="False">
                <table style="width: 100%; height: 28px;">
                    <tr>
                        <td style="width: 103px">
                            <asp:Label ID="Label12" runat="server" Text="Producto"></asp:Label>
                        </td>
                        <td style="width: 175px">
                            <asp:TextBox ID="txtProducto" runat="server" Width="140px"></asp:TextBox>
                        </td>
                        <td style="width: 106px">
                            <asp:Label ID="Label13" runat="server" Text="Cant. Pedido"></asp:Label>
                        </td>
                        <td style="width: 170px">
                            <asp:TextBox ID="txtCantidadPedido" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td style="width: 92px">
                            <asp:Label ID="Label14" runat="server" Text="Cant. Caja"></asp:Label>
                        </td>
                        <td style="width: 75px">
                            <asp:TextBox ID="txtUnidadLogistica" runat="server" Width="50px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label15" runat="server" Text="Cajas Remito"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCajas" runat="server" Width="50px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                </asp:Panel>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 88px">
                            <asp:Label ID="Label20" runat="server" Text="NSEs Caja"></asp:Label>
                        </td>
                        <td style="width: 50px">
                            <asp:TextBox ID="txtTotalNSECaja" runat="server" Width="30px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtTotalNSECaja_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtTotalNSECaja">
                </asp:FilteredTextBoxExtender>
                        </td>
                        <td style="width: 103px">
                            <asp:Label ID="Label17" runat="server" Text="1° NSE Caja"></asp:Label>
                        </td>
                        <td style="width: 160px">
                            <asp:TextBox ID="txtPrimerNSE" runat="server" AutoPostBack="True" Width="140px" OnTextChanged="txtPrimerNSE_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtPrimerNSE_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtPrimerNSE">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td style="width: 94px">
                            <asp:Label ID="Label18" runat="server" Text="Último NSE"></asp:Label>
                        </td>
                        <td style="width: 157px">
                            <asp:TextBox ID="txtUltimoNSE" runat="server" Enabled="False" Width="140px"></asp:TextBox>
                        </td>
                        <td style="width: 40px">
                            <asp:Label ID="Label19" runat="server" Text="Caja"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNSECaja" runat="server" AutoPostBack="True" Enabled="False" Width="140px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNSECaja_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtNSECaja">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td style="width: 71px">
                            <asp:Button ID="cmdAgregarCaja" runat="server" CssClass="button" OnClientClick="this.disabled=true" Text="Agregar" ToolTip="Agregar Caja al Remito" UseSubmitBehavior="false" Width="63px" />
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBEliminarCaja" runat="server" Enabled="False" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar la Caja seleccionada?')" ToolTip="Eliminar" Width="20px" />
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelGrillaCajasRemito" runat="server" Visible="False">
                    <asp:GridView ID="GridViewDatosCajasRemito" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosCajasRemito" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idCaja" >
                                        <Columns>
                                            <asp:CommandField ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" ShowSelectButton="True" />
                                            <asp:BoundField DataField="idCaja" HeaderText="idCaja" InsertVisible="False" Visible="False" />
                                            <asp:BoundField DataField="PrimerNSE" HeaderText="Primer NSE" SortExpression="PrimerNSE" />
                                            <asp:BoundField DataField="UltimoNSE" HeaderText="Ultimo NSE" SortExpression="UltimoNSE" />
                                            <asp:BoundField DataField="Caja" HeaderText="NSE Caja" SortExpression="Caja" />
                                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="Cantidad" />
                                            <asp:BoundField DataField="Activa" HeaderText="Activada" SortExpression="Activa" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>
            </asp:Panel>
            <input id="hideidRemito" runat="server" type="hidden" />
            <input id="hidemodificarRemito" runat="server" type="hidden" />
            <input id="hideidPedido" runat="server" type="hidden" />
            <input id="hideCajasPendientes" runat="server" type="hidden" />
            <input id="hideidCaja" runat="server" type="hidden" />
            <input id="hideUnidadLogistica" runat="server" type="hidden" />
            <input id="hideTotalNSECaja" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemito" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_RemitosIngreso] ORDER BY FechaRemito DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPedidosPendientes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_PedidosPendientes] ORDER BY FechaPedido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCajasRemito" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
