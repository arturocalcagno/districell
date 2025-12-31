<%@ Page Title="Operaciones -> Cerrar H.Rutas" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="CerrarHrutasOld.aspx.vb" Inherits="Districell.CerrarHrutasOld" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>  
    <script type="text/javascript">
    function checkDate(sender,args)
    {
        if (sender._selectedDate > new Date())
        {
             alert("No puede seleccionar una fecha superior a la actual!");
             sender._selectedDate = new Date(); 
             // set the date back to the current date
             sender._textbox.set_Value(sender._selectedDate.format(sender._format))
        }
    }
    </script>
    <asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanelPagosHruta">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
    
    <asp:Panel ID="PanelEncabezadoDepositosPendientes" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Hojas de Ruta Abiertas ¡¡¡ ATENCIÓN: UTILIZAR ÚNICAMENTE EN CASO DE PROBLEMAS CON LA APP MÓVIL DEL CAMINANTE !!!</td>
                        </tr>
                    </table>
            </asp:Panel>       
     <asp:UpdatePanel ID="UpdatePanelDepositos" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelGrillaHrutas" runat="server" BorderStyle="Groove" BorderWidth="1px" Visible="True" Height="150px" ScrollBars="Vertical" Width="911px">
                    <asp:GridView ID="GridViewDatosHrutas" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosHrutas" GridLines="Vertical" Height="34px" Width="870px" DataKeyNames="idHruta" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelidHruta" runat="server" Text='<%# Eval("idHruta")%>' Visible="False"></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />                                           
                                            <asp:BoundField DataField="Hruta" HeaderText="Hoja de Ruta" SortExpression="Hruta" /> 
                                            <asp:BoundField DataField="Fecha" HeaderText="Fecha H.Ruta" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}"/> 
                                            <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
                                            <asp:BoundField DataField="Cobrado" HeaderText="Cobrado" SortExpression="Cobrado" />                                                                                                                                                                                                  
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>                               
            <input id="hideidDeposito" runat="server" type="hidden" />     
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideCelular" runat="server" type="hidden" />
            <input id="hideFechaHruta" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>     
     <asp:UpdatePanel ID="UpdatePanelPagosHruta" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="PanelDetallePagos" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Detalle Pagos Hoja de Ruta Seleccionada
                            </td>
                            <td align="left" class="auto-style46">
                                <asp:Button ID="cmdEliminarHruta" runat="server" CssClass="button" Height="24px" OnClientClick="return confirm('¿Está seguro que desea Eliminar la Hoja de Ruta?');this.disabled=true" Text="Eliminar H.Ruta" Width="110px" Enabled="False" />
                            </td>
                            <td align="left" class="auto-style46">
                                <asp:Label ID="labelMessageHruta" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                            </td>
                        </tr>
                    </table>
            </asp:Panel> 
                <asp:Panel ID="PanelPagosHruta" runat="server" Visible="False" Width="911" BorderStyle="Groove" BorderWidth="1px">                                           
                    <asp:GridView ID="GridViewDatosPagosHruta" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosPagosHruta" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idSelloutMovimiento" >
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
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hidecelcaminante" runat="server" type="hidden" />
            <input id="hideindice" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento8" runat="server" type="hidden" />
            <input id="hidetransaccion" runat="server" type="hidden" />
            <input id="hideidHruta" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="Panel3" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos Hoja de Ruta (Ingresados en la App)
                            </td>
                        </tr>
                    </table>
            </asp:Panel> 
    <asp:UpdatePanel ID="UpdatePanelTickets" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelTickets" runat="server" Visible="False" Width="911px" Height="137px" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosTickets" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosTickets" GridLines="Vertical" Height="34px" Width="870px" DataKeyNames="idDepositoTicket" >
                                        <Columns>
                                            <asp:BoundField DataField="idDepositoTicket" HeaderText="idDepositoTicket" SortExpression="idDepositoTicket" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Depósito" HeaderStyle-Width="150px" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" HeaderStyle-Width="200px" SortExpression="Banco" /> 
                                            <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />                                         
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" HeaderStyle-Width="150px" SortExpression="MontoDeposito" />                                                                                                                                                            
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>  
                    </asp:Panel>
                </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="Panel4" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Agregar Depósitos Hoja de Ruta
                            </td>
                        </tr>
                    </table>
            </asp:Panel>  
    <asp:UpdatePanel ID="UpdatePanelAgregarDepositos" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="PanelAgregarDepositos" runat="server" Visible="False" Width="911px" Height="60px" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label16" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFechaDepositoNuevo" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDepositoNuevo_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDepositoNuevo" OnClientDateSelectionChanged="checkDate"/>
                        </td>
                        <td>
                            <asp:Label ID="Label28" runat="server" Text="Banco"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DdlBancosDepositoNuevo" runat="server" DataSourceID="SqlDataSourceDatosBancos" DataTextField="Banco" DataValueField="idBanco" AppendDataBoundItems="true"></asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label29" runat="server" Text="Transacción"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox runat="server" ID="txtTransaccionDepositoNuevo" Width="260px"/>
                        </td>
                        <td>
                            <asp:Label ID="Label30" runat="server" Text="Monto"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox runat="server" ID="txtMontoDepositoNuevo" Width="100px"/>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtMontoDepositoNuevo" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtMontoDepositoNuevo"></asp:FilteredTextBoxExtender> 
                        </td>
                        <td>
                            <asp:Button ID="cmdAgregarDepositoNuevo" runat="server" CssClass="button" Enabled="True" Height="24px" OnClientClick="return confirm('¿Está seguro que desea Agregar un Depósito?');this.disabled=true" Text="Agregar" Width="80px" />
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="labelMessageDeposito" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="Panel1" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos Hoja de Ruta
                            </td>
                        </tr>
                    </table>
            </asp:Panel>  
    <asp:UpdatePanel ID="UpdatePanelTicketsConfirmacion" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelTicketsConfirmacion" runat="server" Visible="False" Width="911px" Height="257px" BorderStyle="Groove" BorderWidth="1px">
                    <asp:Panel ID="PanelGridViewConfirmacion" runat="server" Width="908px" Height="167px" BorderStyle="Groove" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosTicketsConfirmacion" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idDepositoTicketConfirmacion"
                                       DataSourceID="SqlDataSourceDatosTicketsConfirmacion" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="30px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="870px" >
                                        <Columns>                                            
                                            <%--<asp:CommandField ButtonType="Image" CancelImageUrl="~/Images/Icons/undo.png" EditImageUrl="~/Images/Icons/pencil.png" ShowEditButton="True" UpdateImageUrl="~/Images/Icons/aceptar.png"/>--%>
                                            <asp:BoundField DataField="idDepositoTicketConfirmacion" HeaderText="idDepositoTicketConfirmacion" SortExpression="idDepositoTicketConfirmacion" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                            <asp:CommandField ButtonType="Image" DeleteImageUrl="~/Images/Icons/menos.png" ShowDeleteButton="True" />
                                             <asp:TemplateField HeaderText="Fecha Depósito" SortExpression="FechaDeposito">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="FechaDeposito" Text='<%# Eval("FechaDeposito", "{0:dd/MM/yyyy}")%>' Width="100px" />
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:TextBox runat="server" ID="txtFechaDeposito" Text='<%#Eval("FechaDeposito", "{0:dd/MM/yyyy}")%>' Width="100px" />
                                                            <asp:CalendarExtender ID="txtFechaDeposito_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDeposito" OnClientDateSelectionChanged="checkDate" >
                                                            </asp:CalendarExtender> 
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Banco" HeaderStyle-Width="200px" SortExpression="Banco">
                                                <EditItemTemplate>
                                                            <asp:DropDownList ID="DdlBancos" runat="server" DataSourceID="SqlDataSourceDatosBancos" DataTextField="Banco" DataValueField="idBanco" SelectedValue='<%# Bind("idBanco")%>' AppendDataBoundItems="true">
                                                            </asp:DropDownList>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                            <asp:Label ID="lblBanco" runat="server" Text='<%# Bind("Banco")%>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="100px" />
                                            </asp:TemplateField>   
                                             <asp:TemplateField HeaderText="Transacción" SortExpression="Transaccion">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="Transaccion" Text='<%# Eval("Transaccion")%>' Width="260px"/>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:TextBox runat="server" ID="txtTransaccion" Text='<%#Eval("Transaccion")%>' Width="260px"/>
                                                            <%--<asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtTransaccion" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtTransaccion">
                                                            </asp:FilteredTextBoxExtender>--%> 
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Monto" HeaderStyle-Width="150px" SortExpression="MontoDeposito">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="MontoDeposito" Text='<%# Eval("MontoDeposito")%>' Width="100px"/>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:TextBox runat="server" ID="txtMontoDeposito" Text='<%#Eval("MontoDeposito")%>' Width="100px"/>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtMontoDeposito" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtMontoDeposito">
                                                            </asp:FilteredTextBoxExtender> 
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>

                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>    
                       </asp:Panel>
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <%--<asp:Button ID="cmdEliminarDeposito" runat="server" CssClass="button" Enabled="False" onclick="cmdEliminarDeposito_Click" Height="24px" OnClientClick="if (confirm('¿Está seguro que desea Eliminar el Comprobante Seleccionado?')) {this.disabled=true;} else {return false;}" Text="Eliminar" Width="100px" />--%>
                                <asp:Button ID="cmdEliminarDeposito" runat="server" CssClass="button" Enabled="False" Height="24px" Text="Eliminar Depósito" OnClientClick="return confirm('¿Está seguro que desea Eliminar el Comprobante Seleccionado?');this.disabled=true" Width="120px" Visible="False" />
                            </td>
                            <td>
                                <asp:Label ID="Label25" runat="server" Text="Total $"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDeuda" runat="server" Enabled="False" Width="80px">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtDeuda_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtDeuda" ValidChars="," />
                            </td>
                            <td>
                                <asp:Label ID="Label27" runat="server" Text="Depósitos $"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDepositos" runat="server" Enabled="False" Width="80px">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtDepositos_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtDepositos" ValidChars="," />
                            </td>
                            <td>
                                <asp:Label ID="Label26" runat="server" Text="Diferencia $"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDiferencia" runat="server" Enabled="False" Width="80px">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtDiferencia_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtDiferencia" ValidChars="," />
                            </td>
                            <td>
                                <asp:Button ID="cmdCerrarHruta" runat="server" CssClass="button" Enabled="False" Height="24px" Text="Cerrar H.Ruta" OnClientClick="return confirm('¿Está seguro que desea Cerrar la Hoja de Ruta?');this.disabled=true" Width="110px" />
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                    </table>
                    <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label21" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td style="width: 74px">
                            <asp:TextBox ID="txtFechaDeposito" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDeposito_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDeposito">
                            </asp:CalendarExtender>
                        </td>
                        <td style="width: 28px">
                            <asp:Label ID="Label22" runat="server" Text="Hora"></asp:Label>
                        </td>
                        <td style="width: 75px">
                            <asp:TextBox ID="txtHoraDeposito" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label20" runat="server" Text="Transacción N°"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOperacion" runat="server" Enabled="False" Width="500px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                </asp:Panel>     
            <input id="hideidDepositoTicketConfirmacion" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosHrutas" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT * FROM Vista_HojasdeRutaResumen WHERE Estado = 'Abierta' ORDER BY Caminante, Fecha"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTickets" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTicketsConfirmacion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPagosHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBancos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT idBanco, Banco FROM Bancos ORDER BY Banco"></asp:SqlDataSource>
 </asp:Content>
