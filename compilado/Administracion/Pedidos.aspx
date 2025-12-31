<%@ Page Title="Operaciones -> Pedidos" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Pedidos.aspx.vb" Inherits="Districell.Pedidos" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    
    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>

        <asp:Panel ID="PanelPedidos" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px" 
                Height="268px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Pedido a buscar "></asp:Label>
            <asp:TextBox ID="txtBuscarPedido" runat="server" Width="150px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaPedido" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            &nbsp;<asp:Label ID="Label12" runat="server" Text="Totales: "></asp:Label>
            &nbsp;<asp:TextBox ID="txtTotales" runat="server" Enabled="False" Width="350px"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaPedido" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="None" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosPedido" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosPedido" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPedido" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPedido" HeaderText="idPedido" SortExpression="idPedido" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="FechaPedido" HeaderText="Fecha Pedido" SortExpression="FechaPedido" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Pedido" HeaderText="Pedido" SortExpression="Pedido" /> 
                                        <asp:BoundField DataField="CodigoProducto" HeaderText="Cód.Producto" SortExpression="CodigoProducto" /> 
                                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="Cantidad" />
                                        <asp:BoundField DataField="Cajas" HeaderText="Cajas" SortExpression="Cajas" />
                                        <asp:BoundField DataField="PrecioUnitario" HeaderText="$ Unitario" SortExpression="PrecioUnitario" /> 
                                        <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />                        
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
    <strong>Pedido</strong>
    <asp:UpdatePanel ID="UpdatePanelPrincipal" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarPedido" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Pedido seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessagePedido" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>                              
                            </asp:Panel>
            <asp:Panel ID="PanelABMPedido" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Fecha Pedido"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaPedido" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaPedido_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaPedido">
                        </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Pedido"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtPedido" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label10" runat="server" Text="Producto"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListProducto" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListProducto" runat="server" DataSourceID="SqlDataSourceDatosProducto" DataTextField="CodigoProducto" DataValueField="idProducto" Width="150px" AutoPostBack="True" AppendDataBoundItems="True">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label11" runat="server" Text="Cantidad"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtCantidad" runat="server" Width="50px">1000</asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFV_txtCantidad" runat="server" ControlToValidate="txtCantidad" ErrorMessage="*" Font-Bold="True" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            &nbsp;<asp:RangeValidator ID="RV_txtCantidad" runat="server" ControlToValidate="txtCantidad" ErrorMessage="<=1000" Font-Bold="True" ForeColor="Red" MaximumValue="1000" MinimumValue="1" Type="Integer"></asp:RangeValidator>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label9" runat="server" Text="$ Unitario"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtPrecioUnitario" runat="server" Width="50px">1</asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFV_txtPrecioUnitario" runat="server" ErrorMessage="*" Font-Bold="True" ControlToValidate="txtPrecioUnitario" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="RV_txtPrecioUnitario" runat="server" ErrorMessage="*" ControlToValidate="txtPrecioUnitario" Font-Bold="True" MinimumValue="1" MaximumValue="999999999" Type="Double" ForeColor="Red" SetFocusOnError="True"></asp:RangeValidator>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            <input id="hideidPedido" runat="server" type="hidden" />
            <input id="hidePedido" runat="server" type="hidden" />
            <input id="hideCajas" runat="server" type="hidden" />
            <input id="hideCajasPendientes" runat="server" type="hidden" />
            <input id="hideNewCajasPendientes" runat="server" type="hidden" />
            <input id="hideCantidad" runat="server" type="hidden" />
            <input id="hidemodificarPedido" runat="server" type="hidden" />
            <input id="hideidProducto" runat="server" type="hidden" />
            <input id="hideUnidadLogistica" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosPedido" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Pedidos] ORDER BY FechaPedido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosProducto" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Productos] ORDER BY CodigoProducto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
