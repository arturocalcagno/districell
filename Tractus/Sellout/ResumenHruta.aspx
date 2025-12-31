<%@ Page Title="Consultas -> Resumen H.Ruta" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMapaSellout.Master" CodeBehind="ResumenHruta.aspx.vb" Inherits="Districell.ResumenHruta" %>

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
        document.getElementById("<%=ImgVerMapaUltimasPosiciones.ClientID %>").click();
    }

    function checkDate(sender, args) {
        if (sender._selectedDate > new Date()) {
            alert("No puede seleccionar una fecha superior a la actual!");
            sender._selectedDate = new Date();
            // set the date back to the current date
            sender._textbox.set_Value(sender._selectedDate.format(sender._format))
        }
    }

    var markers = [];

      function init() {
        map = new google.maps.Map(document.getElementById('map'), {
          center: {lat: -32.9265136, lng: -68.7930956},
          zoom: 11,
          mapTypeControl: true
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

    function mostrarmarca2() {
        //Borramos los marcadores
        for (var i = 0; i < markers.length; i++) {           
            markers[i].setMap(null);              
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
                        //id: ide,
                        map: map,
                        title: codigo,
                        icon: {
                            //url: "Images/Icons/g_green.png",
                            url: icono,
                            fillOpacity: '0.5'
                        }
                    });
                    markers.push(marker);
                } else {
                        //Lo agrego
                        var marker = new google.maps.Marker({
                            position: new google.maps.LatLng(latitud, longitud),
                            //id: ide,
                            map: map,
                            title: codigo,
                            labelInBackground: false,
                            label: {
                                color: 'red',
                                fontSize: '20px',
                                fontWeight: 'bold',
                                text: label
                            },
                            icon: {
                                labelOrigin: new google.maps.Point(15, 35),
                                url: icono
                            }
                        });
                        markers.push(marker);
                }                                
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

    function mostrarmarcasecuencial() {
        //Borramos los marcadores
        for (var i = 0; i < markers.length; i++) {            
            markers[i].setMap(null);
        }
        markers = [];
        var inicio = "";
        var finpsr = "";
        var fincaminante = "";
        var totalpuntos = document.getElementById('<%=hideresultado.ClientID()%>').value;
        if (totalpuntos != null && totalpuntos != '') {
            var puntos = totalpuntos.split("#");    
            //var objConfigDR = { map: map }
            const directionsService = new google.maps.DirectionsService();      
            var limites = new google.maps.LatLngBounds();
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
                    finpsr = new google.maps.LatLng(latitud, longitud);
                    var marker = new google.maps.Marker({
                        position: finpsr,
                        //id: ide,
                        map: map,
                        title: codigo,
                        icon: {
                            //url: "Images/Icons/g_green.png",
                            url: icono,
                            labelOrigin: new google.maps.Point(15, 35),
                            fillOpacity: '0.5'
                        },
                        labelInBackground: false,
                        label: {
                            //color: 'red',
                            //fontSize: '20px',
                            //fontWeight: 'bold',
                            text: label
                        }
                    });
                    markers.push(marker);
                    limites.extend(marker.position);
                } else {
                    if (i > 1) {
                        inicio = fincaminante
                    }   
                    fincaminante = new google.maps.LatLng(latitud, longitud);
                    //Lo agrego
                    var marker = new google.maps.Marker({
                        position: fincaminante,
                        //id: ide,
                        map: map,
                        title: codigo,
                        labelInBackground: false,
                        label: {
                            //color: 'red',
                            //fontSize: '20px',
                            //fontWeight: 'bold',
                            text: label
                        }
                        //icon: {
                        //    labelOrigin: new google.maps.Point(15, 35),
                        //    url: icono
                        //}
                    });
                    markers.push(marker);   
                    limites.extend(marker.position);
                    //if (i > 1) {
                    //    directionsService.route({
                    //        origin: inicio, //LatLon - String domicilio
                    //        destination: fincaminante, //'Tabanera 2960, Mendoza, ARgentina',
                    //        travelMode: 'WALKING'
                    //    },
                    //        (response, status) => {
                    //            if (status === "OK") {
                    //                directionsDisplay = new google.maps.DirectionsRenderer({
                    //                //directionsRenderer = new google.maps.DirectionsRenderer({
                    //                    suppressMarkers: true,
                    //                    directions: response,
                    //                    map: map,
                    //                });
                    //            }
                    //        }
                    //    )
                    //}                    
                }               
            }
            //center the map to the geometric center of all markers
            var bounds = new google.maps.LatLngBounds();
            map.setCenter(limites.getCenter());           
            map.fitBounds(limites);
            map.setZoom(11);
            //remove one zoom level to ensure no marker is on the edge.
            //map.setZoom(map.getZoom() - 1);
        }
    }       

