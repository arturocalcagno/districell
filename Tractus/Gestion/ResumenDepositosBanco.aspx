<%@ Page Title="Consultas -> Depósitos Banco" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ResumenDepositosBanco.aspx.vb" Inherits="Districell.ResumenDepositosBanco" %>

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
    <asp:Panel ID="PanelEncabezadoDepositosPendientes" runat="server" Width="100%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Depósitos Confirmados
                            </td>
                            <td align="right">
                                <asp:ImageButton ID="ImageButton1" runat="server" Height="25px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar Depósitos a Excel" Width="25px" OnClick="ExportToExcelUsingClosedXML"/>
                            </td>
                        </tr>
                    </table>
            </asp:Panel>        
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelCaminantes" runat="server" Width="100%" BorderStyle="Groove" BorderWidth="1px">
            <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label31" runat="server" Text="Desde"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate" TargetControlID="txtFechaDesde" />
                        </td>
                        <td>
                            <asp:Label ID="Label32" runat="server" Text="Hasta"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFechaHasta" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaHasta_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate" TargetControlID="txtFechaHasta" />
                        </td>
                        <td>
                            <asp:Label ID="Label33" runat="server" Text="Banco"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DdlBancos" runat="server" AppendDataBoundItems="true" DataSourceID="SqlDataSourceDatosBancos" DataTextField="Banco" DataValueField="idBanco">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="150px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBBuscarMovimientos" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBTodosAcreditacion" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Todos" Width="20px" />
                        </td>
                        <td>
                            <asp:Label ID="Label34" runat="server" Text="Total $"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtTotal" runat="server" AutoPostBack="True" Height="15px" Width="70px" Enabled="False">0</asp:TextBox>
                        </td>    
                        <td style="text-align: center; width: 41px;">
                            <%--<asp:ImageButton ID="ImgBExportExcel" runat="server" Height="25px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar Depósitos a Excel" Width="25px" OnClick="ExportToExcelUsingEPPlus" OnClientClick="__doPostBack('<%= btnExportar.UniqueID %>', ''); return false;"/>--%>
                        </td>
                    </tr>                  
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td">
                            <asp:Label ID="lblResultado" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            </ContentTemplate>
    </asp:UpdatePanel>      
     <asp:UpdatePanel ID="UpdatePanelDepositosConfirmados" runat="server">
        <ContentTemplate>                                           
                <asp:Panel ID="PanelGrillaDepositosConfirmados" runat="server" BorderStyle="Groove" BorderWidth="1px" Visible="False" Height="150px" ScrollBars="Vertical" Width="100%">
                    <asp:GridView ID="GridViewDatosDepositosConfirmados" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosDepositosConfirmados" GridLines="Vertical" Height="34px" Width="100%" DataKeyNames="idDeposito" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="LabelidDeposito" runat="server" Text='<%# Eval("idDepositoTicketConfirmacion")%>' Visible="False"></asp:Label>
                                                </ItemTemplate> 
                                            </asp:TemplateField> 
                                            <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />                                           
                                            <asp:BoundField DataField="FechaHruta" HeaderText="F.H.Ruta" SortExpression="FechaHruta" /> 
                                            <asp:BoundField DataField="Hruta" HeaderText="H.Ruta" SortExpression="Hruta" />
                                            <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" /> 
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="F.Depósito" SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" /> 
                                            <asp:BoundField DataField="Transaccion" HeaderText="Transacción" SortExpression="Transaccion" />                                         
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" SortExpression="MontoDeposito" /> 
                                            <asp:BoundField DataField="ObsTicketsConfirmacion" HeaderText="Observaciones" SortExpression="ObsTicketsConfirmacion" />                                             
                                            <asp:BoundField DataField="FechaConfirmacion" HeaderText="Confirmación" SortExpression="FechaConfirmacion" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="UsuarioConfirmacion" HeaderText="Usuario Conf." SortExpression="UsuarioConfirmacion" />
                                            <asp:BoundField DataField="Fecha" HeaderText="Modif./Agregado" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>
                </asp:Panel>                               
            <input id="hideidDeposito" runat="server" type="hidden" />  
            <input id="hideidBanco" runat="server" type="hidden" />  
            <input id="hideidCaminante" runat="server" type="hidden" />           
            </ContentTemplate>
    </asp:UpdatePanel>   
<asp:Panel ID="Panel2" runat="server" Width="100%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Detalle Pagos Hoja de Ruta Seleccionada
                            </td>
                        </tr>
                    </table>
            </asp:Panel>   
     <asp:UpdatePanel ID="UpdatePanelConfirmarDeposito" runat="server">
        <ContentTemplate>            
                <asp:Panel ID="PanelDatosDeposito" runat="server" Visible="False" Width="100%" BorderStyle="Groove" BorderWidth="1px">                                           
                    <asp:GridView ID="GridViewDatosDeposito" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosDepositos" GridLines="Vertical" Height="34px" Width="100%" DataKeyNames="idSelloutMovimiento" >
                                        <Columns>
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
                                            <asp:BoundField DataField="FechaDeposito" HeaderText="Fecha Dep." SortExpression="FechaDeposito" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="MontoDeposito" HeaderText="Monto" SortExpression="MontoDeposito" /> 
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" />          
                                            <asp:BoundField DataField="Transaccion" HeaderText="Tran." SortExpression="Transaccion" />
                                            <asp:BoundField DataField="Observaciones" HeaderText="Obs." SortExpression="Observaciones" /> 
                                            <asp:BoundField DataField="Banco" HeaderText="Banco" SortExpression="Banco" />
                                            <asp:TemplateField HeaderText="Imagen">
                                                <ItemTemplate>
                                                    <input type="button"
                                                        class="btInGrid" value='Imagen'
                                                        <%# GetButtonAttributes(Eval("Foto").ToString()) %>
                                                        onclick='javascript: window.open("/Sellout/FotoTransferencia.aspx?Indice=<%# Eval("idDepositoTicket") %>", "Imagen Transferencia","height = 700, width = 560, status = yes, resizable = no, toolbar = no, menubar = no, location = center, scrollbars = no, resizable = no")' />                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Confirmado" HeaderText="Conf." SortExpression="Confirmado" />
                                             <asp:BoundField DataField="FechaConfirmacion" HeaderText="Fecha Conf." SortExpression="FechaConfirmacion" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="UsuarioConfirmacion" HeaderText="Usuario" SortExpression="UsuarioConfirmacion" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                    </asp:GridView>                   
                </asp:Panel>                      
            <input id="hideidSelloutMovimiento" runat="server" type="hidden" />
            <input id="hideidHruta" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDepositosConfirmados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDepositos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT DISTINCT idPersonal, Caminante FROM Vista_Depositos WHERE Confirmado = 'False' AND Estado = 'Cerrada' GROUP BY idPersonal, Caminante ORDER BY Caminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBancos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT idBanco, Banco FROM Bancos ORDER BY Banco"></asp:SqlDataSource>
 </asp:Content>
