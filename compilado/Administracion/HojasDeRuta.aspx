<%@ Page Title="Operaciones -> Hojas de Ruta" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="HojasDeRuta.aspx.vb" Inherits="Districell.HojasDeRuta" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <script type="text/javascript">
        function fnLoadNewWindow(strUrl) {
            window.open('/Administracion/output.pdf');
        }
    </script>
    <asp:Button ID="cmdExportarPDF" runat="server" Text="Exportar a PDF" Visible="False" />
    <asp:UpdatePanel ID="UpdatePanelHojaDeRuta" runat="server">
        <ContentTemplate>
            <asp:Panel ID="panelExpandHojaDeRuta" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Hojas de Ruta
                                            <asp:Label ID="textLabelHojaDeRuta" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1HojaDeRuta" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelHojaDeRuta" runat="server" Width="900px">  
                  <table style="width: 100%;">
                    <tr>
                        <td style="width: 33px">
                            <asp:Label ID="Label1" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td style="width: 36px">
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" Width="200px" DataTextField="Caminante" DataValueField="idCaminante" DataSourceID="SqlDataSourceDatosCaminantes" AppendDataBoundItems="True" AutoPostBack="True">
                            <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="text-align: center; width: 76px;">
                            <asp:Label ID="Label2" runat="server" Text="Disponibles"></asp:Label>
                        </td>
                        <td style="text-align: center; width: 101px;">
                            
                            <asp:DropDownList ID="DropDownListFechasCaminante" runat="server" AppendDataBoundItems="True" DataTextField="ProximaVisita" DataValueField="ProximaVisita" Width="100px" Enabled="False" AutoPostBack="True">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="text-align: center; width: 51px;">
                            <asp:CheckBox ID="chkNSE" runat="server" Text="NSE" ToolTip="Incluir NSE" />
                        </td>
                        <td style="text-align: center; width: 26px;">
                            <asp:ImageButton ID="ImgBConsulta" runat="server" Enabled="False" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Calcular Hoja de Ruta" Width="20px" />
                        </td>
                        <td style="text-align: center; width: 27px;">
                            <asp:ImageButton ID="ImgBPDF" runat="server" Enabled="False" Height="20px" ImageUrl="~/Images/Icons/Acrobat.png" ToolTip="Abrir PDF" Width="20px" />
                        </td>
                        <td style="text-align: center;">
                            <asp:Label ID="lblResultadoConsulta" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>          
                <asp:Panel ID="PanelResultadosHojaDeRuta" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelHojaDeRuta_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelHojaDeRuta" CollapseControlID="panelExpandHojaDeRuta" 
                Collapsed="True" ExpandControlID="panelExpandHojaDeRuta" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1HojaDeRuta" TextLabelID="textLabelHojaDeRuta">
            </asp:CollapsiblePanelExtender>
            <input id="hideCaminante" runat="server" type="hidden" />
            <input id="hideFechaCaminante" runat="server" type="hidden" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosFechasCaminante" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idCaminante, Caminante FROM [Vista_Caminantes] WHERE Situacion = 'Activo' ORDER BY Caminante"></asp:SqlDataSource>
</asp:Content>