</script>

    <script src="https://developers.google.com/maps/documentation/javascript/examples/markerclusterer/markerclusterer.js">
    </script>

    <%--Apikey http://zonificacion.distrosol.ar--%>
    <%--<script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyB6MXTJG8r1OpkkODAwFIM_8qMJcXKsDcA&callback=initialize&libraries=drawing">
    </script>--%>
    <%--Apikey localhost--%>
    <script async defer
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyBypzXMJLGA_Fztsl5Ti2Dsr3mWIBQywh8&callback=init&libraries=drawing">
    </script>   
    
    <%-- JavaScript FUERA del UpdatePanel --%>
<%-- TEMPORALMENTE COMENTADO
<script type="text/javascript">
    // Agregar evento Enter al textbox DESPUÉS de cargar la página
    Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(function () {
        var txtIA = document.getElementById('<%= txtIA.ClientID %>');
        if (txtIA) {
            txtIA.onkeydown = function (event) {
                if (event.keyCode === 13 && !event.shiftKey) {
                    event.preventDefault();
                    var btn = document.getElementById('<%= btnEnviar.ClientID %>');
                    if (btn) {
                        btn.click();
                    }
                    return false;
                }
                return true;
            };
        }
    });
</script>
--%>

    <table style="width: 100%"> 
        <tr>
            <td>                       
                <asp:Panel ID="PanelMap" runat="server" BorderStyle="Groove" Height="615px">
                    <div id="map" style="height:615px"></div>
                </asp:Panel>   
            </td>
        </tr>     
    </table> 

<%--<asp:UpdatePanel ID="UpdatePanelIA" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        
        <div style="border: 2px solid blue; padding: 20px; margin: 20px;">
            <h3>🤖 Panel IA - Test</h3>
        
            <asp:TextBox ID="txtIA" runat="server" Width="400px" placeholder="Escribí tu pregunta..."></asp:TextBox>
            <br /><br />
        
            <asp:Button ID="btnEnviar" runat="server" 
                        Text="ENVIAR TEST" 
                        OnClick="btnEnviar_Click"
                        style="padding: 10px 20px; background-color: #28a745; color: white; font-weight: bold; border: none; cursor: pointer;" />
            <br /><br />
        
            <asp:Label ID="lblDebug" runat="server" 
                       ForeColor="Red" 
                       style="display:block; white-space:pre-wrap; border:2px solid red; padding:10px; background-color: #ffeeee;"></asp:Label>
            <br />
        
            <asp:Label ID="lblEstado" runat="server" style="font-weight: bold;"></asp:Label>
            <br /><br />
        
            <asp:Literal ID="litHistorial" runat="server"></asp:Literal>
        </div>
        
    </ContentTemplate>
