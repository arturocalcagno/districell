<%@ Page Title="Consultas -> Zonificacion" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMapa.Master" CodeBehind="Zonificacion.aspx.vb" Inherits="Districell.Zonificacion" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>    
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanelMap">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
    <script type="text/javascript">

        var poly = [];
        var markers = [];
        //var markerCluster = MarkerClusterer(map, markers);

        function colorChanged(sender) {
            var color = new String(sender.get_selectedColor());
            color = color.toLowerCase();
            document.getElementById("<%=hidecolor.ClientID%>").value = "#" + color;
            sender.get_element().BackColor = "#" + color;
        }

        function initialize() {
            map = new google.maps.Map(document.getElementById('map'), {
                zoom: 11,
                center: { lat: -32.9265136, lng: -68.7930956 },
                styles: [
                    {
                        featureType: "poi",
                        elementType: "labels",
                        stylers: [{ visibility: "off" }]
                    },
                    {
                        featureType: "transit.station.bus",
                        stylers: [{ visibility: "off" }]
                    }
                ]
            });
        }

        function init() {
            map = new google.maps.Map(document.getElementById('map'), {
                center: { lat: -32.9265136, lng: -68.7930956 },
                zoom: 11,
                mapTypeControl: false
            });

            // Add controls to the map, allowing users to hide/show features.
            var styleControl = document.getElementById('style-selector-control');
            map.controls[google.maps.ControlPosition.TOP_LEFT].push(styleControl);

            // Apply new JSON when the user chooses to hide/show features.
            document.getElementById('Ocultar').addEventListener('click', function () {
                map.setOptions({ styles: styles['hide'] });
            });
            document.getElementById('Mostrar').addEventListener('click', function () {
                map.setOptions({ styles: styles['default'] });
            });
        }

        var styles = {
            default: null,
            hide: [
                {
                    featureType: 'poi.business',
                    stylers: [{ visibility: 'off' }]
                },
                {
                    featureType: 'transit',
                    elementType: 'labels.icon',
                    stylers: [{ visibility: 'off' }]
                }
            ]
        };


        function mostrarmarca() {
            var latitud1 = '-32.9265136';
            var longitud1 = '-68.7930956';
            var latitud2 = '-32.870012';
            var longitud2 = '-68.846562';
            //var myLatlng1 = new google.maps.LatLng(latitud1, longitud1); 
            //var myLatlng2 = new google.maps.LatLng(latitud2, longitud2); 
            var myLatLng1 = { lat: -32.9265136, lng: -68.7930956 };
            var myLatLng2 = { lat: -32.870012, lng: -68.846562 };
            var icono = document.getElementById('<%=hideicono.ClientID()%>').value;
            var codigo = 'Prueba';
            var marker = new google.maps.Marker({
                position: new google.maps.LatLng(latitud1, longitud1),
                map: map,
                icon: icono,
                title: codigo
            });
            var marker = new google.maps.Marker({
                position: new google.maps.LatLng(latitud2, longitud2),
                map: map,
                icon: icono,
                title: codigo
            });
        }

        function mostrarmarca1() {
            var totalpuntos = document.getElementById('<%=hideresultado.ClientID()%>').value;
            var puntos = totalpuntos.split("C");
            for (var i = 1; i < puntos.length; i++) {
                var punto = puntos[i];
                var marca = punto.split(";");
                var icono = marca[0];
                var codigo = marca[1];
                var latitud = marca[2];
                var longitud = marca[3];
                var marker = new google.maps.Marker({
                    position: new google.maps.LatLng(latitud, longitud),
                    map: map,
                    icon: icono,
                    title: codigo
                });
            }
        }

        function mostrarmarca2(agrupados) {
            //Borramos los marcadores
            for (var i = 0; i < markers.length; i++) {
                markers[i].setMap(null);
                if (agrupados) {
                    if (markerCluster.getClusters() = 0) {
                        markerCluster.removeMarker(markers[i]);
                    }
                }
            }
            markers = [];
            var totalpuntos = document.getElementById('<%=hideresultado.ClientID()%>').value;
            if (totalpuntos != null && totalpuntos != '') {
                var puntos = totalpuntos.split("#");
                for (var i = 1; i < puntos.length; i++) {
                    var punto = puntos[i];
                    var marca = punto.split(";");
                    var icono = marca[0];
                    var codigo = marca[1];
                    var latitud = marca[2];
                    var longitud = marca[3];
                    var marker = new google.maps.Marker({
                        position: new google.maps.LatLng(latitud, longitud),
                        map: map,
                        icon: icono,
                        title: codigo
                    });
                    markers.push(marker);
                }
                // Add a marker clusterer to manage the markers.
                if (agrupados) {
                    markerCluster = new MarkerClusterer(map, markers,
                        { imagePath: 'https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/m' });
                }
                //var bounds = new google.maps.LatLngBounds();
                //for(i=0;i<markers.length;i++) {
                //    bounds.extend(markers[i].getPosition());
                //}
                ////center the map to the geometric center of all markers
                //map.setCenter(bounds.getCenter());
                //map.fitBounds(bounds);
                ////remove one zoom level to ensure no marker is on the edge.
                //    map.setZoom(map.getZoom() - 1);               
            }
        }

        function borrarmarcadores() {
            //Borramos los marcadores
            for (var i = 0; i < markers.length; i++) {
                markers[i].setMap(null);
                //markerCluster.removeMarker(markers[i]);
            }
            markers = [];
        }

        function mostrarmarca3() {
            var totalpuntos = document.getElementById('<%=hidecolor.ClientID()%>').value;
            if (totalpuntos != null && totalpuntos != '') {
                var puntos = totalpuntos.split("#");
                for (var i = 1; i < puntos.length; i++) {
                    var punto = puntos[i];
                    var marca = punto.split(";");
                    var icono = marca[0];
                    var codigo = marca[1];
                    var latitud = marca[2];
                    var longitud = marca[3];
                    var marker = new google.maps.Marker({
                        position: new google.maps.LatLng(latitud, longitud),
                        map: map,
                        icon: icono,
                        title: codigo
                    });
                    markers.push(marker);
                }
                // Add a marker clusterer to manage the markers.
                //markerCluster = new MarkerClusterer(map, markers,
                //    {imagePath: 'https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/m'});
                //var bounds = new google.maps.LatLngBounds();
                //for(i=0;i<markers.length;i++) {
                //    bounds.extend(markers[i].getPosition());
                //}
                //center the map to the geometric center of all markers
                //map.setCenter(bounds.getCenter());
                //map.fitBounds(bounds);
                //remove one zoom level to ensure no marker is on the edge.
                //    map.setZoom(map.getZoom() - 1);               
            }
        }

        function poli(dibujar) {
            var idzona = document.getElementById('<%=hidepolygonid.ClientID()%>').value;
            if (dibujar) {
                poligono = new google.maps.Polygon({
                    path: new google.maps.MVCArray(),
                    strokeColor: document.getElementById("<%=hidecolor.ClientID%>").value,
                    strokeOpacity: 0.8,
                    strokeWeight: 2,
                    fillColor: document.getElementById("<%=hideicono.ClientID%>").value,
                    fillOpacity: 0.35,
                    editable: true,
                    _uniqueId: idzona
                });
                poligono.setMap(map);
                var listenerHandle = map.addListener('click', addLatLng);
            } else {
                //detiene el dibujo del polígono y también la edición
                google.maps.event.clearListeners(map, 'click');
                //hacemos que el polígono no sea más editable
                poligono.setEditable(false);
                //en este punto tenemos que obtener la matriz con todos los puntos para guardarlos
                //tengo que recorrer el array y pasar los datos a la variable oculta hidepolygon
                var len = poligono.getPath().getLength();
                var htmlStr = '';
                for (var i = 0; i < len; i++) {
                    htmlStr += poligono.getPath().getAt(i);
                }
                document.getElementById("<%=hidepolygon.ClientID%>").value = htmlStr;
            }
        }


        // Handles click events on a map, and adds a new point to the Polyline.
        function addLatLng(event) {
            poligono.getPath().push(event.latLng);

            //var path = poligono.getPath();

            //// Because path is an MVCArray, we can simply append a new coordinate
            //// and it will automatically appear.
            //path.push(event.latLng);

            // Add a new marker at the new plotted point on the polyline.
            //var marker = new google.maps.Marker({
            //    position: event.latLng,
            //    title: '#' + path.getLength(),
            //    map: map
            //});
        }

        <%--function mostrarpoli() {
            var vertices = JSON.parse('<%=MostrarPoligono()%>');
            if (dibujar) {
                poligono = new google.maps.Polygon({
                    path: new google.maps.MVCArray(),
                    strokeColor: document.getElementById("<%=hidecolor.ClientID%>").value,
                    strokeOpacity: 0.8,
                    strokeWeight: 2,
                    fillColor: document.getElementById("<%=hidecolor.ClientID%>").value,
                    fillOpacity: 0.35,
                    editable: true
                });
                poligono.setMap(map);
                var listenerHandle = map.addListener('click', addLatLng);
            } else {
                //detiene el dibujo del polígono pero sigue en modo de edición
                google.maps.event.clearListeners(map, 'click');
                //hacemos que el polígono no sea más editable
                poligono.setEditable(false);
                //en este punto tenemos que obtener la matriz con todos los puntos para guardarlos
                //tengo que recorrer el array y pasar los datos a la variable oculta hidepolygon
                var len = poligono.getPath().getLength();
                var htmlStr = '';
                for (var i = 0; i < len; i++) {
                    htmlStr += poligono.getPath().getAt(i);
                }
                document.getElementById("<%=hidepolygon.ClientID%>").value = htmlStr;
            }
        }--%>

        function dibujarpoligonos() {
            //Borramos los marcadores
            //borrarmarcadores();
            //for (var i = 0; i < markers.length; i++) {
            //    markers[i].setMap(null);                
            //}
            //markers = []; 
            //Borramos los polígonos
            for (var i = 0; i < poly.length; i++) {
                poly[i].setMap(null);
            }
            poly = [];
            var totalzonas = document.getElementById('<%=hideresultado.ClientID()%>').value;
            var zonas = totalzonas.split("Z");
            for (var i = 1; i < zonas.length; i++) {
                var poligonCoords = [];
                var Zona = zonas[i];
                var linea = Zona.split("C");
                var idzona = linea[0];
                var totalcolor = linea[1].split('W');
                var idcolor = totalcolor[0];
                var puntos = totalcolor[1].split("/");
                for (var j = 0; j < puntos.length; j++) {
                    var marcador = puntos[j].split(",");
                    poligonCoords.push(new google.maps.LatLng(marcador[0], marcador[1]));
                }
                poly.push(new google.maps.Polygon({
                    paths: poligonCoords,
                    strokeColor: idcolor,
                    strokeOpacity: 0.8,
                    strokeWeight: 2,
                    fillColor: idcolor,
                    fillOpacity: 0.35,
                    editable: false,
                    _uniqueId: idzona
                }));
                poly[poly.length - 1].setMap(map);
            }
            map.fitBounds(poly.my_getBounds());
        }

        function quitarpoligono() {
            var posicion = document.getElementById('<%=hideresultado.ClientID()%>').value;
            for (var i = 0; i < poly.length; i++) {
                if (poly[i]._uniqueId == posicion) {
                    poly[i].setMap(null);
                }
            }
        }

        function borrarpoligonos() {
            for (var i = 0; i < poly.length; i++) {
                poly[i].setMap(null);
            }
            poly = [];
        }

        function dibujarpoligono1() {
            //Borramos los marcadores
            for (var i = 0; i < markers.length; i++) {
                markers[i].setMap(null);
            }
            markers = [];
            //Borramos los polígonos
            for (var i = 0; i < poly.length; i++) {
                poly[i].setMap(null);
            }
            poly = [];
            var totalzonas = document.getElementById('<%=hideresultado.ClientID()%>').value;
            var poligonCoords = [];
            var totalcolor = totalzonas.split("W");
            var idcolor = totalcolor[0];
            var puntos = totalcolor[1].split("/");
            for (var j = 0; j < puntos.length; j++) {
                var marcador = puntos[j].split(",");
                poligonCoords.push(new google.maps.LatLng(marcador[0], marcador[1]));
            }
            poly.push(new google.maps.Polygon({
                paths: poligonCoords,
                strokeColor: idcolor,
                strokeOpacity: 0.8,
                strokeWeight: 2,
                fillColor: idcolor,
                fillOpacity: 0.35,
                editable: false
            }));
            poly[0].setMap(map);
        }

        function dibujarpoligono2() {
            //Borramos los marcadores
            for (var i = 0; i < markers.length; i++) {
                markers[i].setMap(null);
            }
            markers = [];
            //Borramos el último polígono si hubo una zona anterior seleccionada para editar
            var posicion = document.getElementById('<%=hidezonas.ClientID()%>').value;
            //var zonaedicion = document.getElementById('<%=hidezonaedicion.ClientID()%>').value;
            //if (zonaedicion == "true") {
            //poly[posicion].setMap(null);
            //}     
            var totalzonas = document.getElementById('<%=hideresultado.ClientID()%>').value;           
                var poligonCoords = [];
                var totalcolor = totalzonas.split("W");
                var idcolor = totalcolor[0];
                var puntos = totalcolor[1].split("/");
                for (var j = 0; j < puntos.length; j++) {
                    var marcador = puntos[j].split(",");
                    poligonCoords.push(new google.maps.LatLng(marcador[0], marcador[1]));
                }
                poly.push(new google.maps.Polygon({
                    paths: poligonCoords,
                    strokeColor: idcolor,
                    strokeOpacity: 0.8,
                    strokeWeight: 2,
                    fillColor: idcolor,
                    fillOpacity: 0.35,
                    editable: false
                }));
                poly[posicion].setMap(map);
        }

        function dibujarpoligono3() {
            //Borramos los marcadores
            //for (var i = 0; i < markers.length; i++) {
            //    markers[i].setMap(null);                
            //}
            //markers = [];     
            var totalzonas = document.getElementById('<%=hideresultado.ClientID()%>').value;
            var idzona = document.getElementById('<%=hidepolygonid.ClientID()%>').value; 
                var poligonCoords = [];
                var totalcolor = totalzonas.split("W");
                var idcolor = totalcolor[0];
                var puntos = totalcolor[1].split("/");
                for (var j = 0; j < puntos.length; j++) {
                    var marcador = puntos[j].split(",");
                    poligonCoords.push(new google.maps.LatLng(marcador[0], marcador[1]));
                }
                poly.push(new google.maps.Polygon({
                    paths: poligonCoords,
                    strokeColor: idcolor,
                    strokeOpacity: 0.8,
                    strokeWeight: 2,
                    fillColor: idcolor,
                    fillOpacity: 0.35,
                    editable: false,
                    _uniqueId: idzona
                }));
                poly[poly.length - 1].setMap(map);
                //poly[posicion].setMap(map);
        }

        function ocultarpoligono() {
             //Borramos el último polígono si hubo una zona anterior seleccionada para editar
            var posicion = document.getElementById('<%=hideresultado.ClientID()%>').value;
            poly[posicion + 1].setMap(null);
        }

        function borrarpoligono() {
            poligono.setMap(null);
        }

        function editarpoligono(inicio) {
            var posicion = document.getElementById('<%=hidezonas.ClientID()%>').value;
            if (inicio) {
                poly[posicion].setEditable(true);
            } else {                
                google.maps.event.clearListeners(map, 'click');
                poly[posicion].setEditable(false);
                //en este punto tenemos que obtener la matriz con todos los puntos para guardarlos
                //tengo que recorrer el array y pasar los datos a la variable oculta hidepolygon 
                var contentString = '';
                var vertices = poly[posicion].getPath();
                for (var i =0; i < vertices.getLength(); i++) {
                    var xy = vertices.getAt(i);
                    contentString += '(' + xy.lat() + ', ' + xy.lng() + ')';
                }                
                document.getElementById("<%=hidezonaedicion.ClientID%>").value = contentString;                                   
            }

        }

        function editarpoligono1(inicio) {
            var posicion = document.getElementById('<%=hidepolygonid.ClientID()%>').value;
            if (inicio) {
                for (var i = 0; i < poly.length; i++) {
                    if (poly[i]._uniqueId == posicion) {
                         poly[i].setEditable(true);
                        }
                    }              
            } else {                
                google.maps.event.clearListeners(map, 'click');
                for (var i = 0; i < poly.length; i++) {
                    if (poly[i]._uniqueId == posicion) {
                        poly[i].setEditable(false);
                        //en este punto tenemos que obtener la matriz con todos los puntos para guardarlos
                        //tengo que recorrer el array y pasar los datos a la variable oculta hidepolygon 
                        var contentString = '';
                        var vertices = poly[i].getPath();
                        for (var j =0; j < vertices.getLength(); j++) {
                            var xy = vertices.getAt(j);
                            contentString += '(' + xy.lat() + ', ' + xy.lng() + ')';
                        }                
                        document.getElementById("<%=hidepolygon.ClientID%>").value = contentString;  
                        }
                    } 
                                                 
            }

        }

        function finedicion() {
            //detiene la edición      
            document.getElementById("<%=hidepolygon.ClientID%>").value = 'Prueba';
            //google.maps.event.clearListeners(map, 'click');
            //poly[0].setEditable(false);           
            //en este punto tenemos que obtener la matriz con todos los puntos para guardarlos
            //tengo que recorrer el array y pasar los datos a la variable oculta hidepolygon           
            //var len = poly[0].getLength();
            //var htmlStr = '';
            //for (var i = 0; i < len; i++) {
            //    htmlStr += poly[0].getAt(i);
            //}
            //document.getElementById("<%=hidepolygon.ClientID%>").value = htmlStr;                              
         }

        function dibujarpoligono() {
            //var idzona = document.getElementById('<%=hideidzona.ClientID()%>').value;
            var markers = document.getElementById('<%=hideresultado.ClientID()%>').value;           
            var poligonCoords = [];
            var puntos = markers.split('/');
            document.getElementById('Text1').value = puntos[0];
            for (var i = 0; i < puntos.length; i++) {
                var marcador = puntos[i].split(',');
                poligonCoords.push(new google.maps.LatLng(marcador[0], marcador[1]));
            }
            //poligono = new google.maps.Polygon({
            //        path: poligonCoords,
            //        strokeColor: document.getElementById("<%=hidecolor.ClientID%>").value,
            //        strokeOpacity: 0.8,
            //        strokeWeight: 2,
            //        fillColor: document.getElementById("<%=hidecolor.ClientID%>").value,
            //        fillOpacity: 0.35,
            //        editable: false
            //    });                               
            //poligono.setMap(map);
            var poly = {};
            poly[idzona] = new google.maps.Polygon({
                paths: poligonCoords,
                strokeColor: document.getElementById("<%=hidecolor.ClientID%>").value,
                strokeOpacity: 0.8,
                strokeWeight: 2,
                fillColor: document.getElementById("<%=hidecolor.ClientID%>").value,
                fillOpacity: 0.35,
                editable: false
            });
            poly[idzona].setMap(map);

        }

        function mostrarclientes() {
            //for (var i = 0; i < markers.length; i++) {
            //    markers[i].setMap(null);
            //}     
            //markers = [];
            var totalclientes = document.getElementById('<%=hideresultado.ClientID()%>').value;
            //var infoWindow = new google.maps.InfoWindow();
            //var map = new google.maps.Map(document.getElementById("map"), mapOptions);
            var clientes = totalzonas.split("C");
            for (var i = 1; i < clientes.length; i++) {
                var cliente = clientes.split(";");
                //var icono = cliente[0];            
                var icono = 'Images/Icons/g_blue.png';
                var codigo = cliente[1];
                var latitud = cliente[2];
                var longitud = cliente[3];
                //var myLatLng1 = { lat: latitud, lng: longitud };
                //var myLatlng = new google.maps.LatLng(latitud, longitud);               
                var marker = new google.maps.Marker({
                    position: new google.maps.LatLng(latitud, longitud),
                    map: map,
                    icon: icono,
                    title: codigo
                });
                //(function (marker) {
                //    // Attaching a click event to the current marker
                //    google.maps.event.addListener(marker, "click", function (e) {
                //        infoWindow.setContent(codigo);
                //        infoWindow.open(map, marker);
                //    });
                //})(marker, data);
                //markers.push(marker);
            }
            //markers[markers.length - 1].setMap(map);
        }

        //google.maps.event.addDomListener(window, 'load', initialize);

    </script>

    <script src="https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/markerclusterer.js">
    </script>

    <%--Apikey arturocalcagno.com--%>
    <%--<script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyB6MXTJG8r1OpkkODAwFIM_8qMJcXKsDcA&callback=initialize&libraries=drawing">
    </script>--%>
    <%--<%--Apikey localhost--%>
    <script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyBypzXMJLGA_Fztsl5Ti2Dsr3mWIBQywh8&callback=initialize&libraries=drawing">
    </script>

    <asp:UpdatePanel ID="UpdatePanelClientes" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        <asp:Panel ID="panelExpandClientes" runat="server" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" style="height: 24px">Clic aquí para ver los Clientes
                                            <asp:Label ID="textLabelClientes" runat="server" />
                                        </td>
                                        <td align="right" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1Clientes" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>

            <asp:Panel ID="PanelClientes" runat="server" BorderStyle="None" 
                Height="302px" BorderWidth="1px" Width="100%" ScrollBars="None">    
                
            <asp:Label ID="Label9" runat="server" Text="Razón Social: "></asp:Label>
            <asp:TextBox ID="txt_BuscarClientes" runat="server" Width="250px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarClientes" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosClientes" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" /> 
                &nbsp;<asp:Label ID="Label12" runat="server" Text="Total Consulta: "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaClientes" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>           
            <br />
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Panel ID="PanelGrillaClientes" runat="server" Height="270px" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" >
                                <asp:GridView ID="GridViewDatosClientes" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosClientes" GridLines="Vertical" 
                                    PageSize="6"
                                    CaptionAlign="Top" Height="68px" Width="100%" DataKeyNames="idCliente" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>                                        
                                        <asp:BoundField DataField="idCliente" HeaderText="idCliente" SortExpression="idCliente" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="CodCte" HeaderText="Cód.Cte." SortExpression="CodCte" />
                                        <asp:BoundField DataField="RazSocial" HeaderText="Razón Social" 
                                            SortExpression="RazSocial" />
                                        <asp:BoundField DataField="Calle" HeaderText="Calle" 
                                            SortExpression="Calle" />
                                        <asp:BoundField DataField="Altura" HeaderText="Altura" 
                                            SortExpression="Altura" />
                                        <asp:BoundField DataField="Localidad" HeaderText="Localidad" 
                                            SortExpression="Localidad" />
                                        <asp:BoundField DataField="Latitud" HeaderText="Latitud" 
                                            SortExpression="Latitud" />
                                        <asp:BoundField DataField="Longitud" HeaderText="Longitud" 
                                            SortExpression="Longitud" />
                                        <asp:BoundField DataField="Dato1" HeaderText="Dato1" 
                                            SortExpression="Dato1" />
                                        <asp:BoundField DataField="Dato2" HeaderText="Dato2" 
                                            SortExpression="Dato2" />
                                        <asp:BoundField DataField="Dato3" HeaderText="Dato3" 
                                            SortExpression="Dato3" />
                                        <asp:BoundField DataField="Dato4" HeaderText="Dato4" 
                                            SortExpression="Dato4" />
                                        <asp:BoundField DataField="Dato5" HeaderText="Dato5" 
                                            SortExpression="Dato5" />
                                        <asp:BoundField DataField="Dato6" HeaderText="Dato6" 
                                            SortExpression="Dato6" />
                                        <asp:BoundField DataField="Dato7" HeaderText="Dato7" 
                                            SortExpression="Dato7" />
                                        <asp:BoundField DataField="Dato8" HeaderText="Dato8" 
                                            SortExpression="Dato8" />
                                        <asp:BoundField DataField="Dato9" HeaderText="Dato9" 
                                            SortExpression="Dato9" />
                                        <asp:BoundField DataField="Dato10" HeaderText="Dato10" 
                                            SortExpression="Dato10" />
                                        <asp:BoundField DataField="Dato11" HeaderText="Dato11" 
                                            SortExpression="Dato11" />
                                        <asp:BoundField DataField="Dato12" HeaderText="Dato12" 
                                            SortExpression="Dato12" />
                                        <asp:BoundField DataField="Dato13" HeaderText="Dato13" 
                                            SortExpression="Dato13" />
                                        <asp:BoundField DataField="Dato14" HeaderText="Dato14" 
                                            SortExpression="Dato14" />
                                        <asp:BoundField DataField="Dato15" HeaderText="Dato15" 
                                            SortExpression="Dato15" />
                                        <asp:BoundField DataField="Dato16" HeaderText="Dato16" 
                                            SortExpression="Dato16" />
                                        <asp:BoundField DataField="Dato17" HeaderText="Dato17" 
                                            SortExpression="Dato17" />
                                    </Columns>                                 
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>                               
            </asp:Panel>
            <asp:CollapsiblePanelExtender ID="CollapsiblePanelExtender_Clientes" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelClientes" CollapseControlID="panelExpandClientes" 
                Collapsed="True" ExpandControlID="panelExpandClientes" 
                ExpandedSize="310" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Clientes" TextLabelID="textLabelClientes">
                        </asp:CollapsiblePanelExtender>   
            </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ImgBBuscarClientes" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgBTodosClientes" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>  
    <asp:UpdatePanel ID="UpdatePanelFiltros" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        <asp:Panel ID="panelExpandFiltros" runat="server" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style3">Clic aquí para ver los Filtros
                                            <asp:Label ID="textLabelFiltros" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style3" width="10px">
                                            <asp:Image ID="Image1Filtros" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
            <asp:Panel ID="PanelFiltros" runat="server" BorderStyle="Solid" 
                Height="340px" BorderWidth="1px">
                <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:CheckBox ID="chkTodosFiltros" runat="server" AutoPostBack="True" Font-Bold="True" Text="Todos / Ninguno" ToolTip="Seleccionar todos / ninguno de los Filtros" Visible="False" />
                    </td>
                    <td>
                        <asp:Label ID="Label15" runat="server" Font-Bold="True" Text="Filtro"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownListFiltros" runat="server" AppendDataBoundItems="True" AutoPostBack="true" DataSourceID="SqlDataSourceDatosListaFiltros" DataTextField="Filtro" DataValueField="idFiltro" Width="500px">
                            <asp:ListItem>Todos</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkZonasActivas" runat="server" AutoPostBack="False" Font-Bold="True" Text="Zonas Activas" ToolTip="Resultado para Zonas Activas" Visible="False" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chkSinMapa" runat="server" AutoPostBack="False" Font-Bold="True" Text="Sin Mapa" ToolTip="Resultado sin visualizar en Mapa" Visible="False" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chkIconosAgrupados" runat="server" AutoPostBack="False" Font-Bold="True" Text="Iconos Agrupados" Visible="False" />
                    </td>
                    <td>
                        <asp:ImageButton ID="ImgBuscarFiltros" runat="server" Height="30px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="30px" Visible="False" />
                    </td>
                </tr>
            </table>
                <table style="width: 100%; height: 150px;">
                    <tr>
                        <td class="auto-style19" >
                            <asp:Panel ID="PanelGrillaFiltros" runat="server" Height="150px" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" >
                                <asp:GridView ID="GridViewDatosFiltros" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosFiltros" GridLines="Vertical" 
                                    PageSize="6" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idFiltro" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idFiltro" HeaderText="idFiltro" SortExpression="idFiltro" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Icono">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="Filtro" HeaderText="Filtro" SortExpression="Filtro" />                                        
                                        <asp:BoundField DataField="Campo1" HeaderText="Campo1" SortExpression="Campo1" />
                                        <asp:BoundField DataField="Contiene1" HeaderText="Contiene1" SortExpression="Contiene1" />
                                        <asp:BoundField DataField="Condicion" HeaderText="Condición" SortExpression="Condicion" />
                                        <asp:BoundField DataField="Campo2" HeaderText="Campo2" SortExpression="Campo2" />
                                        <asp:BoundField DataField="Contiene2" HeaderText="Contiene2" SortExpression="Contiene2" />
                                    </Columns>                                 
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                    </tr>
                </table>
        <asp:Panel ID="PanelControlesFiltros" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style24" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarFiltro" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarFiltro" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarFiltro" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />                                        
                            &nbsp;<asp:ImageButton ID="ImgBModificarFiltro" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarFiltro" runat="server" Enabled="False" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Filtro Seleccionado?')" ToolTip="Eliminar" Width="20px" />
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="labelMessageFiltros" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMFiltros" runat="server" Enabled="False" 
                BorderStyle="Groove" BorderWidth="1px" Height="60px">
                <table style="width: 99%;"><tr>
                    <td style="text-align: right; width: 100px;" class="auto-style6">            
                        <asp:Label ID="Label14" runat="server" Text="Filtro"></asp:Label>            
                    </td>
                    <td colspan="5">                
                        <asp:TextBox ID="txtFiltro" runat="server" Width="500px"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Label ID="Label20" runat="server" Text="Icono"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:DropDownList ID="DropDownListIconos" runat="server" Height="20px" style="margin-left: 0px" Width="150px">
                            <asp:ListItem Value="Images/Icons/g_black.png">Negro</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_blue.png">Azul</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_brown.png">Marrón</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_gray.png">Gris</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_green.png">Verde</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_orange.png">Naranja</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_red.png">Rojo</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_white.png">Blanco</asp:ListItem>
                            <asp:ListItem Value="Images/Icons/g_yellow.png">Amarillo</asp:ListItem>                          
                        </asp:DropDownList>
                    </td>
            </tr>
                    <tr>
                        <td class="auto-style6" style="text-align: right; width: 100px;">
                            <asp:Label ID="Label16" runat="server" Text="Campo1"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListCampo1" runat="server" Height="20px" style="margin-left: 0px" Width="150px">
                                <asp:ListItem>CodCte</asp:ListItem>
                                <asp:ListItem>RazSocial</asp:ListItem>
                                <asp:ListItem>Localidad</asp:ListItem>
                                <asp:ListItem>Dato1</asp:ListItem>
                                <asp:ListItem>Dato2</asp:ListItem>
                                <asp:ListItem>Dato3</asp:ListItem>
                                <asp:ListItem>Dato4</asp:ListItem>
                                <asp:ListItem>Dato5</asp:ListItem>
                                <asp:ListItem>Dato6</asp:ListItem>
                                <asp:ListItem>Dato7</asp:ListItem>
                                <asp:ListItem>Dato8</asp:ListItem>
                                <asp:ListItem>Dato9</asp:ListItem>
                                <asp:ListItem>Dato10</asp:ListItem>
                                <asp:ListItem>Dato11</asp:ListItem>
                                <asp:ListItem>Dato12</asp:ListItem>
                                <asp:ListItem>Dato13</asp:ListItem>
                                <asp:ListItem>Dato14</asp:ListItem>
                                <asp:ListItem>Dato15</asp:ListItem>
                                <asp:ListItem>Dato16</asp:ListItem>
                                <asp:ListItem>Dato17</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="text-align: right">
                            
                            <asp:Label ID="Label18" runat="server" Text="Contiene1"></asp:Label>
                            
                        </td>
                        <td>
                            <asp:TextBox ID="txtContiene1" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="rbY" runat="server" Checked="True" GroupName="Y" ValidationGroup="Y" AutoPostBack="True" Text="Y" />
                        </td>
                        <td>
                            <asp:RadioButton ID="rbO" runat="server" AutoPostBack="True" GroupName="Y" Text="O" ValidationGroup="Y" />
                        </td>
                        <td>
                            <asp:Label ID="Label17" runat="server" Text="Campo2"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListCampo2" runat="server" Height="20px" style="margin-left: 0px" Width="150px">
                                <asp:ListItem>Ninguno</asp:ListItem>
                                <asp:ListItem>CodCte</asp:ListItem>
                                <asp:ListItem>RazSocial</asp:ListItem>
                                <asp:ListItem>Localidad</asp:ListItem>
                                <asp:ListItem>Dato1</asp:ListItem>
                                <asp:ListItem>Dato2</asp:ListItem>
                                <asp:ListItem>Dato3</asp:ListItem>
                                <asp:ListItem>Dato4</asp:ListItem>
                                <asp:ListItem>Dato5</asp:ListItem>
                                <asp:ListItem>Dato6</asp:ListItem>
                                <asp:ListItem>Dato7</asp:ListItem>
                                <asp:ListItem>Dato8</asp:ListItem>
                                <asp:ListItem>Dato9</asp:ListItem>
                                <asp:ListItem>Dato10</asp:ListItem>
                                <asp:ListItem>Dato11</asp:ListItem>
                                <asp:ListItem>Dato12</asp:ListItem>
                                <asp:ListItem>Dato13</asp:ListItem>
                                <asp:ListItem>Dato14</asp:ListItem>
                                <asp:ListItem>Dato15</asp:ListItem>
                                <asp:ListItem>Dato16</asp:ListItem>
                                <asp:ListItem>Dato17</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label19" runat="server" Text="Contiene2"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtContiene2" runat="server" Width="100px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
    </asp:Panel>
            <asp:CollapsiblePanelExtender ID="CollapsiblePanelExtender_Filtros" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelFiltros" CollapseControlID="panelExpandFiltros" 
                Collapsed="True" ExpandControlID="panelExpandFiltros" 
                ExpandedSize="280" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Filtros" TextLabelID="textLabelFiltros">
                        </asp:CollapsiblePanelExtender>   
            <input id="hideidfiltro" runat="server" type="hidden" />
            <input id="hideidfiltroeditar" runat="server" type="hidden" />
            <input id="hideidlistafiltro" runat="server" type="hidden" />
            <input id="hidemodificarfiltro" runat="server" type="hidden" />
            <input id="hidecampo1" runat="server" type="hidden" />
            <input id="hidecampo2" runat="server" type="hidden" />
            <input id="hideicono" runat="server" type="hidden" />
            <input id="hideconsulta" runat="server" type="hidden" />
            <input id="hideclientesfiltro" runat="server" type="hidden" />
            <input id="hidezonasfiltro" runat="server" type="hidden" />
            <input id="hidetotalclientes" runat="server" type="hidden" />
            <input id="hidetotalzonas" runat="server" type="hidden" />
            </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ImgBGuardarFiltro" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgBEliminarFiltro" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>  
    <table style="width: 100%">
        <tr>
            <td>                       
                        <asp:Panel ID="PanelMap" runat="server" BorderStyle="Groove" Height="615px" Width="100%">
                            <div id="map" style="height:615px;width:1100px">   
                            </div>
                        </asp:Panel>   
            </td>
            <td>          
                <asp:UpdatePanel ID="UpdatePanelMap" runat="server" >
                    <ContentTemplate>
                        <asp:Panel ID="PanelFiltrosNew" runat="server" Width="390px" BorderStyle="Groove" 
                                BorderWidth="2px" Height="217px">
                            <table>
                                <tr>
                                    <td class="style12" style="width: 113px; height: 30px;">
                                        <asp:CheckBox ID="chkTodosFiltrosNew" runat="server" AutoPostBack="True" 
                                            Font-Bold="True" Text="Filtro: Todos / Ninguno" 
                                            ToolTip="Seleccionar todos / ninguno de los Filtros" />
                                    </td>
                                    <td class="style12" style="width: 71px; height: 30px;">
                                        <asp:CheckBox ID="chkZonasActivasNew" runat="server" AutoPostBack="False" Font-Bold="True" Text="Zonas Activas" ToolTip="Resultado para Zonas Activas" />
                                    </td>
                                    <td class="style12" style="width: 66px; height: 30px;">                                    
                                        <asp:ImageButton ID="ImgBuscarFiltrosNew" runat="server" Height="25px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="30px" />                                    
                                        &nbsp;<asp:ImageButton ID="ImgLimpiarClientes" runat="server" Height="25px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar Clientes" Width="30px" /></td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <asp:Panel ID="PanelGrillaFiltrosNew" runat="server" Width="380px" BorderStyle="Groove" 
                                            BorderWidth="2px" ScrollBars="Vertical" Height="180px">
                                        <asp:GridView ID="GridViewDatosFiltrosNew" runat="server" AutoGenerateColumns="False" 
                                            BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" 
                                            CellPadding="4" DataKeyNames="idFiltro" datasourceid="SqlDataSourceDatosFiltrosNew"                                  
                                            EnableSortingAndPagingCallbacks="True" HorizontalAlign="Center" Width="354px">
                                            <Columns>
                                                <asp:BoundField DataField="idFiltro" HeaderText="Filtro" InsertVisible="False" 
                                                    ReadOnly="True" SortExpression="idFiltro" Visible="False" />
                                                <asp:TemplateField HeaderText="Ver">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                        <asp:ImageField DataImageUrlField="Icono">
                                        </asp:ImageField>
                                                <asp:BoundField DataField="Filtro" HeaderText="Filtro" SortExpression="Filtro" > 
                                                    <ItemStyle Width="300px" />
                                                    </asp:BoundField>                                        
                                        <asp:BoundField DataField="Campo1" HeaderText="Campo1" SortExpression="Campo1" />
                                        <asp:BoundField DataField="Contiene1" HeaderText="Contiene1" SortExpression="Contiene1" />
                                        <asp:BoundField DataField="Condicion" HeaderText="Condición" SortExpression="Condicion" />
                                        <asp:BoundField DataField="Campo2" HeaderText="Campo2" SortExpression="Campo2" />
                                        <asp:BoundField DataField="Contiene2" HeaderText="Contiene2" SortExpression="Contiene2" />
                                            </Columns>
                                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                            <RowStyle BackColor="White" ForeColor="#003399" />
                                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                            <SortedDescendingHeaderStyle BackColor="#002876" />
                                        </asp:GridView>

                                        <asp:SqlDataSource ID="SqlDataSourceDatosFiltrosNew" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"
                                        SelectCommand="SELECT * FROM [Vista_Filtros] ORDER BY Filtro"></asp:SqlDataSource>
                                        </asp:Panel>
                                        &nbsp;</td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="PanelZonas" runat="server" Width="390px" BorderStyle="Groove" 
                                BorderWidth="2px" Height="395px">
                            <asp:Panel ID="PanelNombreZona" runat="server" BorderStyle="Groove" 
                                BorderWidth="1px" Width="390px">                            
                            
                            <table style="width: 97%" align="center">
                                <tr>
                                    <td class="style11" colspan="4">                                                                       
                                        <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Zona"></asp:Label>
                                        &nbsp;
                                        <asp:TextBox ID="txtNombreZona" runat="server" Height="20px" Width="200px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style11" colspan="2">
                                        <asp:Button ID="cmdColorZona" runat="server" Height="22px" Text="Color" />
                                        <asp:TextBox ID="txtColorZona" runat="server" Height="22px" Width="70px"></asp:TextBox>
                                        <asp:ColorPickerExtender ID="txtColor_ColorPickerExtender" 
                                            TargetControlID="txtColorZona"
                                            PopupButtonID="cmdColorZona"
                                            SampleControlID="txtColorZona"
                                            Enabled="true"
                                            runat="server">
                                        </asp:ColorPickerExtender>
                                        <%--<asp:ColorPickerExtender ID="txtColor_ColorPickerExtender" runat="server" 
                                            OnClientColorSelectionChanged="colorChanged" PopupButtonID="cmdColorZona" 
                                            SampleControlID="txtColorZona" TargetControlID="txtColorZona">
                                        </asp:ColorPickerExtender>--%>
                                    </td>
                                    <td class="style11" colspan="2">
                                        <asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Tipo"></asp:Label>
                                        <asp:DropDownList ID="DropDownListZonasTipos" runat="server" AppendDataBoundItems="True" DataSourceID="SqlDataSourceDatosZonasTipos" DataTextField="ZonaTipo" DataValueField="idZonaTipo" Width="150px">
                                            <asp:ListItem>Seleccionar</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                </table>
                                <table style="width: 97%" align="center">
                                <tr>
                                    <td class="style11" align="left">
                                        <asp:ImageButton ID="ImgNuevaZona" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" Height="25px" ImageAlign="Middle" 
                                            ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar Zona" Width="25px" />
                                        Agregar</td>
                                    <td align="left" colspan="2">
                                        <asp:ImageButton ID="ImgDibujarZona" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" Enabled="False" Height="25px" ImageAlign="Middle" 
                                            ImageUrl="~/Images/Icons/libreta.png" ToolTip="Dibujar Zona" Width="25px" />
                                        Finalizar</td>
                                    <td class="style8" align="left">
                                        <asp:ImageButton ID="ImgGuardarZona" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" Enabled="False" Height="25px" ImageAlign="Middle" 
                                            ImageUrl="~/Images/Icons/guardar.png" ToolTip="Guardar Zona" 
                                            Width="25px" />
                                        Guardar</td>
                                </tr>
                                <tr>                                
                                    <td class="style6" colspan="4" align="center">
                                    <asp:Label ID="lblAviso" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                                        &nbsp;</td>                                
                                </tr>
                                <tr>
                                    <td class="style7" align="left">
                                        <asp:ImageButton ID="ImgModificarZona" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="25px" ImageAlign="Middle" ImageUrl="~/Images/Icons/SelectInDiagram.png" ToolTip="Editar Zona" Width="25px" Enabled="False" />
                                        Editar</td>
                                    <td class="style7" align="left" colspan="2">
                                        <asp:ImageButton ID="ImgEliminarZona" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" Height="25px" ImageAlign="Middle" 
                                            ImageUrl="~/Images/Icons/borrar.png" ToolTip="Eliminar Zona" Width="25px" 
                                            Enabled="False" 
                                            OnClientClick="return confirm('¿Está seguro que desea eliminar la Zona seleccionada? Se eliminará la asignación de clientes asociados a la misma')"/>
                                        Eliminar</td>
                                    <td align="left">
                                        <asp:ImageButton ID="ImgCancelarZona" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" Height="25px" ImageAlign="Middle" 
                                            ImageUrl="~/Images/Icons/remove.png" ToolTip="Finalizar Edición Zona" 
                                            Width="25px" Enabled="False" />
                                        Cancelar</td>
                                </tr>
                            </table>
                            </asp:Panel>

                            <asp:Panel ID="PanelBotonesZonas" runat="server" BorderStyle="None" 
                                Width="365px" Height="240px" 
                                HorizontalAlign="Center">
                            <table>
                                <tr>
                                    <td class="style12" style="width: 133px; height: 33px;">
                                        <asp:CheckBox ID="chkTodosNinguno" runat="server" AutoPostBack="True" 
                                            Font-Bold="True" Text="Todas / Ninguna" 
                                            ToolTip="Seleccionar todas / ninguna de las Zonas" />
                                    </td>
                                    <td class="style12" style="width: 110px; height: 33px;">
                                        <asp:DropDownList ID="DropDownListZonasTiposBuscar" runat="server" AppendDataBoundItems="True" DataSourceID="SqlDataSourceDatosZonasTipos" DataTextField="ZonaTipo" DataValueField="idZonaTipo" Width="150px" AutoPostBack="True">
                                            <asp:ListItem>Todos Tipos</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="style12" style="width: 66px; height: 33px;">
                                        <asp:ImageButton ID="ImgVerMapa" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="25px" ImageAlign="Middle" ImageUrl="~/Images/Icons/radar4.png" ToolTip="Mostrar Selección" Width="25px" />                                        
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <asp:Panel ID="PanelGrillaZonas" runat="server" BorderStyle="Groove" Width="380px" 
                                ScrollBars="Vertical" Height="200px" 
                                HorizontalAlign="Center">
                                        <asp:GridView ID="GridViewZonas" runat="server" AutoGenerateColumns="False" 
                                            BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" 
                                            CellPadding="4" DataKeyNames="idZona" datasourceid="SqlDataSourceZonas" 
                                            EnableSortingAndPagingCallbacks="True" HorizontalAlign="Center" Width="354px">
                                            <Columns>
                                                <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                                <asp:BoundField DataField="idZona" HeaderText="idZona" InsertVisible="False" 
                                                    ReadOnly="True" SortExpression="idZona" Visible="False" />
                                                <asp:TemplateField HeaderText="Ver">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Zona" HeaderText="Zona" SortExpression="Zona" />
                                                <asp:BoundField DataField="ZonaTipo" HeaderText="Tipo" SortExpression="ZonaTipo" />
                                                <asp:BoundField DataField="Color" HeaderText="Color" SortExpression="Color" 
                                                    Visible="False" />
                                                <asp:BoundField HeaderText="Col" ReadOnly="True" />
                                            </Columns>
                                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                            <RowStyle BackColor="White" ForeColor="#003399" />
                                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                            <SortedDescendingHeaderStyle BackColor="#002876" />
                                        </asp:GridView>

                                        <asp:SqlDataSource ID="SqlDataSourceZonas" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>" 
                                            ProviderName="<%$ ConnectionStrings:SQLConnectionDistrosol.ProviderName %>" 
                                            SelectCommand="SELECT * FROM [Vista_Zonas] ORDER BY Zona, ZonaTipo"></asp:SqlDataSource>
                                        </asp:Panel>
                                        &nbsp;</td>
                                </tr>
                            </table>
                                &nbsp;</asp:Panel>
                        </asp:Panel>  
                        <input id="hidecolor" type="hidden" runat="server" />
                        <input id="hidepolygon" type="hidden" runat="server" />  
                        <input id="hidepolygonid" type="hidden" runat="server" /> 
                        <input id="hideidzona" type="hidden" runat="server" />
                        <input id="hidenombrezona" type="hidden" runat="server" />
                        <input id="hidezona" type="hidden" runat="server" />
                        <input id="hidenuevazona" type="hidden" runat="server" /> 
                        <input id="hideresultado" type="hidden" runat="server" /> 
                        <input id="hideprueba" type="hidden" runat="server" />
                        <input id="hideidZonaTipo" type="hidden" runat="server" />
                        <input id="hideidZonaTipoBuscar" type="hidden" runat="server" />
                        <input id="hidezonas" type="hidden" runat="server" />
                        <input id="hidezonaposicion" type="hidden" runat="server" />
                        <input id="hidezonaedicion" type="hidden" runat="server" />                        
        </ContentTemplate>                    
                    <%--<Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ImgBGuardarFiltro" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgBEliminarFiltro" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="chkTodosFiltrosNew" EventName="CheckedChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ImgBuscarFiltrosNew" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="GridViewZonas" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ImgNuevaZona" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgGuardarZona" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgEliminarZona" EventName="Click" />
                    </Triggers>--%>
    </asp:UpdatePanel>
            </td>
        </tr>
        <tr> 
            <td colspan="2">  
                <asp:UpdatePanel ID="UpdatePanelTotales" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                <asp:Panel ID="PanelTotales" runat="server" BorderColor="#000099" 
                        BorderStyle="Groove" BorderWidth="2px" Height="37px" Width="100%">
                        <table class="style85">
                            <tr>
                                <td class="style43">
                                    Clientes</td>
                                <td class="style43">
                                    <asp:TextBox ID="txtTotalClientes" runat="server" Height="18px" Width="96px" Enabled="False">0</asp:TextBox>
                                </td>
                                <td class="style94">
                                    Zonas</td>
                                <td class="style95">
                                    <asp:TextBox ID="txtTotalZonas" runat="server" Height="18px" Width="70px" Enabled="False">0</asp:TextBox>
                                </td>                                
                                <td class="style134">
                                    Clientes en Zonas</td>
                                <td class="style91">
                                    <asp:TextBox ID="txtTotalClientesZonas" runat="server" Height="17px" Width="100px" Enabled="False">0</asp:TextBox>
                                </td>
                                <td class="style137">
                                    Clientes Consulta</td>
                                <td class="style137">
                                    <asp:TextBox ID="txtTotalClientesConsulta" runat="server" Height="17px" Width="100px" Enabled="False">0</asp:TextBox>
                                </td>
                                <td class="style137">Zonas Consulta</td>
                                <td class="style136">
                                    <asp:TextBox ID="txtTotalZonasConsulta" runat="server" Height="17px" 
                                        Width="80px" Enabled="False">0</asp:TextBox>
                                </td>
                                <td class="style136">
                                    <asp:Label ID="labelmessageinforme" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                                </td>   
                            </tr>
                        </table>
                    </asp:Panel>        
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ImgGuardarZona" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgEliminarZona" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgBuscarFiltrosNew" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="ImgVerMapa" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="cmdInforme" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table> 
    <asp:UpdatePanel ID="UpdatePanelInforme" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="PanelInforme" runat="server">
                <asp:Button ID="cmdInforme" runat="server" cssclass="button" Text="Informe Clientes / Zonas" Width="100%" Enabled="True" Height="32px" OnClientClick="this.disabled=true" UseSubmitBehavior="false"/>
            </asp:Panel>
            <asp:Panel ID="PanelReport" runat="server" Width="100%">
                    <rsweb:ReportViewer ID="ReportViewerResultados" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="100%" KeepSessionAlive="True" ShowPageNavigationControls="False">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel> 
            <input id="hideconsultainforme" type="hidden" runat="server" />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="cmdInforme" EventName="Click" />
            <%--<asp:AsyncPostBackTrigger ControlID="ImgGuardarZona" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgEliminarZona" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ImgVerMapa" EventName="Click" />--%>
        </Triggers>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourcePoly" runat="server" ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"></asp:SqlDataSource> 
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"                
                ></asp:SqlDataSource>    
    <asp:SqlDataSource ID="SqlDataSourceClientesZonas" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"                
                ></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceReporte" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"                
                ></asp:SqlDataSource>
     <asp:SqlDataSource ID="SqlDataSourceDatosZonasTipos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"
        SelectCommand="SELECT * FROM [ZonasTipos] ORDER BY ZonaTipo"></asp:SqlDataSource>   
    <asp:SqlDataSource ID="SqlDataSourceDatosFiltros" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"
        SelectCommand="SELECT * FROM [Vista_Filtros] ORDER BY Filtro"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosListaFiltros" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"
        SelectCommand="SELECT * FROM [Vista_Filtros] ORDER BY Filtro"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosClientes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnectionDistrosol %>"                
                ></asp:SqlDataSource>
</asp:Content>
