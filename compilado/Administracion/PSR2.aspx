<%@ Page Title="Administración -> PSR" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="PSR2.aspx.vb" Inherits="Districell.PSR2" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:Panel ID="PanelImportarPSR" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                   <table style="width: 100%;">
                        <tr>
                        <td class="auto-style28" style="text-align: center; width: 74px;" rowspan="2">
                            <asp:ImageButton ID="ImgBExportExcel" runat="server" Height="60px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar PSR a Excel" Width="60px" />
                        </td>
                            <td class="auto-style28" colspan="4" style="text-align: left; height: 21px; ">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Seleccione el archivo de PSR a Importar (.csv)"></asp:Label>
                            </td>
                    </tr>
                        <tr>
                            <td class="auto-style28" style="text-align: right; height: 47px; width: 214px;">
                                <asp:RadioButton ID="rbPuntosSIM" runat="server" AutoPostBack="True" CausesValidation="True" Checked="True" GroupName="Archivo" Text="PSR Agencia" ValidationGroup="Archivo" />                            
                                <asp:RadioButton ID="rbFrecuenciasPSR" runat="server" AutoPostBack="True" CausesValidation="True" GroupName="Archivo" Text="PSR Frecuencia" ValidationGroup="Archivo" Visible="False" />
                            </td>
                            <td style="width: 13px">
                                <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="20px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="500px" />
                            </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Subir Archivo PSR" Width="50px" />
                                &nbsp; </td>
                            <td class="auto-style20" style="height: 47px">
                                &nbsp;</td>
                        </tr>
                    <tr>
                        <td colspan="5">
                            <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    </table>
                </asp:Panel>

