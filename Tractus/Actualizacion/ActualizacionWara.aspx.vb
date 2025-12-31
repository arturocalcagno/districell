Imports System.IO
Imports System.Net   'HttpWeb functions
Public Class ActualizacionWara
    Inherits System.Web.UI.Page
    Public Usuario As String = ""
    Public Password As String = ""
    Public postData As String = ""

    Private Sub ActualizacionWara_Init(sender As Object, e As EventArgs) Handles Me.Init
        lblResultado.Text = ""
        'Comenzamos con las actualizaciones automática       
        ActualizarWara()
        lblResultado.Text = "Fin Actualización"
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ObtenerUsuario()
        SqlDataSourceSeleccion.SelectCommand = "SELECT Usuario, Password FROM Usuarios WHERE Aplicacion = 'Itec'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            Usuario = dr("Usuario").ToString
            Password = dr("Password").ToString
        Next
        postData = "Username=" + Usuario + "&Password=" + Password
    End Sub

    Private Sub ActualizarWara()
        'Procesamos la selección realizada
        ObtenerUsuario()
        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim container As New CookieContainer()
        Dim encoding As New UTF8Encoding
        Dim byteData As Byte() = encoding.GetBytes(postData)
        Try
            Dim postReq As HttpWebRequest = DirectCast(WebRequest.Create("https://apps.visionblo.com/rb/"), HttpWebRequest)
            postReq.CookieContainer = New CookieContainer
            postReq.Method = "POST"
            postReq.KeepAlive = True
            postReq.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            postReq.Host = "apps.visionblo.com"
            postReq.Referer = "https://apps.visionblo.com"
            postReq.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            postReq.CookieContainer = container
            postReq.ContentLength = byteData.Length
            Dim postreqstream As Stream = postReq.GetRequestStream()
            postreqstream.Write(byteData, 0, byteData.Length)
            postreqstream.Close()
            Dim postresponse As HttpWebResponse
            postresponse = DirectCast(postReq.GetResponse(), HttpWebResponse)
            Dim postreqreader As New StreamReader(postresponse.GetResponseStream())
            Dim thepage As String = postreqreader.ReadToEnd

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los PSR
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=True&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=True&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrAgency&FilenamePrefix=PsrAgencia&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&ShouldFilterByCreationDate=false&CreationDateFrom=31%2F10%2F2016&CreationDateTo=30%2F11%2F2016&PsrAddress=&PsrCode=&POPMaterial=todos&PointOfSaleStateEnumId=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
            'Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=True&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=True&ShouldFilterByProductType=True&ShouldFilterByWarehouse=True&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=True&Type=ProductStock&FilenamePrefix=StockProductos&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=40&ProductId=&Nim="
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/PsrAgency"
            'request.Referer = "https://itec.claro.com.ar/Reports/ProductStock"
            request.ContentLength = bdata.Length
            request.Timeout() = 36000000
            Dim postrequest As Stream = request.GetRequestStream()
            postrequest.Write(bdata, 0, bdata.Length)
            postrequest.Close()
            Dim response As HttpWebResponse
            response = DirectCast(request.GetResponse(), HttpWebResponse)
            Dim postreader As New StreamReader(response.GetResponseStream())
            Dim page As String = postreader.ReadToEnd
            response.Close()
            'Obtenemos el siguiente string: {"filename":"PsrAgencia_2016120813521357.csv","success":true}
            'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
            'GET /Reports/Download?filename=PsrAgencia_2016120820013429.csv HTTP/1.1
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 31)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrAgency", "PSRAgencia")
            'Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/ProductStock", "PSRAgencia")
            If Left(resultado, 5) = "Error" Then
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '0', '0', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
    End Sub

    Public Function ObtenerArchivo(ByVal URL As String, Cookie As CookieContainer, Referencia As String, Importacion As String) As String
        Dim resultado As String = ""
        Dim reqfile As HttpWebRequest
        Dim SourceStream As System.IO.Stream = Nothing
        Dim responsefile As HttpWebResponse = Nothing
        Try
            'create a web request to the URL  
            reqfile = DirectCast(WebRequest.Create(URL), HttpWebRequest)
            reqfile.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            reqfile.Method = "GET"
            reqfile.KeepAlive = True
            reqfile.CookieContainer = Cookie
            reqfile.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            reqfile.Referer = Referencia
            responsefile = DirectCast(reqfile.GetResponse(), HttpWebResponse)
            'Source stream with requested document  
            SourceStream = responsefile.GetResponseStream()
            'Dim encode As Encoding = System.Text.Encoding.GetEncoding("utf-8")
            ' Pipes the response stream to a higher level stream reader with the required encoding format. 
            Dim sr As New StreamReader(SourceStream, System.Text.Encoding.Default)
            Dim results As String = sr.ReadToEnd()
            If Importacion = "PSRAgencia" Then
                resultado = ImportarPSR(results)
                Return resultado
                'If ImportarPSR(results) = True Then
                '    Return True
                'Else
                '    Return False
                'End If
            Else

            End If
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            Return resultado
        Finally
            SourceStream.Close()
            responsefile.Close()
        End Try
        Return resultado
    End Function

    Private Function ImportarPSR(ByVal results As String) As String
        Dim resultado As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actualizados As Integer = 0
        Dim agregados As Integer = 0
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim TipoPSR As String = ""
        Dim PSR As String = ""
        Dim Nombre As String = ""
        Dim Calle As String = ""
        Dim Altura As String = ""
        Dim AlturaNew() As String = Nothing
        Dim Localidad As String = ""
        Dim Provincia As String = ""
        Dim Zona As String = ""
        Dim Frecuencia As String = ""
        Dim Caminante As String = ""
        Dim idCaminante As String = ""
        Dim MaterialPop As String = ""
        Dim Rubro As String = ""
        Dim NroPOS As String = ""
        Dim sellout As String = ""
        Dim fechasellout As String = ""
        Dim CodigoPostal As String = ""
        Dim Territorio As String = ""
        Dim Latitud As String = ""
        Dim Longitud As String = ""
        Dim fechaCreacion As String = ""
        Dim creacion As String = ""
        Dim fechaUltimaCompra As String = ""
        Dim ultimacompra As String = ""
        Dim ultimavisita As String = ""
        Dim fechaUltimaVisita As String = ""
        Dim horaUltimaVisita As String = ""
        Dim Consulta As String = "CodigoPSR <> '"
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "TipoPSR, CodigoPSR, NombrePSR, Calle, Altura, Localidad, Provincia, Zona, Frecuencia, idCaminante, MaterialPop, Rubro"
        campos = campos + ", NroPOS, CodigoPostal, Territorio, Latitud, Longitud, FechaCreacion, Actualizacion, Activo, Contacto, CelContacto, UltimaVisita, HoraUltimaVisita"
        Dim actualizar As String = "P.TipoPSR = T.TipoPSR, P.CodigoPSR = T.CodigoPSR, P.NombrePSR = T.NombrePSR, P.Calle = T.Calle, P.Altura = T.Altura, P.Localidad = T.Localidad, P.Provincia = T.Provincia, "
        actualizar = actualizar + "P.Zona = T.Zona, P.Frecuencia = T.Frecuencia, P.idCaminante = T.idCaminante, P.MaterialPop = T.MaterialPop, P.Rubro = T.Rubro, "
        actualizar = actualizar + "P.NroPOS = T.NroPOS, P.CodigoPostal = T.CodigoPostal, P.Territorio = T.Territorio, P.Latitud = T.Latitud, P.Longitud = T.Longitud, P.FechaCreacion = T.FechaCreacion, "
        actualizar = actualizar + "P.Actualizacion = T.Actualizacion, P.Activo = T.Activo, P.Contacto = T.Contacto, P.CelContacto = T.CelContacto, P.UltimaVisita = T.UltimaVisita, P.HoraUltimaVisita = T.HoraUltimaVisita"

        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    If Len(PSR) < 15 Then
                        For j = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    If y = 0 Then
                        Consulta = Consulta + PSR + "'"
                    Else
                        Consulta = Consulta + " AND CodigoPSR <> '" + PSR + "'"
                    End If
                    y = y + 1
                    TipoPSR = Replace(HttpUtility.HtmlDecode(datoslinea(0)).ToString, "'", " ")
                    TipoPSR = TipoPSR.Replace(vbCr, "").Replace(vbLf, "")
                    Nombre = Replace(HttpUtility.HtmlDecode(datoslinea(2)).ToString, "'", " ")
                    Nombre = Replace(Nombre, Chr(34), "")
                    Calle = Replace(HttpUtility.HtmlDecode(datoslinea(3)).ToString, "'", " ")
                    Altura = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    AlturaNew = Altura.Split(",")
                    Altura = AlturaNew(0).ToString
                    If IsNumeric(Altura) = False Then
                        Altura = "0"
                    End If
                    Localidad = Replace(HttpUtility.HtmlDecode(datoslinea(7)).ToString, "'", " ")
                    Provincia = Replace(HttpUtility.HtmlDecode(datoslinea(8)).ToString, "'", " ")
                    Zona = Replace(HttpUtility.HtmlDecode(datoslinea(9)).ToString, "'", " ")
                    Frecuencia = Replace(HttpUtility.HtmlDecode(datoslinea(10)).ToString, "'", " ")
                    Caminante = Replace(HttpUtility.HtmlDecode(datoslinea(11)).ToString, "'", " ")
                    MaterialPop = Replace(HttpUtility.HtmlDecode(datoslinea(12)).ToString, "'", " ") 'CAMBIAR POR MODALIDAD
                    fechaUltimaCompra = HttpUtility.HtmlDecode(datoslinea(13)).ToString
                    If fechaUltimaCompra <> "" Then
                        ultimacompra = Mid(fechaUltimaCompra, 7, 4) + "-" + Mid(fechaUltimaCompra, 4, 2) + "-" + Mid(fechaUltimaCompra, 1, 2)
                    Else
                        ultimacompra = ""
                    End If
                    fechaUltimaVisita = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                    If fechaUltimaVisita <> "" Then
                        ultimavisita = Mid(fechaUltimaVisita, 7, 4) + "-" + Mid(fechaUltimaVisita, 4, 2) + "-" + Mid(fechaUltimaVisita, 1, 2)
                        horaUltimaVisita = CDate(fechaUltimaVisita).Hour.ToString + ":" + CDate(fechaUltimaVisita).Minute.ToString + ":" + CDate(fechaUltimaVisita).Second.ToString
                    Else
                        ultimavisita = ""
                        horaUltimaVisita = ""
                    End If
                    Rubro = Replace(HttpUtility.HtmlDecode(datoslinea(15)).ToString, "'", " ")
                    NroPOS = Replace(HttpUtility.HtmlDecode(datoslinea(16)).ToString, "'", " ")
                    CodigoPostal = Replace(HttpUtility.HtmlDecode(datoslinea(17)).ToString, "'", " ")
                    Territorio = Replace(HttpUtility.HtmlDecode(datoslinea(21)).ToString, "'", " ")
                    Latitud = Replace(HttpUtility.HtmlDecode(datoslinea(24)).ToString, "'", " ")
                    Latitud = Replace(Latitud, Chr(34), "")
                    Latitud = Replace(Latitud, "=", "")
                    Longitud = Replace(HttpUtility.HtmlDecode(datoslinea(25)).ToString, "'", " ")
                    Longitud = Replace(Longitud, Chr(34), "")
                    Longitud = Replace(Longitud, "=", "")
                    fechaCreacion = HttpUtility.HtmlDecode(datoslinea(28)).ToString
                    creacion = Mid(fechaCreacion, 7, 4) + "-" + Mid(fechaCreacion, 4, 2) + "-" + Mid(fechaCreacion, 1, 2)
                    'Buscamos el caminante
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Caminante FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            idCaminante = dr("idPersonal").ToString
                        Next
                    End If
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            sellout = dr("NroPOS").ToString
                        Next
                        'Actualizamos datos
                        actual = "TipoPSR='" + TipoPSR + "', NombrePSR='" + Nombre + "', Calle='" + Calle + "', Altura = '" + Altura + "', Localidad='" + Localidad + "', "
                        actual = actual + "Provincia='" + Provincia + "', Zona='" + Zona + "', Frecuencia='" + Frecuencia + "', idCaminante='" + idCaminante + "', MaterialPop='" + MaterialPop + "', "
                        actual = actual + "Rubro='" + Rubro + "', NroPOS='" + NroPOS + "', CodigoPostal='" + CodigoPostal + "', Territorio='" + Territorio + "', Latitud='" + Latitud + "', Longitud='" + Longitud + "', FechaCreacion='" + creacion + "', "
                        actual = actual + "Actualizacion='" + FechaActualizacion + "', Activo='True'"
                        If ultimacompra <> "" Then
                            actual = actual + ",UltimaCompra='" + ultimacompra + "'"
                        End If
                        If sellout = "" And NroPOS <> "" Then
                            fechasellout = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                            actual = actual + ",FechaSellout='" + fechasellout + "'"
                        End If
                        actual = actual + ",UltimaVisita='" + ultimavisita + "',HoraUltimaVisita='" + horaUltimaVisita + "'"
                        'Actualizamos el PSR
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                        SqlDataSourceSeleccion.Update()
                        actualizados = actualizados + 1
                    Else
                        'Agregamos un nuevo PSR
                        datos = "'" + TipoPSR + "', '" + PSR + "', '" + Nombre + "', '" + Calle + "', '" + Altura + "', '" + Localidad + "', '" + Provincia + "', '" + Zona + "', '" + Frecuencia + "', '"
                        datos = datos + idCaminante + "', '" + MaterialPop + "', '" + Rubro + "', '" + NroPOS + "', '" + CodigoPostal + "', '" + Territorio + "', '" + Latitud + "', '" + Longitud + "', '"
                        datos = datos + creacion + "', '" + FechaActualizacion + "', 'True', ' ', ' ', '" + ultimavisita + "', '" + horaUltimaVisita + "'"
                        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO PSR (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        SqlDataSourceSeleccion.Insert()
                        agregados = agregados + 1
                    End If
                End If
            Next
            'Buscamos ahora los Codigos de PSR no incluidos en el archivo, que serán aquellos no activos
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, CodigoPSR FROM PSR WHERE (" + Consulta + ") AND Activo = 'True'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE PSR SET Activo = 'False' WHERE idPSR = '" + dr("idPSR").ToString + "'"
                    SqlDataSourceSeleccion1.Update()
                Next
            End If
            'Finalmente actualizamos los campos Actividad, CatSellout y Ventas A partir de la Vista_PSRActividadMes
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE PS SET Actividad = AM.Actividad, CatSellout = AM.CatSellout, Ventas = AM.Ventas FROM PSR PS JOIN Vista_PSRActividadMes AM ON PS.idPSR = AM.idPSR"
            SqlDataSourceSeleccion.Update()
            resultado = lineas.Count.ToString + " registros procesados"
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Importación PSR Agencia - Correcta"
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Error datos"
        End Try
    End Function

End Class