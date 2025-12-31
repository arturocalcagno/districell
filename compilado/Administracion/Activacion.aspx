<%@ Page Title="Operaciones -> Activación" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Activacion.aspx.vb" Inherits="Districell.Activacion" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>     
    <script>
        function CopyToClipboard() {
            var email = document.getElementById('<%=txtArchivoActivacion.ClientID%>');
            var emailValue = email.value;
            //copy to clipboard
            window.clipboardData.setData('Text', emailValue);
        }

</script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PanelEncabezado" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Cód. área"></asp:Label>
                        </td>
                        <td style="width: 150px">
                        <asp:DropDownList ID="DropDownListBloques" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosBloques" DataTextField="CodigoArea" DataValueField="idBloque" Width="150px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Entidad"></asp:Label>
                        </td>
                        <td style="width: 155px">
                            <asp:TextBox ID="txtEntidad" runat="server">32140</asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="POS"></asp:Label>
                        </td>
                        <td style="width: 159px">
                            <asp:TextBox ID="txtPOS" runat="server">D1</asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="DNI"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDNI" runat="server">33333333</asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="labelMessageActivacion" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                        <td colspan="4">
                            
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="panelExpandCajas" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver las Cajas sin activar
                                            <asp:Label ID="textLabelCajas" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Cajas" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelCajas" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="150px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                    <tr>
                    <td style="width: 36px">
                    </td>
                        <td style="width: 31px">
                            <asp:ImageButton ID="ImgBTodas" runat="server" Height="20px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Seleccionar Todas" Width="20px" />
                        </td>
                        <td style="width: 73px">
                            <asp:ImageButton ID="ImgBNinguna" runat="server" Height="20px" ImageUrl="~/Images/Icons/cancelarChico.png" ToolTip="Destildar Selección" Width="20px" />
                        </td>
                        <td style="width: 205px">
                            <asp:ImageButton ID="ImgBAgregarCajas" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar Cajas" Width="20px" />
                        </td>
                        <td style="width: 101px">
                            <asp:Label ID="lblKeyword" runat="server" Text="Cajas sin Activar"></asp:Label>
                        </td>
                        <td style="width: 216px">
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListCajas" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListCajas" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosListaCajas" DataTextField="Caja" DataValueField="idCaja" Width="200px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>                     
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBAgregarListaCajas" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar Cajas" Width="20px" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessagePendientes" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    </table>
                    <table style="width: 100%; height: 214px;">
                    <tr>
                    <td colspan="2">
                    <asp:Panel ID="PanelGrillaCajas" runat="server" Height="206px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" >
                    <asp:GridView ID="GridViewDatosCajas" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosCajas" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idCaja" ShowHeaderWhenEmpty="True" AllowSorting="True" >
                                        <Columns>
                                            <asp:BoundField DataField="idCaja" HeaderText="idCaja" InsertVisible="False" Visible="False" />
                                            <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkCaja" runat="server" />
                                                    </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="FechaRecepcion" HeaderText="Fecha Recepción" SortExpression="FechaRecepcion" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Caja" HeaderText="NSE Caja" SortExpression="Caja" />
                                            <asp:BoundField DataField="PrimerNSE" HeaderText="Primer NSE" SortExpression="PrimerNSE" />
                                            <asp:BoundField DataField="UltimoNSE" HeaderText="Ultimo NSE" SortExpression="UltimoNSE" />
                                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="Cantidad" />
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
            <asp:CollapsiblePanelExtender ID="PanelCajas_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelCajas" CollapseControlID="panelExpandCajas" 
                Collapsed="True" ExpandControlID="panelExpandCajas" 
                ExpandedSize="250" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Cajas" TextLabelID="textLabelCajas">
                        </asp:CollapsiblePanelExtender>
            <br>
            <asp:Panel ID="panelExpandNSE" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver las SIMs rechazadas para reintentar activar
                                            <asp:Label ID="textLabelNSE" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1NSE" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>
                <asp:Panel ID="PanelNSE" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="150px" Width="911px">
                    <table style="width: 100%;">
                    <tr>
                    <td style="width: 66px">
                    </td>
                        <td style="width: 220px">
                            <asp:CheckBox ID="chkTodosNSE" runat="server" AutoPostBack="True" Font-Bold="True" Text="Todas / Ninguna" ToolTip="Seleccionar todas / ninguna de las SIMs" />
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBAgregarNSE" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar SIMs" Width="20px" />
                        </td>
                    </tr>
                    </table>
                    <table style="width: 100%; height: 214px;">
                    <tr>
                    <td>
                    <asp:Panel ID="PanelGrillaNSE" runat="server" Height="206px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" >
                    <asp:GridView ID="GridViewDatosNSE" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosNSE" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idNSE" ShowHeaderWhenEmpty="True" >
                                        <Columns>                                           
                                            <asp:BoundField DataField="idNSE" HeaderText="idNSE" InsertVisible="False" Visible="False" />
                                            <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkNSE" runat="server" />
                                                    </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="NSE" HeaderText="NSE" SortExpression="NSE" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
                </table>
                </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelNSE_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelNSE" CollapseControlID="panelExpandNSE" 
                Collapsed="True" ExpandControlID="panelExpandNSE" 
                ExpandedSize="250" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1NSE" TextLabelID="textLabelNSE">
                        </asp:CollapsiblePanelExtender>
            <br>
