<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Gestion.aspx.vb" Inherits="Districell.Gestion" %>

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
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <header>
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
                        <asp:MenuItem Text="Administración" Value="Administración" NavigateUrl="~/Administracion/Administracion.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                        </asp:MenuItem>
                        <asp:MenuItem Text="Parámetros" Value="Parámetros">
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
                <div id="banner">
	<div id="slider">
		<div class="viewer">
			<div class="reel">
				<div class="slide">
					<h2>Trazabilidad de Tarjetas SIM.</h2>
					<p>Tareas de Pedido, Activación y Seguimiento.</p>
					<img src="Images/pic01.jpg" alt="" /> </div>
				<div class="slide">
					<h2>Puntos de SIMs y Recargas (PSR) .</h2>
					<p>Alta, Asignación de Rutas y Seguimiento Comercial.</p>
					<img src="Images/pic02.jpg" alt="" /> </div>
				<div class="slide">
					<h2>Caminantes.</h2>
					<p>Registro, Planificación y Seguimiento de tareas.</p>
					<img src="Images/pic03.jpg" alt="" /> </div>
			</div>
		</div>
		<div class="indicator">
			<ul>
				<li class="active">1</li>
				<li>2</li>
				<li>3</li>
			</ul>
		</div>
	</div>
	<script type="text/javascript">
	    $('#slider').slidertron({
	        viewerSelector: '.viewer',
	        reelSelector: '.viewer .reel',
	        slidesSelector: '.viewer .reel .slide',
	        advanceDelay: 4000,
	        speed: 'slow',
	        navPreviousSelector: '.previous-button',
	        navNextSelector: '.next-button',
	        indicatorSelector: '.indicator ul li',
	        slideLinkSelector: '.link'
	    });
	</script> 
</div>
            </div>
        <div id="footer" runat="server">
<p>&copy; <a href="http://arcesoluciones.com.ar">Arce Soluciones</a> para Districell.com</p>
</div>
    </form>
</body>
</html>
