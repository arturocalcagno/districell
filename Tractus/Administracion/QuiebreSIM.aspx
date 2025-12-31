<%@ Page Title="Consultas -> Quiebres SIMs" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMapa.Master" CodeBehind="QuiebreSIM.aspx.vb" Inherits="Districell.QuiebreSIM" %>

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
                if (agrupados) {
                    markerCluster = new MarkerClusterer(map, markers,
                    {imagePath: 'https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/m'});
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
            <td style="width: 70%">                       
                        <asp:Panel ID="PanelMap" runat="server" BorderStyle="Groove" Height="615px">
                            <div id="map" style="height:615px">                                   
                            </div>
                        </asp:Panel>   
            </td>
            <td style="width: 30%">          
                <asp:UpdatePanel ID="UpdatePanelMap" runat="server" UpdateMode="Conditional" >
                    <ContentTemplate>
                        <asp:Panel ID="PanelFiltrosNew" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="300px">
                            <table>
                                <tr>
                                    <td class="style12" style="height: 30px;">
                                        <asp:CheckBox ID="chkTodosCaminantes" runat="server" AutoPostBack="True" 
                                            Font-Bold="True" Text="Todos / Ningún Caminante" 
                                            ToolTip="Seleccionar todos / ningún Caminante" />
                                    </td>
                                    <td class="style12" style="height: 30px;">                                    
                                        <asp:ImageButton ID="ImgVerMapaCaminantes" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="25px" ImageAlign="Middle" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Mostrar Selección" Width="25px" />
                                    </td>
                                    <td class="style12" style="height: 30px;">                                    
                                        <asp:Label ID="Label19" runat="server" Text="Total"></asp:Label>
                                    </td>
                                    <td class="style12" style="height: 30px;">                                    
                                        <asp:TextBox ID="txtTotalCaminantes" runat="server" Width="50px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:Panel ID="PanelGrillaCaminantesQuiebres" runat="server" BorderStyle="Groove" 
                                            BorderWidth="2px" ScrollBars="Vertical" Height="260px">
                                        <asp:GridView ID="GridViewDatosCaminantesQuiebres" runat="server" AutoGenerateColumns="False" 
                                            BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" 
                                            CellPadding="4" DataKeyNames="idPersonal" datasourceid="SqlDataSourceDatosCaminantesQuiebres"                                  
                                            EnableSortingAndPagingCallbacks="True" HorizontalAlign="Center" >
                                            <Columns>
                                                <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                                Visible="False" InsertVisible="False" ReadOnly="True" />
                                                <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" /> 
                                                <asp:TemplateField HeaderText="Ver">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                        <asp:ImageField DataImageUrlField="Semaforo"></asp:ImageField>                                       
                                        <asp:BoundField DataField="Codigo" HeaderText="Cód." SortExpression="Codigo" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="TotalPSR" HeaderText="PSR" SortExpression="TotalPSR" />
                                        <asp:BoundField DataField="StockIdeal" HeaderText="Ideal" SortExpression="StockIdeal" />
                                        <asp:BoundField DataField="StockReal" HeaderText="Real" SortExpression="StockReal" />
                                        <asp:BoundField DataField="Quiebres" HeaderText="Quiebres" SortExpression="Quiebres" />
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

                                        <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesQuiebres" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
                                        SelectCommand="SELECT * FROM [Vista_CaminantesQuiebresSemaforo] ORDER BY Quiebres DESC"></asp:SqlDataSource>
                                        </asp:Panel>
                                        &nbsp;</td>
                                </tr>
                            </table>
                        </asp:Panel>                 
                            <asp:Panel ID="PanelBotonesZonas" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="310px" >
                            <table>
                                <tr>
                                    <td class="style12" style="height: 33px;">
                                        <asp:CheckBox ID="chkTodosNinguno" runat="server" AutoPostBack="True" 
                                            Font-Bold="True" Text="Todos / Ningún PSR" 
                                            ToolTip="Seleccionar todos / ninguno de los PSR" />
                                    </td>
                                    <td class="style12" style="height: 30px;">
                                        <asp:ImageButton ID="ImgVerMapaPSR" runat="server" BorderStyle="Groove" BorderWidth="2px" Height="25px" ImageAlign="Middle" ImageUrl="~/Images/Icons/radar4.png" ToolTip="Mostrar Selección en Mapa" Width="25px" />                                        
                                    </td>
                                    <td class="style12" style="height: 30px;">                                    
                                        <asp:Label ID="Label1" runat="server" Text="Total"></asp:Label>
                                    </td>
                                    <td class="style12" style="height: 30px;">                                    
                                        <asp:TextBox ID="txtTotalPSR" runat="server" Width="50px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:Panel ID="PanelPSRStock" runat="server" BorderStyle="Groove" BorderWidth="2px" 
                                ScrollBars="Vertical" Height="270px" 
                                HorizontalAlign="Center">
                                        <asp:GridView ID="GridViewPSRStock" runat="server" AutoGenerateColumns="False" 
                                            BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" 
                                            CellPadding="4" DataKeyNames="idPSR" datasourceid="SqlDataSourceDatosPSRStock" 
                                            EnableSortingAndPagingCallbacks="True" HorizontalAlign="Center" Width="354px">
                                            <Columns>
                                                <asp:BoundField DataField="idPSR" HeaderText="idPSR" InsertVisible="False" 
                                                    ReadOnly="True" SortExpression="idPSR" Visible="False" />
                                                <asp:TemplateField HeaderText="Ver">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:ImageField DataImageUrlField="Semaforo"></asp:ImageField> 
                                                <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                                <asp:BoundField DataField="CodigoPSR" HeaderText="CodigoPSR" SortExpression="CodigoPSR" />
                                                <asp:BoundField DataField="NombrePSR" HeaderText="NombrePSR" SortExpression="NombrePSR" />
                                                <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" SortExpression="Domicilio" />
                                                <asp:BoundField DataField="StockIdeal" HeaderText="Ideal" SortExpression="StockIdeal" />
                                                <asp:BoundField DataField="StockReal" HeaderText="Real" SortExpression="StockReal" />
                                                <asp:BoundField DataField="Quiebres" HeaderText="Quiebres" SortExpression="Quiebres" />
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
                                        <asp:SqlDataSource ID="SqlDataSourceDatosPSRStock" runat="server" 
                                            ConnectionString="<%$ ConnectionStrings:SQLConnection %>"></asp:SqlDataSource>
                                        </asp:Panel>
                                        &nbsp;</td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <input id="hideidpersonal" type="hidden" runat="server" />
                        <input id="hideidpsr" type="hidden" runat="server" />
                        <input id="hidecolor" type="hidden" runat="server" />
                        <input id="hideicono" type="hidden" runat="server" />
                        <input id="hideresultado" type="hidden" runat="server" /> 
                        <input id="hideprueba" type="hidden" runat="server" />                    
        </ContentTemplate>                    
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="chkTodosCaminantes" EventName="CheckedChanged" />   
                        <asp:AsyncPostBackTrigger ControlID="chkTodosNinguno" EventName="CheckedChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ImgVerMapaPSR" EventName="Click" />
                    </Triggers>
    </asp:UpdatePanel>
            </td>
        </tr>
    </table> 
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>    
    <asp:SqlDataSource ID="SqlDataSourceClientesZonas" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceReporte" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SQLConnection %>"                
                ></asp:SqlDataSource>
</asp:Content>
