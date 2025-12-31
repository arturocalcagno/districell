<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Mapas.aspx.vb" Inherits="Districell.Mapas" %>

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
<link href="css/administracion.css" rel="stylesheet" type="text/css" media="all" />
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
        .auto-style1 {
            width: 122px;
        }
        .auto-style3 {
            width: 432px;
        }
        .auto-style5 {
            width: 63px;
        }
        .auto-style8 {
            width: 113px;
        }
        .auto-style10 {
            width: 130px;
        }
        </style>
    <meta name="viewport" content="initial-scale=1.0, width=device-width"/>
    <script type="text/javascript" charset="UTF-8" src="https://js.api.here.com/v3/3.0/mapsjs-core.js"></script>
    <script type="text/javascript" charset="UTF-8" src="https://js.api.here.com/v3/3.0/mapsjs-service.js"></script>
    <script type="text/javascript" charset="UTF-8" src="https://js.api.here.com/v3/3.0/mapsjs-ui.js"></script>
    <script type="text/javascript" charset="UTF-8" src="https://js.api.here.com/v3/3.0/mapsjs-mapevents.js"></script>

    <script>
        function cargaMapa() {
            var platform = new H.service.Platform({
                'app_id': 'SC34dZGQJ9v6SKrqv8o2',
                'app_code': 'aWdgYgfAqklRx7D6lptA2Q'
            });

            // Obtain the default map types from the platform object:
            var defaultLayers = platform.createDefaultLayers();

            // Instantiate (and display) a map object:
            var map = new H.Map(
                document.getElementById('divmapa'),
                defaultLayers.normal.map,
                {
                    zoom: 10,
                    center: { lat: -32.8900, lng: -68.8400 }
                });
            // Enable the event system on the map instance:
            var mapEvents = new H.mapevents.MapEvents(map);
            // Add event listener:
            map.addEventListener('tap', function (evt) {
                // Log 'tap' and 'mouse' events:
                console.log(evt.type, evt.currentPointer.type);
            });
            // Instantiate the default behavior, providing the mapEvents object:
            var behavior = new H.mapevents.Behavior(mapEvents);
        }
        function centrarMapa(latitud, longitud) {
            var platform = new H.service.Platform({
                'app_id': 'SC34dZGQJ9v6SKrqv8o2',
                'app_code': 'aWdgYgfAqklRx7D6lptA2Q'
            });
            // Obtain the default map types from the platform object:
            var defaultLayers = platform.createDefaultLayers();
            // Instantiate (and display) a map object:
            var map = new H.Map(
                document.getElementById('divmapa'),
                defaultLayers.normal.map,
                {
                    zoom: 10,
                    center: { lat: latitud, lng: longitud }
                });
            //map.setCenter({ lat: -32.8900, lng: -68.8400 });
        }
        function buscarDomicilio(domicilio) {
            var platform = new H.service.Platform({
                'app_id': 'SC34dZGQJ9v6SKrqv8o2',
                'app_code': 'aWdgYgfAqklRx7D6lptA2Q'
            });
            // Obtain the default map types from the platform object:
            var defaultLayers = platform.createDefaultLayers();
            // Instantiate (and display) a map object:
            var map = new H.Map(
                document.getElementById('divmapa'),
                defaultLayers.normal.map,
                {
                    zoom: 10,
                    center: { lat: -32.8900, lng: -68.8400 }
                });
            //map.setCenter({ lat: -32.8900, lng: -68.8400 });
            // Enable the event system on the map instance:
            var mapEvents = new H.mapevents.MapEvents(map);
            // Add event listener:
            map.addEventListener('tap', function (evt) {
                // Log 'tap' and 'mouse' events:
                console.log(evt.type, evt.currentPointer.type);
            });
            // Instantiate the default behavior, providing the mapEvents object:
            var behavior = new H.mapevents.Behavior(mapEvents);
            // Create the parameters for the geocoding request:
            var geocodingParams = {
                searchText: domicilio
            };
            // Define a callback function to process the geocoding response:
            var onResult = function (result) {
                var locations = result.Response.View[0].Result,
                position,
                marker;
                // Add a marker for each location found
                    position = {
                        lat: locations[0].Location.DisplayPosition.Latitude,
                        lng: locations[0].Location.DisplayPosition.Longitude
                    };
                    document.getElementById('txtLatitud').value = locations[0].Location.DisplayPosition.Latitude;
                    document.getElementById('txtLongitud').value = locations[0].Location.DisplayPosition.Longitude;
                    document.getElementById('txtResultado').value = locations[0].Location.Address.Label;
                    map.setCenter(position);
                    map.setZoom(15);
                    marker = new H.map.Marker(position);
                    map.addObject(marker);
            };
            // Get an instance of the geocoding service:
            var geocoder = platform.getGeocodingService();
            // Call the geocode method with the geocoding parameters,
            // the callback and an error callback function (called if a
            // communication error occurs):
            geocoder.geocode(geocodingParams, onResult, function (e) {
                alert(e);
            });
        }
        function demoInversa(posicion) {
            var platform = new H.service.Platform({
                'app_id': 'SC34dZGQJ9v6SKrqv8o2',
                'app_code': 'aWdgYgfAqklRx7D6lptA2Q'
            });
            // Get default map types from the platform object:
            var defaultLayers = platform.createDefaultLayers();
            // Instantiate (and display) a map object:
            var map = new H.Map(
                document.getElementById('divmapa'),
                defaultLayers.normal.map,
                {
                    zoom: 10,
                    center: { lat: -32.8900, lng: -68.8400 }
                });
            // Enable the event system on the map instance:
            var mapEvents = new H.mapevents.MapEvents(map);
            // Add event listener:
            map.addEventListener('tap', function (evt) {
                // Log 'tap' and 'mouse' events:
                console.log(evt.type, evt.currentPointer.type);
            });
            // Instantiate the default behavior, providing the mapEvents object:
            var behavior = new H.mapevents.Behavior(mapEvents);
            var reverseGeocodingParameters = {
                prox: posicion,
                mode: 'retrieveAddresses',
                maxresults: 1
            };
            // Define a callback function to process the geocoding response:
            var onSuccess = function (result) {
                //map.setZoom(15);
                var location = result.Response.View[0].Result[0];
                var position = { lat: location.Location.DisplayPosition.Latitude, lng: location.Location.DisplayPosition.Longitude };
                document.getElementById('txtDomicilio').value = location.Location.Address.Label;
                map.setCenter(position);
                map.setZoom(15);
                marker = new H.map.Marker(position);
                map.addObject(marker);
            };

            // Get an instance of the geocoding service:
            var geocoder = platform.getGeocodingService();         
            geocoder.reverseGeocode(reverseGeocodingParameters, onSuccess, function (e) { alert(e); });
        }
        function cargarPSR(latitud, longitud) {
            var platform = new H.service.Platform({
                'app_id': 'SC34dZGQJ9v6SKrqv8o2',
                'app_code': 'aWdgYgfAqklRx7D6lptA2Q'
            });

            // Obtain the default map types from the platform object:
            var defaultLayers = platform.createDefaultLayers();

            // Instantiate (and display) a map object:
            var map = new H.Map(
                document.getElementById('divmapa'),
                defaultLayers.normal.map,
                {
                    zoom: 10,
                    center: { lat: -32.8900, lng: -68.8400 }
                });
            // Enable the event system on the map instance:
            var mapEvents = new H.mapevents.MapEvents(map);
            // Add event listener:
            map.addEventListener('tap', function (evt) {
                // Log 'tap' and 'mouse' events:
                console.log(evt.type, evt.currentPointer.type);
            });
            // Creamos un grupo para asignar los clientes
            //group = new H.map.group();
            // Armamos un bucle para el array de datos
            // for (x = 0; x < psr.length; x++)
            //{
            //    marker = new H.map.Marker(psr[x]);
                //group.addObject(marker);
            //}          
            //map.addObject(marker);
            //marker = new H.map.Marker(psr[0]);
            //map.addObject(marker);
            // Posicionamos en el mapa a partir de latitud y longitud
            // var cliente = psr;
            // document.getElementById('txtDomicilio').value = location.Location.Address.Label;
            // map.setCenter(cliente);
            // map.setZoom(15);
            // marker = new H.map.Marker(cliente);
            // map.addObject(marker);

            //var position = psr;
            //map.setCenter(position);
            //map.setZoom(15);
            //marker = new H.map.Marker(position);
            //map.addObject(marker);

            group = new H.map.group();
            // Armamos un bucle para el array de datos
            //for (x = 0; x < latitud.length; x++)
            //{
            var position = { lat: this.javaSerial.Serialize(latitud[0]), lng: this.javaSerial.Serialize(longitud[0]) };
            map.setCenter(position);
            map.setZoom(15);
            marker = new H.map.Marker(position);
            map.addObject(marker);
            //}          
            //map.addObject(group);
        }
    </script>
