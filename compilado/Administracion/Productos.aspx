<%@ Page Title="Parámetros -> Productos" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Productos.aspx.vb" Inherits="Districell.Productos" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
        <asp:Panel ID="panelExpandProductos" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Clic aquí para ver los Productos
                                            <asp:Label ID="textLabelProductos" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1Productos" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelProductos" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="320px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Código de Producto a buscar "></asp:Label>
            <asp:TextBox ID="txtBuscarProducto" runat="server" Width="150px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaProducto" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaProducto" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosProducto" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosProducto" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idProducto" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idProducto" HeaderText="idProducto" SortExpression="idProducto" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="CodigoProducto" HeaderText="Código Producto" SortExpression="CodigoProducto" />
                                        <asp:BoundField DataField="Producto" HeaderText="Producto" SortExpression="Producto" /> 
                                        <asp:BoundField DataField="UnidadLogistica" HeaderText="U. Logística" SortExpression="UnidadLogistica" />                        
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
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarProducto" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Producto seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageProducto" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMProducto" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Código Producto"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtCodigoProducto" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Producto"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtProducto" runat="server" Width="250px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label9" runat="server" Text="Unidad Logística"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtUnidadLogistica" runat="server" Width="50px">100</asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFV_txtUnidadLogistica" runat="server" ErrorMessage="*" Font-Bold="True" ForeColor="Red" ControlToValidate="txtUnidadLogistica" SetFocusOnError="True"></asp:RequiredFieldValidator>
                            &nbsp;<asp:RangeValidator ID="RV_txtUnidadLogistica" runat="server" ControlToValidate="txtUnidadLogistica" ErrorMessage="1 a 1000" Font-Bold="True" ForeColor="Red" MaximumValue="1000" MinimumValue="1" Type="Integer"></asp:RangeValidator>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            </asp:Panel>
        <asp:CollapsiblePanelExtender ID="PanelProductos_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelProductos" CollapseControlID="panelExpandProductos" 
                Collapsed="True" ExpandControlID="panelExpandProductos" 
                ExpandedSize="330" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Productos" TextLabelID="textLabelProductos">
                        </asp:CollapsiblePanelExtender> 
<br>
            <asp:Panel ID="panelExpandBloques" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Clic aquí para ver los Bloques
                                <asp:Label ID="textLabelBloques" runat="server" />
                            </td>
                            <td align="right" class="auto-style41" width="10px">
                                <asp:Image ID="Image1Bloques" runat="server" ImageUrl="~/Images/downarrow2.png" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelBloques" runat="server" Width="911px" BorderStyle="Solid" 
                Height="298px" BorderWidth="1px">
                
            <asp:Label ID="Label16" runat="server" Text="Bloque a buscar: "></asp:Label>
            <asp:TextBox ID="txt_BuscarBloques" runat="server" Width="250px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" /> 
                &nbsp;<asp:Label ID="Label17" runat="server" Text="Total Consulta: "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaBloques" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 214px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaBloques" runat="server" Height="206px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" >
                                <asp:GridView ID="GridViewDatosBloques" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                    DataSourceID="SqlDataSourceDatosBloques" GridLines="Vertical" 
                                    PageSize="6" Width="614px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idBloque" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idBloque" HeaderText="idBloque" SortExpression="idBloque" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="CodigoArea" HeaderText="Código área" SortExpression="CodigoArea" />
                                        <asp:BoundField DataField="Caracteres" HeaderText="Caracteres" SortExpression="Caracteres" />  
                                        <asp:BoundField DataField="Bloque" HeaderText="Bloque" SortExpression="Bloque" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                    </tr>
                </table>

<asp:Panel ID="PanelControlesBloques" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style24" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarBloques" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Bloque seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageBloques" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMBloques" runat="server" Width="896px" Enabled="False" 
                BorderStyle="Groove" BorderWidth="1px" Height="26px">
                <table style="width: 99%;"><tr>
                    <td style="text-align: right; width: 83px;" class="auto-style34">
                        <asp:Label ID="Label49" runat="server" Text="Código área"></asp:Label>
                        :
                    </td>
                    <td class="auto-style35">               
                        <asp:TextBox ID="txtCodigoArea" runat="server" Width="50px" AutoPostBack="True"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodigoArea_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCodigoArea">
                            </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="auto-style33" style="width: 86px">
                        <asp:Label ID="Label18" runat="server" Text="Caracteres"></asp:Label>
                    </td>
                    <td class="auto-style16">
                        <asp:TextBox ID="txtCaracteres" runat="server" Width="50px" Enabled="False"></asp:TextBox>                        
                    </td>
                    <td class="auto-style16">
                        <asp:Label ID="Label50" runat="server" Text="Bloque"></asp:Label>
                    </td>
                    <td class="auto-style16">
                        <asp:TextBox ID="txtBloque" runat="server" Width="150px"></asp:TextBox>
                    </td>
            </tr>
                </table>
            </asp:Panel>
    </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelBloques_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelBloques" CollapseControlID="panelExpandBloques" 
                Collapsed="True" ExpandControlID="panelExpandBloques" 
                ExpandedSize="320" BehaviorID="cpe2" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Bloques" TextLabelID="textLabelBloques">
                        </asp:CollapsiblePanelExtender> 
