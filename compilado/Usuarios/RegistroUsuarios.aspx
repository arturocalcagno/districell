<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="RegistroUsuarios.aspx.vb" Inherits="Districell.RegistroUsuarios" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent" enctype="multipart/form-data" method="post">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanelUsuarios" runat="server">
        <ContentTemplate>    
            <asp:Panel ID="panelExpandUsuarios" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Usuarios del Sistema
                                            <asp:Label ID="textLabelUsuarios" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                        </asp:Panel>

            <asp:Panel ID="PanelUsuarios" runat="server" Width="911px" BorderStyle="Solid" 
                Height="416px" BorderWidth="1px">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Usuario a buscar: "></asp:Label>
            <asp:TextBox ID="txt_BuscarUsuario" runat="server" Width="250px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosUsuarios" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
                &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta: "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaUsuarios" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 214px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaUsuarios" runat="server" Height="206px" 
                                Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" >
                                <asp:GridView ID="GridViewDatosUsuarios" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosUsuarios" GridLines="Vertical" 
                                    PageSize="6" Width="614px" 
                                    CaptionAlign="Top" Height="28px" DataKeyNames="UserId" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="UserId" HeaderText="UserId" SortExpression="UserId" 
                                            Visible="False" InsertVisible="False" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" 
                                            SortExpression="Usuario" />  
                                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" SortExpression="Descripcion" />
                                        <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                                        <asp:BoundField DataField="Bloqueado" HeaderText="Bloqueado" SortExpression="Bloqueado" />
                                        <asp:BoundField DataField="FechaCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Creación" SortExpression="FechaCreacion" />
                                        <asp:BoundField DataField="UltimoAcceso" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Último Acceso" SortExpression="UltimoAcceso" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                    </tr>
                </table>

<asp:Panel ID="PanelControlesUsuarios" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style24" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarUsuario" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;&nbsp;</td>
                        <td>
                            <asp:Label ID="labelMessageUsuario" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMUsuarios" runat="server" Width="909px" Enabled="False" 
                BorderStyle="Groove" BorderWidth="1px" Height="138px">
                <table style="width: 99%;"><tr>
                    <td style="text-align: right" class="auto-style26">
                        <asp:Label ID="Label13" runat="server" Text="Usuario"></asp:Label>
                    </td>
                    <td class="auto-style22" style="width: 283px">
                        <asp:TextBox ID="txtUsuario" runat="server" Width="150px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtUsuario" ErrorMessage="*" Font-Bold="True" ForeColor="Red" SetFocusOnError="True" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </td>
                    <td class="auto-style23">
                        <asp:Label ID="Label16" runat="server" Text="Descripción"></asp:Label>
                    </td>
                    <td class="auto-style16">
                        <asp:TextBox ID="txtDescripcion" runat="server" Width="200px"></asp:TextBox>
                    </td>
                    <td class="auto-style16" rowspan="4" style="text-align: center">
                        <asp:Panel ID="PanelGrillaRoles" runat="server" ScrollBars="Auto" Height="134px">
                        <asp:GridView ID="GridViewDatosRoles" runat="server" AutoGenerateColumns="False" CssClass="gridView" DataKeyNames="RoleName" DataSourceID="SqlDataSourceDatosRoles" GridLines="Vertical" Height="16px" Width="192px">
                            <AlternatingRowStyle BackColor="#DCDCDC" />
                            <Columns>
                                <asp:BoundField DataField="RoleName" HeaderText="RoleName" SortExpression="RoleName" Visible="False" ShowHeader="False" />
                                <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccion" runat="server" Checked="True" />
                                    </ItemTemplate>
                                    <ItemStyle Width="20px" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="RoleName" HeaderText="Roles" SortExpression="RoleName" />
                            </Columns>
                            <SelectedRowStyle CssClass="gridViewSelectedRow" />
                        </asp:GridView>
                            </asp:Panel>
                    </td>
            </tr>
                    <tr>
                        <td class="auto-style26" style="text-align: right; height: 21px;">
                            <asp:Label ID="Label11" runat="server" Text="Email"></asp:Label>
                        </td>
                        <td class="auto-style22" colspan="3" style="height: 21px;">
                            <asp:TextBox ID="txtEmailUsuario" runat="server" Width="300px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtEmailUsuario" ErrorMessage="*" Font-Bold="True" ForeColor="Red" SetFocusOnError="True" EnableClientScript="False"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REVtxtEmailUsuario" runat="server" ControlToValidate="txtEmailUsuario" Display="Dynamic" ErrorMessage="*" Font-Bold="True" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="Contactos" EnableClientScript="False"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style26" style="text-align: right">
                            <asp:Label ID="Label14" runat="server" Text="Contraseña"></asp:Label>
                        </td>
                        <td class="auto-style22" style="width: 283px">
                            <asp:TextBox ID="txtPwd1" runat="server" Width="150px" TextMode="Password"></asp:TextBox>
                                
                        </td>
                        <td class="auto-style23">
                            <asp:Label ID="Label15" runat="server" Text="Repetir Contraseña"></asp:Label>
                        </td>
                        <td class="auto-style16">
                            <asp:TextBox ID="txtPwd2" runat="server" Width="150px" TextMode="Password"></asp:TextBox>
                                
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style26" style="text-align: right">
                            <asp:Label ID="Label17" runat="server" Text="Estado"></asp:Label>
                        </td>
                        <td class="auto-style22" style="width: 283px">
                            <asp:TextBox ID="txtEstadoUsuario" runat="server" Enabled="False" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style23">
                            <asp:RadioButton ID="rbDesbloquearUsuario" runat="server" AutoPostBack="True" Checked="True" GroupName="BloquearUsuario" Text="Desbloquear" ToolTip="Desbloquear Usuario" ValidationGroup="BloquearUsuario" />
                        </td>
                        <td class="auto-style16">
                            <asp:RadioButton ID="rbBloquearUsuario" runat="server" AutoPostBack="True" GroupName="BloquearUsuario" Text="Bloquear" ToolTip="Bloquear Usuario" ValidationGroup="BloquearUsuario" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
    </asp:Panel>              
            <input id="hideidUsuario" type="hidden" runat="server" />
            <input id="hideidRol" type="hidden" runat="server" />
            <input id="hidemodificarUsuario" type="hidden" runat="server" />
            <input id="hidepwd" type="hidden" runat="server" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosUsuarios" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
        SelectCommand="SELECT * FROM Vista_Usuarios ORDER BY Usuario">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRoles" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
        SelectCommand="SELECT * FROM [aspnet_Roles] ORDER BY RoleName">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
