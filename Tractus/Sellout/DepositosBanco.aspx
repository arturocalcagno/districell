<%@ Page Title="Operaciones -> Depósitos Banco" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="DepositosBanco.aspx.vb" Inherits="Districell.DepositosBanco" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>  
    
    <asp:Panel ID="PanelEncabezadoDepositosPendientes" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos de Caminantes Pendientes de Confirmación
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelCaminantes" runat="server" Width="911" BorderStyle="Groove" BorderWidth="1px">
            <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30" style="width: 51px">
                            <asp:Label ID="Label1" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td style="width: 286px">
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" Width="280px" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal">
                            <asp:ListItem>Seleccionar</asp:ListItem>
                        </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="labelMessageDeposito" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            </ContentTemplate>
    </asp:UpdatePanel>      
     <asp:UpdatePanel ID="UpdatePanelDepositos" runat="server" UpdateMode="Conditional">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelGrillaDepositosPendientes" runat="server" BorderStyle="Groove" BorderWidth="1px" Visible="False" Height="150px" ScrollBars="Vertical" Width="911px">
                    <asp:GridView ID="GridViewDatosDepositosPendientes" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosSelloutDepositos" GridLines="Vertical" Height="34px" Width="870px" DataKeyNames="idDeposito" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelidDeposito" runat="server" Text='<%# Eval("idDeposito")%>' Visible="False"></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />                                           
                                            <asp:BoundField DataField="Hruta" HeaderText="Hoja de Ruta" SortExpression="Hruta" /> 
                                            <asp:BoundField DataField="FechaHruta" HeaderText="Fecha H.Ruta" SortExpression="FechaHruta" /> 
                                            <asp:BoundField DataField="Operacion" HeaderText="Operación" SortExpression="Operacion" /> 
                                            <asp:BoundField DataField="Fecha" HeaderText="Fecha Operación" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Transacciones" HeaderText="Transacciones" SortExpression="Transacciones" />                                         
                                            <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />                                                                                                                                                           
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>                               
            <input id="hideidDeposito" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />           
            </ContentTemplate>
         <Triggers>
             <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantes" EventName="SelectedIndexChanged" />
             <asp:AsyncPostBackTrigger ControlID="cmdGuardarDeposito" EventName="Click" />
         </Triggers>
    </asp:UpdatePanel>
    <asp:Panel ID="Panel1" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Detalle Tickets de Depósito
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
    <asp:UpdatePanel ID="UpdatePanelTickets" runat="server" UpdateMode="Conditional">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelTickets" runat="server" Visible="False" Width="911px" Height="180px" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Vertical">
                    <asp:GridView ID="GridViewDatosTickets" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosTickets" GridLines="Vertical" Height="34px" Width="870px" DataKeyNames="idDepositoTicket" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelidDeposito" runat="server" Text='<%# Eval("idDepositoTicket")%>' Visible="False"></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Depósito" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" /> 
                                            <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />                                         
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" SortExpression="MontoDeposito" />                                     
                                        <asp:TemplateField HeaderText="Ticket">
                                            <%--<ItemTemplate>
                                                <img src="data:image/jpeg;base64,<%# Eval("FotoComprobante") %>" height="50" width="80" onclick='javascript:window.open("http://localhost:15707/Sellout/FotoDeposito.aspx?iddeposito=<%# Eval("idDeposito") %>", "Stone Detail","height=200,width=500,status=yes,resizable=no,toolbar=no, menubar=no,location=center,scrollbars=no,resizable=no")' />
                                            </ItemTemplate>--%>
                                            <ItemTemplate>
                                                <!-- BUTTON CONTROL TO OPEN WINDOW  -->
                                                <!-- NOTE: WRITE THE onclick EVENT IN A SINGLE LINE. -->
                                                <input type="button"
                                                    class="btInGrid" value='Ver Ticket'
                                                    onclick='javascript: window.open("/Sellout/FotoDeposito.aspx?iddepositoticket=<%# Eval("idDepositoTicket") %>", "Ticket Depósito","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                                                 
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>                                          
            </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="GridViewDatosDepositosPendientes" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantes" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="cmdGuardarDeposito" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
<asp:Panel ID="Panel2" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Confirmación Depósitos de Caminantes y Detalle
                            </td>
                        </tr>
                    </table>
            </asp:Panel>   
     <asp:UpdatePanel ID="UpdatePanelConfirmarDeposito" runat="server" UpdateMode="Conditional">
        <ContentTemplate>            
                <asp:Panel ID="PanelDatosDeposito" runat="server" Visible="False" Width="911" BorderStyle="Groove" BorderWidth="1px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 242px">                           
                            <asp:Button ID="cmdGuardarDeposito" runat="server" CssClass="button" Enabled="False" Height="24px" OnClientClick="this.disabled=true" Text="Confirmar Depósito" UseSubmitBehavior="false" Width="200px" />                            
                        </td>
                        <td>
                            
                        </td>
                    </tr>
                </table>                              
                    <asp:GridView ID="GridViewDatosDeposito" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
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
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hidecelcaminante" runat="server" type="hidden" />
            <input id="hideindice" runat="server" type="hidden" />
            <input id="hideidSelloutMovimiento8" runat="server" type="hidden" />
            <input id="hidetransaccion" runat="server" type="hidden" />
            <input id="hideidHruta" runat="server" type="hidden" />
            </ContentTemplate>
         <Triggers>
             <asp:AsyncPostBackTrigger ControlID="GridViewDatosDepositosPendientes" EventName="SelectedIndexChanged" />
             <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantes" EventName="SelectedIndexChanged" />
             <asp:AsyncPostBackTrigger ControlID="cmdGuardarDeposito" EventName="Click" />
         </Triggers>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutDepositos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosTickets" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDepositosPendientes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT DISTINCT idPersonal, Caminante FROM Vista_Depositos WHERE Confirmado = 'False' AND Estado = 'Cerrada' GROUP BY idPersonal, Caminante ORDER BY Caminante"></asp:SqlDataSource>
 </asp:Content>
