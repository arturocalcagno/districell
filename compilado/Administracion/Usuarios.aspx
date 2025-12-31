<%@ Page Title="Parámetros -> Usuarios Itec - Orga" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Usuarios.aspx.vb" Inherits="Districell.Usuarios" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
        <asp:Panel ID="panelExpandUsuarios" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Clic aquí para ver los Usuarios
                                            <asp:Label ID="textLabelUsuarios" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1Usuarios" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelUsuarios" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="320px" Wrap="False">
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaUsuarios" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosUsuarios" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosUsuarios" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idUsuario" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idUsuario" HeaderText="idUsuario" SortExpression="idUsuario" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Aplicacion" HeaderText="Aplicación" SortExpression="Aplicacion" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" /> 
                                        <asp:BoundField DataField="Password" HeaderText="Contraseña" SortExpression="Password" />    
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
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
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Usuario seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageUsuario" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMUsuario" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30" style="width: 585px">
                            <asp:RadioButton ID="rbITEC" runat="server" AutoPostBack="True" Checked="True" GroupName="Aplicacion" Text="Itec (1 usuario)" ValidationGroup="Aplicacion" />
                        </td>
                        <td class="auto-style25" style="width: 997px">
                            <asp:RadioButton ID="rbClaroRecargas" runat="server" AutoPostBack="True" GroupName="Aplicacion" Text="Claro Recargas (1 usuario)" ValidationGroup="Aplicacion" />
                        </td>
                        <td class="auto-style25" style="width: 1000px">
                            <asp:RadioButton ID="rbORGA" runat="server" AutoPostBack="True" GroupName="Aplicacion" Text="Orga (1 usuario x Caminante)" ValidationGroup="Aplicacion" />
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Usuario" style="text-align: right"></asp:Label>
                        </td>
                        <td class="auto-style25" style="width: 130px">
                            <asp:TextBox ID="txtUsuario" runat="server" Width="120px"></asp:TextBox>
                        </td>
                        <td class="auto-style25" style="text-align: right; width: 100px;">
                            <asp:Label ID="Label9" runat="server" Text="Contraseña"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtPassword" runat="server" Width="120px"></asp:TextBox>
                        </td>
                    </tr>   
                   </Table>
                   <Table style="width: 100%;">
                       <tr>
                           <td class="auto-style30" style="text-align: right; width: 697px;">
                               <asp:Label ID="Label10" runat="server" Text="Caminante (Orga)"></asp:Label>
                           </td>
                           <td class="auto-style25" colspan="3">
                               <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Enabled="False" Width="250px">
                                   <asp:ListItem>Todos</asp:ListItem>
                               </asp:DropDownList>
                           </td>
                           <td class="auto-style25" style="width: 212px; text-align: right;">
                               <asp:Label ID="Label11" runat="server" Text="Observaciones"></asp:Label>
                           </td>
                           <td class="auto-style25" colspan="2">
                               <asp:TextBox ID="txtObservaciones" runat="server" Width="300px"></asp:TextBox>
                           </td>
                       </tr>
                       <caption>
                       </caption>
                </Table>
            </asp:Panel>
            </asp:Panel>
        <asp:CollapsiblePanelExtender ID="PanelUsuarios_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelUsuarios" CollapseControlID="panelExpandUsuarios" 
                Collapsed="True" ExpandControlID="panelExpandUsuarios" 
                ExpandedSize="330" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Usuarios" TextLabelID="textLabelUsuarios">
                        </asp:CollapsiblePanelExtender> 
            <input id="hideidUsuario" runat="server" type="hidden" />
            <input id="hidemodificarUsuario" runat="server" type="hidden" /> 
            <input id="hideidCaminante" runat="server" type="hidden" />                
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosUsuarios" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_UsuariosImportacion] ORDER BY Aplicacion, Usuario"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