<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel3">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Button ID="cmdProcesar" runat="server" cssclass="button" Enabled="False" Text="Procesar Archivo Manualmente" Width="900px" />
                    </td>
                </tr>
            </table>   
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>      
            <asp:Panel ID="panelExpandPSR" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver los PSR
                                            <asp:Label ID="textLabelPSR" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1PSR" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelPSR" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="241px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                    <tr>
                    <td style="width: 45px">
                        <asp:Label ID="lblKeyword" runat="server" Text="Campo"></asp:Label>
                        </td>
                        <td style="width: 203px">
                            <asp:DropDownList ID="DropDownListCampos" runat="server" AppendDataBoundItems="True" Width="200px">
                                <asp:ListItem>Todos</asp:ListItem>
                                <asp:ListItem>Código PSR</asp:ListItem>
                                <asp:ListItem>Nombre PSR</asp:ListItem>
                                <asp:ListItem>Calle</asp:ListItem>
                                <asp:ListItem>Localidad</asp:ListItem>
                                <asp:ListItem>Provincia</asp:ListItem>
                                <asp:ListItem>Cód. Postal</asp:ListItem>
                                <asp:ListItem>Pop</asp:ListItem>
                                <asp:ListItem>Frecuencia</asp:ListItem>
                                <asp:ListItem>Rubro</asp:ListItem>
                                <asp:ListItem>Territorio</asp:ListItem>
                                <asp:ListItem>Visita</asp:ListItem>
                                <asp:ListItem>Caminante</asp:ListItem>
                                <asp:ListItem>Supervisor</asp:ListItem>
                                <asp:ListItem>Activo(SI/NO)</asp:ListItem>
                                <asp:ListItem>NroPOS</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 17px; text-align: center;">                            
                        <asp:Label ID="Label8" runat="server" Text="="></asp:Label>
                        </td>
                        <td style="width: 130px; margin-left: 40px;">
                        <asp:TextBox ID="txtDato" runat="server"></asp:TextBox>
                        </td>
                        <td style="width: 24px">
                            <asp:ImageButton ID="ImgBConsulta" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td style="width: 25px">
                            <asp:ImageButton ID="ImgBTodosPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
                        </td>
                        <td style="width: 57px">
                            <asp:Label ID="Label10" runat="server" Text="Consulta"></asp:Label>
                        </td>
                        <td style="width: 37px">
                            <asp:Label ID="lblTotalConsulta" runat="server" Text="0"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    </table>
                    <table style="width: 100%; height: 214px;">
                    <tr>
                    <td colspan="2">
                    <asp:Panel ID="PanelGrillaPSR" runat="server" Height="206px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" >
                    <asp:GridView ID="GridViewDatosPSR" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosPSR" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idPSR" ShowHeaderWhenEmpty="True" >
                                        <Columns>
                                            <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                            <asp:BoundField DataField="idPSR" HeaderText="idPSR" InsertVisible="False" Visible="False" />                                          
                                            <asp:BoundField DataField="CodigoPSR" HeaderText="Código PSR" SortExpression="CodigoPSR" />
                                            <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" />
                                            <asp:BoundField DataField="Activo" HeaderText="Activo" SortExpression="Activo" />
                                            <asp:BoundField DataField="Actualizacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Actualización" SortExpression="Actualizacion" />
                                            <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                            <asp:BoundField DataField="Calle" HeaderText="Calle" SortExpression="Calle" />
                                            <asp:BoundField DataField="Altura" HeaderText="Altura" SortExpression="Altura" />
                                            <asp:BoundField DataField="Localidad" HeaderText="Localidad" SortExpression="Localidad" />
                                            <asp:BoundField DataField="Provincia" HeaderText="Provincia" SortExpression="Provincia" />
                                            <asp:BoundField DataField="CodigoPostal" HeaderText="Cód.Postal" SortExpression="CodigoPostal" />
                                            <asp:BoundField DataField="Detalle" HeaderText="Detalle" SortExpression="Detalle" />
                                            <asp:BoundField DataField="Observacion" HeaderText="Observacion" SortExpression="Observacion" />
                                            <asp:BoundField DataField="FechaCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha Creación" SortExpression="FechaCreacion" />
                                            <asp:BoundField DataField="MaterialPop" HeaderText="Modalidad de Pago" SortExpression="MaterialPop" />
                                            <asp:BoundField DataField="Frecuencia" HeaderText="Frecuencia" SortExpression="Frecuencia" />
                                            <asp:BoundField DataField="Rubro" HeaderText="Rubro" SortExpression="Rubro" />
                                            <asp:BoundField DataField="NroPOS" HeaderText="NroPOS" SortExpression="NroPOS" />
                                            <asp:BoundField DataField="Territorio" HeaderText="Territorio" SortExpression="Territorio" />
                                            <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                            <asp:BoundField DataField="UltimaVisita" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ultima Visita" SortExpression="UltimaVisita" />
                                            <asp:BoundField DataField="SIMsEntregadas" HeaderText="SIMs Entregadas" SortExpression="SIMsEntregadas" />
                                            <asp:BoundField DataField="ProximaVisita" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Próxima Visita" SortExpression="ProximaVisita" />
                                            <asp:BoundField DataField="Supervisor" HeaderText="Supervisor" SortExpression="Supervisor" />
                                            <asp:BoundField DataField="Contacto" HeaderText="Contacto" SortExpression="Contacto" />
                                            <asp:BoundField DataField="CelContacto" HeaderText="Cel.Contacto" SortExpression="CelContacto" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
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
            <asp:CollapsiblePanelExtender ID="PanelPSR_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelPSR" CollapseControlID="panelExpandPSR" 
                Collapsed="True" ExpandControlID="panelExpandPSR" 
                ExpandedSize="250" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1PSR" TextLabelID="textLabelCajas">
                        </asp:CollapsiblePanelExtender>
            <input id="hidepath" runat="server" type="hidden" />
            <input id="hideTotalPSR" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hidebuscar" runat="server" type="hidden" />                      
            </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="cmdProcesar" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgBConsulta" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgBTodosPSR" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgBGuardarPSR" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="GridViewDatosPSR" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarPSR" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Producto seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" Visible="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessagePSR" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMPSR" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Código PSR"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtCodigoPSR" runat="server" AutoPostBack="True" Width="150px" OnTextChanged="txtCodigoPSR_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodigoPSR_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCodigoPSR">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label2" runat="server" Text="Nombre PSR"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtnombrePSR" runat="server" Width="400px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label43" runat="server" Text="Actualización"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtActualizacion" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False"></asp:TextBox>
                            <asp:CalendarExtender ID="txtActualizacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtActualizacion">
                            </asp:CalendarExtender>
                        </td>
                    </tr>                  
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="Calle"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCalle" runat="server" Width="250px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label12" runat="server" Text="Altura"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAltura" runat="server" Width="120px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="Localidad"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLocalidad" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label14" runat="server" Text="Provincia"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtProvincia" runat="server" Width="130px">Mendoza</asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label17" runat="server" Text="Cód.Postal"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCodPostal" runat="server" Width="60px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodPostal_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCodPostal">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label20" runat="server" Text="Latitud"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLatitud" runat="server" Width="100px" Wrap="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label21" runat="server" Text="Longitud"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLongitud" runat="server" Width="100px" Wrap="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label33" runat="server" Text="Detalle"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDetalle" runat="server" Width="300px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label34" runat="server" Text="Observación"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtObservacion" runat="server" Width="230px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="POP"></asp:Label>
                        </td>
                        <td style="width: 85px">
                            <asp:RadioButton ID="rbPOPSI" runat="server" Checked="True" GroupName="POP" Text="SI" ValidationGroup="POP" />
                            <asp:RadioButton ID="rbPOPNO" runat="server" GroupName="POP" Text="NO" ValidationGroup="POP" />
                        </td>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="Frecuencia"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListFrecuencia" runat="server" AppendDataBoundItems="True" Width="150px">
                                <asp:ListItem>Semanalmente</asp:ListItem>
                                <asp:ListItem>Quincenalmente</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label15" runat="server" Text="Rubro"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRubro" runat="server" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label19" runat="server" Text="Territorio"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTerritorio" runat="server" Width="180px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label22" runat="server" Text="Supervisor"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtSupervisor" runat="server" Width="180px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="200px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label35" runat="server" Text="Visita"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListVisita" runat="server" AppendDataBoundItems="True" Width="60px">
                                <asp:ListItem>Sel</asp:ListItem>
                                <asp:ListItem>LUN</asp:ListItem>
                                <asp:ListItem>MAR</asp:ListItem>
                                <asp:ListItem>MIE</asp:ListItem>
                                <asp:ListItem>JUE</asp:ListItem>
                                <asp:ListItem>VIE</asp:ListItem>
                                <asp:ListItem>SAB</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label36" runat="server" Text="Creación"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreacion" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtCreacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtCreacion">
                            </asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label29" runat="server" Text="Últ.Visita"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtUltimaVisita" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtUltimaVisita_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtUltimaVisita">
                            </asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label40" runat="server" Text="Hora últ.Visita"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHoraUltimaVisita" runat="server" AutoPostBack="True" Width="80px" DataFormatString="{HH:mm}" TextMode="Time"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label38" runat="server" Text="Próx.Visita"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtProximaVisita" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtProximaVisita_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtProximaVisita">
                            </asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label37" runat="server" Text="Activo"></asp:Label>
                        </td>
                        <td>
                            <asp:RadioButton ID="rbActivoSI" runat="server" Checked="True" GroupName="Activo" Text="SI" ValidationGroup="Activo" />
                            <asp:RadioButton ID="rbActivoNO" runat="server" GroupName="Activo" Text="NO" ValidationGroup="Activo" />
                        </td>
                    </tr>
                </table>     
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label41" runat="server" Text="Últ.Compra"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtUltimaCompra" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtUltimaCompra_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtUltimaCompra">
                            </asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label42" runat="server" Text="Motivo No Compra"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMotivoNoCompra" runat="server" Width="180px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label39" runat="server" Text="Tipo PSR"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTipoPSR" runat="server" Width="120px">PDV+PDA</asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label16" runat="server" Text="Nro.POS"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNroPOS" runat="server" Width="90px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNroPOS_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtNroPOS">
                            </asp:FilteredTextBoxExtender>
                        </td>
                    </tr>
                </table>    
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="Zona"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtZona" runat="server" Width="180px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label23" runat="server" Text="Gte.Regional"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtGerenteRegional" runat="server" Width="200px"></asp:TextBox>
                        </td>                                           
                        <td>
                            <asp:Label ID="Label27" runat="server" Text="Gte.Nacional"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtGerenteNacional" runat="server" Width="200px"></asp:TextBox>
                        </td>
                    </tr>
                </table>  
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 73px">
                            <asp:Label ID="Label9" runat="server" Text="Contacto"></asp:Label>
                        </td>
                        <td style="width: 469px">
                            <asp:TextBox ID="txtContacto" runat="server" Width="350px"></asp:TextBox>
                        </td>
                        <td style="width: 106px">
                            <asp:Label ID="Label18" runat="server" Text="Celular Contacto"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCelContacto" runat="server" Width="150px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCelContacto_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCelContacto">
                            </asp:FilteredTextBoxExtender>
                        </td>    
                    </tr>
               </table>             
            </asp:Panel>
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hidemodificarPSR" runat="server" type="hidden" />
        </ContentTemplate>   
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelInforme" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <table>
                        <tr>
                            <td>
                                <asp:Button ID="cmdInforme" runat="server" cssclass="button" Text="Reporte PSR" Width="911px" Enabled="False" Height="32px" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Width="911px">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="911px" KeepSessionAlive="True" ShowPageNavigationControls="True">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel> 
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
</asp:Content>
