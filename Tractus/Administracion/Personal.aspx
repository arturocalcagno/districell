<%@ Page Title="Parámetros -> Personal" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Personal.aspx.vb" Inherits="Districell.Personal" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
        <!-- Script is used to call the JQuery for dropdown
<script type="text/javascript" language="javascript">
    $(document).ready(function (e) {
        try {
            $("#DropDownListIcono").msDropDown();
        } catch (e) {
            alert(e.message);
        }
    });
</script> -->

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelBuscarPersonal" runat="server" Height="267px">
                <asp:Label ID="lblKeyword" runat="server" Text="Apellido a buscar: "></asp:Label>
            <asp:TextBox ID="txt_BuscarApellido" runat="server" Width="250px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarApellido" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosApellido" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
                &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta: "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaApellido" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
                &nbsp;<br />
                <table style="width: 100%; height: 227px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaPersonal" runat="server" Height="227px" 
                                Width="910px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Horizontal" >
                                <asp:GridView ID="GridViewDatosPersonal" runat="server" AutoGenerateColumns="False" CssClass="gridView"                 
                                    DataSourceID="SqlDataSourceDatosPersonal" GridLines="Vertical" 
                                    Width="850px" 
                                    CaptionAlign="Top" Height="71px" DataKeyNames="idPersonal" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                            Visible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Codigo" HeaderText="Código" 
                                            SortExpression="Codigo" />  
                                        <asp:BoundField DataField="Apellido" HeaderText="Apellido" SortExpression="Apellido" />
                                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" />
                                        <asp:BoundField DataField="Ingreso" HeaderText="Ingreso" SortExpression="Ingreso" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Categoria" HeaderText="Categoría" SortExpression="Categoria" />
                                        <asp:BoundField DataField="Territorio" HeaderText="Territorio" SortExpression="Territorio" />
                                        <asp:BoundField DataField="Nacimiento" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Nacimiento" SortExpression="Nacimiento" />
                                        <asp:BoundField DataField="Documento" HeaderText="Documento" SortExpression="Documento" />
                                        <asp:BoundField DataField="CUIT" HeaderText="CUIT" SortExpression="CUIT" />
                                        <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" />
                                        <asp:BoundField DataField="Localidad" HeaderText="Localidad" SortExpression="Localidad" />
                                        <asp:BoundField DataField="Provincia" HeaderText="Provincia" SortExpression="Provincia" />
                                        <asp:BoundField DataField="Pais" HeaderText="País" SortExpression="Pais" />
                                        <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                                        <asp:BoundField DataField="Telefono" HeaderText="Teléfono" SortExpression="Telefono" />
                                        <asp:BoundField DataField="Celular" HeaderText="Celular" SortExpression="Celular" />
                                        <asp:BoundField DataField="Egreso" HeaderText="Egreso" SortExpression="Egreso" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:ImageField DataImageUrlField="Icono" HeaderText="Icono">
                                        </asp:ImageField>
                                    </Columns>
                                    <SelectedRowStyle CssClass="gridViewSelectedRow" />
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
            <br>       
            <asp:Panel ID="panelExpandPersonal" runat="server" Width="910px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style15">Clic aquí para ver el Legajo del Personal Seleccionado
                                <asp:Label ID="textLabelPersonal" runat="server" />
                            </td>
                            <td align="right" class="auto-style41" width="10px">
                                <asp:Image ID="Image1Personal" runat="server" 
                                 ImageUrl="~/Images/downarrow2.png" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelPersonal" runat="server" Width="910px" BorderStyle="Solid" 
                Height="325px" BorderWidth="1px">
                
