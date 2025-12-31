<%@ Page Title="Operaciones -> Importación" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="ImportacionesSellout.aspx.vb" Inherits="Districell.ImportacionesSellout" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelImportarSellout" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1" Height="90px">
                   <table style="width: 100%; height: 80px;">
                        <tr>
                            <td class="auto-style28" style="text-align: left; height: 21px; " colspan="3">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Seleccione el archivo de Sellout a Importar (.csv)"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style28" style="text-align: left; height: 40px; width: 505px;">
                                <asp:Panel ID="Panel1" runat="server" BorderStyle="Groove" BorderWidth="1px" GroupingText="Pretups">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:RadioButton ID="rbPretups" runat="server" AutoPostBack="True" GroupName="Archivo" Text="Pretups Vta.Caminante" ValidationGroup="Archivo" Checked="True" />
                                            </td>
                                            <td>
                                                <asp:RadioButton ID="rbPretupsITEC" runat="server" AutoPostBack="True" GroupName="Archivo" Text="Itec Vta.Caminante" ValidationGroup="Archivo" Visible="false"/>
                                            </td>
                                            <td><asp:RadioButton ID="rbPretupsPSR" runat="server" AutoPostBack="True" GroupName="Archivo" Text="Pretups Vta.PSR" ValidationGroup="Archivo" /></td>
                                            <td>
                                                <asp:CheckBox ID="chkPretups" runat="server" Checked="False" Text="Diferido" Visible="False" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                            <td class="auto-style28" style="text-align: left; height: 40px; ">
                                <asp:Button ID="cmdGenerarHRutas" runat="server" CssClass="button" Height="24px" OnClientClick="return confirm('¿Está seguro que desea generar Hojas de Ruta del día?')" Text="H.Ruta" ToolTip="Generar H.Rutas del día" Width="63px" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="PanelImportar" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">  
        <table style="width: 100%;">
            <tr>
                <td style="width: 450px">
                    <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="20px" style="margin-left: 0px; margin-right: 6px;" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="400px" />
                </td>
                <td style="width: 53px">
                    <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Subir Archivo Sellout" Width="50px" />
                </td>
                <td>
                    <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>      
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandAcreditacion" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Clic aquí para ver los Movimientos de Sellout
                                            <asp:Label ID="textLabelAcreditacion" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1Acreditacion" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelAcreditacion" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="340px" Wrap="False">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 59px">
                        <asp:Label ID="lblKeyword1" runat="server" Text="Desde"></asp:Label>
                    </td>
                    <td style="width: 86px">
                        <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                        </asp:CalendarExtender>
                    </td>
                    <td style="width: 62px">
                        <asp:Label ID="lblKeyword2" runat="server" Text="Hasta"></asp:Label>
                    </td>
                    <td style="width: 95px">
                        <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                        </asp:CalendarExtender>
                    </td>
                    <td style="width: 64px">
                        <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="idPersonal" Width="430px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBBuscarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                    <td style="text-align: center">
                        <asp:Label ID="Label4" runat="server" style="text-align: center" Text="Total"></asp:Label>
                    </td>
                    <td style="text-align: center">
                        <asp:TextBox ID="txtTotalConsultaAcreditacion" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 59px">&nbsp;</td>
                    <td style="width: 86px">&nbsp;</td>
                    <td style="width: 62px">
                        <asp:Label ID="lblKeyword" runat="server" Text="PSR"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPSR" runat="server" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar" Width="140px"></asp:TextBox>
                    </td>
                    <td style="width: 208px">
                        <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="idPSR" Width="210px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                        <asp:ListSearchExtender ID="DropDownListPSRFiltro_ListSearchExtender" runat="server" PromptText="" QueryPattern="Contains" TargetControlID="DropDownListPSRFiltro">
                        </asp:ListSearchExtender>
                        r
                    </td>
                    <td>
                        <asp:Label ID="lblKeyword0" runat="server" Text="Concepto"></asp:Label>
                    </td>
                    <td style="width: 216px">
                        <asp:DropDownList ID="DropDownListConceptosFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosConceptosFiltro" DataTextField="Descripcion" DataValueField="Concepto" Width="160px">
                            <asp:ListItem>Todos (1-4-9)</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBTodosAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Todos" Width="20px" />
                    </td>
                    <td colspan="2" style="text-align: center">
                        <asp:Button ID="cmdEliminarSeleccion" runat="server" CssClass="button" Enabled="False" Height="24px" OnClientClick="return confirm('¿Está seguro que desea eliminar las Operaciones Seleccionadas?')" Text="Eliminar" ToolTip="Elimina las Selecciones" Width="63px" />
                    </td>
                </tr>
            </table>  
                <table style="width: 100%; height: 289px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaAcreditacion" runat="server" Height="273px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosAcreditacion" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosAcreditacion" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idSelloutMovimiento" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="False" HorizontalAlign="Left" visible="false">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" SortExpression="idSelloutMovimiento" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:TemplateField HeaderText="Sel.">
                                             <ItemTemplate>
                                                  <asp:CheckBox ID="chkMovimiento" runat="server" />
                                             </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" /> 
                                        <asp:BoundField DataField="Concepto" HeaderText="Concepto" SortExpression="Concepto" />                        
                                        <asp:BoundField DataField="SelloutConcepto" HeaderText="Detalle" SortExpression="Detalle" />
                                        <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="CelCaminante" HeaderText="Cel.Caminante" SortExpression="CelCaminante" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="NroPosPSR" HeaderText="Pos PSR" SortExpression="NroPosPSR" />
                                        <asp:BoundField DataField="NIM" HeaderText="NIM" SortExpression="NIM" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                                <asp:GridView ID="GridViewDatos6" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatos6" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idSelloutMovimiento6" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="False" HorizontalAlign="Left" visible="false">
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimiento6" HeaderText="idSelloutMovimiento6" SortExpression="idSelloutMovimiento6" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" /> 
                                        <asp:BoundField DataField="Concepto" HeaderText="Concepto" SortExpression="Concepto" />                        
                                        <asp:BoundField DataField="SelloutConcepto" HeaderText="Detalle" SortExpression="Detalle" />
                                        <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="CelCaminante" HeaderText="Cel.Caminante" SortExpression="CelCaminante" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="NroPosPSR" HeaderText="Pos PSR" SortExpression="NroPosPSR" />
                                        <asp:BoundField DataField="NIM" HeaderText="NIM" SortExpression="NIM" />
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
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
            </asp:Panel>  
            <asp:CollapsiblePanelExtender ID="PanelAcreditacion_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelAcreditacion" CollapseControlID="panelExpandAcreditacion" 
                Collapsed="True" ExpandControlID="panelExpandAcreditacion" 
                ExpandedSize="360" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Acreditacion" TextLabelID="textLabelAcreditacion">
            </asp:CollapsiblePanelExtender>  
            </ContentTemplate>
    </asp:UpdatePanel>   
     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>                    
            <asp:Panel ID="PanelControles" runat="server" Width="911px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBGuardarMovimientos" runat="server" Enabled="False" Height="20px" ImageUrl="~/Images/Icons/Function.png" ToolTip="Guardar Movimientos Grilla" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBModificarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;&nbsp;<asp:ImageButton ID="ImgBEliminarAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar la Acreditación seleccionada?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageAcreditacion" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMAcreditacion" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="911px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30" style="width: 47px">
                            <asp:Label ID="Label16" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td class="auto-style25" style="width: 71px">
                            <asp:TextBox ID="txtFecha" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFecha">
                        </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25" style="width: 36px">
                            <asp:Label ID="Label17" runat="server" Text="Hora"></asp:Label>
                        </td>
                        <td class="auto-style25" style="width: 98px">
                            <asp:TextBox ID="txtHora" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False"></asp:TextBox>                           
                        </td>
                        <td class="auto-style25" style="width: 64px">
                            <asp:Label ID="Label15" runat="server" Text="Concepto"></asp:Label>
                        </td>
                        <td class="auto-style25" style="width: 206px">
                            <asp:DropDownList ID="DropDownListConceptos" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosConceptos" DataTextField="Descripcion" Width="180px" DataValueField="Concepto" Enabled="False">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Monto"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtMonto" runat="server" Width="50px">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtMonto_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtMonto" ValidChars=","></asp:FilteredTextBoxExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label1" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="200px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>                  
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label18" runat="server" Text="PSR"></asp:Label>
                        </td>
                        <td>
                             <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSR" PromptText="" QueryPattern="Contains" ></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListPSR" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSR" DataTextField="DetallePSR" DataValueField="idPSR" Width="200px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label19" runat="server" Text="NIM"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNIM" runat="server" AutoPostBack="True" Width="140px" Enabled="False" ></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNIM_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtNIM">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label20" runat="server" Text="Observaciones"></asp:Label>
                        </td>
                        <td style="width: 379px">
                            <asp:TextBox ID="txtObservaciones" runat="server" Width="230px"></asp:TextBox>
                            <asp:RadioButton ID="rbincobrabilidad" runat="server" GroupName="Concepto4" Visible="False" ValidationGroup="Concepto4" Checked="True" Text="Incobrabilidad" AutoPostBack="True" CausesValidation="True" />
                            <asp:RadioButton ID="rbextraccionsaldo" runat="server" Text="Extracción de saldo" AutoPostBack="True" CausesValidation="True" GroupName="Concepto4" ValidationGroup="Concepto4" Visible="False" />
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelMovimientos" runat="server" Visible="False">
                    <asp:GridView ID="GridViewDatosMasivos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMasivos" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idSelloutMovimientoTMP" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutMovimientoTMP" HeaderText="idSelloutMovimientoTMP" SortExpression="idSelloutMovimiento" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Concepto" HeaderText="" SortExpression="Concepto" />                        
                                        <asp:BoundField DataField="SelloutConcepto" HeaderText="Concepto" SortExpression="Detalle" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
                                        <asp:BoundField DataField="Celular" HeaderText="Celular" SortExpression="Celular" />                                       
                                        <asp:TemplateField HeaderText="PSR" SortExpression="idPSR">
                                            <ItemTemplate>
                                                <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="idPSR" PromptText="" QueryPattern="Contains" ></asp:ListSearchExtender>
                                                <asp:DropDownList ID="idPSR" runat="server" DataSourceID="SqlDataSourceDatosPSRTMP" DataTextField="DetallePSR" DataValueField="idPSR" SelectedValue='<%# Bind("idPSR")%>' AppendDataBoundItems="true">
                                                    <asp:ListItem  Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Importe">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtImporteMovimiento" runat="server" Text='<%#Eval("Importe")%>' Width="50px" ></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtImporteMovimiento">
                                                    </asp:FilteredTextBoxExtender> 
                                                </ItemTemplate>   
                                        </asp:TemplateField> 
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                </asp:Panel>
            </asp:Panel> 
            <asp:Button ID="cmdAgregarDepositos" runat="server" CssClass="button" Height="24px" OnClientClick="return confirm('¿Está seguro que desea validar Depósitos de Ajustes?')" Text="Depósitos Ajustes" ToolTip="Procesa los depósitos de los ajustes" Width="121px" Visible="False" />                      
            <input id="hidepath" runat="server" type="hidden" />
            <input id="hideTotalSellout" runat="server" type="hidden" />
            <input id="hidearchivo" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento8" runat="server" type="hidden" />
            <input id="hideConcepto" runat="server" type="hidden" />
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideidCaminanteFiltro" runat="server" type="hidden" />
            <input id="hideidCaminanteConsulta" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hideidPSRFiltro" runat="server" type="hidden" />
            <input id="hidemodificar" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hidecelcaminante" runat="server" type="hidden" />
            <input id="hidenropos" runat="server" type="hidden" />
            <input id="hideindice" runat="server" type="hidden" />
            <input id="hideMontoAnterior" runat="server" type="hidden" />
            <input id="hideDeposito" runat="server" type="hidden" />
            <input id="hideidCaminanteSellout" runat="server" type="hidden" />
            <input id="hideSaldoAnterior" runat="server" type="hidden" />
            <input id="hideConceptoFiltro" runat="server" type="hidden" />
            <input id="hideconsulta" runat="server" type="hidden" />
            <input id="hideusuario" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
         ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosAcreditacion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatos6" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosMasivos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosConceptos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT Concepto, Descripcion FROM [Vista_SelloutConceptos] ORDER BY Concepto"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosConceptosFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT Concepto, Descripcion FROM [Vista_SelloutConceptos] ORDER BY Concepto"></asp:SqlDataSource> 
       <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRTMP" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
</asp:Content>
