<%@ Page Title="Consulta -> Activaciones" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="ConsultaActivaciones.aspx.vb" Inherits="Districell.ConsultaActivaciones" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanelActivaciones" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandActivaciones" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Activaciones de SIMs
                                            <asp:Label ID="textLabelActivaciones" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Activaciones" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelActivaciones" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 180px">
                            <asp:RadioButton ID="rbActivadas" runat="server" AutoPostBack="True" CausesValidation="True" Checked="True" GroupName="Activaciones" Text="Activadas" ValidationGroup="Activaciones" />
                            <asp:RadioButton ID="rbPendientes" runat="server" AutoPostBack="True" CausesValidation="True" GroupName="Activaciones" Text="Pendientes" ValidationGroup="Activaciones" />
                        </td>
                        <td style="width: 36px">
                            <asp:Label ID="Label1" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnio" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label2" runat="server" Text="Mes"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:DropDownList ID="DropDownListMesDesde" runat="server" Width="120px">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBActivaciones" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar Todas" Width="20px" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblResultadoActivaciones" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadosActivaciones" runat="server" Width="900" ScrollBars="Auto">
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
            <asp:CollapsiblePanelExtender ID="PanelActivaciones_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelActivaciones" CollapseControlID="panelExpandActivaciones" 
                Collapsed="True" ExpandControlID="panelExpandActivaciones" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Activaciones" TextLabelID="textLabelActivaciones">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelConsulta" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandConsulta" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Consulta de Trazabilidad de SIMS hasta la Activación
                                            <asp:Label ID="textLabelConsulta" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Consulta" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>   
            <asp:Panel ID="PanelConsulta" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 33px">
                            <asp:Label ID="Label5" runat="server" Text="Dato"></asp:Label>
                        </td>
                        <td style="width: 36px">
                            <asp:DropDownList ID="DropDownListCampos" runat="server" Width="150px">
                                <asp:ListItem Value="Pedido">Pedido</asp:ListItem>
                                <asp:ListItem Value="Remito">Remito Ingreso</asp:ListItem>
                                <asp:ListItem Value="Caja">Caja</asp:ListItem>
                                <asp:ListItem Value="NSE">NSE</asp:ListItem>
                                <asp:ListItem Value="NIM">NIM</asp:ListItem>
                                <asp:ListItem Value="RemitoCaminante">Remito Caminante</asp:ListItem>
                                <asp:ListItem Value="Caminante">Caminante</asp:ListItem>
                                <asp:ListItem Value="CodigoPSR">Código PSR</asp:ListItem>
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
                        <td style="text-align: center;">
                            <asp:Label ID="lblResultadoConsulta" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadosConsulta" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer2" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelConsulta_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelConsulta" CollapseControlID="panelExpandConsulta" 
                Collapsed="True" ExpandControlID="panelExpandConsulta" 
                ExpandedSize="350" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Consulta" TextLabelID="textLabelConsulta">
            </asp:CollapsiblePanelExtender>
            <input id="hideDato" runat="server" type="hidden" />
        </ContentTemplate>     
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelEntregadasGestion" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandEntregadasGestion" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">SIMs Entregadas a los Caminantes (Gestion)
                                            <asp:Label ID="textLabelEntregadasGestion" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1EntregadasGestion" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelEntregadasGestion" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label3" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnioEntregadasGestion" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label10" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:TextBox ID="txtFechaDesde" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde">
                            </asp:CalendarExtender>
                            <asp:DropDownList ID="DropDownListMesEntregadasGestion" runat="server" Width="120px" Visible="False">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBBuscarEntregadasGestion" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar SIMs Entregadas" Width="20px" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblEntregadasGestion" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadoEntregadasGestion" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer3" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelEntregadasGestion_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelEntregadasGestion" CollapseControlID="panelExpandEntregadasGestion" 
                Collapsed="True" ExpandControlID="panelExpandEntregadasGestion" 
                ExpandedSize="350" BehaviorID="cpe2" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1EntregadasGestion" TextLabelID="textLabelEntregadasGestion">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelEntregadasITEC" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandEntregadasITEC" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">SIMs Activadas, Montos y Entregas (ITEC)
                                            <asp:Label ID="textLabelEntregadasITEC" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1EntregadasITEC" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelEntregadasITEC" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label4" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnioEntregadasITEC" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label6" runat="server" Text="Mes"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:DropDownList ID="DropDownListMesEntregadasITEC" runat="server" Width="120px">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBBuscarEntregadasITEC" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar SIMs Entregadas" Width="20px" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblEntregadasITEC" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadoEntregadasITEC" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer4" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelEntregadasITEC_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelEntregadasITEC" CollapseControlID="panelExpandEntregadasITEC" 
                Collapsed="True" ExpandControlID="panelExpandEntregadasITEC" 
                ExpandedSize="350" BehaviorID="cpe3" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1EntregadasITEC" TextLabelID="textLabelEntregadasITEC">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelRecargas" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandRecargas" runat="server" Width="900px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Recargas de SIMs
                                            <asp:Label ID="textLabelRecargas" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Recargas" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelRecargas" runat="server" Width="900px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 181px">
                            <asp:RadioButton ID="rbRecargasTodas" runat="server" AutoPostBack="True" CausesValidation="True" Checked="True" GroupName="Recargas" Text="Todas" ValidationGroup="Recargas" />
                            <asp:RadioButton ID="rbRecargasCaminantes" runat="server" AutoPostBack="True" CausesValidation="True" GroupName="Recargas" Text="ICB Caminantes" ValidationGroup="Recargas" />
                        </td>
                        <td style="width: 36px">
                            <asp:Label ID="Label7" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnioRecargas" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label9" runat="server" Text="Mes"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:DropDownList ID="DropDownListMesRecargas" runat="server" Width="120px">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 30px">
                            <asp:Label ID="Label11" runat="server" Text="Días" Visible="False"></asp:Label>
                        </td>
                        <td style="width: 67px">
                            <asp:DropDownList ID="DropDownListDias" runat="server" Visible="False">
                                <asp:ListItem>Menor</asp:ListItem>
                                <asp:ListItem>Todos</asp:ListItem>
                                <asp:ListItem>Igual</asp:ListItem>
                                <asp:ListItem>Mayor</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 130px">
                            <asp:TextBox ID="TextBox1" runat="server" Visible="False"></asp:TextBox>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBBuscarRecargas" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar SIMs Recargadas" Width="20px" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblRecargas" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadoRecargas" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer5" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelRecargas_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelRecargas" CollapseControlID="panelExpandRecargas" 
                Collapsed="True" ExpandControlID="panelExpandRecargas" 
                ExpandedSize="350" BehaviorID="cpe4" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Recargas" TextLabelID="textLabelRecargas">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelSellout" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="panelExpandSellout" runat="server" Width="900px" CssClass="panel" Visible="false">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Sellout
                                            <asp:Label ID="textLabelSellout" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Sellout" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>          
            <asp:Panel ID="PanelSellout" runat="server" Width="900px" Visible="false">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label13" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnioSellout" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label14" runat="server" Text="Mes"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:DropDownList ID="DropDownListMesSellout" runat="server" Width="120px">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBBuscarSellout" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar SIMs Recargadas" Width="20px" Enabled="False" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblSellout" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelResultadoSellout" runat="server" Width="900" ScrollBars="Auto">
                    <rsweb:ReportViewer ID="ReportViewer6" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
                </asp:Panel>
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="PanelSellout_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelSellout" CollapseControlID="panelExpandSellout" 
                Collapsed="True" ExpandControlID="panelExpandSellout" 
                ExpandedSize="350" BehaviorID="cpe5" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Sellout" TextLabelID="textLabelSellout">
            </asp:CollapsiblePanelExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceConsulta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
