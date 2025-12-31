<%@ Page Title="Operaciones -> Liquidaciones" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="Liquidaciones.aspx.vb" Inherits="Districell.Liquidaciones" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
    <ProgressTemplate>
        <div class="modal">
            <div class="center">
                <img alt="" src="Images/ajax-loader.gif" />
            </div>
        </div>
    </ProgressTemplate>
    </asp:UpdateProgress>

    <script type="text/javascript">
        function validarNumeros(e) {
            // Permite números, retroceso, tab, delete y enter
            if (!((e.keyCode >= 48 && e.keyCode <= 57) || (e.keyCode >= 96 && e.keyCode <= 105) || e.keyCode == 8 || e.keyCode == 9 || e.keyCode == 46 || e.keyCode == 13)) {
                e.preventDefault();
            }
        }

        // Función para enlazar los eventos (la vamos a usar en dos lugares)
        function bindEvents() {
            // Enlaza la función de validación al evento keydown del textbox
            $('#<%=txtLiquidacion.ClientID%>').on('keydown', function (e) {
            validarNumeros(e);

            // Si se presiona Enter, simula un clic en el botón
            if (e.keyCode === 13) {
                $('#<%=btnBuscarLiquidacion.ClientID%>').click();
                e.preventDefault();
            }
        });
        
        // Evento para la pérdida de foco (blur)
        $('#<%=txtLiquidacion.ClientID%>').on('blur', function () {
            // Si el valor no está vacío, simula el clic
            if ($(this).val().trim() !== '') {
                $('#<%=btnBuscarLiquidacion.ClientID%>').click();
            }
        });
        }

        // Se ejecuta la primera vez que la página carga
        $(document).ready(function () {
            bindEvents();
        });

        // Se ejecuta después de cada postback asíncrono del UpdatePanel
        if (typeof Sys !== 'undefined') {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                bindEvents();
            });
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandLiquidaciones" runat="server" Width="98%" CssClass="panel">
                <table style="width: 100%">
                    <tr>
                        <td align="left" class="auto-style47" style="height: 24px">Liquidaciones de Sellout de PSR
                            <asp:TextBox ID="txtLiquidacion" runat="server" Width="150px" ToolTip="Liquidacion a Buscar"></asp:TextBox>
                            <asp:Button ID="btnBuscarLiquidacion" runat="server" Text="Buscar Liquidacion" OnClick="btnBuscarLiquidacion_Click" />
                            <asp:Button ID="btnRegistrarLiquidacion" runat="server" Text="Registrar Liquidacion" OnClick="btnRegistrarLiquidacion_Click" Enabled="False"/>
                        </td>
                    </tr>
                </table>
            </asp:Panel>   
        <asp:Panel ID="PanelLiquidaciones" runat="server" Width="98%" BorderStyle="Groove" BorderWidth="1px">
            <table>
                <tr>
                    <td>                           
                        <asp:Label ID="lblDesde" runat="server" Text="Desde"></asp:Label>   
                        <asp:DropDownList ID="DropDownListMesDesde" runat="server" Width="90px">
                            <asp:ListItem Value="01">Enero</asp:ListItem>
                            <asp:ListItem Value="02">Febrero</asp:ListItem>
                            <asp:ListItem Value="03">Marzo</asp:ListItem>
                            <asp:ListItem Value="04">Abril</asp:ListItem>
                            <asp:ListItem Value="05">Mayo</asp:ListItem>
                            <asp:ListItem Value="06">Junio</asp:ListItem>
                            <asp:ListItem Value="07">Julio</asp:ListItem>
                            <asp:ListItem Value="08">Agosto</asp:ListItem>
                            <asp:ListItem Value="09">Septiembre</asp:ListItem>
                            <asp:ListItem Value="10">Octubre</asp:ListItem>
                            <asp:ListItem Value="11">Noviembre</asp:ListItem>
                            <asp:ListItem Value="12">Diciembre</asp:ListItem>
                        </asp:DropDownList>
                    </td>   
                    <td>
                        <asp:DropDownList ID="DropDownListAnio" runat="server" Width="60px">
                        </asp:DropDownList>
                    </td>  
                    <td>
                        <asp:Label ID="lblHasta" runat="server" Text="Hasta"></asp:Label>
                        <asp:DropDownList ID="DropDownListMesHasta" runat="server" Width="90px">
                            <asp:ListItem Value="01">Enero</asp:ListItem>
                            <asp:ListItem Value="02">Febrero</asp:ListItem>
                            <asp:ListItem Value="03">Marzo</asp:ListItem>
                            <asp:ListItem Value="04">Abril</asp:ListItem>
                            <asp:ListItem Value="05">Mayo</asp:ListItem>
                            <asp:ListItem Value="06">Junio</asp:ListItem>
                            <asp:ListItem Value="07">Julio</asp:ListItem>
                            <asp:ListItem Value="08">Agosto</asp:ListItem>
                            <asp:ListItem Value="09">Septiembre</asp:ListItem>
                            <asp:ListItem Value="10">Octubre</asp:ListItem>
                            <asp:ListItem Value="11">Noviembre</asp:ListItem>
                            <asp:ListItem Value="12">Diciembre</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListAnioHasta" runat="server" Width="60px">
                        </asp:DropDownList>
                    </td> 
                    <td>
                        <asp:Label ID="lblCaminante" runat="server" Text="Caminante" />
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True"
                            DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="Caminante" Width="200px">
                            <asp:ListItem>Seleccionar</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="padding-left:20px;">
                        <asp:Label ID="lblPSR" runat="server" Text="PSR" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtPSR" runat="server" Width="150px" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar"></asp:TextBox>
                        <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListPSRFiltro" PromptText=""></asp:ListSearchExtender>
                        <asp:DropDownList ID="DropDownListPSRFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True"
                            DataSourceID="SqlDataSourceDatosPSRFiltro" DataTextField="DetallePSR" DataValueField="NombrePSR" Width="250px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>                    
                </tr>
            </table> 
            <table>
                <tr>
                    <td>
                        <asp:Panel ID="PanelNuevosLiquidaciones" runat="server" Width="180px" style="text-align:left" GroupingText="Generar Liquidaciones" Enabled="true">
                           <asp:Button ID="cmdAgregarLiquidaciones" runat="server" CssClass="button" Height="24px" OnClientClick="return confirm('¿Está seguro que desea generar nuevas Liquidaciones?');this.disabled=true" Text="Generar Liquidaciones" Width="160px" />
                        </asp:Panel>                           
                    </td>
                    <td>
                        <asp:Panel ID="PanelBuscar" runat="server" Width="250px" style="text-align:left" GroupingText="Buscar Liquidaciones" Enabled="true">
                            <asp:CheckBox ID="chkCreado" runat="server" Text="Creadas" />
                            <asp:CheckBox ID="chkRegistrado" runat="server" Text="Registradas" />
                            <asp:ImageButton ID="ImgBBuscarLiquidaciones" runat="server" Height="20px"
                                ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </asp:Panel>                            
                    </td>
                    <td>
                        <asp:Panel ID="PanelResultados" runat="server" Width="300px" style="text-align:left" GroupingText="Resultados">                               
                            <table>
                                <tr>                       
                                    <td>
                                        <asp:Label ID="Label22" runat="server" Text="Creadas = "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCreados" runat="server" Enabled="False" Width="30px">0</asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label24" runat="server" Text="Registradas = "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRegistrados" runat="server" Enabled="False" Width="30px">0</asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td align="right">
                        <asp:ImageButton ID="ImageButton1" runat="server" Height="25px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar Grilla a Excel" Width="30px" OnClick="ExportToExcelUsingClosedXML"/>
                    </td>