</head>
<body onload="cargaMapa();" >
    <form id="form1" runat="server">
    <header>
        <asp:ScriptManager runat="server" EnableScriptGlobalization="True" EnablePageMethods="True"></asp:ScriptManager>
                <div class="content-wrapper">
                    <div class="float-left">
                        <div id="logo">
			                <h1><a>Districell Gestión</a></h1>
                            <h2><a>Administración</a></h2> 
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
                            <asp:MenuItem NavigateUrl="~/Sellout/Sellout.aspx" Text="Sellout" Value="Sellout"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Gestion/Gestion2.aspx" Text="Gestión" Value="Gestión"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Operaciones" Value="Operaciones">
                            <asp:MenuItem NavigateUrl="~/Administracion/Pedidos.aspx" Text="Pedidos" Value="Pedidos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/IngresoRemitos.aspx" Text="Ingreso Remitos" Value="Ingreso Remitos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Activacion.aspx" Text="Activación" Value="Activación"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Etiquetas.aspx" Text="Etiquetas" Value="Etiquetas"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/PSR.aspx" Text="PSR" Value="PSR"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Importaciones.aspx" Text="Importaciones" Value="Importaciones"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/BajaNSE.aspx" Text="Baja NSE" Value="Baja NSE"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/HojasDeRuta.aspx" Text="Hojas De Ruta" Value="Hojas De Ruta"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Consultas" Value="Consultas">
                            <asp:MenuItem NavigateUrl="~/Administracion/Mapas.aspx" Text="Mapas" Value="Mapas"></asp:MenuItem>
                        </asp:MenuItem>
                        <asp:MenuItem Text="Parámetros" Value="Parámetros">
                            <asp:MenuItem NavigateUrl="~/Administracion/Productos.aspx" Text="Productos" Value="Productos"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Personal.aspx" Text="Personal" Value="Personal"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Supervisores.aspx" Text="Supervisores" Value="Supervisores"></asp:MenuItem>
                            <asp:MenuItem NavigateUrl="~/Administracion/Localidades.aspx" Text="ICB Localidades" Value="ICB Localidades"></asp:MenuItem>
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
    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
            <asp:Panel ID="Panel1" runat="server" Width="600">
            <table style="width: 600px">
                <tr>
                    <td class="auto-style5">
                        <asp:Label ID="Label1" runat="server" Text="Latitud"></asp:Label>
                    </td>
                    <td class="auto-style1">
                        <asp:TextBox ID="txtLatitud" runat="server" Width="100px" Wrap="False">-32.8900</asp:TextBox>
                    </td>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Longitud"></asp:Label>
                    </td>
                    <td class="auto-style10">
                        <asp:TextBox ID="txtLongitud" runat="server" Width="100px" Wrap="False">-68.8400</asp:TextBox>
                    </td>
                    <td class="auto-style8">
                        <asp:Button ID="cmdCentrarDomicilio" runat="server" Text="Centrar" ToolTip="Centrar Mapa" Width="100px" />
                        <asp:Button ID="cmdPSR" runat="server" Text="PSR" />
                    </td>
                    <td>
                        <asp:Button ID="cmdGeoInversa" runat="server" Text="Buscar" ToolTip="Buscar Domicilio a partir de Latitud y Longitud" Width="100px" />
                    </td>
                </tr>
                </table>
                <table>
                <tr>
                    <td class="auto-style5">
                        <asp:Label ID="Label3" runat="server" Text="Domicilio"></asp:Label>
                    </td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtDomicilio" runat="server" Width="410px" Wrap="False" ></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="cmdBuscarDomicilio" runat="server" Text="Buscar" ToolTip="Buscar Domicilio" Width="100px" />
                    </td>
                </tr>
            </table>
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style5">
                            <asp:Label ID="Label4" runat="server" Text="Resultado"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtResultado" runat="server" Enabled="False" Width="520px" Wrap="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style5">
                            <asp:Label ID="Label6" runat="server" Text="Cliente"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCliente" runat="server" Width="520px" Wrap="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PanelLink" runat="server" Visible="False">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style5">
                            <asp:Button ID="Button1" runat="server" Text="Link" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtLink" runat="server" TextMode="MultiLine" Width="520px" style="resize:none;" Rows="2" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                </asp:Panel>
            </asp:Panel>
            <input id="hideLatitud" runat="server" type="hidden" /> 
            <input id="hideLongitud" runat="server" type="hidden" /> 
            <input id="hideidCliente" runat="server" type="hidden" />
            <input id="hideGeoInversa" runat="server" type="hidden" />
        </ContentTemplate>
    </asp:UpdatePanel>  
    <asp:UpdatePanel ID="UpdatePanelMapa" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id='divmapa' style="width:600px; height:300px;"></div>  
        </ContentTemplate> 
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="cmdCentrarDomicilio" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="cmdGeoInversa" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="cmdBuscarDomicilio" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>                      
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</div>
        <div id="footer" runat="server">
<p>&copy; <a href="http://arcesoluciones.com.ar">Arce Soluciones</a> para Districell.com</p>
</div>
    </form>
</body>
</html>