</asp:UpdatePanel>--%>


    <asp:UpdatePanel ID="UpdatePanelMap" runat="server" >
                    <ContentTemplate> 

                    <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="99%" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td style="width: 177px">Resumen Hojas de Ruta
                            </td>
                            <td style="width: 52px">Fecha
                                </td>
                            <td style="width: 88px">
                                <asp:TextBox ID="txtFecha" runat="server" AutoPostBack="True" Height="15px" Width="70px"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFecha" OnClientDateSelectionChanged="checkDate"/>
                            </td>
                            <td style="width: 99px">
                                <asp:Button ID="cmdActualizar" runat="server" cssclass="button" Height="30px" OnClientClick="this.disabled=true" Text="Actualizar" UseSubmitBehavior="false" Width="92px" />
                            </td>
                            <td>
                                <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                            </td>
                            <td align="right" class="auto-style41" width="10px" style="height: 24px">
                                            <asp:Image ID="Image1EncabezadoResumen" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                            </td>
                        </tr>
                    </table>
            </asp:Panel>     
        <asp:Panel ID="PanelResumen" runat="server" Width="99%" BorderStyle="Groove" BorderWidth="1px" 
                Height="384px" Wrap="False">           
                <table style="width: 100%; height: 374px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaResumen" runat="server" Height="372px" 
                                Width="100%" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto">
                                <asp:GridView ID="GridViewDatosResumen" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosResumen" GridLines="Vertical" 
                                    PageSize="6" Width="100%" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idHruta" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left">
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idHruta" HeaderText="idHruta" SortExpression="idHruta" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:ImageField DataImageUrlField="Semaforo">
                                        </asp:ImageField>
                                        <asp:BoundField DataField="Hruta" HeaderText="Hoja de Ruta" SortExpression="Hruta" />
                                        <asp:BoundField DataField="Estado" HeaderText="Estado" SortExpression="Estado" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="TotalPSR" HeaderText="PSR" SortExpression="TotalPSR" />
                                        <asp:BoundField DataField="Visitados" HeaderText="Visitados" SortExpression="Visitados" />
                                        <asp:BoundField DataField="Fueraruta" HeaderText="Fuera Ruta" SortExpression="Fueraruta" />
                                        <asp:BoundField DataField="FueraCliente" HeaderText="Fuera Cliente" SortExpression="FueraCliente" />                             
                                        <asp:BoundField DataField="PorVisitar" HeaderText="A Visitar" SortExpression="PorVisitar" />
                                        <asp:BoundField DataField="PorVisitados" HeaderText="%Visitados" SortExpression="PorVisitados" />
                                        <asp:BoundField DataField="PorCobrar" HeaderText="$Cobrar" SortExpression="PorCobrar" />
                                        <asp:BoundField DataField="Cobrado" HeaderText="$Cobrado" SortExpression="Cobrado" />
                                        <asp:BoundField DataField="PorCobrado" HeaderText="%Cobrado" SortExpression="PorCobrado" />
                                        <asp:BoundField DataField="ACobrar" HeaderText="$A Cobrar" SortExpression="ACobrar" />
                                        <asp:BoundField DataField="NoPagaPSR" HeaderText="No Paga PSR" SortExpression="NoPagaPSR" />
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
            <asp:CollapsiblePanelExtender ID="PanelEncabezadoResumen_CollapsiblePanelExtender" 
                            runat="server" Enabled="True" 
                TargetControlID="PanelResumen" CollapseControlID="PanelEncabezadoResumen" 
                Collapsed="True" ExpandControlID="PanelEncabezadoResumen" 
                ExpandedSize="385" BehaviorID="cpe1" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1EncabezadoResumen" >
            </asp:CollapsiblePanelExtender> 
                        <asp:Panel ID="panelExpandDepositosConfirmados" runat="server" CssClass="panel" Width="99%">
                            <table style="width: 100%">
                                <tr>
                                    <td class="auto-style47" style="height: 24px">Detalle</td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
                                            <asp:ListItem>Seleccionar</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:Label ID="lblKeyword3" runat="server" Text="PSR"></asp:Label>
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:TextBox ID="txtPSR" runat="server" AutoPostBack="True" ToolTip="Código / Nombre PSR a Buscar" Width="170px"></asp:TextBox>
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:Label ID="lblKeyword4" runat="server" Text="Fuera Cliente"></asp:Label>
                                        <asp:CheckBox ID="chkSI" runat="server" Checked="True" Text="SI" />
                                        <asp:CheckBox ID="chkNO" runat="server" Checked="True" Text="NO" />
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:CheckBox ID="chkTodosNinguno" runat="server" AutoPostBack="True" Checked="True" Text="Todos / Ninguno" />
                                    </td>
                                    <td class="auto-style47" style="height: 24px">
                                        <asp:ImageButton ID="ImgBuscar" runat="server" Height="25px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="25px" />
                                        <asp:ImageButton ID="ImgVerMapa" runat="server" Height="25px" ImageUrl="~/Images/Icons/radar4.png" ToolTip="Mostrar Selección en Mapa" Width="25px" />
                                        <asp:ImageButton ID="ImgLimpiar" runat="server" Height="25px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Limpiar" Width="25px" />
                                    </td>
                                    <td align="right" class="auto-style41" style="height: 24px" width="10px">
                                        <asp:Panel ID="panelexpandDepCon" runat="server" CssClass="panel" Width="99%">
                                        <asp:Image ID="ImageDepositosConfirmados" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="PanelHruta" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="99%" Wrap="False" >
                            <table style="width: 100%; height: 360px;">
                                <tr>
                                    <td class="auto-style19">
                                        <asp:Panel ID="PanelGrillaHruta" runat="server" BorderStyle="Groove" BorderWidth="1px" Height="360px" ScrollBars="Auto" Width="100%" Wrap="False" Visible="False">
                                            <asp:GridView ID="GridViewHruta" runat="server" AutoGenerateColumns="False" CaptionAlign="Top" cssclass="gridView" DataKeyNames="idSelloutMovimiento" DataSourceID="SqlDataSourceDatosHruta" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" GridLines="Vertical" Height="68px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="100%">
                                                <Columns>
                                                    <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" InsertVisible="False" ReadOnly="True" SortExpression="idSelloutMovimiento" Visible="False" />
                                                    <asp:TemplateField HeaderText="Ver">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chk" runat="server" checked="true" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Orden" HeaderText="Orden" SortExpression="Orden" />
                                                    <asp:BoundField DataField="Fecha" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha" SortExpression="Fecha" />
                                                    <asp:BoundField DataField="Hora" HeaderText="Hora" SortExpression="Hora" />
                                                    <asp:BoundField DataField="DetallePSR" HeaderText="PSR" SortExpression="DetallePSR" />
                                                    <asp:BoundField DataField="Dias" HeaderText="Días" SortExpression="Dias" />
                                                    <asp:BoundField DataField="Importe" HeaderText="Importe" SortExpression="Importe" />
                                                    <asp:BoundField DataField="FueraRuta" HeaderText="Fuera Ruta" SortExpression="FueraRuta" />
                                                    <asp:BoundField DataField="FueraCliente" HeaderText="Fuera Cliente" SortExpression="FueraCliente" />
                                                    <asp:BoundField DataField="Distancia" HeaderText="Dist.(m)" SortExpression="Distancia" />
                                                    <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                                    <asp:BoundField DataField="Motivo" HeaderText="Motivo" SortExpression="Motivo" />
                                                    <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                                                    <asp:BoundField DataField="Latitud" HeaderText="Lat.Pago" SortExpression="Latitud" />
                                                    <asp:BoundField DataField="Longitud" HeaderText="Lon.Pago" SortExpression="Longitud" />
                                                    <asp:BoundField DataField="LatitudPSR" HeaderText="Lat.PSR" SortExpression="LatitudPSR" />
                                                    <asp:BoundField DataField="LongitudPSR" HeaderText="Lon.PSR" SortExpression="LongitudPSR" />
                                                </Columns>
                                                <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                                <HeaderStyle CssClass="gridviewHeader" />
                                                <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White" />
                                                <SortedAscendingCellStyle BackColor="LightBlue" />
                                                <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                                <SortedDescendingCellStyle BackColor="LightGreen" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:CollapsiblePanelExtender ID="panelExpandDepositosConfirmados_CollapsiblePanelExtender" runat="server" BehaviorID="cpe2" CollapseControlID="panelexpandDepCon" Collapsed="True" CollapsedImage="~/Images/downarrow2_m.png" CollapsedSize="0" CollapsedText="(Abrir...)" Enabled="True" ExpandControlID="panelexpandDepCon" ExpandedImage="~/Images/uparrow2_m.png" ExpandedSize="360" ExpandedText="(Cerrar...)" ImageControlID="ImageDepositosConfirmados" TargetControlID="PanelHruta" />
                        <asp:Panel ID="panelExpandPosicion" runat="server" CssClass="panel" Width="99%">
                            <table style="width: 100%">
                                <tr>
                                    <td style="width: 1259px">Últimas Posiciones Caminantes </td>
                                    <td align="right" style="width: 400px">
                                        <asp:ImageButton ID="ImgVerMapaUltimasPosiciones" runat="server" Height="25px" ImageUrl="~/Images/Icons/radar4.png" ToolTip="Mostrar Última Posición en Mapa" Width="25px" />
                                    </td>
                                    <td align="right" class="auto-style41" style="height: 24px" width="10px">
                                        <asp:Image ID="ImagePosicion" runat="server" ImageUrl="~/Images/downarrow2.png" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="PanelGrillaUltimaPosicion" runat="server" BorderStyle="None" BorderWidth="1px" Height="302px" ScrollBars="None" Width="99%">
                            <asp:GridView ID="GridViewDatosUltimaPosicion" runat="server" AllowSorting="False" AutoGenerateColumns="False" CaptionAlign="Top" cssclass="gridView" DataKeyNames="idSelloutMovimiento" DataSourceID="SqlDataSourceUltimaPosicion" EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="False" GridLines="Vertical" Height="68px" HorizontalAlign="Left" PageSize="6" ShowHeaderWhenEmpty="True" Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="idSelloutMovimiento" HeaderText="idSelloutMovimiento" InsertVisible="False" ReadOnly="True" SortExpression="idSelloutMovimiento" Visible="False" />
                                    <%--<asp:ImageField DataImageUrlField="Icono" HeaderText="Icono"></asp:ImageField>--%>
                                    <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                    <asp:BoundField DataField="FechaHora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" HeaderText="Fecha" SortExpression="FechaHora" />
                                    <asp:BoundField DataField="CodigoPSR" HeaderText="Cód.PSR" SortExpression="CodigoPSR" />
                                    <asp:BoundField DataField="NombrePSR" HeaderText="PSR" SortExpression="NombrePSR" />
                                    <asp:BoundField DataField="Importe" HeaderText="$ Importe" SortExpression="Importe" />
                                    <asp:BoundField DataField="Fueraruta" HeaderText="Fuera Ruta" SortExpression="Fueraruta" />
                                    <asp:BoundField DataField="Cliente" HeaderText="Cliente" SortExpression="Cliente" />
                                    <asp:BoundField DataField="Distancia" HeaderText="Dist.(m)" SortExpression="Distancia" />
                                </Columns>
                                <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                <HeaderStyle CssClass="gridviewHeader" />
                                <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="LightBlue" />
                                <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                <SortedDescendingCellStyle BackColor="LightGreen" />
                            </asp:GridView>
                        </asp:Panel>
                        <input id="hideresultado" type="hidden" runat="server" />
                        <input id="hidefecha" type="hidden" runat="server" />
                        <input id="hideidhruta" type="hidden" runat="server" />
                        <input id="hideidseleccion" type="hidden" runat="server" />
                        <asp:CollapsiblePanelExtender ID="panelExpandPosicion_CollapsiblePanelExtender" runat="server" BehaviorID="cpe3" CollapseControlID="panelExpandPosicion" Collapsed="True" CollapsedImage="~/Images/downarrow2_m.png" CollapsedSize="0" CollapsedText="(Abrir...)" Enabled="True" ExpandControlID="panelExpandPosicion" ExpandedImage="~/Images/uparrow2_m.png" ExpandedSize="360" ExpandedText="(Cerrar...)" ImageControlID="ImagePosicion" TargetControlID="PanelGrillaUltimaPosicion" />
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
    <asp:SqlDataSource ID="SqlDataSourceDatosResumen" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosHruta" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
