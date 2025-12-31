<%@ Page Title="Operaciones -> Contratos" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="Contratos.aspx.vb" Inherits="Districell.Contratos" %>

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
            $('#<%=txtContrato.ClientID%>').on('keydown', function (e) {
            validarNumeros(e);

            // Si se presiona Enter, simula un clic en el botón
            if (e.keyCode === 13) {
                $('#<%=btnBuscarContrato.ClientID%>').click();
                e.preventDefault();
            }
        });
        
        // Evento para la pérdida de foco (blur)
        $('#<%=txtContrato.ClientID%>').on('blur', function () {
            // Si el valor no está vacío, simula el clic
            if ($(this).val().trim() !== '') {
                $('#<%=btnBuscarContrato.ClientID%>').click();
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
            <asp:Panel ID="panelExpandContratos" runat="server" Width="98%" CssClass="panel">
                <table style="width: 100%">
                    <tr>
                        <td align="left" class="auto-style47" style="height: 24px">Contratos de Sellout
                            <asp:TextBox ID="txtContrato" runat="server" Width="150px" ToolTip="Contrato a Buscar"></asp:TextBox>
                            <asp:Button ID="btnBuscarContrato" runat="server" Text="Buscar Contrato" OnClick="btnBuscarContrato_Click" />
                            <asp:Button ID="btnRegistrarContrato" runat="server" Text="Registrar Contrato" OnClick="btnRegistrarContrato_Click" Enabled="False"/>
                        </td>
                    </tr>
                </table>
            </asp:Panel>   
        <asp:Panel ID="PanelContratos" runat="server" Width="98%" BorderStyle="Groove" BorderWidth="1px" 
                Wrap="False">
            <!-- Tabla 1: Fila de selección de Caminante y PSR -->
            <table>
                <tr>
                    <!-- Columna Caminante -->
                    <td>
                        <asp:Label ID="lblCaminante" runat="server" Text="Caminante" />
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListCaminantesFiltro" runat="server" AppendDataBoundItems="True" AutoPostBack="True"
                            DataSourceID="SqlDataSourceDatosCaminantesFiltro" DataTextField="Caminante" DataValueField="Caminante" Width="200px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <!-- Columna PSR -->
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
                    <td style="align-items: flex-start">
                            <asp:CheckBox ID="chkPendiente" runat="server" Text="Pendiente" />
                            <asp:CheckBox ID="chkCreado" runat="server" Text="Creado" />
                            <asp:CheckBox ID="chkRegistrado" runat="server" Text="Registrado" />
                    </td>
                    <!-- Botones de acción -->
                    <td style="align-items: flex-start">
                        <asp:ImageButton ID="ImgBBuscarContratos" runat="server" Height="20px"
                            ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                    </td>
                </tr>
            </table>                 
            </asp:Panel> 
            <asp:Panel ID="PanelResultados" runat="server" Width="98%" BorderStyle="Groove" BorderWidth="1px">                               
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style47" style="height: 24px">
                            <asp:Panel ID="PanelNuevosContratos" runat="server" Width="300px" style="text-align:left" GroupingText="Generar Contratos" Enabled="false">
                                <asp:CheckBox ID="chkTodosNinguno" runat="server" AutoPostBack="True" Checked="False" Text="Todos / Ninguno" />
                               <asp:Button ID="cmdAgregarContratos" runat="server" CssClass="button" Height="24px" OnClientClick="return confirm('¿Está seguro que desea generar nuevos Contratos?');this.disabled=true" Text="Generar Contratos" Width="130px" />
                            </asp:Panel>                           
                        </td>
                        <td style="text-align: right;">
                            <asp:Label ID="Label23" runat="server" Text="Pendientes = "></asp:Label>
                        </td>
                        <td style="text-align: left;">
                            <asp:TextBox ID="txtPendientes" runat="server" Enabled="False" Width="30px">0</asp:TextBox>
                        </td>
                        <td style="text-align: right;">
                            <asp:Label ID="Label22" runat="server" Text="Creados = "></asp:Label>
                        </td>
                        <td style="text-align: left;">
                            <asp:TextBox ID="txtCreados" runat="server" Enabled="False" Width="30px">0</asp:TextBox>
                        </td>
                        <td style="text-align: right;">
                            <asp:Label ID="Label24" runat="server" Text="Registrados = "></asp:Label>
                        </td>
                        <td style="text-align: left;">
                            <asp:TextBox ID="txtRegistrados" runat="server" Enabled="False" Width="30px">0</asp:TextBox>
                        </td>
                        <td style="align-items: flex-start; height: 23px">
                            <asp:Label ID="labelMessageContratos" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Width="300px"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="PanelGrillaContratos" runat="server" Height="273px" 
                                Width="98%" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Visible="True">
                                <asp:GridView ID="GridViewDatosContratos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosContratos" GridLines="Vertical" Width="884px" 
                                    Height="68px" DataKeyNames="idContrato" HorizontalAlign="Left" Visible="true" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sel">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="idContrato" HeaderText="idContrato" SortExpression="idContrato" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Estado" HeaderText="Estado" SortExpression="Estado" />                                        
                                        <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />   
                                        <asp:BoundField DataField="Contrato" HeaderText="Contrato" SortExpression="Contrato" />
                                        <asp:BoundField DataField="FechaContrato" HeaderText="Fecha" SortExpression="FechaContrato" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:TemplateField HeaderText="Doc.">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnGenerarContrato" runat="server" 
                                                    ImageUrl="~/Images/Icons/pdf.png" 
                                                    ToolTip="Contrato" 
                                                    CommandName="GenerarContrato" 
                                                    CommandArgument='<%# Eval("idContrato") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="PersonalContrato" HeaderText="Personal" SortExpression="PersonalContrato" />
                                        <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" />
                                        <asp:BoundField DataField="Localidad" HeaderText="Localidad" SortExpression="Localidad" />
                                        <asp:BoundField DataField="Provincia" HeaderText="Provincia" SortExpression="Provincia" />
                                        <asp:BoundField DataField="CelContacto" HeaderText="CelContacto" SortExpression="CelContacto" />
                                        <asp:BoundField DataField="DNI" HeaderText="DNI" SortExpression="DNI" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Rubro" HeaderText="Rubro" SortExpression="Rubro" />
                                        <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                        <asp:BoundField DataField="NroPos" HeaderText="Pos PSR" SortExpression="NroPos" />
                                        <asp:BoundField DataField="FechaRegistro" HeaderText="Registro" SortExpression="FechaRegistro" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="PersonalRegistro" HeaderText="Registrante" SortExpression="PersonalRegistro" />
                                        <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" SortExpression="Ubicacion" />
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
    <asp:SqlDataSource ID="SqlDataSourceDatosContratos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
