<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Gestion2.aspx.vb" Inherits="Districell.Gestion2" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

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
<link href="css/gestion.css" rel="stylesheet" type="text/css" media="all" />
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
        .auto-style2 {
            height: 35px;
        }
        .nuevoEstilo1 {
            font-family: Arial, Helvetica, sans-serif;
            font-size: medium;
            border-right-style: groove;
            border-right-width: thin;
            border-left-style: groove;
            border-left-width: thin;
        }
        .auto-style5 {
            height: 30px;
            text-align: center;
        }
        .auto-style8 {
            border-style: solid;
            border-width: 1px;
            padding: 1px;
            text-align: center;
        }
        .auto-style11 {
            border-style: solid;
            border-width: 1px;
            text-align: center;
        }
        .auto-style16 {
            border-style: solid;
            border-width: 1px;
            padding: 1px;
            text-align: center;
            height: 30px;
        }
        .auto-style19 {
            height: 30px;
        }
        .auto-style20 {
            height: 20px;
        }
        .auto-style21 {
            border-style: solid;
            border-width: 1px;
            text-align: center;
            width: 10px;
        }
        .auto-style25 {
            border-style: solid;
            border-width: 1px;
            padding: 1px;
            text-align: center;
            width: 15px;
        }
        .auto-style26 {
            width: 20px;
        }
        .auto-style27 {
            height: 30px;
            text-align: center;
            width: 20px;
        }
        .auto-style28 {
            height: 30px;
            width: 20px;
        }
        .auto-style29 {
            height: 20px;
            width: 20px;
        }
        .auto-style45 {
            text-align: right;
            height: 24px;
        }
        .auto-style46 {
            height: 24px;
        }
        .auto-style49 {
            text-align: right;
            height: 24px;
        }
        .auto-style50 {
            height: 24px;
        }
        .auto-style51 {
            text-align: left;
            height: 24px;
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
                            <h2><a>Gestión</a></h2> 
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
                            <asp:MenuItem NavigateUrl="~/Administracion/Administracion2.aspx" Text="SIMS" Value="SIMS"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Sellout2.aspx" Text="Sellout" Value="Sellout"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                            <asp:MenuItem NavigateUrl="~/Gestion/Liquidaciones.aspx" Text="Liquidaciones" Value="Liquidaciones"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                            <asp:MenuItem NavigateUrl="~/Gestion/ConsultaActivaciones.aspx" Text="Activaciones" Value="Activaciones"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/ConsultaPSR.aspx" Text="Actividad PSR" Value="Actividad PSR"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/ResumenCategorias.aspx" Text="Resumen Categorías" Value="Resumen Categorías"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem NavigateUrl="~/Usuarios/RegistroUsuarios.aspx" Text="Usuarios" Value="Usuarios"></asp:MenuItem>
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
            <asp:Timer ID="Timer1" runat="server" Interval="600000"></asp:Timer>
            <asp:Panel ID="PanelReportes" runat="server" Width="1000px">  
                <table style="width: 100%;">
                    <tr>
                        <td rowspan="3" class="auto-style32">
                            <img alt="" src="Images/carro-verde.png" />
                        </td>
                        <td class="auto-style50">Proyección ICB Mes</td>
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
                        <td class="auto-style50">Proyección Ventas PSR Total</td>
                        <td class="auto-style49">
                            <asp:Label ID="lblRecaudacionTotal" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style50">Proyección ICB Semana</td>
                        <td class="auto-style49">
                            <asp:Label ID="lblICBSemana" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td class="auto-style51">Proyección Ventas Caminantes</td>
                        <td class="auto-style50">Proyección Ventas PSR Propios</td>
                        <td style="text-align: right" class="auto-style50">
                            <asp:Label ID="lblRecaudacionPSR" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="auto-style50"></td>
                        <td class="auto-style49"></td>
                        <td class="auto-style50">Proyección Ventas PSR SubAgentes</td>
                        <td style="text-align: right" class="auto-style50">
                            <asp:Label ID="lblRecaudacionSubAgentes" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>                    
                </table>          
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label20" runat="server" Font-Bold="True" Font-Size="X-Large" Text="ICB TOTAL"></asp:Label>
                        </td>
                        <td style="text-align: center" class="auto-style26">
                            </td>
                        <td style="text-align: center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label24" runat="server" Font-Bold="True" Font-Size="X-Large" Text="ICB SUPERVISORES"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style25" rowspan="5">    
                            
                              <asp:Panel ID="Panel1" runat="server" Width="390px">
                                  <rsweb:ReportViewer ID="ReportViewerICB" runat="server" AsyncRendering="False" CssClass="aspNetDisabled" Enabled="False" Font-Names="Verdana" Font-Size="8pt" Height="380px" InternalBorderStyle="None" KeepSessionAlive="True" ShowBackButton="False" ShowFindControls="False" ShowPageNavigationControls="False" ShowRefreshButton="False" ShowToolBar="False" ShowWaitControlCancelLink="False" ShowZoomControl="False" SizeToReportContent="True" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="380px">
                                      <LocalReport EnableExternalImages="True">
                                      </LocalReport>
                                  </rsweb:ReportViewer>
                            </asp:Panel>                                              
                        </td>
                        <td class="auto-style27"></td>
                        <td class="auto-style11" rowspan="5">
                            <asp:Panel ID="Panel2" runat="server" Width="390px">
                                <rsweb:ReportViewer ID="ReportViewerICBSupervisores" runat="server" AsyncRendering="False" CssClass="aspNetDisabled" Enabled="False" Font-Names="Verdana" Font-Size="8pt" Height="280px" InternalBorderStyle="None" KeepSessionAlive="True" ShowBackButton="False" ShowFindControls="False" ShowPageNavigationControls="False" ShowRefreshButton="False" ShowToolBar="False" ShowWaitControlCancelLink="False" ShowZoomControl="False" SizeToReportContent="True" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="280px">
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                </rsweb:ReportViewer>
                        </asp:Panel>                         
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style28"></td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style29">
                        </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style28">&nbsp;</td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style28">&nbsp;</td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style2" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label16" runat="server" Text="ICB CAMINANTES" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8">    
                                    <asp:Panel ID="Panel3" runat="server" Width="790px">
                                <rsweb:ReportViewer ID="ReportViewerICBCaminantesTotal" runat="server" AsyncRendering="False" CssClass="aspNetDisabled" Enabled="False" Font-Names="Verdana" Font-Size="8pt" Height="280px" InternalBorderStyle="None" KeepSessionAlive="True" ShowBackButton="False" ShowFindControls="False" ShowPageNavigationControls="False" ShowRefreshButton="False" ShowToolBar="False" ShowWaitControlCancelLink="False" ShowZoomControl="False" SizeToReportContent="True" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="280px">
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                </rsweb:ReportViewer>
                        </asp:Panel>                                           
                            &nbsp;</td>
                    </tr>              
                </table> 
                <table style="width: 100%;">
                    <tr>
                        <td style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" colspan="2">
                            <asp:Label ID="Label18" runat="server" Text="STOCK" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                        <td style="text-align: center">
                            </td>
                        <td style="text-align: center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="lblActivaciones" runat="server" Font-Bold="True" Font-Size="X-Large" Text="ACTIVACIONES"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8" rowspan="5">    
                            
                              <asp:Panel ID="PanelReportStock" runat="server">
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="300px" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                            </asp:Panel>                                              
                        </td>
                        <td class="auto-style21" rowspan="2">
                            <asp:Label ID="Label17" runat="server" Text="SIMS"></asp:Label>
                            <asp:Label ID="lblTotalSIMSStock" runat="server"></asp:Label>
                        </td>
                        <td class="auto-style5"></td>
                        <td class="auto-style11" rowspan="5">
                            <asp:Panel ID="PanelBloques" runat="server">
                            <rsweb:ReportViewer ID="ReportViewer2" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="400px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="400px" KeepSessionAlive="True" ShowPageNavigationControls="False" InternalBorderStyle="None" ShowToolBar="False" SizeToReportContent="True" AsyncRendering="False">                                    
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>                                        
                                    </rsweb:ReportViewer>
                        </asp:Panel>                         
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style19"></td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style21" rowspan="2">
                            <asp:Label ID="Label19" runat="server" Text="Activadas"></asp:Label>
                            <asp:Label ID="lblSIMSActivadas" runat="server"></asp:Label>
                        </td>
                        <td class="auto-style20">
                        </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style19">&nbsp;</td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style21">
                            <asp:Label ID="Label21" runat="server" Text="Pendientes"></asp:Label>
                            <asp:Label ID="lblSIMSPendientes" runat="server"></asp:Label>
                        </td>
                        <td class="auto-style19">&nbsp;</td>
                    </tr>
                </table>      
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style2" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label1" runat="server" Text="PEDIDOS" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8">    
                            <asp:Label ID="Label8" runat="server" Text="Pedidos = "></asp:Label>
                            <asp:Label ID="lblTotalPedidos" runat="server"></asp:Label>     
                            <asp:Label ID="Label4" runat="server" Text=" del "></asp:Label>                   
                            <asp:Label ID="lblTotalPedidosDesde" runat="server" Text=""></asp:Label>
                            <asp:Label ID="Label3" runat="server" Text=" al "></asp:Label>
                            <asp:Label ID="lblTotalPedidosHasta" runat="server" Text=""></asp:Label>  
                            <asp:Label ID="Label2" runat="server" Text=" $ "></asp:Label>
                            <asp:Label ID="lblMontoTotal" runat="server" Text=""></asp:Label>                                                   
                            &nbsp;</td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style16">
                            &nbsp;<asp:Label ID="Label9" runat="server" Text="SIMs = "></asp:Label>
                            <asp:Label ID="lblTotalSIMsPedidos" runat="server"></asp:Label>
                            <asp:Label ID="Label10" runat="server" Text="Pendientes = "></asp:Label>
                            <asp:Label ID="lblPedidosPendientes" runat="server"></asp:Label>
                            &nbsp;<asp:Label ID="Label13" runat="server" Text="Pedidos y "></asp:Label>
                            <asp:Label ID="lblSIMSPedidosPendientes" runat="server"></asp:Label>
                            &nbsp;<asp:Label ID="Label14" runat="server" Text="SIMs"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td style="text-align: center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style20">
                            <asp:Label ID="Label22" runat="server" Font-Bold="True" Font-Size="X-Large" Text="REMITOS INGRESO"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style16">
                            <asp:Label ID="Label6" runat="server" Text="Total Remitos = "></asp:Label>
                            <asp:Label ID="lblTotalRemitosIngreso" runat="server"></asp:Label>
                            <asp:Label ID="Label5" runat="server" Text=" del "></asp:Label>
                            <asp:Label ID="lblTotalRemitosDesde" runat="server" Text=""></asp:Label>
                            <asp:Label ID="Label7" runat="server" Text=" al "></asp:Label>
                            <asp:Label ID="lblTotalRemitosHasta" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style16">                           
                            <asp:Label ID="Label11" runat="server" Text="Cajas = "></asp:Label>
                            <asp:Label ID="lblTotalCajasIngreso" runat="server"></asp:Label>
                            <asp:Label ID="Label12" runat="server" Text=" SIMs = "></asp:Label>
                            <asp:Label ID="lblSIMsRemitosIngreso" runat="server"></asp:Label>
                            <asp:Label ID="Label15" runat="server" Text="  Días Promedio = "></asp:Label>
                            <asp:Label ID="lblDiasPromedioIngreso" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>                               
            </asp:Panel>
</ContentTemplate>
</asp:UpdatePanel>
            
        
    <asp:SqlDataSource ID="SqlDataSourceDatosPedidos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPedido, Pedido FROM [Pedidos] ORDER BY Pedido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemitosIngreso" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idRemitoIngreso, Remito FROM [RemitosIngreso] ORDER BY Remito"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosProducto" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idProducto, CodigoProducto FROM [Productos] ORDER BY CodigoProducto"></asp:SqlDataSource>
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
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] ORDER BY Caminante"></asp:SqlDataSource>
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
        <asp:SqlDataSource ID="SqlDataSourceDatosICBSupervisores" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSourceDatosICBCaminantesTotal" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
        </div>
</div>

<div id="footer" runat="server">
<p>&copy; <a href="http://arcesoluciones.com.ar">Arce Soluciones</a> para Districell.com</p>
</div>
    </form>
</body>
</html>
