<%@ Page Title="Operaciones -> Depósitos App" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="DepositosApp.aspx.vb" Inherits="Districell.DepositosApp" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>            
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoDepositosPendientes" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Confirmación Depósitos de Caminantes
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
            </ContentTemplate>
    </asp:UpdatePanel>   
     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>                    
            <asp:Panel ID="PanelControles" runat="server" Width="911px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 242px">
                            <asp:ImageButton ID="ImgBAgregarDeposito" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarDeposito" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarDeposito" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" OnClientClick="return confirm('¿Está seguro que desea Guardar el Depósito Ingresado?')" ToolTip="Guardar" Width="20px" Enabled="False" Visible="False" />              
                            &nbsp;<asp:Button ID="cmdGuardarDeposito" runat="server" CssClass="button" Height="24px" Text="Confirmar" OnClientClick="this.disabled=true"  UseSubmitBehavior="false" Width="80px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBModificarDeposito" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" Visible="False" />
                            &nbsp;&nbsp;<asp:ImageButton ID="ImgBEliminarDeposito" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Depósito Seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" Visible="False" />
                            &nbsp;<asp:ImageButton ID="ImgBActualizarServicios" runat="server" Height="20px" ImageUrl="~/Images/Icons/Constructor.png" OnClientClick="return confirm('¿Está seguro que desea ACTUALIZAR LOS SERVICIOS?')" ToolTip="Actualizar Servicios" Width="20px" Visible="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageDeposito" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMDeposito" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="911px" Height="303px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30" style="width: 89px">
                            <asp:Label ID="Label1" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" Width="300px" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal">
                            <asp:ListItem>Seleccionar</asp:ListItem>
                        </asp:DropDownList>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label25" runat="server" Text="Transacción N°"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:DropDownList ID="DropDownListTransaccion" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosTransaccion" DataTextField="Detalle" DataValueField="Observaciones" Width="400px" Enabled="False">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>                  
                </table>
                <asp:Panel ID="PanelDatosDeposito" runat="server" BorderStyle="Solid" BorderWidth="1px" GroupingText="Datos Depósito Bancario" Enabled="False">
                <asp:Panel ID="PanelGrillaDepositosPendientes" runat="server" Visible="False" Height="208px" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosDepositosPendientes" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosDepositosPendientes" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idSelloutMovimiento" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelidSelloutMovimiento" runat="server" Text='<%# Eval("idSelloutMovimiento")%>' Visible="False"></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" /> 
                                            <asp:TemplateField HeaderText="Cód.PSR">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelCodigoPSR" runat="server" Text='<%# Eval("CodigoPSR")%>'></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>                                       
                                            <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                            <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" /> 
                                            <asp:BoundField DataField="Observaciones" HeaderText="Transacción" SortExpression="Observaciones" />                                                                                                                                                                         
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>
                    <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label21" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td style="width: 74px">
                            <asp:TextBox ID="txtFechaDeposito" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDeposito_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDeposito">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 28px">
                            <asp:Label ID="Label22" runat="server" Text="Hora"></asp:Label>
                        </td>
                        <td style="width: 75px">
                            <asp:TextBox ID="txtHoraDeposito" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        </td>
                        <td style="width: 50px">
                            <asp:Label ID="Label24" runat="server" Text="Depósito"></asp:Label>
                        </td>
                        <td style="width: 61px">
                            <asp:TextBox ID="txtDeuda" runat="server" Enabled="False" Width="80px">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtDeuda_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtDeuda" ValidChars=",">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label20" runat="server" Text="Transacción N°"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOperacion" runat="server" Width="380px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                </asp:Panel>
            </asp:Panel>                       
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hidemodificarDeposito" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hidecelcaminante" runat="server" type="hidden" />
            <input id="hidenropos" runat="server" type="hidden" />
            <input id="hideindice" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento8" runat="server" type="hidden" />
            <input id="hideidSelloutDeposito" runat="server" type="hidden" />
            <input id="hidetransaccion" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandDepositosConfirmados" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Clic aquí para ver los de los Depósitos Confirmados
                                            <asp:Label ID="LabelDepositosConfirmados" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1DepositosConfirmados" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelDepositosConfirmados" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="320px" Wrap="False">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 89px">
                        <asp:Label ID="lblKeyword1" runat="server" Text="Desde"></asp:Label>
                    </td>
                    <td style="width: 106px">
                        <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                        </asp:CalendarExtender>
                    </td>
                    <td style="width: 106px">
                        <asp:Label ID="lblKeyword2" runat="server" Text="Hasta"></asp:Label>
                    </td>
                    <td style="width: 106px">
                        <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta">
                        </asp:CalendarExtender>
                    </td>
                    <td style="width: 106px">
                        <asp:Label ID="Label3" runat="server" Text="Campo"></asp:Label>
                    </td>
                    <td style="width: 208px">
                        <asp:DropDownList ID="DropDownListSelloutDepositos" runat="server" Width="150px" AppendDataBoundItems="True">
                            <asp:ListItem>Caminante</asp:ListItem>
                            <asp:ListItem Value="CodigoPSR">Código PSR</asp:ListItem>
                            <asp:ListItem Value="Transaccion">Transacción</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 44px">
                        <asp:Label ID="Label6" runat="server" Text="Valor"></asp:Label>
                    </td>
                    <td style="width: 44px">
                        <asp:TextBox ID="txtSelloutDepositos" runat="server" Width="180px"></asp:TextBox>
                    </td>
                    <td style="width: 28px">
                        <asp:ImageButton ID="ImgBBuscarSelloutDepositos" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                    <td style="width: 104px">
                        <asp:Label ID="Label7" runat="server" Text="Total"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotalSelloutDepositos" runat="server" Enabled="False" Width="60px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="11">
                        <asp:Label ID="labelMessageConsulta" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                    </td>
                </tr>
            </table>  
                <table style="width: 100%; height: 289px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaSelloutDepositos" runat="server" Height="273px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Visible="False">
                                <asp:GridView ID="GridViewSelloutDepositos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosSelloutDepositos" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idSelloutDeposito" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idSelloutDeposito" HeaderText="idSelloutDeposito" SortExpression="idSelloutDeposito" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" />
                                        <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="Código PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Observaciones" SortExpression="Observaciones">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservaciones" runat="server" Width="250px" TextMode="MultiLine" style="resize:none;" Rows="2" Text='<%# Bind("Observaciones")%>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha Dep." SortExpression="FechaDeposito" />
                                        <asp:BoundField DataField="HoraDeposito" HeaderText="Hora Dep." SortExpression="HoraDeposito" />
                                        <asp:BoundField DataField="Deposito" HeaderText="Depósito" SortExpression="Deposito" />
                                        <asp:TemplateField HeaderText="Transacción" SortExpression="Transaccion">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTransaccion" runat="server" Width="250px" TextMode="MultiLine" style="resize:none;" Rows="2" Text='<%# Bind("Transaccion")%>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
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
            <asp:CollapsiblePanelExtender ID="CollapsiblePanelDepositosConfirmados" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelDepositosConfirmados" CollapseControlID="panelExpandDepositosConfirmados" 
                Collapsed="True" ExpandControlID="panelExpandDepositosConfirmados" 
                ExpandedSize="330" BehaviorID="cpe2" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1DepositosConfirmados" TextLabelID="textLabelDepositosConfirmados">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDepositosPendientes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '5' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutDepositos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTransaccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') ORDER BY Apellido DESC"></asp:SqlDataSource>
    </asp:Content>