<strong>Datos para activación de SIMs</strong>
            <asp:Panel ID="PanelActivacion" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                <asp:GridView ID="GridViewActivacion" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosActivacion" GridLines="Vertical" Height="34px" Width="851px" ShowHeaderWhenEmpty="True" >
                                        <Columns>
                                            <asp:BoundField DataField="SIM" HeaderText="SIM" SortExpression="SIM" />                                          
                                            <asp:BoundField DataField="SIM_HASTA" HeaderText="SIM_HASTA" SortExpression="SIM_HASTA" />
                                            <asp:BoundField DataField="COD_AREA" HeaderText="COD_AREA" SortExpression="COD_AREA" />
                                            <asp:BoundField DataField="TIPO_DOC" HeaderText="TIPO_DOC" SortExpression="TIPO_DOC" />
                                            <asp:BoundField DataField="NRO_DOC" HeaderText="NRO_DOC" SortExpression="NRO_DOC" />
                                            <asp:BoundField DataField="SEXO" HeaderText="SEXO" SortExpression="SEXO" />
                                            <asp:BoundField DataField="COMPANIA" HeaderText="COMPANIA" SortExpression="COMPANIA" />
                                            <asp:BoundField DataField="ENTIDAD" HeaderText="ENTIDAD" SortExpression="ENTIDAD" />
                                            <asp:BoundField DataField="POS" HeaderText="POS" SortExpression="POS" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                               
            </asp:Panel>    
            <input id="hideidBloque" runat="server" type="hidden" /> 
            <input id="hideidNSE" runat="server" type="hidden" />  
            <input id="hideidCaja" runat="server" type="hidden" /> 
            <input id="hideidCajaddl" runat="server" type="hidden" />   
            <input id="hideTotalActivacion" runat="server" type="hidden" />  
            <input id="hideActivados" runat="server" type="hidden" />  
            <input id="hideNoActivados" runat="server" type="hidden" />
            <input id="hidePortapapeles" runat="server" type="hidden" />
            <input id="hideCodigoArea" runat="server" type="hidden" />
         </ContentTemplate>
    </asp:UpdatePanel>   

<table style="width: 911px;">
                    <tr>
                        <td>
                            <asp:Button ID="cmdGenerarArchivo" runat="server" Text="Generar Archivo Activación" Width="250px" CssClass="button" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtArchivoActivacion" runat="server" Width="200px" Enabled="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBCopiar" OnClientClick="CopyToClipboard()" runat="server" ImageUrl="~/Images/Copy.png" ToolTip="Copiar Nombre de Archivo al Portapapeles" Width="30px" Enabled="False" />
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBDescargarArchivo" runat="server" ImageUrl="~/Images/flechaAbajo.png" ToolTip="Descargar Archivo" Width="30px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Button ID="cmdEliminarDatos" runat="server" OnClientClick="return confirm('¿Está seguro que desea eliminar los datos de Activación ingresados?')" Text="Eliminar Datos" Width="250px" CssClass="button"/>
                        </td>
                    </tr>
                    </table>   
                  
    <br>
        <asp:Panel ID="PanelActivar" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                    <asp:Label ID="Label5" runat="server" Font-Bold="True" 
                        Text="Seleccione el archivo a Importar (.csv) con el resultado de la Activación (Stealth)"></asp:Label>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Label ID="Label68" runat="server" Text="Activación"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaActivacion" runat="server" AutoPostBack="True" ToolTip="Fecha Activación" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaActivacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaActivacion">
                        </asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:Label ID="Label67" runat="server" Text="Archivo"></asp:Label>
                    </td>
                    <td>
                        <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="20px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="400px" />
                    </td>
                    <td>
                        <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Procesar Archivo Activación" Width="50px" />
                    </td>
                </tr>
            </table>        
            <table style="width: 100%;">
                        <tr>
                        <td>
                            <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                            </td>
                    </tr>
                    </table>
                </asp:Panel>
        <asp:SqlDataSource ID="SqlDataSourceDatosCajas" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Cajas] WHERE Activada = 'False' AND EnLote = 'False' ORDER BY FechaRecepcion"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosListaCajas" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Cajas] WHERE Activada = 'False' AND EnLote = 'False' ORDER BY FechaRecepcion"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNSE" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [NSE] WHERE Estado <> 'PENDIENTE' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBloques" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Bloques] ORDER BY CodigoArea"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosActivacion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