<br>
            <asp:Panel ID="panelExpandObjetivos" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Clic aquí para ver los Objetivos
                                <asp:Label ID="textLabelObjetivos" runat="server" />
                            </td>
                            <td align="right" class="auto-style41" width="10px">
                                <asp:Image ID="Image1Objetivos" runat="server" ImageUrl="~/Images/downarrow2.png" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelObjetivos" runat="server" BorderStyle="Solid" BorderWidth="1px" 
                Width="911px" Height="301px">
              
            <asp:Label ID="Label2" runat="server" Text="Bloque a buscar: "></asp:Label>
            <asp:TextBox ID="txt_BuscarObjetivos" runat="server" Width="250px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" /> 
                &nbsp;<asp:Label ID="Label13" runat="server" Text="Total Consulta: "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaObjetivos" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
            <table class="style11">
                    <tr>
                        <td class="auto-style4">
                            <asp:Panel ID="PanelGrillaObjetivos" runat="server" Height="206px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" >
                                <asp:GridView ID="GridViewDatosObjetivos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosObjetivos" GridLines="Vertical" 
                                    PageSize="6" Width="614px" 
                                    CaptionAlign="Top" Height="16px" DataKeyNames="idBloqueObjetivo" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idBloqueObjetivo" HeaderText="idBloqueObjetivo" SortExpression="idBloqueObjetivo" 
                                            Visible="False" />
                                        <asp:BoundField DataField="FechaInicial" HeaderText="Fecha Inicial" 
                                            SortExpression="FechaInicial" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Objetivo" HeaderText="Objetivo" 
                                            SortExpression="Objetivo" />
                                        <asp:BoundField DataField="DetalleBloque" HeaderText="Bloque" 
                                            SortExpression="DetalleBloque" />                                       
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                    </tr>
                </table>
  <asp:Panel ID="PanelControlesObjetivos" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style24" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarObjetivos" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Objetivo Seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageObjetivos" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
        <asp:Panel ID="PanelABMObjetivos" runat="server" Width="896px" 
            Enabled="False" BorderStyle="Groove" BorderWidth="1px" Height="28px">
            <table style="width: 99%;"><tr><td style="text-align: right" class="auto-style30">
                <asp:Label ID="Label51" runat="server" Text="Fecha Inicial"></asp:Label>
                </td>
                <td style="width: 115px">
                    <asp:TextBox ID="txtFechaInicial" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaInicial">
                        </asp:CalendarExtender>
                </td>
                <td class="auto-style30" style="text-align: right">
                    <asp:Label ID="Label15" runat="server" Text="Bloque"></asp:Label>
                </td>
                <td class="auto-style31" style="width: 305px">
                    <asp:DropDownList ID="DropDownListBloques" runat="server" Enabled="False" Width="250px" DataSourceID="SqlDataSourceDatosVistaBloques" DataTextField="DetalleBloque" DataValueField="idBloque" AutoPostBack="True" AppendDataBoundItems="True">
                        <asp:ListItem>Seleccionar</asp:ListItem>
                    </asp:DropDownList>
        </td>
                <td class="auto-style31">
                    <asp:Label ID="Label14" runat="server" Text="Objetivo"></asp:Label>
                </td>
                <td class="auto-style31">
                    <asp:TextBox ID="txtObjetivo" runat="server" Width="100px"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtObjetivo">
                    </asp:FilteredTextBoxExtender>
                </td>
    </table></asp:Panel>
    </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelObetivos_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelObjetivos" CollapseControlID="panelExpandObjetivos" 
                Collapsed="True" ExpandControlID="panelExpandObjetivos" 
                ExpandedSize="320" BehaviorID="cpe3" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Objetivos" TextLabelID="textLabelObjetivos">
                        </asp:CollapsiblePanelExtender>  
            <input id="hideidProducto" runat="server" type="hidden" />
            <input id="hidemodificarProducto" runat="server" type="hidden" />
            <input id="hideidBloque" runat="server" type="hidden" />
            <input id="hidemodificarBloque" runat="server" type="hidden" />
            <input id="hideidListaBloque" runat="server" type="hidden" />
            <input id="hidemodificarObjetivo" runat="server" type="hidden" />
            <input id="hideidBloqueObjetivo" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosProducto" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Productos] ORDER BY CodigoProducto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBloques" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Bloques] ORDER BY Bloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosVistaBloques" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Bloques] ORDER BY DetalleBloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosObjetivos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_BloquesObjetivos] ORDER BY FechaInicial DESC, DetalleBloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
