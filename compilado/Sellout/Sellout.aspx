<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Sellout.aspx.vb" Inherits="Districell.Sellout" %>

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
<link href="css/sellout.css" rel="stylesheet" type="text/css" media="all" />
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
        .auto-style31 {
            border-style: solid;
            border-width: 1px;
            padding: 1px;
            text-align: center;
            height: 30px;
            width: 262px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <header>r>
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
                            <asp:MenuItem NavigateUrl="~/Administracion/Administracion2.aspx" Text="SIMS" Value="SIMS"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/Gestion2.aspx" Text="Gestión" Value="Gestión"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                            <asp:MenuItem NavigateUrl="~/Sellout/ImportacionesSellout.aspx" Text="Importación" Value="Importación"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/DepositosNew.aspx" Text="Depósitos" Value="Depósitos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/DepositosApp.aspx" Text="Depósitos App" Value="Depósitos App"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                            <asp:MenuItem NavigateUrl="~/Sellout/Resumen.aspx" Text="Resumen Cta.Cte." Value="Resumen Cta.Cte."></asp:MenuItem>                            
                            <asp:MenuItem NavigateUrl="~/Sellout/MovimientosNew2.aspx" Text="Movimientos" Value="Movimientos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ImpoSaldosNew2.aspx" Text="Saldos Sellout" Value="Saldos Sellout"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ReportesVentas.aspx" Text="Reportes Ventas" Value="Reportes Ventas"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/ComisionesPSR.aspx" Text="Comisiones PSR" Value="Comisiones PSR"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Parámetros" Value="Parámetros">
                            <asp:MenuItem NavigateUrl="~/Sellout/SaldosIniciales.aspx" Text="Saldos Iniciales" Value="Saldos Iniciales"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Sellout/Categorias.aspx" Text="Categorías" Value="Categorías"></asp:MenuItem>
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
            <asp:Panel ID="PanelReportes" runat="server" Width="800px">                         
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
                        <td class="auto-style2" style="text-align:center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" colspan="3">
                            <asp:Label ID="Label1" runat="server" Text="INFORMES PSR" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style8" colspan="3">    
                            <asp:Label ID="Label8" runat="server" Text="PSR Agencia = "></asp:Label>
                            <asp:Label ID="lblActualizacionPSRAgencia" runat="server"></asp:Label>     
                            <asp:Label ID="Label4" runat="server" Text=". Total PSRs Actualizados = "></asp:Label>                   
                            <asp:Label ID="lblTotalPSRAgencia" runat="server" Text=""></asp:Label>                                                 
                            &nbsp;</td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style16" colspan="3">
                            &nbsp;<asp:Label ID="Label9" runat="server" Text="PSR Frecuencia = "></asp:Label>
                            <asp:Label ID="lblActualizacionPSRFrecuencia" runat="server"></asp:Label>
                            <asp:Label ID="Label10" runat="server" Text=" (Próxima Visita). Total PSR = "></asp:Label>
                            <asp:Label ID="lblTotalPSRFrecuencia" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td style="text-align: center;border:1px solid black;border-collapse:collapse; background-color: #CCCCCC;" class="auto-style20" colspan="3">
                            <asp:Label ID="Label22" runat="server" Font-Bold="True" Font-Size="X-Large" Text="INFORMES IMPORTACIONES"></asp:Label>
                        </td>
                    </tr>
                    <tr class="nuevoEstilo1">
                        <td class="auto-style31">
                            <asp:Panel ID="PanelProductosVendidos" runat="server" ScrollBars="Auto" Height="150px" Width="265px">
                            <asp:GridView ID="GridViewDatosProductosVendidos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosProductosVendidos" GridLines="Vertical" 
                                    PageSize="6" Width="250px" 
                                    CaptionAlign="Top" Height="16px" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" DataKeyNames="Actualizacion" >
                                    <Columns>
                                        <asp:BoundField DataField="Informe" HeaderText="Informe" SortExpression="Informe" >
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Actualizacion" HeaderText="Fecha Entrega" 
                                            SortExpression="Actualizacion" DataFormatString="{0:dd/MM/yyyy}" >
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Total" HeaderText="Total" 
                                            SortExpression="Total" >
                                        <ItemStyle Width="50px" />
                                        </asp:BoundField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                        <td class="auto-style16">
                            <asp:Panel ID="PanelPSRVisitados" runat="server" Height="150px" ScrollBars="Auto" Width="265px">
                                <asp:GridView ID="GridViewDatosPSRVisitados" runat="server" AutoGenerateColumns="False" CaptionAlign="Top" cssclass="gridView" DataKeyNames="Actualizacion" DataSourceID="SqlDataSourceDatosPSRVisitados" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="16px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="250px">
                                    <Columns>
                                        <asp:BoundField DataField="Informe" HeaderText="Informe" SortExpression="Informe">
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Actualizacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ultima Visita" SortExpression="Actualizacion">
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total">
                                        <ItemStyle Width="50px" />
                                        </asp:BoundField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                        <td class="auto-style16">
                        <asp:Panel ID="PanelRecargas" runat="server" Height="150px" ScrollBars="Auto" Width="265px" >
                                <asp:GridView ID="GridViewDatosRecargas" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="Acreditacion" DataSourceID="SqlDataSourceDatosRecargas" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="16px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="250px">
                                    <Columns>
                                        <asp:BoundField DataField="Informe" HeaderText="Informe" SortExpression="Informe">
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Acreditacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Acreditación" SortExpression="Acreditacion">
                                        <ItemStyle Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total">
                                        <ItemStyle Width="50px" />
                                        </asp:BoundField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>                               
            </asp:Panel>
</ContentTemplate>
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
        <asp:SqlDataSource ID="SqlDataSourceDatosICBCaminantes" runat="server" 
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