<asp:Panel ID="PanelControlesPersonal" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style45">
                            <asp:ImageButton ID="ImgBAgregarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarPersonal" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Personal seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessagePersonal" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMPersonal" runat="server" Width="896px" Enabled="False" 
                BorderStyle="Groove" BorderWidth="1px" Height="293px">
                <table style="width: 99%; height: 209px;">
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label1" runat="server" Text="Código"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtCodigo" runat="server" Width="150px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFVtxtCodigo" runat="server" ControlToValidate="txtCodigo" Display="Dynamic" ErrorMessage="Requerido" ValidationGroup="Personal" Font-Bold="True" ForeColor="Red"></asp:RequiredFieldValidator> 
                        </td>
                        <td class="auto-style11" style="height: 30px">
                            <asp:Label ID="Label64" runat="server" Text="Ingreso"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtFechaIngreso" runat="server" AutoPostBack="True" ToolTip="Fecha Ingreso" Width="100px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaIngreso_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaIngreso">
                            </asp:CalendarExtender>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:Label ID="Label82" runat="server" Text="Egreso"></asp:Label>
                        </td>
                        <td class="auto-style20" style="height: 30px">
                            <asp:TextBox ID="txtFechaEgreso" runat="server" AutoPostBack="True" ToolTip="Fecha Egreso" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaEgreso_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaEgreso">
                            </asp:CalendarExtender>
                            </td>
                        <td class="auto-style16" rowspan="5" align="center">
                            <asp:Image ID="imgPersonal" runat="server" Height="140px" Width="140px" ImageUrl="~/Images/Icons/chofer.png" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label67" runat="server" Text="Foto"></asp:Label>
                        </td>
                    <td class="auto-style16" colspan="4" style="height: 30px">                          
                        <asp:AsyncFileUpload ID="AFUploader" runat="server" style="margin-left: 0px" Width="500px" PersistFile="true" Enabled="True" ViewStateMode="Enabled" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" OnUploadedComplete ="SubirFoto" Height="20px" />
                    </td>
                        <td class="auto-style20" style="height: 30px">
                            <asp:ImageButton ID="IBAgregarFoto" runat="server" 
                                                    BorderStyle="Outset" BorderWidth="3px" EnableTheming="True" Height="20px" 
                                                    ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar Foto al Personal" Width="20px" />
                                                &nbsp;
                                                <asp:ImageButton ID="IBEliminarFoto" runat="server" 
                                                    BorderStyle="Outset" BorderWidth="3px" Enabled="False" Height="20px" 
                                                    ImageUrl="~/Images/Icons/menos.png" 
                                                    OnClientClick="return confirm('¿Está seguro que desea eliminar la Foto seleccionada?')" 
                                                    ToolTip="Eliminar Foto del Personal" Width="20px" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style34" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label42" runat="server" Text="Apellido"></asp:Label>
                        </td>
                        <td class="auto-style37" style="height: 30px">
                            <asp:TextBox ID="txtApellido" runat="server" Width="150px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFVtxtApellido" runat="server" ControlToValidate="txtApellido" Display="Dynamic" ErrorMessage="Requerido" Font-Bold="True" ForeColor="Red" ValidationGroup="Personal"></asp:RequiredFieldValidator>
                        </td>
                        <td class="auto-style32" style="height: 30px">
                            <asp:Label ID="Label43" runat="server" Text="Nombre"></asp:Label>
                        </td>
                        <td class="auto-style37" colspan="2" style="height: 30px"><asp:TextBox ID="txtNombre" runat="server" Width="200px"></asp:TextBox>
                        </td>
                        <td class="auto-style33" style="height: 30px">
                            <asp:RequiredFieldValidator ID="RFVtxtNombre" runat="server" ControlToValidate="txtNombre" Display="Dynamic" ErrorMessage="Requerido" Font-Bold="True" ForeColor="Red" ValidationGroup="Personal"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label44" runat="server" Text="Categoría"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:DropDownList ID="DropDownListCategoria" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCategoriaPersonal" DataTextField="Categoria" DataValueField="idPersonalCategoria" Height="26px" Width="210px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="auto-style11" style="height: 30px">
                            <asp:Label ID="Label83" runat="server" Text="Territorio"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:DropDownList ID="DropDownListTerritorio" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosTerritorios" DataTextField="Territorio" DataValueField="idTerritorio" Height="26px" Width="210px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:Label ID="Label66" runat="server" Text="Nacimiento"></asp:Label>
                        </td>
                        <td class="auto-style20" style="height: 30px">
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" AutoPostBack="True" ToolTip="Fecha Nacimiento" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender_txtFechaNacimiento" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaNacimiento" />
                        </td>
            </tr>
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label46" runat="server" Text="Documento"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtDocumento" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style11" style="height: 30px">
                            <asp:Label ID="Label47" runat="server" Text="CUIT"></asp:Label>
                        </td>
                        <td class="auto-style16" colspan="2" style="height: 30px">
                            <asp:TextBox ID="txtCUIT" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style20" style="height: 30px">&nbsp;</td>
                    </tr>                   
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label48" runat="server" Text="Domicilio"></asp:Label>
                        </td>
                        <td class="auto-style16" colspan="6" style="height: 30px">
                            
                            <asp:TextBox ID="txtDomicilio" runat="server" Width="750px"></asp:TextBox>
                            
                        </td>
                    </tr>
                    </table>
                <table style="width: 99%">
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px; width: 71px;">
                            <asp:Label ID="Label49" runat="server" Text="Localidad"></asp:Label>
                        </td>
                    <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtLocalidad" runat="server" Width="150px"></asp:TextBox>
                        </td>
                    <td class="auto-style11" style="height: 30px">

                            <asp:Label ID="Label50" runat="server" Text="Provincia"></asp:Label>

                    </td>
                        <td class="auto-style16" colspan="2" style="height: 30px">
                            <asp:TextBox ID="txtProvincia" runat="server" Width="150px"></asp:TextBox>
                        </td>
                    <td class="auto-style20" style="height: 30px">
                            <asp:Label ID="Label51" runat="server" Text="País"></asp:Label>
                            </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtPais" runat="server" Width="150px">Argentina</asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 99%">
                    <tr>
                        <td class="auto-style28" style="text-align: right; height: 30px;">
                            <asp:Label ID="Label52" runat="server" Text="Email"></asp:Label>
                        </td>
                    <td class="auto-style16" style="height: 30px; width: 241px;">
                            <asp:TextBox ID="txtEmail" runat="server" Width="220px"></asp:TextBox>
                        </td>
                    <td class="auto-style11" style="height: 30px">

                            <asp:Label ID="Label53" runat="server" Text="Teléfono"></asp:Label>

                    </td>
                        <td class="auto-style16" style="height: 30px; width: 169px;">
                            <asp:TextBox ID="txtTelefono" runat="server" Width="120px">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtTelefono_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtTelefono">
                            </asp:FilteredTextBoxExtender>
                        </td>
                    <td class="auto-style20" style="height: 30px">
                            <asp:Label ID="Label54" runat="server" Text="Celular"></asp:Label>
                            </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:TextBox ID="txtCelular" runat="server" Width="120px">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCelular_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCelular">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:Label ID="Label84" runat="server" Text="Ícono Mapa"></asp:Label>
                        </td>
                        <td class="auto-style16" style="height: 30px">
                            <asp:DropDownList ID="DropDownListIcono" runat="server" AutoPostBack="True" onselectedindexchanged="DropDownListIcono_SelectedIndexChanged" Height="30px" Width="100px" Enabled="false">
                                <asp:ListItem Value="Images/Icons/aazul.png">Azul</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aarojo.png">Rojo</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aarojooscuro.png">Rojo Oscuro</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aaverde.png">Verde</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aaverdeoscuro.png">Verde Oscuro</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aablanco.png">Blanco</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aagris.png">Gris</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aamarron.png">Marrón</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aaceleste.png">Celeste</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aanaranja.png">Naranja</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aamarillo.png">Amarillo</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aadorado.png">Dorado</asp:ListItem>
                                <asp:ListItem Value="Images/Icons/aavioleta.png">Violeta</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
    </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelPersonal_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelPersonal" CollapseControlID="panelExpandPersonal" 
                Collapsed="True" ExpandControlID="panelExpandPersonal" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Personal" TextLabelID="textLabelPersonal">
                        </asp:CollapsiblePanelExtender>
            <input id="hidemodificarPersonal" type="hidden" runat="server" />
            <input id="hidefilaPersonal" runat="server" type="hidden" />
            <input id="hidemodificarNovedadPersonal" type="hidden" runat="server" />
            <input id="hidemodificarVencimientoPersonal" type="hidden" runat="server" />
            <input id="hidefilaFuncionPersonal" runat="server" type="hidden" />        
            <input id="hidefilaVencimientoPersonal" runat="server" type="hidden" />
            <input id="hideidPersonalFuncion" runat="server" type="hidden" />    
            <input id="hideidVencimiento" runat="server" type="hidden" />     
            <input id="hideidPersonalCategoria" runat="server" type="hidden" /> 
            <input id="hideidPersonal" runat="server" type="hidden" /> 
            <input id="hideidNovedadPersonal" runat="server" type="hidden" />
            <input id="hideidPersonalNovedad" runat="server" type="hidden" />
            <input id="hideidPersonalVencimiento" runat="server" type="hidden" />
            <input id="hideidLugarTrabajo" runat="server" type="hidden" />
            <input id="hideidTerritorio" runat="server" type="hidden" />
            <input id="hideidRegimenTrabajo" runat="server" type="hidden" />
            <input id="hideidObraSocial" runat="server" type="hidden" />
            <input id="hidefoto" runat="server" type="hidden" />
            <input id="hideEgreso" runat="server" type="hidden" />
            <input id="hideEstado" runat="server" type="hidden" />
            <input id="hideUnicaVez" runat="server" type="hidden" />
            <input id="hideVigencia" runat="server" type="hidden" />
            <input id="hidedisponible" runat="server" type="hidden" />
            <input id="hideEsChofer" runat="server" type="hidden" />
            <input id="hideNovedad" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosPersonal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Personal] ORDER BY Codigo"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCategoriaPersonal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonalCategoria, Categoria FROM [PersonalCategorias] ORDER BY Categoria">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTerritorios" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idTerritorio, Territorio FROM [Territorios] ORDER BY Territorio">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosFuncionPersonal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNovedadesPersonal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_NovedadesPersonal] ORDER BY DetalleNovedad"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPersonalNovedades" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"> 
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosVencimientosPersonal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"> 
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceVencimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Vencimientos] WHERE VencimientoCategoria = 'Personal' ORDER BY DescripcionVencimientos"></asp:SqlDataSource>
       <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceVencimientoFuncion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosLugaresTrabajo" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [LugaresTrabajo] ORDER BY LugarTrabajo"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRegimenTrabajo" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_RegimenesTrabajo] ORDER BY Regimen"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosIconos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
