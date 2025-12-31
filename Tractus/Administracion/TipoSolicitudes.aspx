<%@ Page Title="Parámetros -> Tipos de Solicitudes" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="TipoSolicitudes.aspx.vb" Inherits="Districell.TipoSolicitudes" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelTipoSolicitudes" runat="server">
        <ContentTemplate>
        <asp:Panel ID="panelExpandTipoSolicitudes" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Tipos de Solicitudes
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelTipoSolicitud" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="320px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Tipo de TipoSolicitud a buscar "></asp:Label>
            <asp:TextBox ID="txtBuscarTipoSolicitud" runat="server" Width="150px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaTipoSolicitud" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaTipoSolicitud" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosTipoSolicitud" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosTipoSolicitud" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idTipoSolicitud" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idTipoSolicitud" HeaderText="idTipoSolicitud" SortExpression="idTipoSolicitud" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="TipoSolicitud" HeaderText="Tipo de Solicitud" SortExpression="TipoSolicitud" />                        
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
                            <asp:ImageButton ID="ImgBAgregarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarTipoSolicitud" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Producto seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageTipoSolicitud" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMTipoSolicitud" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Tipo de Solicitud"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtTipoSolicitud" runat="server" Width="450px"></asp:TextBox>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            </asp:Panel> 
            <input id="hideidTipoSolicitud" runat="server" type="hidden" />
            <input id="hidemodificarTipoSolicitud" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosTipoSolicitud" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [TipoSolicitud] ORDER BY TipoSolicitud"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
