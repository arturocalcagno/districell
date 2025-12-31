<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Gestion3.aspx.vb" Inherits="Districell.Gestion3" %>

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
        .auto-style8 {
            border-style: solid;
            border-width: 1px;
            padding: 1px;
            text-align: center;
        }
        .auto-style21 {
            height: 35px;
            width: 400px;
        }
        .auto-style23 {
            width: 99%;
        }
        .auto-style24 {
            width: 140px;
        }
        .auto-style26 {
            text-align: right;
        }
        .auto-style27 {
            width: 280px;
        }
        </style>
</head>
<body>
    <form id="form1" runat="server">
    <header>
        <asp:ScriptManager runat="server" EnableScriptGlobalization="True" EnableScriptLocalization="true"
                  LoadScriptsBeforeUI="true" ></asp:ScriptManager>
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
                            <asp:MenuItem NavigateUrl="~/Administracion/Administracion3.aspx" Text="SIMS" Value="SIMS"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Sellout2.aspx" Text="Sellout" Value="Sellout"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                            <asp:MenuItem NavigateUrl="~/Gestion/CerrarHrutas.aspx" Text="Cerrar H.Rutas" Value="CerrarHrutas"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                            <asp:MenuItem NavigateUrl="~/Gestion/ConsultaActivaciones.aspx" Text="Activaciones" Value="Activaciones"></asp:MenuItem>
                            <%--<asp:MenuItem NavigateUrl="~/Gestion/ConsultaPSR.aspx" Text="Actividad PSR" Value="Actividad PSR"></asp:MenuItem>--%>
                            <asp:MenuItem NavigateUrl="~/Gestion/ResumenCategorias.aspx" Text="Resumen Categorías" Value="Resumen Categorías"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/ResumenDepositosBanco.aspx" Text="Depósitos Banco" Value="Depósitos Banco"></asp:MenuItem>
                             <asp:MenuItem NavigateUrl="~/Gestion/ReporteVisitasNew.aspx" Text="Supervisión Visitas" Value="Supervisión Visitas"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/ConsultaEliminados.aspx" Text="Movimientos Eliminados" Value="Movimientos Eliminados"></asp:MenuItem>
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
            <asp:Panel ID="PanelReportes" runat="server" Width="1000px">   
                <table style="width: 100%;">
                    <tr>
                        <td rowspan="3" class="auto-style32">
                            <img alt="" src="Images/carro-verde.png" />
                        </td>
                        <td class="auto-style34">Proyección ICB Mes</td>
                        <td class="auto-style26">
                            <asp:Label ID="lblICBMes" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td rowspan="3" class="auto-style45">
                            <img alt="" src="Images/pesos-azul.png" />
                        </td>
                        <td class="auto-style24">
                            <asp:Label ID="lblRecargas" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td class="auto-style46" rowspan="3">
                            <img alt="" src="Images/pesos-rojo.png" />
                        </td>
                        <td class="auto-style27">Proyección Ventas PSR Total</td>
                        <td class="auto-style26">
                            <asp:Label ID="lblRecaudacionTotal" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style35">Proyección ICB Semana</td>
                        <td class="auto-style44" style="text-align: right">
                            <asp:Label ID="lblICBSemana" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                        <td class="auto-style24">Proyección Ventas Caminantes</td>
                        <td class="auto-style27">Proyección Ventas PSR Propios</td>
                        <td class="auto-style26">
                            <asp:Label ID="lblRecaudacionPSR" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                        <td class="auto-style24"></td>
                        <td class="auto-style27">Proyección Ventas PSR SubAgentes</td>
                        <td class="auto-style26">
                            <asp:Label ID="lblRecaudacionSubAgentes" runat="server" Font-Size="Medium" Text=""></asp:Label>
                        </td>
                    </tr>                    
                </table> 
                </asp:Panel> 
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanelICB" runat="server">
            <ContentTemplate>
            <asp:Panel ID="PanelICB" runat="server" Width="1000px">                       
                <table class="auto-style23">
                    <tr>
                        <td class="auto-style21" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            &nbsp;&nbsp;<asp:Label ID="Label23" runat="server" Font-Bold="True" Font-Size="X-Large" Text="ICB"></asp:Label>
                        </td>
                        <td class="auto-style2" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:RadioButton ID="rbICBTotal" runat="server" AutoPostBack="True" Checked="True" Font-Bold="True" Font-Size="Large" GroupName="ICBTotal" Text="Total" ValidationGroup="ICBTotal" />
                            <asp:RadioButton ID="rbICBCaminantes" runat="server" AutoPostBack="True" Font-Bold="True" Font-Size="Large" GroupName="ICBTotal" Text="Caminantes" ValidationGroup="ICBTotal" />
                            <asp:RadioButton ID="rbICBTerritorios" runat="server" AutoPostBack="True" Font-Bold="True" Font-Size="Large" GroupName="ICBTotal" Text="Territorios" ValidationGroup="ICBTotal" />
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8" colspan="2">    
                                    <asp:Panel ID="Panel3" runat="server" Width="990px" Height="450px">
                                <rsweb:ReportViewer ID="ReportViewerICB" runat="server" AsyncRendering="False" CssClass="aspNetDisabled" Enabled="False" Font-Names="Verdana" Font-Size="8pt" Height="300px" InternalBorderStyle="None" KeepSessionAlive="True" ShowBackButton="False" ShowFindControls="False" ShowPageNavigationControls="False" ShowRefreshButton="False" ShowToolBar="False" ShowWaitControlCancelLink="False" ShowZoomControl="False" SizeToReportContent="True" Width="990px">
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                </rsweb:ReportViewer>
                        </asp:Panel>                                           
                            &nbsp;</td>
                    </tr>              
                </table>   
                <asp:Panel ID="PanelPSRSinActividad" runat="server" Visible="False">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style21" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:Label ID="Label1" runat="server" Text="PSR Sin Actividad" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                        <td class="auto-style2" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;">
                            <asp:RadioButton ID="rbPSRTotal" runat="server" AutoPostBack="True" Checked="True" Font-Bold="True" Font-Size="Large" GroupName="PSRTotal" Text="Total" ValidationGroup="PSRTotal" />
                            <asp:RadioButton ID="rbPSRCaminantes" runat="server" AutoPostBack="True" Font-Bold="True" Font-Size="Large" GroupName="PSRTotal" Text="Caminantes" ValidationGroup="PSRTotal" />
                            <asp:RadioButton ID="rbPSRSupervisores" runat="server" AutoPostBack="True" Font-Bold="True" Font-Size="Large" GroupName="PSRTotal" Text="Supervisores" ValidationGroup="PSRTotal" />
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8" colspan="2">    
                        </td>
                    </tr>
                </table> 
                </asp:Panel>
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
<p>&copy; <a href="http://arturocalcagno.com">Arturo Calcagno</a> para Districell.com</p>
</div>
    </form>
</body>
</html>
