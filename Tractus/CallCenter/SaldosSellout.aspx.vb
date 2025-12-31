Imports System.IO
Imports System.Net   'HttpWeb functions
Imports System.IO.Compression
Imports Microsoft.Reporting.WebForms

Public Class SaldosSellout
    Inherits System.Web.UI.Page
    Public Usuario As String = ""
    Public Password As String = ""
    Public postData As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If IsPostBack = False Then
        '    SqlDataSourceDatosSelloutSaldosCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutSaldosCaminantes WHERE Fecha IN (SELECT TOP 1 Fecha FROM Vista_SelloutSaldosCaminantes ORDER BY Fecha DESC) ORDER BY Caminante"
        '    GridViewSelloutSaldosCaminantes.DataBind()
        '    If GridViewSelloutSaldosCaminantes.Rows.Count > 0 Then
        '        PanelGrillaResumen.Visible = True
        '        cmdTodosCaminantes.Enabled = True
        '    Else
        '        PanelGrillaResumen.Visible = False
        '        cmdTodosCaminantes.Enabled = False
        '    End If
        'End If
    End Sub

    Private Sub Decompress(ByVal fileToDecompress As FileInfo)
        Using originalFileStream As FileStream = fileToDecompress.OpenRead()
            Dim currentFileName As String = fileToDecompress.FullName
            Dim newFileName = currentFileName.Remove(currentFileName.Length - fileToDecompress.Extension.Length)
            Using decompressedFileStream As FileStream = File.Create(newFileName)
                Using decompressionStream As GZipStream = New GZipStream(originalFileStream, CompressionMode.Decompress)
                    decompressionStream.CopyTo(decompressedFileStream)
                    'Console.WriteLine("Decompressed: {0}", fileToDecompress.Name)
                End Using
            End Using
        End Using
    End Sub

    Private Function ImportarSelloutSaldo(ByVal archivo As String)
        Dim datoslinea() As String
        Dim nivel As String = ""
        Dim ID As String = ""
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim dv1 As DataView
        Dim fechacarga As String = ""
        Dim fecha As String = ""
        Dim hora As String = ""
        Dim concepto As String = ""
        Dim importe As String = ""
        Dim datocaminante() As String
        Dim Caminante As String = ""
        Dim celcaminante As String = ""
        Dim idPersonal As String = ""
        Dim pospsr As String = ""
        Dim idPSR As String = ""
        Dim obs As String = ""
        Dim indice As String = ""
        Dim nim As String = ""
        Dim camposcaminantes = "idCaminante, Balance, Fecha, ID"
        Dim campospsr = "idPSR, Balance, Fecha, ID"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x = 0 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    ID = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    fecha = HttpUtility.HtmlDecode(datoslinea(5)).ToString
                    importe = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    nivel = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    If nivel = "SUCURSAL" Then
                        datocaminante = Split(HttpUtility.HtmlDecode(datoslinea(1)).ToString, " ")
                        If datocaminante.Length > 2 Then
                            Caminante = datocaminante(2).ToString + ", " + datocaminante(0).ToString + " " + datocaminante(1).ToString
                        Else
                            If datocaminante.Length > 1 Then
                                Caminante = datocaminante(1).ToString + ", " + datocaminante(0).ToString
                            Else
                                Caminante = ""
                            End If
                        End If
                        If Caminante <> "" Then
                            'Verificamos el Caminante
                            idPersonal = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPersonal = dr("idPersonal").ToString
                                Next
                                If idPersonal <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutBalanceCaminantes WHERE idCaminante = '" + idPersonal + "' AND Balance = '" + importe + "' AND Fecha = '" + fecha + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        datos = "'" + idPersonal + "', '" + importe + "', '" + fecha + "', '" + ID + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutBalanceCaminantes (" + CStr(camposcaminantes) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                    End If
                                End If
                            End If
                        End If
                    Else
                        If nivel = "POS" Then
                            pospsr = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                            'Verificamos el PSR
                            idPSR = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                Next
                                If idPSR <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutBalancePSR WHERE idPSR = '" + idPSR + "' AND Balance = '" + importe + "' AND Fecha = '" + fecha + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        datos = "'" + idPSR + "', '" + importe + "', '" + fecha + "', '" + ID + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutBalancePSR (" + CStr(campospsr) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/SelloutSaldos/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Protected Sub cmdImportar_Click(sender As Object, e As EventArgs) Handles cmdImportar.Click
        labelMessageResultado.Text = ""
        Dim dv As DataView
        Dim data As String = ""
        Dim data1 As String = ""
        'Del caminante CelCaminante, idPersonal
        Dim celcaminante As String = ""
        Dim idpersonal As String = ""
        Dim caminante As String = ""
        Dim resultado As String = ""
        'Tenemos que buscar todos los usuarios registrados y hacer un loop para obtener los datos de cada uno de ellos
        SqlDataSourceSeleccion.SelectCommand = "SELECT Usuario, Password FROM Usuarios WHERE Aplicacion = 'Itec'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            Usuario = dr("Usuario").ToString
            Password = dr("Password").ToString
        Next
        postData = "Username=" + Usuario + "&Password=" + Password
        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim container As New CookieContainer()
        Dim encoding As New UTF8Encoding
        Dim byteData As Byte() = encoding.GetBytes(postData)
        Try
            Dim postReq As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Home/Login?"), HttpWebRequest)
            postReq.CookieContainer = New CookieContainer
            postReq.Method = "POST"
            postReq.KeepAlive = True
            postReq.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            postReq.Host = "itec.claro.com.ar"
            postReq.Referer = "https://itec.claro.com.ar"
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

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar Reportes>Puntos sim y recargas>Stock de Productos seleccionando Carga Virtual            
            data = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=True&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=True&ShouldFilterByProductType=True&ShouldFilterByWarehouse=True&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=True&Type=ProductStock&FilenamePrefix=StockProductos&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=40&ProductId=&Nim="
            'Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=False&ShouldFilterByTerritory=False&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=False&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrAccountState&FilenamePrefix=EstadoCuenta&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&PsrCode="
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/ProductStock"
            'request.Referer = "https://itec.claro.com.ar/Reports/PsrAccountState"
            request.ContentLength = bdata.Length
            request.Timeout() = 360000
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
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 35)
            'Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 33)
            resultado = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/ProductStock", "StockProductos")
            'Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrAccountState", "StockProductos")
            If Left(resultado, 5) = "Error" Then
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Productos', '0', '0', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Productos', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
        ActualizarListaFechas()
    End Sub

    Public Function ObtenerArchivo(ByVal URL As String, Cookie As CookieContainer, Referencia As String, Importacion As String) As String
        Dim resultado As String = ""
        Dim reqfile As HttpWebRequest
        Dim SourceStream As System.IO.Stream = Nothing
        Dim responsefile As HttpWebResponse = Nothing
        Try
            'create a web request to the URL  
            reqfile = DirectCast(WebRequest.Create(URL), HttpWebRequest)
            reqfile.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/79.0.3945.88 Safari/537.36"
            reqfile.Method = "GET"
            reqfile.KeepAlive = True
            reqfile.CookieContainer = Cookie
            reqfile.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            reqfile.Referer = Referencia
            reqfile.Timeout() = 14400000
            responsefile = DirectCast(reqfile.GetResponse(), HttpWebResponse)
            'Source stream with requested document  
            SourceStream = responsefile.GetResponseStream()
            'Dim encode As Encoding = System.Text.Encoding.GetEncoding("utf-8")
            ' Pipes the response stream to a higher level stream reader with the required encoding format. 
            Dim sr As New StreamReader(SourceStream, System.Text.Encoding.Default)
            Dim results As String = sr.ReadToEnd()
            If Importacion = "StockProductos" Then
                resultado = ImportarStockProductos(results)
                Return resultado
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

    Private Function ImportarStockProductos(ByVal results As String) As String
        Dim resultado As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actualizados As Integer = 0
        Dim agregados As Integer = 0
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim dv1 As DataView
        Dim PSR As String = ""
        Dim idPSR As String = ""
        Dim idCaminante As String = ""
        Dim saldo As String = ""
        Dim Consulta As String = "CodigoPSR <> '"
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "idPSR, Saldo, idCaminante, Fecha"
        'Eliminamos de la tabla SelloutSaldosPSR aquellos que no están activos
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutSaldosPSR WHERE idPSR IN (SELECT idPSR FROM PSR WHERE Activo = 'False')"
        SqlDataSourceSeleccion.Delete()
        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    PSR = Replace(Replace(PSR, Chr(10), ""), Chr(13), "")
                    PSR = Replace(PSR, " ", "")
                    If Len(PSR) < 15 Then
                        For j = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    'Verificamos si el PSR está activo para continuar o no
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante, Activo FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            If dr("Activo").ToString = True Then
                                idPSR = dr("idPSR").ToString
                                idCaminante = dr("idCaminante").ToString
                                saldo = HttpUtility.HtmlDecode(datoslinea(13)).ToString
                                'saldo = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                                'Si el idPSR está en la tabla actualizamos o de lo contrario agregamos
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutSaldoPSR FROM SelloutSaldosPSR WHERE idPSR = '" + idPSR + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count > 0 Then
                                    'Actualizamos
                                    SqlDataSourceSeleccion2.UpdateCommand = "UPDATE SelloutSaldosPSR SET Saldo = '" + saldo + "', idCaminante = '" + idCaminante + "', Fecha = '" + FechaActualizacion + "' WHERE idPSR = '" + idPSR + "'"
                                    SqlDataSourceSeleccion2.Update()
                                    actualizados = actualizados + 1
                                Else
                                    'Agregamos
                                    SqlDataSourceSeleccion2.InsertCommand = "INSERT INTO SelloutSaldosPSR (idPSR, Saldo, idCaminante, Fecha) VALUES ('" + idPSR + "', '" + saldo + "', '" + idCaminante + "', '" + FechaActualizacion + "')"
                                    SqlDataSourceSeleccion2.Insert()
                                    agregados = agregados + 1
                                End If
                            End If
                        Next
                    End If
                End If
            Next
            resultado = lineas.Count.ToString + " registros procesados"
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Saldos Sellout', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Importación Saldos Sellout - Correcta"
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Saldos Sellout', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Error datos"
        End Try
    End Function

    Public Function ObtenerPSRIds(ByVal todos As String) As String
        'Dim data As String = "operatorId=260256&operatorId=267728&operatorId=212786&operatorId=231291&operatorId=166960&operatorId=160650&operatorId=259352&operatorId=168505&operatorId=137607&operatorId=259666&operatorId=218174&operatorId=166952&operatorId=212861&operatorId=125898&operatorId=160646&operatorId=137732&operatorId=137721&operatorId=125872&operatorId=259665&operatorId=125897&operatorId=166957&operatorId=134791&operatorId=120014&operatorId=82797&operatorId=82894&operatorId=212900&operatorId=116413&operatorId=253592&operatorId=137723&operatorId=134792&operatorId=116414&operatorId=134793&operatorId=133733&operatorId=82076&operatorId=133796&operatorId=137611&operatorId=133772&operatorId=120012&operatorId=160649&operatorId=134782&operatorId=261576&operatorId=134788&operatorId=239121&operatorId=256072&operatorId=217899&operatorId=133687&operatorId=161905&operatorId=212919&operatorId=259663&operatorId=267745&operatorId=147619&operatorId=134832&operatorId=137734&operatorId=137714&operatorId=211249&operatorId=258385&operatorId=203462&operatorId=242888&operatorId=160651&operatorId=149149&operatorId=224853&operatorId=82075&operatorId=253619&operatorId=257626&operatorId=250185&operatorId=137716&operatorId=203461&operatorId=147608&operatorId=266193&operatorId=120013&operatorId=168002&operatorId=212666&operatorId=208832&operatorId=166941&operatorId=82800&operatorId=146290&operatorId=192530&operatorId=247249&operatorId=252589&operatorId=116415&operatorId=260716&operatorId=212887&operatorId=252821&operatorId=133753&operatorId=221555&operatorId=149172&operatorId=212904&operatorId=206186&operatorId=188513&operatorId=133689&operatorId=166949&operatorId=166966&operatorId=257592&operatorId=125876&operatorId=162559&operatorId=203459&operatorId=166947&operatorId=149166&operatorId=211616&operatorId=257660&operatorId=230472&operatorId=82074&operatorId=203189&operatorId=174433&operatorId=239945&operatorId=159780&operatorId=257598&operatorId=253860&operatorId=137735&operatorId=133732&operatorId=257100&operatorId=254578&operatorId=214884&operatorId=260100&operatorId=268124&operatorId=137720&operatorId=162557&operatorId=82798&operatorId=134776&operatorId=254602&operatorId=257596&operatorId=154562&operatorId=240774&operatorId=125892&operatorId=216153&operatorId=82801&operatorId=226033&operatorId=212779&operatorId=229434&operatorId=242654&operatorId=135214&operatorId=160951&operatorId=233958&operatorId=159180&operatorId=120034&operatorId=187757&operatorId=137733&operatorId=134812&operatorId=160461&operatorId=257599&operatorId=149148&operatorId=133682&operatorId=133721&operatorId=168506&operatorId=256068&operatorId=204968&operatorId=137715&operatorId=175352&operatorId=159179&operatorId=255516&operatorId=199530&operatorId=225590&operatorId=259659&operatorId=257370&operatorId=168504&operatorId=134794&operatorId=257601&operatorId=236781&operatorId=231412&operatorId=200613&operatorId=257602&operatorId=212804&operatorId=212696&operatorId=228872&operatorId=134786&operatorId=134775&operatorId=159177&operatorId=212871&operatorId=212775&operatorId=137752&operatorId=133755&operatorId=133685&operatorId=116382&operatorId=133773&operatorId=134779&operatorId=116383&operatorId=197385&operatorId=203340&operatorId=233254&operatorId=202135&operatorId=257324&operatorId=116384&operatorId=133735&operatorId=253918&operatorId=253912&operatorId=212709&operatorId=252563&operatorId=254579&operatorId=258577&operatorId=259660&operatorId=259657&operatorId=261108&operatorId=256070&operatorId=256067&operatorId=196156&operatorId=124372&operatorId=212703&operatorId=166945&operatorId=190692&operatorId=257600&operatorId=231714&operatorId=203460&operatorId=124373&operatorId=256065&operatorId=134780&operatorId=254603&operatorId=120015&operatorId=238574&operatorId=166943&operatorId=166963&operatorId=255224&operatorId=212793&operatorId=166968&operatorId=116412&operatorId=212878&startDay="
        Dim resultado As String = "&posId="
        'Selección para comenzar split: <select name="operatorId" multiple="multiple">
        'Selección para finalizar split: <font class="text">Seleccione la fecha de inicio:</font> 
        'Selección para dividir dentro del split: <option value=
        Dim posId As String = ""
        Dim lineas() As String = Nothing
        Dim registros() As String = Nothing
        Dim registrosfin() As String = Nothing
        Dim splitlineas As String = "<value>"
        Dim splitregistros As String = "CDATA"
        Dim splitfin As String = "]"
        'Dim splitdatos As String = "<option value="""
        'Dim splitfinal As String = """>"
        'Hacemos el primer split para separar las líneas
        'Dim psrId() As String
        'Dim final() As String
        lineas = Regex.Split(todos, splitlineas)
        For i = 1 To lineas.Count - 1
            registros = Regex.Split(lineas(i), splitregistros)
            registrosfin = Regex.Split(registros(1), splitfin)
            If i = 1 Then
                resultado = resultado + Replace(registrosfin(0).ToString, "[", "")
            Else
                resultado = resultado + "&posId=" + Replace(registrosfin(0).ToString, "[", "")
            End If
        Next
        Return resultado
    End Function

    Public Function ProcesarSaldosPSR(ByVal idcaminante As String, ByVal caminante As String, ByVal valores As String) As String
        Dim lineas() As String = Nothing
        Dim lineanropos() As String = Nothing
        Dim lineamonto() As String = Nothing
        Dim nropos As String = ""
        Dim monto As String = ""
        Dim celpos() As String = Nothing
        Dim resultado As String = ""
        Dim idpsr As String = ""
        Dim posnoencontrado As String = ""
        Dim agregados As Integer = 0
        Dim splitpsr As String = "<td rowspan=""2"" style=""width: 84px; word-wrap: break-word; ""><span style=""font-family: sansserif; font-size: 10.0px;"">"
        Dim splitmonto As String = "<td rowspan=""2"" style=""width: 95px; word-wrap: break-word; ""><span style=""font-family: SansSerif; font-size: 10.0px;"">"
        Dim splitfin As String = "</span>"
        Dim campos As String = "Fecha, idPSR, Saldo, idCaminante"
        Dim datos As String = ""
        Dim dv As DataView
        Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
        ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
        Try
            'Tenemos que extraer de los datos: celular del PSR y monto = saldo de sellout.
            'Hacemos el primer split para separar las líneas por el número de celular del PSR
            lineas = Regex.Split(valores, splitmonto)
            If lineas.Count > 0 Then
                'Eliminamos los registros más antiguos de 30 días y del día actual
                SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutSaldosPSR WHERE idCaminante = '" + idcaminante + "' AND (Fecha < (CONVERT(VARCHAR(10),GETDATE() - 30,103)) OR Fecha=(CONVERT(VARCHAR(10),GETDATE(),103)))"
                SqlDataSourceSeleccion.Delete()
            End If
            For i = 1 To lineas.Count - 1
                lineamonto = Regex.Split(lineas(i), splitfin)
                monto = lineamonto(0).ToString
                monto = Replace(monto, ".", "").ToString
                monto = Replace(monto, ",", ".").ToString
                lineanropos = Regex.Split(lineas(i), splitpsr)
                celpos = Regex.Split(lineanropos(1), splitfin)
                nropos = celpos(0).ToString
                'Con el nropos obtengo el idpsr
                idpsr = ""
                SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + nropos + "'"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    For Each dr As DataRow In dv.Table.Rows
                        idpsr = dr("idPSR").ToString
                    Next
                    'En este punto tengo los datos para guardar uno de los registros
                    datos = "'" + ahora + "', '" + idpsr + "', '" + monto + "', '" + idcaminante + "'"
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutSaldosPSR (" + campos + ") VALUES (" + datos + ")"
                    SqlDataSourceSeleccion.Insert()
                    agregados = agregados + 1
                Else
                    If posnoencontrado = "" Then
                        posnoencontrado = nropos
                    Else
                        posnoencontrado = posnoencontrado + "-" + nropos
                    End If
                End If
            Next
            resultado = CStr(lineas.Count - 1) + " registros procesados"
            If posnoencontrado <> "" Then
                resultado = resultado + " - POS no encontrados: " + posnoencontrado
            End If
            'Eliminamos el registro anterior y luego agregamos el nuevo
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ImportacionesSelloutSaldosPSR WHERE Caminante = '" + caminante + "'"
            SqlDataSourceSeleccion.Delete()
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO ImportacionesSelloutSaldosPSR (Caminante, Fecha, Registros, Resultado) VALUES ('" + caminante + "', '" + ahora + "', '" + CStr(lineas.Count - 1) + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Importación Saldos Sellout PSR - Correcta"
        Catch ex As Exception
            resultado = "Error datos (agregados = " + agregados.ToString + " de " + CStr(lineas.Count - 1) + "): " + ex.ToString
            Return resultado
        End Try
    End Function

    Private Sub ActualizarListaFechas()
        'SqlDataSourceDatosFechasBalance.SelectCommand = "SELECT DISTINCT Fecha FROM SelloutBalanceCaminantes ORDER BY Fecha DESC"
        SqlDataSourceDatosFechasBalance.SelectCommand = "SELECT DISTINCT Fecha FROM SelloutSaldosPSR ORDER BY Fecha DESC"
        DropDownListFechas.Items.Clear()
        DropDownListFechas.DataBind()
    End Sub

    Private Sub ImportarSaldo(ByVal archivo As String)
        Dim datoslinea() As String
        Dim nivel As String = ""
        Dim ID As String = ""
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim dv1 As DataView
        Dim fechacarga As String = ""
        Dim fecha As String = ""
        Dim hora As String = ""
        Dim concepto As String = ""
        Dim importe As String = ""
        Dim datocaminante() As String
        Dim Caminante As String = ""
        Dim celcaminante As String = ""
        Dim idPersonal As String = ""
        Dim pospsr As String = ""
        Dim idPSR As String = ""
        Dim obs As String = ""
        Dim indice As String = ""
        Dim nim As String = ""
        Dim camposcaminantes = "idCaminante, Balance, Fecha, ID"
        Dim campospsr = "idPSR, Balance, Fecha, ID, idCaminante"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x = 0 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    ID = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    fecha = HttpUtility.HtmlDecode(datoslinea(5)).ToString
                    'fecha = Mid(fechacarga, 7, 4).ToString + "-" + Mid(fechacarga, 4, 2).ToString + "-" + Mid(fechacarga, 1, 2) + " " + Mid(fechacarga, 12, fechacarga.Count)
                    importe = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    nivel = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    If nivel = "SUCURSAL" Then
                        datocaminante = Split(HttpUtility.HtmlDecode(datoslinea(1)).ToString, " ")
                        If datocaminante.Length > 2 Then
                            Caminante = datocaminante(2).ToString + ", " + datocaminante(0).ToString + " " + datocaminante(1).ToString
                        Else
                            If datocaminante.Length > 1 Then
                                Caminante = datocaminante(1).ToString + ", " + datocaminante(0).ToString
                            Else
                                Caminante = ""
                            End If
                        End If
                        If Caminante <> "" Then
                            'Verificamos el Caminante
                            idPersonal = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPersonal = dr("idPersonal").ToString
                                Next
                                If idPersonal <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutBalanceCaminantes WHERE idCaminante = '" + idPersonal + "' AND Balance = '" + importe + "' AND Fecha = '" + fecha + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        datos = "'" + idPersonal + "', '" + importe + "', '" + fecha + "', '" + ID + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutBalanceCaminantes (" + CStr(camposcaminantes) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                    End If
                                End If
                            Else
                                'Buscamos al revés
                                If datocaminante.Length > 2 Then
                                    Caminante = datocaminante(0).ToString + ", " + datocaminante(1).ToString + " " + datocaminante(2).ToString
                                Else
                                    If datocaminante.Length > 1 Then
                                        Caminante = datocaminante(0).ToString + ", " + datocaminante(1).ToString
                                    End If
                                End If
                                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                                For Each dr As DataRow In dv.Table.Rows
                                    idPersonal = dr("idPersonal").ToString
                                Next
                                If idPersonal <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutBalanceCaminantes WHERE idCaminante = '" + idPersonal + "' AND Balance = '" + importe + "' AND Fecha = '" + fecha + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        datos = "'" + idPersonal + "', '" + importe + "', '" + fecha + "', '" + ID + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutBalanceCaminantes (" + CStr(camposcaminantes) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                    End If
                                End If
                            End If
                        End If
                    Else
                        If nivel = "POS" Then
                            pospsr = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                            'Verificamos el PSR
                            idPSR = ""
                            'SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante FROM Vista_PSR WHERE NroPOS = '" + pospsr + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                    idPersonal = dr("idCaminante").ToString
                                Next
                                If idPSR <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutBalancePSR WHERE idPSR = '" + idPSR + "' AND Balance = '" + importe + "' AND Fecha = '" + fecha + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        datos = "'" + idPSR + "', '" + importe + "', '" + fecha + "', '" + ID + "', '" + idPersonal + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutBalancePSR (" + CStr(campospsr) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
        End Try
    End Sub

    Protected Sub ImgBBuscar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscar.Click
        If chkFechaActual.Checked = True Then
            SqlDataSourceDatosSelloutSaldosCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutSaldosCaminantes WHERE Fecha IN (SELECT TOP 1 Fecha FROM Vista_SelloutSaldosCaminantes ORDER BY Fecha DESC) ORDER BY Caminante"
        Else
            hidefecha.Value = DropDownListFechas.SelectedValue
            SqlDataSourceDatosSelloutSaldosCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutSaldosCaminantes WHERE Fecha = '" + hidefecha.Value + "' ORDER BY Caminante"
        End If
        GridViewSelloutSaldosCaminantes.DataBind()
        If GridViewSelloutSaldosCaminantes.Rows.Count > 0 Then
            PanelGrillaResumen.Visible = True
            cmdTodosCaminantes.Enabled = True
        Else
            PanelGrillaResumen.Visible = False
            cmdTodosCaminantes.Enabled = False
        End If
    End Sub

    Protected Sub cmdTodosCaminantes_Click(sender As Object, e As EventArgs) Handles cmdTodosCaminantes.Click
        If chkFechaActual.Checked = False Then
            'Borramos todo de la tabla temporal
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutPSR"
            SqlDataSourceSeleccion.Delete()
            'Insertamos los valores actuales
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutPSR (idPSR, DeudaTotal, DeudaVencida) SELECT idPSR, DeudaTotal, DeudaVencida FROM Vista_SelloutPSRResumenNew"
            SqlDataSourceSeleccion.Insert()
            'Buscamos los PSR de todos los Caminantes y actualizamos la grilla
            SqlDataSourceDatosSelloutSaldosPSR.SelectCommand = "SELECT * FROM Vista_SelloutSaldosPSR WHERE Fecha = '" + hidefecha.Value + "' ORDER BY DeudaVencida DESC"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatosSelloutSaldosPSR"
            rds.Name = "DataSetSelloutSaldosPSR"
            ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSaldosPSR.rdlc"
            ReportViewer1.LocalReport.EnableExternalImages = True
            ReportViewer1.LocalReport.DataSources.Add(rds)
            ReportViewer1.LocalReport.Refresh()
        Else
            'Buscamos los PSR de todos los Caminantes y actualizamos la grilla
            SqlDataSourceDatosSelloutSaldosPSR.SelectCommand = "SELECT * FROM Vista_SelloutPSRVentaSugerida ORDER BY VtaSugerida DESC, DiasStock DESC"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatosSelloutSaldosPSR"
            rds.Name = "DataSetSelloutPSRVentaSugerida"
            ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutVentaSugerida.rdlc"
            ReportViewer1.LocalReport.EnableExternalImages = True
            ReportViewer1.LocalReport.DataSources.Add(rds)
            ReportViewer1.LocalReport.Refresh()
        End If
    End Sub

    Protected Sub DropDownListFechas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListFechas.SelectedIndexChanged

    End Sub

    Protected Sub GridViewSelloutSaldosCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewSelloutSaldosCaminantes.SelectedIndexChanged
        hideidCaminante.Value = GridViewSelloutSaldosCaminantes.SelectedValue
        If chkFechaActual.Checked = False Then
            'Borramos los PSR de la tabla temporal
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutPSR WHERE idPSR IN (SELECT idPSR FROM PSR WHERE idCaminante = '" + hideidCaminante.Value + "')"
            SqlDataSourceSeleccion.Delete()
            'Insertamos los valores actuales
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutPSR (idPSR, DeudaTotal, DeudaVencida) SELECT idPSR, DeudaTotal, DeudaVencida FROM Vista_SelloutPSRResumenNew WHERE idPSR IN (SELECT idPSR FROM PSR WHERE idCaminante = '" + hideidCaminante.Value + "')"
            SqlDataSourceSeleccion.Insert()
            'Buscamos los PSR y actualizamos la grilla
            SqlDataSourceDatosSelloutSaldosPSR.SelectCommand = "SELECT * FROM Vista_SelloutSaldosPSR WHERE idCaminante = '" + hideidCaminante.Value + "' AND Fecha = '" + hidefecha.Value + "' ORDER BY DeudaVencida DESC"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatosSelloutSaldosPSR"
            rds.Name = "DataSetSelloutSaldosPSR"
            ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSaldosPSR.rdlc"
            ReportViewer1.LocalReport.EnableExternalImages = True
            ReportViewer1.LocalReport.DataSources.Add(rds)
            ReportViewer1.LocalReport.Refresh()
        Else
            SqlDataSourceDatosSelloutSaldosPSR.SelectCommand = "SELECT * FROM Vista_SelloutPSRVentaSugerida WHERE idCaminante = '" + hideidCaminante.Value + "' ORDER BY VtaSugerida DESC, DiasStock DESC"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatosSelloutSaldosPSR"
            rds.Name = "DataSetSelloutPSRVentaSugerida"
            ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutVentaSugerida.rdlc"
            ReportViewer1.LocalReport.EnableExternalImages = True
            ReportViewer1.LocalReport.DataSources.Add(rds)
            ReportViewer1.LocalReport.Refresh()
        End If

    End Sub

    Protected Sub chkFechaActual_CheckedChanged(sender As Object, e As EventArgs) Handles chkFechaActual.CheckedChanged
        If chkFechaActual.Checked = False Then
            DropDownListFechas.SelectedIndex = -1
            DropDownListFechas.Enabled = False
        Else
            DropDownListFechas.SelectedIndex = -1
            DropDownListFechas.Enabled = True
        End If
    End Sub
End Class