<td>
    <asp:Label ID="labelMessageLiquidaciones" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
</td>
                </tr>
            </table> 
            </asp:Panel>             
            <asp:Panel ID="PanelGrillaLiquidaciones" runat="server" Height="273px" 
                                Width="98%" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Visible="True">
                                <asp:GridView ID="GridViewDatosLiquidaciones" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosLiquidaciones" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idLiquidacion" HorizontalAlign="Left" Visible="true" >
                                    <Columns>
                                        <asp:BoundField DataField="idLiquidacion" HeaderText="idLiquidacion" SortExpression="idLiquidacion" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="EstadoLiquidacion" HeaderText="Estado" SortExpression="EstadoLiquidacion" />                                        
                                        <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />   
                                        <asp:BoundField DataField="Liquidacion" HeaderText="Liquidación" SortExpression="Liquidacion" />
                                        <asp:BoundField DataField="FechaDesde" HeaderText="Desde" SortExpression="FechaDesde" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="FechaHasta" HeaderText="Hasta" SortExpression="FechaHasta" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="FechaLiquidacion" HeaderText="Fecha" SortExpression="FechaLiquidacion" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:TemplateField HeaderText="Doc.">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnGenerarLiquidacion" runat="server" 
                                                    ImageUrl="~/Images/Icons/pdf.png" 
                                                    ToolTip="Liquidacion" 
                                                    CommandName="GenerarLiquidacion" 
                                                    CommandArgument='<%# Eval("idLiquidacion") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="UsuarioLiquidacion" HeaderText="Usuario" SortExpression="UsuarioLiquidacion" />
                                        <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" />
                                        <asp:BoundField DataField="Localidad" HeaderText="Localidad" SortExpression="Localidad" />
                                        <asp:BoundField DataField="Provincia" HeaderText="Provincia" SortExpression="Provincia" />
                                        <asp:BoundField DataField="CelContacto" HeaderText="CelContacto" SortExpression="CelContacto" />
                                        <asp:BoundField DataField="DNI" HeaderText="DNI" SortExpression="DNI" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Rubro" HeaderText="Rubro" SortExpression="Rubro" />
                                        <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                        <asp:BoundField DataField="NroPos" HeaderText="Pos PSR" SortExpression="NroPos" />
                                        <asp:BoundField DataField="FechaRegistroLiquidacion" HeaderText="Registro" SortExpression="FechaRegistroLiquidacion" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="UsuarioRegistroLiquidacion" HeaderText="Registrante" SortExpression="UsuarioRegistroLiquidacion" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>   
            <input id="hideCaminante" runat="server" type="hidden" />   
            <input id="hideidCaminante" runat="server" type="hidden" />    
            <input id="hidePSR" runat="server" type="hidden" /> 
            <input id="hideConsulta" runat="server" type="hidden" />
            </asp:Panel>
            </ContentTemplate>
        <Triggers>
          <asp:PostBackTrigger ControlID="ImageButton1" />
        </Triggers>
    </asp:UpdatePanel>   
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT DISTINCT Caminante FROM Contratos ORDER BY Caminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRFiltro" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT NombrePSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosLiquidaciones" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
