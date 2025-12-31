<%@ Page Title="Consultas -> Mapa Última Posición" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMapaSellout.Master" CodeBehind="MapaUltimaPosicion.aspx.vb" Inherits="Districell.MapaUltimaPosicion" %>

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

    function clickbtn() {
        document.getElementById("<%=cmdUltimaPosicion.ClientID %>").click();
    }

        var poly = [];
        var markers = [];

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
                center: {lat: -32.9265136, lng: -68.7930956},
                zoom: 11,
                mapTypeControl: false
            });

            // Add controls to the map, allowing users to hide/show features.
            var styleControl = document.getElementById('style-selector-control');
            map.controls[google.maps.ControlPosition.TOP_LEFT].push(styleControl);

            // Apply new JSON when the user chooses to hide/show features.
            document.getElementById('Ocultar').addEventListener('click', function() {
                map.setOptions({styles: styles['hide']});
            });
            document.getElementById('Mostrar').addEventListener('click', function() {
                 map.setOptions({styles: styles['default']});
            });
        }

      var styles = {
        default: null,
        hide: [
          {
            featureType: 'poi.business',
            stylers: [{visibility: 'off'}]
          },
          {
            featureType: 'transit',
            elementType: 'labels.icon',
            stylers: [{visibility: 'off'}]
          }
        ]
      };

        function mostrarmarca() {  
            var latitud1 = '-32.9265136';
            var longitud1 = '-68.7930956';
            var latitud2 = '-32.870012';
            var longitud2 = '-68.846562';
            var myLatLng1 = { lat: -32.9265136, lng: -68.7930956 };
            var myLatLng2 = { lat: -32.870012, lng: -68.846562 };
            <%--var icono = document.getElementById('<%=hideicono.ClientID()%>').value;--%>
            var icono = 'Images/Icons/g_green.png';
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
                var tipo = marca[1];
                var ide = marca[2];
                var label = marca[3];
                var codigo = marca[4];
                var latitud = marca[5];
                var longitud = marca[6];
                if (tipo != "Caminante") {
                    var marker = new google.maps.Marker({
                        position: new google.maps.LatLng(latitud, longitud),
                        id: ide,
                        map: map,
                        title: codigo,
                        icon: {
                            url: "Images/Icons/g_green.png",
                            fillOpacity: '0.5'
                        }
                    });
                    markers.push(marker);
                } else {
                    if (markers[i] != ide) {
                        //Lo agrego
                        var marker = new google.maps.Marker({
                            position: new google.maps.LatLng(latitud, longitud),
                            id: ide,
                            map: map,
                            title: codigo,
                            labelInBackground: false,
                            label: {
                                color: 'red',
                                fontSize: '30px',
                                fontWeight: 'bold',
                                text: label
                            },
                            icon: {
                                labelOrigin: new google.maps.Point(15, 35),
                                url: icono
                            }
                        });
                        markers.push(marker);
                    } else {
                        //Lo actualizo

                    }

                }
                // Add a marker clusterer to manage the markers.
                if (agrupados) {
                    //markerCluster = new MarkerClusterer(map, markers,
                    //    { imagePath: 'https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/m' });
                    mcOptions = {
                        styles: [{
                            height: 53,
                            url: "https://github.com/googlemaps/js-marker-clusterer/tree/gh-pages/images/m1.png",
                            width: 53
                        },
                        {
                            height: 56,
                            url: "https://github.com/googlemaps/js-marker-clusterer/tree/gh-pages/images/m2.png",
                            width: 56
                        },
                        {
                            height: 66,
                            url: "https://github.com/googlemaps/js-marker-clusterer/tree/gh-pages/images/m3.png",
                            width: 66
                        },
                        {
                            height: 78,
                            url: "https://github.com/googlemaps/js-marker-clusterer/tree/gh-pages/images/m4.png",
                            width: 78
                        },
                        {
                            height: 90,
                            url: "https://github.com/googlemaps/js-marker-clusterer/tree/gh-pages/images/m5.png",
                            width: 90
                        }
                        ]
                    }

                    //init clusterer with your options
                    new MarkerClusterer(map, markers, mcOptions);
                }
                //var bounds = new google.maps.LatLngBounds();
                //for (i = 0; i < markers.length; i++) {
                //    bounds.extend(markers[i].getPosition());
                //}
                ////center the map to the geometric center of all markers
                //map.setCenter(bounds.getCenter());
                //map.fitBounds(bounds);
                ////remove one zoom level to ensure no marker is on the edge.
                //map.setZoom(map.getZoom() - 1);
                map.setZoom(8);
            }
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
            var totalpuntos = document.getElementById('<%=hideresultado.ClientID()%>').value;    
            if(totalpuntos != null && totalpuntos != '') {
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

    <%--Apikey http://zonificacion.distrosol.ar--%>
    <%--<script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyB6MXTJG8r1OpkkODAwFIM_8qMJcXKsDcA&callback=initialize&libraries=drawing">
    </script>--%>
    <%--Apikey localhost--%>
    <script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyBypzXMJLGA_Fztsl5Ti2Dsr3mWIBQywh8&callback=initialize&libraries=drawing">
    </script>

    <table style="width: 100%">
        <tr>
            <td>                       
                <asp:Panel ID="PanelMap" runat="server" BorderStyle="Groove" Height="615px">
                    <div id="map" style="height:615px"></div>
                </asp:Panel>   
            </td>
        </tr>
    </table>
    
                <asp:UpdatePanel ID="UpdatePanelMap" runat="server" >
                    <ContentTemplate>
                        <asp:Panel ID="PanelGrillaUltimaPosicion" runat="server" BorderStyle="None" Height="302px" BorderWidth="1px" Width="100%" ScrollBars="None">    
                            <asp:Button ID="cmdUltimaPosicion" runat="server" cssclass="button" Text="Actualizar Última Posición" Width="100%" Height="30px"/>
                            <asp:GridView ID="GridViewDatosUltimaPosicion" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceUltimaPosicion" GridLines="Vertical" 
                                    PageSize="6"
                                    CaptionAlign="Top" Height="68px" Width="100%" DataKeyNames="idSelloutMovimiento" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>                                        
                                        <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" SortExpression="idSelloutMovimiento" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <%--<asp:ImageField DataImageUrlField="Icono" HeaderText="Icono"></asp:ImageField>--%>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="FechaHora" HeaderText="Fecha" SortExpression="FechaHora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                                        <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" />
                                        <asp:BoundField DataField="NombrePSR" HeaderText="PSR" SortExpression="NombrePSR" />
                                        <asp:BoundField DataField="Importe" HeaderText="$ Importe" SortExpression="Importe" />
                                        <asp:BoundField DataField="Fueraruta" HeaderText="Fuera Ruta" SortExpression="Fueraruta" />
                                        <asp:BoundField DataField="Cliente" HeaderText="Cliente" SortExpression="Cliente" />
                                        <asp:BoundField DataField="Distancia" HeaderText="Dist.(m)" SortExpression="Distancia" />
                                        <asp:BoundField DataField="Latitud" HeaderText="Lat.Pago" SortExpression="Latitud" />
                                        <asp:BoundField DataField="Longitud" HeaderText="Lon.Pago" SortExpression="Longitud" />
                                        <asp:BoundField DataField="LatitudPSR" HeaderText="Lat.PSR" SortExpression="LatitudPSR" />
                                        <asp:BoundField DataField="LongitudPSR" HeaderText="Lon.PSR" SortExpression="LongitudPSR" />
                                    </Columns>                                 
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                        </asp:Panel>
                        <input id="hideresultado" type="hidden" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel> 

    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>    
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceUltimaPosicion" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>
</asp:Content>
