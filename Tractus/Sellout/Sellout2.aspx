<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Sellout2.aspx.vb" Inherits="Districell.Sellout2" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html>
<html lang="es">
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title></title>
<meta name="keywords" content="" />
<meta name="description" content="" />
<script type="text/javascript" src="Scripts/jquery-1.7.1.min.js"></script>
<script type="text/javascript" src="Scripts/jquery.slidertron-1.1.js"></script>
<link href="http://fonts.googleapis.com/css?family=Open+Sans:400,300,600|Archivo+Narrow:400,700" rel="stylesheet" type="text/css" />
<link href="css/sellout2.css" rel="stylesheet" type="text/css" media="all" />
<!--[if IE 6]>
<link href="default_ie6.css" rel="stylesheet" type="text/css" />
<![endif]-->
    <style type="text/css">
        .content-wrapper {
            height: 69px;
        }
        .float-left {
            height: 0px;
        }
        .nuevoEstilo1 {
            font-family: Arial, Helvetica, sans-serif;
            font-size: medium;
            border-right-style: groove;
            border-right-width: thin;
            border-left-style: groove;
            border-left-width: thin;
        }
        .auto-style32 {
            width: 90px;
        }
        .auto-style33 {
            height: 28px;
            text-align: right;
        }
        .auto-style34 {
            height: 28px;
            width: 180px;
        }
        .auto-style35 {
            width: 180px;
        }
        .auto-style36 {
            height: 28px;
            width: 260px;
        }
        .auto-style44 {
            width: 126px;
        }
        .auto-style45 {
            width: 110px;
            text-align: right;
        }
        .auto-style46 {
            width: 110px;
            text-align: right;
        }
        .aspNetDisabled {}
        .auto-style49 {
            height: 28px;
            text-align: right;
            width: 126px;
        }
        .auto-style50 {
            height: 28px;
            width: 140px;
        }
        .auto-style51 {
            width: 140px;
        }
        .auto-style52 {
            width: 569px;
        }
        .auto-style54 {
            width: 578px;
        }
        .auto-style55 {
            width: 550px;
        }
        .auto-style56 {
            width: 260px;
        }
        .auto-style57 {
            width: 100%;
            height: 330px;
        }
        .auto-style58 {
            width: 100%;
        }
        .auto-style59 {
            width: 330px;
        }
        .auto-style60 {
            width: 329px;
        }
        .auto-style62 {
            width: 340px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <header>
        <asp:ScriptManager runat="server" EnableScriptGlobalization="True" EnablePageMethods="True"></asp:ScriptManager>
                <div class="content-wrapper">
                    <div class="float-left">
                        <div id="logo">
			                <h1><a>Districell Gestión</a></h1>
                            <h2><a>Sellout</a></h2> 
                        </div>
                    </div>
                        <nav style="height: 0px">
                            <ul id="menu">
                                <asp:Menu ID="Menu1" runat="server" 
                    EnableViewState="false" IncludeStyleBlock="false" Orientation="Horizontal" 
                                    DynamicPopOutImageTextFormatString="Expandir {0}" 
                                    ScrollDownText="Desplazar hacia abajo" ScrollUpText="Desplazar hacia arriba" 
                                    StaticPopOutImageTextFormatString="Expandir {0}" CssClass="menu">
                    <Items>
                        <asp:MenuItem Text="Módulos" Value="Módulos">
                            <asp:MenuItem NavigateUrl="~/Administracion/Administracion3.aspx" Text="SIMS" Value="SIMS"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/Gestion3.aspx" Text="Gestión" Value="Gestión"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                            <asp:MenuItem NavigateUrl="~/Sellout/ImportacionesSellout.aspx" Text="Importación" Value="Importación"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/DepositosBancoNew2.aspx" Text="Depósitos Bancos PSR" Value="Depósitos Bancos PSR"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Contratos.aspx" Text="Contratos" Value="Contratos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Liquidaciones.aspx" Text="Liquidaciones" Value="Liquidaciones"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                            <asp:MenuItem NavigateUrl="~/Sellout/Resumen.aspx" Text="Resumen Cta.Cte." Value="Resumen Cta.Cte."></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ResumenHruta.aspx" Text="Resumen H.Ruta" Value="Resumen H.Ruta"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/MovimientosNew2.aspx" Text="Movimientos" Value="Movimientos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ImpoSaldosNew2.aspx" Text="Saldos Sellout" Value="Saldos Sellout"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ReportesVentas.aspx" Text="Reportes Ventas" Value="Reportes Ventas"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ComisionesPSR.aspx" Text="Comisiones PSR" Value="Comisiones PSR"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Quiebres.aspx" Text="Quiebres" Value="Quiebres"></asp:MenuItem> 
                            <asp:MenuItem NavigateUrl="~/Sellout/MapaUltimaPosicion.aspx" Text="Mapa Última Posición" Value="MapaUltimaPosicion"></asp:MenuItem> 
                        </asp:MenuItem>
                        <asp:MenuItem Text="Parámetros" Value="Parámetros">
                            <asp:MenuItem NavigateUrl="~/Sellout/SaldosIniciales.aspx" Text="Saldos Iniciales" Value="Saldos Iniciales"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Categorias.aspx" Text="Categorías" Value="Categorías"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Bancos.aspx" Text="Bancos" Value="Bancos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/MotivosNoCobranza.aspx" Text="Motivos No Cobranza" Value="Motivos No Cobranza"></asp:MenuItem>
                        </asp:MenuItem>
                    </Items>
                </asp:Menu>
                            </ul>
                        </nav>
                    <section id="login">
                            <asp:LoginView ID="LoginView1" runat="server" ViewStateMode="Disabled">
                                <AnonymousTemplate>
                                    <ul>                                        
                                        <li><a id="A2" runat="server" href="~/Default.aspx">Ingresar</a></li>
                                    </ul>
                                </AnonymousTemplate>
                                <LoggedInTemplate>
                                    <p>
                                        <a id="A3" runat="server" class="username"><asp:LoginName ID="LoginName1" runat="server" CssClass="username" /></a>                                     
                                        <asp:LoginStatus ID="LoginStatus1" runat="server" LogoutAction="Redirect" LogoutText="Salir" LogoutPageUrl="~/Default.aspx" />
                                    </p>
                                </LoggedInTemplate>
                            </asp:LoginView>
                        </section>
                    </div>
            </header>

<div id="wrapper">
    <div id="page" class="container">
        <asp:UpdatePanel ID="UpdatePanelStock" runat="server">
            <ContentTemplate>
            <asp:Panel ID="PanelReportes" runat="server" Width="1000px">   
                <table style="width: 100%;">
                    <tr>
                        <td rowspan="3" class="auto-style32">
                            <img alt="" src="Images/carro-verde.png" />
                        </td>
                        <td class="auto-style34">Proyección ICB Mes</td>
                        <td class="auto-style49">
                            <asp:Label ID="lblICBMes" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td rowspan="3" class="auto-style45">
                            <img alt="" src="Images/pesos-azul.png" />
                        </td>
                        <td class="auto-style50">
                            <asp:Label ID="lblRecargas" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td class="auto-style46" rowspan="3">
                            <img alt="" src="Images/pesos-rojo.png" />
                        </td>
                        <td class="auto-style36">Proyección Ventas PSR Total</td>
                        <td class="auto-style33">
                            <asp:Label ID="lblRecaudacionTotal" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style35">Proyección ICB Semana</td>
                        <td class="auto-style44" style="text-align: right">
                            <asp:Label ID="lblICBSemana" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td class="auto-style51">Proyección Ventas Caminantes</td>
                        <td class="auto-style56">Proyección Ventas PSR Propios</td>
                        <td style="text-align: right">
                            <asp:Label ID="lblRecaudacionPSR" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                        <td class="auto-style51"></td>
                        <td class="auto-style56">Proyección Ventas PSR SubAgentes</td>
                        <td>
                            <asp:Label ID="lblRecaudacionSubAgentes" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>                    
                </table> 
                </asp:Panel> 
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanelDeudaCaminantes" runat="server">
            <ContentTemplate>
                <asp:Panel ID="PanelDeudaCaminantes" runat="server" Width="1000px">
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style55">
                            <asp:Label ID="Label2" runat="server" Text="DEUDA CAMINANTES" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label3" runat="server" Font-Size="Medium" Text="Caminante "></asp:Label>
                            <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Height="30px" Width="300px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                  </table>
                  <table style="width: 100%;">
                    <tr>                    
                        <td>
                            <asp:Panel ID="PanelTortaDeudaCaminantes" runat="server" Height="450px" Width="400px">
                                <rsweb:ReportViewer ID="ReportViewerTortaDeudaCaminantes" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="500px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" 
                         Enabled="False"
                        CssClass="aspNetDisabled" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False" Width="400px">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>                           
                            </asp:Panel> 
                        </td>
                        <td>
                            <asp:Panel ID="PanelGrillaDeudaCaminantes" runat="server" Height="450px" Width="580px" ScrollBars="Auto">
                            <rsweb:ReportViewer ID="ReportViewerGrillaDeudaCaminantes" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="500px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" 
                         Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="580px" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                            </asp:Panel> 
                        </td>
                    </tr>
                </table>
            </asp:Panel> 
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantes" EventName="SelectedIndexChanged" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanelVentasCaminantes" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="PanelVtasCaminantes" runat="server" Width="1000px" Height="350px">
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style59">
                            <asp:Label ID="Label5" runat="server" Text="VENTAS CAMINANTES" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label6" runat="server" Font-Size="Medium" Text="Caminante "></asp:Label>
                            <asp:DropDownList ID="DropDownListCaminantesVentas" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Height="30px" Width="200px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label4" runat="server" Font-Size="Medium" Text="PSR "></asp:Label>
                            <asp:DropDownList ID="DropDownListPSRVtasCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesPSR" DataTextField="DetallePSR" DataValueField="idPSR" Height="30px" Width="260px" Enabled="False">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" PromptText="" QueryPattern="Contains" TargetControlID="DropDownListPSRVtasCaminantes">
                                </asp:ListSearchExtender>
                        </td>
                    </tr>
                </table> 
                <table class="auto-style58">
                    <tr>
                        <td class="auto-style52">
                            <asp:Panel ID="PanelVentasCaminantes" runat="server" Height="300px" Width="1000px">
                            <rsweb:ReportViewer ID="ReportViewerVentasCaminantes" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" Enabled="False"
                        CssClass="aspNetDisabled" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False" Width="990px">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                            </asp:Panel>
                            <asp:Panel ID="PanelVentasCaminantesPSR" runat="server" Height="300px" Width="1000px">
                            <rsweb:ReportViewer ID="ReportViewerVentasCaminantesPSR" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" Enabled="False"
                        CssClass="aspNetDisabled" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False" Width="990px">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                            </asp:Panel> 
                        </td>
                    </tr>
                </table>                                              
            </asp:Panel>
                <input id="hideidPersonal" type="hidden" runat="server" />
                <input id="hideidPersonalVentas" type="hidden" runat="server" />
                <input id="hideidPSRVtaCaminante" type="hidden" runat="server" />
</ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantesVentas" EventName="SelectedIndexChanged" />
            </Triggers>
</asp:UpdatePanel>
<asp:UpdatePanel ID="UpdatePanelVentasPSR" runat="server">
            <ContentTemplate>
                <asp:Panel ID="PanelVtasPSR" runat="server" Width="1000px" Height="370px">
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style60">
                            <asp:Label ID="Label1" runat="server" Text="VENTAS PSR" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                            &nbsp;<asp:CheckBox ID="chkVtasCaminantes" runat="server" AutoPostBack="True" Font-Bold="True" Text="Vtas. Caminantes" ToolTip="Seleccionar todas / ninguna de las SIMs" /></td>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style62">
                            <asp:Label ID="Label7" runat="server" Font-Size="Medium" Text="Caminante "></asp:Label>
                            <asp:DropDownList ID="DropDownListCaminantesPSRVentas" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSRCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Height="30px" Width="200px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label23" runat="server" Font-Size="Medium" Text="PSR "></asp:Label>
                            <asp:DropDownList ID="DropDownListPSRVentas" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSR" DataTextField="DetallePSR" DataValueField="idPSR" Height="30px" Width="260px" Enabled="False">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                            <asp:ListSearchExtender ID="ListSearchExtender2" runat="server" PromptText="" QueryPattern="Contains" TargetControlID="DropDownListPSRVentas">
                                </asp:ListSearchExtender>
                        </td>
                    </tr>
                </table> 
                <table class="auto-style57">
                    <tr>
                        <td class="auto-style54">
                            <asp:Panel ID="PanelVentasPSR" runat="server" Height="327px" Width="1000px" ScrollBars="Auto">
                            <rsweb:ReportViewer ID="ReportViewerVentasPSR" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="990px" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                            </asp:Panel> 
                        </td>
                   </tr>
                </table>                                              
            </asp:Panel>
                <input id="hideidPSRCaminante" type="hidden" runat="server" />
                <input id="hideidPSR" type="hidden" runat="server" />
</ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DropDownListPSRVentas" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="DropDownListCaminantesVentas" EventName="SelectedIndexChanged" />
            </Triggers>
</asp:UpdatePanel>
            
        
    <asp:SqlDataSource ID="SqlDataSourceDatosProductosVendidos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRVisitados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRecargas" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaja" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idCaja, Caja FROM [Cajas] ORDER BY Caja"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNSE" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idNSE, NSE FROM [NSE] ORDER BY NSE"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNIM" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idNIM, NIM FROM [NIM] ORDER BY NIM"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosBloque" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idBloque, DetalleBloque FROM [Vista_Bloques] ORDER BY DetalleBloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemitosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idRemitoCaminante, RemitoCaminante FROM [RemitosCaminantes] ORDER BY RemitoCaminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE Situacion = 'Activo' ORDER BY Caminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSRCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE Situacion = 'Activo' ORDER BY Caminante"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] ORDER BY DetallePSR"></asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosVencimientos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosICB" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosICBCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosTortaDeudaCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosGrillaDeudaCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosVentasCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosVentasCaminantesPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosVentasPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" >
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" >
    </asp:SqlDataSource>
        </div>
</div>

<div id="footer" runat="server">
<p>&copy; <a href="http://arturocalcagno.com">Arturo Calcagno</a> para Districell.com</p>
</div>
    </form>
</body>
</html>
