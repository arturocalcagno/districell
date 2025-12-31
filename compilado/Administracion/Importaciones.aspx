<%@ Page Title="Administración -> Importaciones" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Importaciones.aspx.vb" Inherits="Districell.Importaciones" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
            <asp:Panel ID="PanelImportarPSR" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                   <table style="width: 100%;">
                        <tr>
                            <td class="auto-style28" colspan="3" style="text-align: left; height: 21px; ">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Seleccione el Informe a Importar (.csv)"></asp:Label>
                            </td>
                    </tr>
                        <tr>
                            <td class="auto-style28" style="text-align: right; height: 47px; width: 573px;">
                                <asp:UpdatePanel ID="UpdatePanelTipoArchivo" runat="server">
                                    <ContentTemplate>                                        
                                        <asp:RadioButton ID="rbSIMsEntregadas" runat="server" GroupName="Archivo" Text="Prod.Vendidos" ValidationGroup="Archivo" AutoPostBack="True" Checked="True" />
                                <asp:CheckBox ID="chkITEC1" runat="server" Text="ITEC1" AutoPostBack="True" />
                                <asp:RadioButton ID="rbPSRVisitados" runat="server" GroupName="Archivo" Text="PSR Visitados" ValidationGroup="Archivo" AutoPostBack="True" />
                                <asp:RadioButton ID="rbPSRNoVisitados" runat="server" GroupName="Archivo" Text="PSR NoVisitados" ValidationGroup="Archivo" AutoPostBack="True" />
                                <asp:RadioButton ID="rbRecargas" runat="server" GroupName="Archivo" Text="Recargas" ValidationGroup="Archivo" AutoPostBack="True" />
                                <asp:RadioButton ID="rbRecargasITEC" runat="server" GroupName="Archivo" Text="Recargas ITEC" ValidationGroup="Archivo" AutoPostBack="True" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>                             
                            </td>
                            <td style="width: 270px; height: 47px;">
                                <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="25px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="220px" />
                            </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Subir Archivo Informe" Width="50px" />
                                &nbsp; </td>
                        </tr>
                    <tr>
                        <td colspan="3">
                            <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                            <asp:Button ID="cmdICBCaminantes" runat="server" Text="Caminantes" Visible="False" />
                            <asp:Button ID="cmdHojaDeRuta" runat="server" style="height: 26px" Text="Hoja De Ruta" Visible="False" />
                            <asp:Button ID="cmdHojaDeRuta0" runat="server" style="height: 26px" Text="ICB Total" Visible="False" />
                        </td>
                    </tr>
                    </table>               
                </asp:Panel>
    <asp:UpdatePanel ID="UpdatePanelFaltantes" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandFaltantes" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">SIMs Entregadas que no están en el Sistema
                                            <asp:Label ID="textLabelFaltantes" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Faltantes" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelFaltantes" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 33px">
                            <asp:Label ID="Label1" runat="server" Text="Dato"></asp:Label>
                        </td>
                        <td style="width: 36px">
                            <asp:DropDownList ID="DropDownListCampos" runat="server" Width="150px">
                                <asp:ListItem Value="NSE">NSE</asp:ListItem>
                                <asp:ListItem Value="Caminante">Caminante</asp:ListItem>
                                <asp:ListItem Value="PSR">PSR</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 21px; text-align: center;">
                            <asp:Label ID="Label8" runat="server" Text="="></asp:Label>
                        </td>
                        <td style="width: 143px">
                            <asp:TextBox ID="txtDato" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td style="width: 33px">
                            <asp:ImageButton ID="ImgBConsulta" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar Todas" Width="20px" />
                        </td>
                        <td style="width: 33px">
                            <asp:ImageButton ID="ImgBEliminarNSEFaltantes" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Registro de NSE Faltantes?')" ToolTip="Eliminar" Width="20px" />
                        </td>
                        <td style="text-align: center;">
                            <asp:Label ID="lblResultadoConsulta" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadosFaltantes" runat="server" Width="900" ScrollBars="Auto">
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
            <asp:CollapsiblePanelExtender ID="PanelFaltantes_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelFaltantes" CollapseControlID="panelExpandFaltantes" 
                Collapsed="True" ExpandControlID="panelExpandFaltantes" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Faltantes" TextLabelID="textLabelFaltantes">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <input id="hidepath" runat="server" type="hidden" />
    <input id="hidearchivo" runat="server" type="hidden" />
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceSeleccion2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceConsulta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
