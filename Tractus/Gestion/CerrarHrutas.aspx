<%@ Page Title="Operaciones -> Cerrar H.Rutas" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="CerrarHrutas.aspx.vb" Inherits="Districell.CerrarHrutas" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>  
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("No puede seleccionar una fecha superior a la actual!");
                sender._selectedDate = new Date();
                // set the date back to the current date
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))
            }
        }
    </script>
<%--    <asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanelDepositos">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>--%>
    
    <asp:Panel ID="PanelEncabezadoDepositosPendientes" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Hojas de Ruta Abiertas ¡¡¡ ATENCIÓN: UTILIZAR ÚNICAMENTE EN CASO DE PROBLEMAS CON LA APP MÓVIL DEL CAMINANTE !!!</td>
                        </tr>
                    </table>
            </asp:Panel>       
     <asp:UpdatePanel ID="UpdatePanelDepositos" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelGrillaHrutas" runat="server" BorderStyle="Groove" BorderWidth="1px" Visible="True" Height="150px" ScrollBars="Vertical" Width="98%">
                    <asp:GridView ID="GridViewDatosHrutas" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosHrutas" GridLines="Vertical" Height="34px" Width="98%" DataKeyNames="idHruta" >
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
    <asp:Panel ID="PanelPagosTransferenciaHruta" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Detalle Pagos por Transferencias PSR
                            </td>
                        </tr>
                    </table>
            </asp:Panel> 
         <asp:UpdatePanel ID="UpdatePanelPagosTransferenciaHruta" runat="server">
        <ContentTemplate>            
                <asp:Panel ID="PanelDatosPagosTransferenciaHruta" runat="server" Visible="False" Width="98%" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto">                                           
                    <asp:GridView ID="GridViewDatosPagosTransferenciaHruta" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosPagosTransferenciaHruta" GridLines="Vertical" Height="34px" Width="98%" DataKeyNames="idSelloutMovimiento" >
                                        <Columns>
                                            <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" SortExpression="idSelloutMovimiento" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True"/>
                                            <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" ReadOnly="True"/> 
                                            <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" ReadOnly="True"/>                     
                                            <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" ReadOnly="True"/>
                                            <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" ReadOnly="True"/>
                                            <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" ReadOnly="True"/>
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Depósito" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True"/>
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="$ Depósito" SortExpression="MontoDeposito" ReadOnly="True"/>                                       
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" ReadOnly="True"/>
                                            <asp:TemplateField HeaderText="Imagen">
                                                <ItemTemplate>
                                                    <input type="button"
                                                        class="btInGrid" value='Imagen'
                                                        onclick='javascript: window.open("/Sellout/FotoTransferencia.aspx?Indice=<%# Eval("idDepositoTicket") %>", "Imagen Transferencia","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>                   
                </asp:Panel>                      
            </ContentTemplate>
    </asp:UpdatePanel>
     <asp:UpdatePanel ID="UpdatePanelDetallePagos" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="PanelDetallePagos" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Detalle Pagos Efectivo Hoja de Ruta Seleccionada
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanelPagosEfectivoHruta" runat="server">
        <ContentTemplate> 
                <asp:Panel ID="PanelPagosEfectivoHruta" runat="server" Visible="False" Width="98%" BorderStyle="Groove" BorderWidth="1px">                                           
                    <asp:GridView ID="GridViewDatosPagosEfectivoHruta" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosPagosEfectivoHruta" GridLines="Vertical" Height="34px" Width="98%" DataKeyNames="idSelloutMovimiento" >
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
    <asp:Panel ID="PanelAgregarPagos" runat="server" Width="98%" CssClass="panel">
            <table style="width: 100%">
                <tr>
                    <td align="left" class="auto-style46">Agregar Pagos Hoja de Ruta
                    </td>
                </tr>
            </table>
    </asp:Panel>  
    <asp:Panel ID="Panel2" runat="server" Width="98%" Height="70px" BorderStyle="Groove" BorderWidth="1px">
        <table style="width: 100%;">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate> 
                            <asp:TextBox ID="txtFechaPago" runat="server" AutoPostBack="True" Enabled="False" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaPago" OnClientDateSelectionChanged="checkDate"/>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 208px">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate> 
                            <asp:DropDownList ID="DropDownListPSR" runat="server" AppendDataBoundItems="True" AutoPostBack="True" Enabled="False" DataSourceID="SqlDataSourceDatosPSR" DataTextField="DetallePSR" DataValueField="idPSR" Width="210px">
                                <asp:ListItem>Seleccione PSR</asp:ListItem>
                            </asp:DropDownList>
                            <asp:ListSearchExtender ID="DropDownListPSR_ListSearchExtender" runat="server" PromptText="" QueryPattern="Contains" TargetControlID="DropDownListPSR">
                            </asp:ListSearchExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Banco"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate> 
                            <asp:DropDownList ID="DropDownListBancosPagos" runat="server" Enabled="False" DataSourceID="SqlDataSourceDatosBancos" DataTextField="Banco" DataValueField="idBanco" AppendDataBoundItems="true"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Transacción"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate> 
                            <asp:TextBox runat="server" ID="txtTransaccionPago" Enabled="False" Width="40px"/>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="$"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="txtMontoPago" Enabled="False" Width="50px"/>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtMontoPago"></asp:FilteredTextBoxExtender> 
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 250px; height: 20px;">
                    <asp:FileUpload ID="AFUploaderPago" runat="server" Height="25px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="220px" />
                </td>
                 <td class="auto-style20" style="height: 20px; width: 100px;">
                     <asp:ImageButton ID="IBProcesarArchivoPago" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Agregar Depósito Pago" Width="50px" />
                 </td>
            </tr>
        </table>
        <table style="width: 100%;">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate> 
                            <asp:Label ID="labelMessagePago" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>                  
        </table>
    </asp:Panel>  
    <asp:Panel ID="Panel3" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos Hoja de Ruta (Ingresados desde la App)
                            </td>
                        </tr>
                    </table>
            </asp:Panel> 
    <asp:UpdatePanel ID="UpdatePanelTickets" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelTickets" runat="server" Visible="False" Width="98%" Height="137px" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosTickets" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosTickets" GridLines="Vertical" Height="34px" Width="98%" DataKeyNames="idDepositoTicketConfirmacion" >
                                        <Columns>
                                            <asp:BoundField DataField="idDepositoTicketConfirmacion" HeaderText="idDepositoTicketConfirmacion" SortExpression="idDepositoTicketConfirmacion" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Depósito" HeaderStyle-Width="150px" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" HeaderStyle-Width="200px" SortExpression="Banco" /> 
                                            <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />                                         
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" HeaderStyle-Width="150px" SortExpression="MontoDeposito" />       
                                            <asp:TemplateField HeaderText="Imagen">
                                                <ItemTemplate>
                                                    <input type="button"
                                                        class="btInGrid" value='Imagen'
                                                        onclick='javascript: window.open("/Sellout/FotoTransferenciaConfirmacion.aspx?Indice=<%# Eval("idDepositoTicketConfirmacion") %>", "Imagen Transferencia","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>  
                    </asp:Panel>
                </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="Panel4" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Agregar Depósitos Hoja de Ruta
                            </td>
                        </tr>
                    </table>
            </asp:Panel>  
            <asp:Panel ID="PanelAgregarDepositos" runat="server" Width="98%" Height="70px" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="FechaDepositoNuevo" runat="server">
                                <ContentTemplate> 
                                    <asp:TextBox ID="txtFechaDepositoNuevo" runat="server" AutoPostBack="True" Enabled="False" Height="15px" Width="80px"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaDepositoNuevo_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDepositoNuevo" OnClientDateSelectionChanged="checkDate"/>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:Label ID="Label28" runat="server" Text="Banco"></asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanelBancosDepositoNuevo" runat="server">
                                <ContentTemplate> 
                                    <asp:DropDownList ID="DdlBancosDepositoNuevo" runat="server" Enabled="False" DataSourceID="SqlDataSourceDatosBancos" DataTextField="Banco" DataValueField="idBanco" AppendDataBoundItems="true"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:Label ID="Label29" runat="server" Text="Transacción"></asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanelTransaccionDepositoNuevo" runat="server">
                                <ContentTemplate> 
                                    <asp:TextBox runat="server" ID="txtTransaccionDepositoNuevo" Enabled="False" Width="50px"/>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:Label ID="Label30" runat="server" Text="$"></asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanelMontoDepositoNuevo" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox runat="server" ID="txtMontoDepositoNuevo" Enabled="False" Width="60px"/>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtMontoDepositoNuevo" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtMontoDepositoNuevo"></asp:FilteredTextBoxExtender> 
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td style="width: 270px; height: 20px;">
                            <asp:FileUpload ID="AFUploader" runat="server" Height="25px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="220px" />
                        </td>
                         <td class="auto-style20" style="height: 20px; width: 100px;">
                             <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Agregar Depósito" Width="50px" />
                         </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanelMessageDeposito" runat="server">
                                <ContentTemplate> 
                                    <asp:Label ID="labelMessageDeposito" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>    
    <asp:Panel ID="PanelDepositosHRuta" runat="server" Width="98%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos Hoja de Ruta (Ingresados en ésta pantalla)
                            </td>
                        </tr>
                    </table>
            </asp:Panel>  
    <asp:UpdatePanel ID="UpdatePanelTicketsConfirmacion" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelTicketsConfirmacion" runat="server" Visible="False" Width="98%" Height="257px" BorderStyle="Groove" BorderWidth="1px">
                    <asp:Panel ID="PanelGridViewConfirmacion" runat="server" Width="98%" Height="167px" BorderStyle="Groove" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosTicketsConfirmacion" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idDepositoTicketConfirmacion"
                                       DataSourceID="SqlDataSourceDatosTicketsConfirmacion" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="30px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="870px" >
                                        <Columns>
                                            <asp:BoundField DataField="idDepositoTicketConfirmacion" HeaderText="idDepositoTicketConfirmacion" SortExpression="idDepositoTicketConfirmacion" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Depósito" HeaderStyle-Width="150px" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" HeaderStyle-Width="200px" SortExpression="Banco" /> 
                                            <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />                                         
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" HeaderStyle-Width="150px" SortExpression="MontoDeposito" />
                                            <asp:BoundField DataField="Usuario" HeaderText="Usuario" HeaderStyle-Width="150px" SortExpression="Usuario" />
                                            <asp:TemplateField HeaderText="Imagen">
                                                <ItemTemplate>
                                                    <input type="button"
                                                        class="btInGrid" value='Imagen'
                                                        onclick='javascript: window.open("/Sellout/FotoTransferenciaConfirmacion.aspx?Indice=<%# Eval("idDepositoTicketConfirmacion") %>", "Imagen Transferencia","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>    
                       </asp:Panel>
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Button ID="cmdEliminarDeposito" runat="server" CssClass="button" Enabled="False" Height="24px" Text="Eliminar Depósito" OnClientClick="return confirm('¿Está seguro que desea Eliminar el Comprobante Seleccionado?');this.disabled=true" Width="120px" Visible="False" />
                            </td>                            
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
    <asp:Panel ID="PanelCierreHRuta" runat="server" Width="98%" CssClass="panel">
                <table style="width: 100%">
                    <tr>
                        <td align="left" class="auto-style46">Cerrar Hoja de Ruta
                        </td>
                    </tr>
                </table>
        </asp:Panel>  
<asp:UpdatePanel ID="UpdatePanelHRuta" runat="server">
    <ContentTemplate>                                           
            <asp:Panel ID="PanelCerrarHRuta" runat="server" Width="98%" Height="100%" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="Transferencias PSR $"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTransferenciasPSR" runat="server" AutoPostBack="True" Height="15px" Width="80px" Enabled="false"></asp:TextBox>
                        </td> 
                        <td>
                            <asp:Label ID="Label25" runat="server" Text="Efectivo PSR $"></asp:Label>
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
                    </tr>
                </table>
            </asp:Panel>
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
    <asp:SqlDataSource ID="SqlDataSourceDatosPagosTransferenciaHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPagosEfectivoHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBancos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT idBanco, Banco FROM Bancos ORDER BY Banco"></asp:SqlDataSource>
 </asp:Content>
