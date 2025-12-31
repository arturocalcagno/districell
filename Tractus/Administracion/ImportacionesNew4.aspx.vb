Imports System.IO
Imports System.Net   'HttpWeb functions

Public Class ImportacionesNew4
    Inherits System.Web.UI.Page
    Public Usuario As String = ""
    Public Password As String = ""
    Public postData As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            txtDesdePrimeraRecarga.Text = DateAdd(DateInterval.Day, -3, Today.Date).ToShortDateString
            txtHastaPrimeraRecarga.Text = Today.ToShortDateString
            txtDesdeProdVendidos.Text = DateAdd(DateInterval.Day, -1, Today.Date).ToShortDateString
            txtHastaProdVendidos.Text = Today.ToShortDateString
            ActualizarImportaciones()
        End If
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

    Private Sub ActualizarImportaciones()
        'Actualizamos los datos de las importaciones
        Dim dv As DataView
        'PSR Agencia
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Fecha, Actualizados, Agregados, Resultado FROM Importaciones WHERE Importacion = 'PSR Agencia' ORDER BY Fecha DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtUltimaImpPSRAgencia.Text = dr("Fecha").ToString
                txtRegActualPSRAgencia.Text = dr("Actualizados").ToString
                txtRegAgregPSRAgencia.Text = dr("Agregados").ToString
                txtResultadoPSRAgencia.Text = dr("Resultado").ToString
            Next
        End If
        'Primera Recarga
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Fecha, Actualizados, Agregados, Desde, Hasta, Resultado FROM Importaciones WHERE Importacion = 'Primera Recarga' ORDER BY Fecha DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtUltimaImpPrimeraRecarga.Text = dr("Fecha").ToString + " (" + CDate(dr("Desde").ToString).ToShortDateString + " - " + CDate(dr("Hasta").ToString).ToShortDateString + ")"
                txtRegActualPrimeraRecarga.Text = dr("Actualizados").ToString
                txtRegAgregPrimeraRecarga.Text = dr("Agregados").ToString
                txtResultadoPrimeraCarga.Text = dr("Resultado").ToString
            Next
        End If
        'PSR Frecuencia
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Fecha, Actualizados, Agregados, Resultado FROM Importaciones WHERE Importacion = 'PSR Frecuencia' ORDER BY Fecha DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtUltimaImpPSRFrecuencia.Text = dr("Fecha").ToString
                txtRegActualPSRFrecuencia.Text = dr("Actualizados").ToString
                txtRegAgregPSRFrecuencia.Text = dr("Agregados").ToString
                txtResultadoPSRFrecuencia.Text = dr("Resultado").ToString
            Next
        End If
        'Productos Vendidos
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Fecha, Actualizados, Agregados, Resultado FROM Importaciones WHERE Importacion = 'Productos Vendidos' ORDER BY Fecha DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtUltimaImpProdVendidos.Text = dr("Fecha").ToString
                txtRegActualProdVendidos.Text = dr("Actualizados").ToString
                txtRegAgregProdVendidos.Text = dr("Agregados").ToString
                txtResultadoProdVendidos.Text = dr("Resultado").ToString
            Next
        End If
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
            Else
                If Importacion = "PrimeraRecarga" Then
                    resultado = ImportarPrimeraRecarga(results)
                    Return resultado
                Else
                    If Importacion = "PSRFrecuencia" Then
                        resultado = ImportarPSRFrecuencia(results)
                        Return resultado
                    Else
                        If Importacion = "ItecProductosVendidos" Then
                            resultado = ImportarItecProductosVendidos(results)
                            ActualizarBajasNSE()
                            Return resultado
                        End If
                    End If
                End If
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

    Private Sub ActualizarBajasNSE()
        'Colocamos en estado de baja todas las NSE cuya fecha de fin comercial ya pasó y están activas
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET Baja = 'True' WHERE idNSE IN (SELECT idNSE FROM NSE WHERE Baja = 'False' AND FechaFinComercial < '" + Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString + "')"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Function ImportarItecProductosVendidos(ByVal results As String) As String
        Dim resultado As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actualizados As Integer = 0
        Dim agregados As Integer = 0
        Dim material As String = ""
        Dim dv As DataView
        Dim CodigoPSR As String = ""
        Dim NSE As String = ""
        Dim idNSE As String = ""
        Dim idPSR As String = ""
        Dim continuar As Boolean = True
        Dim fechaEntrega As String = ""
        Dim entrega As String = ""
        Dim Caminante As String = ""
        Dim idCaminante As String = ""
        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    material = datoslinea(10).ToString
                    If material <> "Carga Virtual" Then
                        fechaEntrega = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        fechaEntrega = Replace(Replace(fechaEntrega, Chr(10), ""), Chr(13), "")
                        entrega = Mid(fechaEntrega, 7, 4) + "-" + Mid(fechaEntrega, 4, 2) + "-" + Mid(fechaEntrega, 1, 2)
                        CodigoPSR = datoslinea(1).ToString
                        CodigoPSR = Replace(Replace(CodigoPSR, Chr(10), ""), Chr(13), "")
                        Caminante = Replace(HttpUtility.HtmlDecode(datoslinea(8)).ToString, "'", " ")
                        NSE = HttpUtility.HtmlDecode(datoslinea(11)).ToString
                        'lote = HttpUtility.HtmlDecode(datoslinea(16)).ToString
                        'Buscamos el caminante
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idCaminante = dr("idPersonal").ToString
                            Next
                        End If
                        'Buscamos el idPSR
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + CodigoPSR + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            continuar = False
                        Else
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                            Next
                            continuar = True
                        End If
                        'Buscamos el idNSE
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idNSE FROM NSE WHERE NSE = '" + NSE + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            continuar = False
                        Else
                            For Each dr As DataRow In dv.Table.Rows
                                idNSE = dr("idNSE").ToString
                            Next
                            continuar = True
                        End If
                        If continuar = True Then
                            'Actualizamos el idPSR en la tabla NSE
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idPSR = '" + idPSR + "', FechaEntrega = '" + entrega + "', idPersonal = '" + idCaminante + "' WHERE idNSE = '" + idNSE + "'"
                            SqlDataSourceSeleccion.Update()
                            actualizados = actualizados + 1
                        End If
                    End If
                End If
            Next
            resultado = CStr(lineas.Count - 2) + " registros procesados"
            Dim desde As String = CDate(txtDesdeProdVendidos.Text).Year.ToString + "-" + CDate(txtDesdeProdVendidos.Text).Month.ToString + "-" + CDate(txtDesdeProdVendidos.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaProdVendidos.Text).Year.ToString + "-" + CDate(txtHastaProdVendidos.Text).Month.ToString + "-" + CDate(txtHastaProdVendidos.Text).Day.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Importación ITEC Productos Vendidos - Correcta"
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            Dim desde As String = CDate(txtDesdeProdVendidos.Text).Year.ToString + "-" + CDate(txtDesdeProdVendidos.Text).Month.ToString + "-" + CDate(txtDesdeProdVendidos.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaProdVendidos.Text).Year.ToString + "-" + CDate(txtHastaProdVendidos.Text).Month.ToString + "-" + CDate(txtHastaProdVendidos.Text).Day.ToString
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Error datos"
        End Try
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
        Dim DNI As String = ""
        Dim DNIPSR As String = ""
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
        campos = campos + ", NroPOS, CodigoPostal, Territorio, LatitudPSR, LongitudPSR, FechaCreacion, Actualizacion, Activo, Contacto, CelContacto, UltimaVisita, HoraUltimaVisita, GeoPSR, Itec, DNI"
        Dim actualizar As String = "P.TipoPSR = T.TipoPSR, P.CodigoPSR = T.CodigoPSR, P.NombrePSR = T.NombrePSR, P.Calle = T.Calle, P.Altura = T.Altura, P.Localidad = T.Localidad, P.Provincia = T.Provincia, "
        actualizar = actualizar + "P.Zona = T.Zona, P.Frecuencia = T.Frecuencia, P.idCaminante = T.idCaminante, P.MaterialPop = T.MaterialPop, P.Rubro = T.Rubro, "
        actualizar = actualizar + "P.NroPOS = T.NroPOS, P.CodigoPostal = T.CodigoPostal, P.Territorio = T.Territorio, P.LatitudPSR = T.LatitudPSR, P.LongitudPSR = T.LongitudPSR, P.FechaCreacion = T.FechaCreacion, "
        actualizar = actualizar + "P.Actualizacion = T.Actualizacion, P.Activo = T.Activo, P.Contacto = T.Contacto, P.CelContacto = T.CelContacto, P.UltimaVisita = T.UltimaVisita, P.HoraUltimaVisita = T.HoraUltimaVisita, P.DNI = T.DNI"
        'Dim latitudnew As String = ""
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
                        'horaUltimaVisita = Right(fechaUltimaVisita, 8)
                    Else
                        ultimavisita = ""
                        horaUltimaVisita = ""
                    End If
                    Rubro = Replace(HttpUtility.HtmlDecode(datoslinea(15)).ToString, "'", " ")
                    NroPOS = Replace(HttpUtility.HtmlDecode(datoslinea(16)).ToString, "'", " ")
                    CodigoPostal = Replace(HttpUtility.HtmlDecode(datoslinea(17)).ToString, "'", " ")
                    DNI = Replace(HttpUtility.HtmlDecode(datoslinea(19)).ToString, "'", " ")
                    Territorio = Replace(HttpUtility.HtmlDecode(datoslinea(21)).ToString, "'", " ")
                    Latitud = Replace(HttpUtility.HtmlDecode(datoslinea(24)).ToString, "'", " ")
                    Latitud = Replace(Latitud, Chr(34), "")
                    Latitud = Replace(Latitud, "=", "")
                    Latitud = Replace(Latitud, ",", ".")
                    Longitud = Replace(HttpUtility.HtmlDecode(datoslinea(25)).ToString, "'", " ")
                    Longitud = Replace(Longitud, Chr(34), "")
                    Longitud = Replace(Longitud, "=", "")
                    Longitud = Replace(Longitud, ",", ".")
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
                            DNIPSR = dr("DNI").ToString
                        Next
                        'Actualizamos datos
                        actual = "TipoPSR='" + TipoPSR + "', NombrePSR='" + Nombre + "', Calle='" + Calle + "', Altura = '" + Altura + "', Localidad='" + Localidad + "', "
                        actual = actual + "Provincia='" + Provincia + "', Zona='" + Zona + "', Frecuencia='" + Frecuencia + "', idCaminante='" + idCaminante + "', MaterialPop='" + MaterialPop + "', "
                        actual = actual + "Rubro='" + Rubro + "', NroPOS='" + NroPOS + "', CodigoPostal='" + CodigoPostal + "', Territorio='" + Territorio + "', FechaCreacion='" + creacion + "', "
                        actual = actual + "Actualizacion='" + FechaActualizacion + "', Activo='True'"
                        If ultimacompra <> "" Then
                            actual = actual + ",UltimaCompra='" + ultimacompra + "'"
                        End If
                        If sellout = "" And NroPOS <> "" Then
                            fechasellout = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                            actual = actual + ",FechaSellout='" + fechasellout + "'"
                        End If
                        If DNI <> "" And DNIPSR = "" Then
                            actual = actual + ",DNI='" + DNI + "'"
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
                        datos = datos + creacion + "', '" + FechaActualizacion + "', 'True', ' ', ' ', '" + ultimavisita + "', '" + horaUltimaVisita + "', geography::Point(" + Latitud + "," + Longitud + ",4326), '1', '" + DNI + "'"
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
            'labelMessage.Text = "Error: " + ex.ToString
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

    'Protected Sub CmdITECPSRAgencia_Click(sender As Object, e As EventArgs) Handles cmdITECPSRAgencia.Click
    '    'Procesamos la selección realizada
    '    labelMessage.Text = ""
    '    ObtenerUsuario()
    '    'Dim postData As String = "Username=AGED032140&Password=H4XF39lCeQd"
    '    Dim container As New CookieContainer()
    '    Dim encoding As New UTF8Encoding
    '    Dim byteData As Byte() = encoding.GetBytes(postData)
    '    Dim postReq As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Home/Login?"), HttpWebRequest)
    '    postReq.CookieContainer = New CookieContainer
    '    postReq.Method = "POST"
    '    postReq.KeepAlive = True
    '    postReq.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
    '    postReq.Host = "itec.claro.com.ar"
    '    postReq.Referer = "https://itec.claro.com.ar"
    '    'postReq.Referer = "https://itec.claro.com.ar/Reports/PsrAgency"
    '    postReq.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
    '    postReq.CookieContainer = container
    '    postReq.ContentLength = byteData.Length
    '    Dim postreqstream As Stream = postReq.GetRequestStream()
    '    postreqstream.Write(byteData, 0, byteData.Length)
    '    postreqstream.Close()
    '    Dim postresponse As HttpWebResponse
    '    postresponse = DirectCast(postReq.GetResponse(), HttpWebResponse)
    '    Dim postreqreader As New StreamReader(postresponse.GetResponseStream())
    '    Dim thepage As String = postreqreader.ReadToEnd

    '    'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los PSR
    '    Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=True&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=True&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrAgency&FilenamePrefix=PsrAgencia&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&ShouldFilterByCreationDate=false&CreationDateFrom=31%2F10%2F2016&CreationDateTo=30%2F11%2F2016&PsrAddress=&PsrCode=&POPMaterial=todos&PointOfSaleStateEnumId=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
    '    Dim bdata As Byte() = encoding.GetBytes(data)
    '    Try
    '        Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
    '        request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
    '        request.Method = "POST"
    '        request.KeepAlive = True
    '        request.CookieContainer = container
    '        request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
    '        request.Referer = "https://itec.claro.com.ar/Reports/PsrAgency"
    '        request.ContentLength = bdata.Length
    '        request.Timeout() = 360000
    '        Dim postrequest As Stream = request.GetRequestStream()
    '        postrequest.Write(bdata, 0, bdata.Length)
    '        postrequest.Close()
    '        Dim response As HttpWebResponse
    '        response = DirectCast(request.GetResponse(), HttpWebResponse)
    '        Dim postreader As New StreamReader(response.GetResponseStream())
    '        Dim page As String = postreader.ReadToEnd
    '        response.Close()
    '        'Obtenemos el siguiente string: {"filename":"PsrAgencia_2016120813521357.csv","success":true}
    '        'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
    '        'GET /Reports/Download?filename=PsrAgencia_2016120820013429.csv HTTP/1.1
    '        Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 31)
    '        Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrAgency", "PSRAgencia")
    '        If Left(resultado, 5) = "Error" Then
    '            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
    '            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
    '            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
    '            'Finalmente registramos en la tabla Importaciones la actualización realizada
    '            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '0', '0', '" + resultado + "')"
    '            SqlDataSourceSeleccion.Insert()
    '        End If
    '    Catch ex As Exception
    '        'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
    '        Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
    '        ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
    '        'Finalmente registramos en la tabla Importaciones la actualización realizada
    '        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '0', '0', 'Error Acceso ITEC')"
    '        SqlDataSourceSeleccion.Insert()
    '    End Try
    '    'Mostramos finalmente los datos importados
    '    ActualizarImportaciones()
    'End Sub

    Protected Sub CmdITECPSRAgencia_Click(sender As Object, e As EventArgs) Handles cmdITECPSRAgencia.Click
        'Procesamos la selección realizada
        labelMessage.Text = ""
        ObtenerUsuario()

        'Dim postData As String = "Username=AGED032140&Password=H4XF39lCeQd"

        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        ' Declarar el contenedor de cookies y la codificación
        Dim container As New CookieContainer()
        Dim encoding As New UTF8Encoding()
        ' Preparar los datos POST
        Dim byteData As Byte() = encoding.GetBytes(postData)
        ' Crear la solicitud HTTP
        Dim postReq As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Home/Login?"), HttpWebRequest)
        postReq.CookieContainer = container
        postReq.Method = "POST"
        postReq.KeepAlive = True
        postReq.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
        postReq.Host = "itec.claro.com.ar"
        postReq.Referer = "https://itec.claro.com.ar"
        postReq.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
        postReq.ContentLength = byteData.Length
        ' Enviar los datos POST
        Dim postreqstream As Stream = postReq.GetRequestStream()
        postreqstream.Write(byteData, 0, byteData.Length)
        postreqstream.Close()

        Dim postresponse As HttpWebResponse
        postresponse = DirectCast(postReq.GetResponse(), HttpWebResponse)
        Dim postreqreader As New StreamReader(postresponse.GetResponseStream())
        Dim thepage As String = postreqreader.ReadToEnd

        'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los PSR
        Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=True&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=True&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrAgency&FilenamePrefix=PsrAgencia&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&ShouldFilterByCreationDate=false&CreationDateFrom=31%2F10%2F2016&CreationDateTo=30%2F11%2F2016&PsrAddress=&PsrCode=&POPMaterial=todos&PointOfSaleStateEnumId=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
        Dim bdata As Byte() = encoding.GetBytes(data)
        Try
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/PsrAgency"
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
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 31)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrAgency", "PSRAgencia")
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
        'Mostramos finalmente los datos importados
        ActualizarImportaciones()
    End Sub

    'Protected Sub CmdITECPrimeraRecarga_Click(sender As Object, e As EventArgs) Handles cmdITECPrimeraRecarga.Click
    '    labelMessage.Text = ""
    '    ObtenerUsuario()
    '    'Verificamos primero que las fechas estén en orden
    '    If txtDesdePrimeraRecarga.Text = "" Or txtDesdePrimeraRecarga.Text = " " Or txtHastaPrimeraRecarga.Text = "" Or txtHastaPrimeraRecarga.Text = " " Then
    '        labelMessage.Text = "Verifique las fechas de Primera Recarga"
    '        Exit Sub
    '    End If
    '    If CDate(txtHastaPrimeraRecarga.Text) < CDate(txtDesdePrimeraRecarga.Text) Then
    '        labelMessage.Text = "Verifique las fechas de Primera Recarga"
    '        Exit Sub
    '    End If
    '    'Procesamos la selección realizada
    '    'Dim postData As String = "Username=AGED032140&Password=I9UijvM8PuW"
    '    Dim container As New CookieContainer()
    '    Dim encoding As New UTF8Encoding
    '    Dim byteData As Byte() = encoding.GetBytes(postData)
    '    Try
    '        Dim postReq As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Home/Login?"), HttpWebRequest)
    '        postReq.CookieContainer = New CookieContainer
    '        postReq.Method = "POST"
    '        postReq.KeepAlive = True
    '        postReq.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
    '        postReq.Host = "itec.claro.com.ar"
    '        postReq.Referer = "https://itec.claro.com.ar"
    '        'postReq.Referer = "https://itec.claro.com.ar/Reports/FirstLoad"
    '        postReq.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
    '        postReq.CookieContainer = container
    '        postReq.ContentLength = byteData.Length
    '        Dim postreqstream As Stream = postReq.GetRequestStream()
    '        postreqstream.Write(byteData, 0, byteData.Length)
    '        postreqstream.Close()
    '        Dim postresponse As HttpWebResponse
    '        postresponse = DirectCast(postReq.GetResponse(), HttpWebResponse)
    '        Dim postreqreader As New StreamReader(postresponse.GetResponseStream())
    '        Dim thepage As String = postreqreader.ReadToEnd
    '        'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar las primeras recargas
    '        Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=False&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=False&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=True&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=FirstLoad&FilenamePrefix=PrimeraRecarga&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=True&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&TerritoryId=&PsrCode=&SerialNumber=&FirstLoadDateFrom="
    '        'Formato de fecha de búsqueda = FirstLoadDateFrom=08%2F12%2F2016&FirstLoadDateTo=09%2F12%2F2016
    '        data = data + Mid(txtDesdePrimeraRecarga.Text, 1, 2) + "%2F" + Mid(txtDesdePrimeraRecarga.Text, 4, 2) + "%2F" + Mid(txtDesdePrimeraRecarga.Text, 7, 4) + "&FirstLoadDateTo="
    '        data = data + Mid(txtHastaPrimeraRecarga.Text, 1, 2) + "%2F" + Mid(txtHastaPrimeraRecarga.Text, 4, 2) + "%2F" + Mid(txtHastaPrimeraRecarga.Text, 7, 4)
    '        Dim bdata As Byte() = encoding.GetBytes(data)
    '        Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
    '        request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
    '        request.Method = "POST"
    '        request.KeepAlive = True
    '        request.CookieContainer = container
    '        request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
    '        request.Referer = "https://itec.claro.com.ar/Reports/FirstLoad"
    '        request.ContentLength = bdata.Length
    '        request.Timeout() = 360000
    '        Dim postrequest As Stream = request.GetRequestStream()
    '        postrequest.Write(bdata, 0, bdata.Length)
    '        postrequest.Close()
    '        Dim response As HttpWebResponse
    '        response = DirectCast(request.GetResponse(), HttpWebResponse)
    '        Dim postreader As New StreamReader(response.GetResponseStream())
    '        Dim page As String = postreader.ReadToEnd
    '        response.Close()
    '        'Obtenemos el siguiente string: {"filename":"PrimeraRecarga_2016120915313832.csv","success":true}
    '        'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
    '        'GET /Reports/Download?filename=PrimeraRecarga_2016120915313832.csv HTTP/1.1
    '        Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 35)
    '        Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/FirstLoad", "PrimeraRecarga")
    '        If Left(resultado, 5) = "Error" Then
    '            Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
    '            Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
    '            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
    '            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
    '            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
    '            'Finalmente registramos en la tabla Importaciones la actualización realizada
    '            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', '" + resultado + "')"
    '            SqlDataSourceSeleccion.Insert()
    '        End If
    '    Catch ex As Exception
    '        Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
    '        Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
    '        'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
    '        Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
    '        ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
    '        'Finalmente registramos en la tabla Importaciones la actualización realizada
    '        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', 'Error Acceso ITEC')"
    '        SqlDataSourceSeleccion.Insert()
    '    End Try
    '    'Mostramos finalmente los datos importados
    '    ActualizarImportaciones()
    'End Sub

    Protected Sub CmdITECPrimeraRecarga_Click(sender As Object, e As EventArgs) Handles cmdITECPrimeraRecarga.Click
        labelMessage.Text = ""
        ObtenerUsuario()
        'Verificamos primero que las fechas estén en orden
        If txtDesdePrimeraRecarga.Text = "" Or txtDesdePrimeraRecarga.Text = " " Or txtHastaPrimeraRecarga.Text = "" Or txtHastaPrimeraRecarga.Text = " " Then
            labelMessage.Text = "Verifique las fechas de Primera Recarga"
            Exit Sub
        End If
        If CDate(txtHastaPrimeraRecarga.Text) < CDate(txtDesdePrimeraRecarga.Text) Then
            labelMessage.Text = "Verifique las fechas de Primera Recarga"
            Exit Sub
        End If
        'Procesamos la selección realizada
        'Dim postData As String = "Username=AGED032140&Password=I9UijvM8PuW"
        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        ' Declarar el contenedor de cookies y la codificación
        Dim container As New CookieContainer()
        Dim encoding As New UTF8Encoding
        ' Preparar los datos POST
        Dim byteData As Byte() = encoding.GetBytes(postData)
        Try
            ' Crear la solicitud HTTP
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
            ' Enviar los datos POST
            Dim postreqstream As Stream = postReq.GetRequestStream()
            postreqstream.Write(byteData, 0, byteData.Length)
            postreqstream.Close()
            Dim postresponse As HttpWebResponse
            postresponse = DirectCast(postReq.GetResponse(), HttpWebResponse)
            Dim postreqreader As New StreamReader(postresponse.GetResponseStream())
            Dim thepage As String = postreqreader.ReadToEnd
            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar las primeras recargas
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=False&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=False&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=True&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=FirstLoad&FilenamePrefix=PrimeraRecarga&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=True&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&TerritoryId=&PsrCode=&SerialNumber=&FirstLoadDateFrom="
            'Formato de fecha de búsqueda = FirstLoadDateFrom=08%2F12%2F2016&FirstLoadDateTo=09%2F12%2F2016
            data = data + Mid(txtDesdePrimeraRecarga.Text, 1, 2) + "%2F" + Mid(txtDesdePrimeraRecarga.Text, 4, 2) + "%2F" + Mid(txtDesdePrimeraRecarga.Text, 7, 4) + "&FirstLoadDateTo="
            data = data + Mid(txtHastaPrimeraRecarga.Text, 1, 2) + "%2F" + Mid(txtHastaPrimeraRecarga.Text, 4, 2) + "%2F" + Mid(txtHastaPrimeraRecarga.Text, 7, 4)
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/FirstLoad"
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
            'Obtenemos el siguiente string: {"filename":"PrimeraRecarga_2016120915313832.csv","success":true}
            'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
            'GET /Reports/Download?filename=PrimeraRecarga_2016120915313832.csv HTTP/1.1
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 35)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/FirstLoad", "PrimeraRecarga")
            If Left(resultado, 5) = "Error" Then
                Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
                Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
        'Mostramos finalmente los datos importados
        ActualizarImportaciones()
    End Sub

    Private Function ImportarPrimeraRecarga(ByVal results As String) As String
        Dim resultado As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actualizados As Integer = 0
        Dim agregados As Integer = 0
        Dim campos As String = "idRecarga, NIM, NSE, "
        campos = campos + "FechaAcreditacion, Monto, PrimerCarga, CodigoPSR, idNSE, idPSR"
        Dim linea As String = ""
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim idRecarga As String = ""
        Dim CodigoPSR As String = ""
        Dim idPSR As String = ""
        Dim NIM As String = ""
        Dim NSE As String = ""
        Dim idNSE As String = ""
        Dim fechaAcreditacion As String = ""
        Dim acreditacion As String = ""
        Dim Monto As String = ""
        Dim PrimerCarga As String = ""
        Dim Recarga As String = ""
        Dim RowNum As String = ""
        Dim continuar As Boolean = True
        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    CodigoPSR = datoslinea(0).ToString
                    CodigoPSR = Replace(Replace(CodigoPSR, Chr(10), ""), Chr(13), "")
                    CodigoPSR = Replace(CodigoPSR, " ", "")
                    NIM = HttpUtility.HtmlDecode(datoslinea(10)).ToString
                    NSE = HttpUtility.HtmlDecode(datoslinea(9)).ToString
                    'Buscamos el idPSR
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + CodigoPSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count = 0 Then
                        continuar = False
                    Else
                        For Each dr As DataRow In dv.Table.Rows
                            idPSR = dr("idPSR").ToString
                        Next
                        continuar = True
                    End If
                    If NIM = "" And continuar = True Then
                        'Tenemos que buscarla a partir de la NSE
                        SqlDataSourceSeleccion.SelectCommand = "SELECT NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM NSE WHERE NSE = '" + NSE + "')"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            continuar = False
                        Else
                            For Each dr As DataRow In dv.Table.Rows
                                NIM = dr("NIM").ToString
                                idNSE = dr("idNSE").ToString
                            Next
                            continuar = True
                        End If
                    Else
                        'Buscamos el idNSE
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idNSE FROM NSE WHERE NSE = '" + NSE + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            continuar = False
                        Else
                            For Each dr As DataRow In dv.Table.Rows
                                idNSE = dr("idNSE").ToString
                            Next
                            continuar = True
                        End If
                    End If
                    If continuar = True Then
                        fechaAcreditacion = HttpUtility.HtmlDecode(datoslinea(13)).ToString  'Fecha Primera Carga
                        acreditacion = Mid(fechaAcreditacion, 7, 4) + "-" + Mid(fechaAcreditacion, 4, 2) + "-" + Mid(fechaAcreditacion, 1, 2)
                        Recarga = Mid(fechaAcreditacion, 7, 4) + Mid(fechaAcreditacion, 4, 2) + Mid(fechaAcreditacion, 1, 2)
                        Monto = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                        PrimerCarga = "True"
                        RowNum = Right(NIM, 6)
                        'Conformamos el indice con la fecha y el Rownum
                        idRecarga = Recarga & RowNum
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idRecarga FROM Recargas WHERE idNSE = '" + idNSE + "' AND NIM = '" + NIM + "' AND PrimerCarga = '1' AND FechaAcreditacion = '" + acreditacion + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            'Agregamos datos
                            'Dim campos As String = "idRecarga, NIM, NSE, "
                            'campos = campos + "FechaAcreditacion, Monto, PrimerCarga, CodigoPSR, idNSE"
                            datos = "'" + idRecarga + "', '" + NIM + "', '" + NSE + "', '"
                            datos = datos + acreditacion + "', '" + Monto + "', '" + PrimerCarga + "', '" + CodigoPSR + "', '" + idNSE + "', '" + idPSR + "'"
                            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Recargas (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                            SqlDataSourceSeleccion.Insert()
                            agregados = agregados + 1
                        Else
                            'Actualizamos el CodigoPSR
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Recargas SET CodigoPSR = '" + CodigoPSR + "', idPSR = '" + idPSR + "' WHERE idNSE = '" + idNSE + "' AND NIM = '" + NIM + "' AND PrimerCarga = '1' AND FechaAcreditacion = '" + acreditacion + "'"
                            SqlDataSourceSeleccion.Update()
                            actualizados = actualizados + 1
                        End If
                    End If
                End If
            Next
            resultado = CStr(lineas.Count - 2) + " registros procesados"
            Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            ActualizarICBTotalNew()
            ActualizarICBCaminantesNew()
            ActualizarICBTerritoriosNew()
            ActualizarProyecciones()
            Return "Importación Primera Recarga - Correcta"
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Error datos"
        End Try
    End Function
    Private Sub ActualizarICBTerritoriosNew()
        Dim dv As DataView
        Dim dv1 As DataView
        Dim dv2 As DataView
        Dim A As Double = "0.0"
        Dim B As Double = "0.0"
        Dim ICB As Double = "0.0"
        Dim Dias As Integer = 0
        Dim campos As String = "idTerritorio, Territorio, AÑO, MES, ICB, Orden"
        Dim Territorio As String = ""
        Dim filas As Integer = 0
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim CountX As Integer = 0
        Dim SumXY As Integer = 0
        Dim SumX As Integer = 0
        Dim SumY As Integer = 0
        Dim SumX2 As Integer = 0
        Dim Pendiente As Double = 0
        Dim ICBActual As Integer = 0
        Dim ICBProyectado As String = "0"
        Dim datos As String = ""
        Dim idTerritorio As String = ""
        Dim ANIO As String = ""
        Dim ANIOANTERIOR As String = ""
        Dim MES As String = ""

        'Hacemos un bucle para generar la matriz para cada Territorio
        SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT idTerritorio, Territorio FROM Vista_ICBTerritorios GROUP BY idTerritorio, Territorio ORDER BY Territorio"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idTerritorio = dr("idTerritorio").ToString
                Territorio = dr("Territorio").ToString
                'Calculamos el ICB Proyectado del Territorio para el mes actual
                SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_ICBDiasABNTerritorios WHERE idTerritorio = '" + idTerritorio + "'"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr1 As DataRow In dv1.Table.Rows
                    A = dr1("A")
                    B = dr1("B")
                    ICB = dr1("ICB")
                    Dias = dr1("Dias")
                Next
                'Tenemos que hacer un bucle sumando el ICB proyectado desde N+1 hasta fin de mes
                'es decir desde N+1 hasta N+Dias
                'ICB proyectado es Y = A + B X (N)
                For i = 1 To Dias
                    ICB = ICB + A + (B * (40 - Dias + i))
                Next
                'Eliminamos a continuación el ICB del Territorio actual
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM ICBTerritorios WHERE idTerritorio = '" + idTerritorio + "'"
                SqlDataSourceSeleccion1.Delete()
                'Introducimos los datos de los últimos 2 meses provenientes de la Vista_ICBTerritorios
                SqlDataSourceSeleccion1.SelectCommand = "SELECT TOP 4 * FROM Vista_ICBTerritorios WHERE idTerritorio = '" + idTerritorio + "' ORDER BY AÑO DESC, MES DESC"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                If dv1.Table.Rows.Count > 0 Then
                    i = dv1.Table.Rows.Count
                    j = i + 1
                    For Each dr1 As DataRow In dv1.Table.Rows
                        If i = dv1.Table.Rows.Count Then
                            ANIO = CStr(CInt(dr1("AÑO").ToString) - 1)
                            MES = dr1("MES").ToString
                            SqlDataSourceSeleccion2.SelectCommand = "SELECT ICB FROM Vista_ICBTerritorios WHERE idTerritorio = '" + idTerritorio + "' AND AÑO = '" + ANIO + "' AND MES = '" + MES + "'"
                            dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                            For Each dr2 As DataRow In dv2.Table.Rows
                                datos = "'" + idTerritorio + "', '" + Territorio + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "'"
                                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTerritorios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion1.Insert()
                            Next
                            j = j - 1
                            i = i - 1
                        End If
                        datos = "'" + idTerritorio + "', '" + Territorio + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "'"
                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTerritorios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        SqlDataSourceSeleccion1.Insert()
                        j = j - 1
                    Next
                End If
            Next
        End If
    End Sub
    Private Sub ActualizarProyecciones()
        Dim ICB As Double = "0.0"
        'Calculamos el ICB Total Proyectado
        ICB = ICBTotalProyectado()
        'Calculamos el ICB Proyectado de los Caminantes
        ICBTotalProyectadoCaminantes()
        'Calculamos el ICB Proyectado de los Territorios
        ICBTotalProyectadoTerritorios()
        Dim A As Double = "0.0"
        Dim B As Double = "0.0"
        Dim Dias As Integer = 0
        Dim VentaCaminante As Double = "0.0"
        Dim VentaPSRTotal As Double = "0.0"
        Dim VentaPSRPropios As Double = "0.0"
        Dim VentaPSRSubAgentes As Double = "0.0"
        'lblICBMes.Text = FormatNumber(CInt(ICB), 0)
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutVentasCaminantesDiasABN"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            'N = dr("N")
            VentaCaminante = dr("VentaCaminante")
            Dias = dr("DIAS")
        Next
        'Tenemos que hacer un bucle sumando la VentaCaminante proyectada desde N+1 hasta fin de mes
        'es decir desde N+1 hasta N+Dias
        'VentaCaminante proyectada es Y = A + B X (N)
        For i = 1 To Dias
            VentaCaminante = VentaCaminante + A + (B * (40 - Dias + i))
        Next
        'lblRecargas.Text = FormatNumber(CInt(VentaCaminante), 0)
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRDiasABN"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            'N = dr("N")
            VentaPSRTotal = dr("VentaPSR")
            Dias = dr("DIAS")
        Next
        'Tenemos que hacer un bucle sumando la VentaCaminante proyectada desde N+1 hasta fin de mes
        'es decir desde N+1 hasta N+Dias
        'VentaCaminante proyectada es Y = A + B X (N)
        For i = 1 To Dias
            VentaPSRTotal = VentaPSRTotal + A + (B * (40 - Dias + i))
        Next
        'lblRecaudacionTotal.Text = FormatNumber(CInt(VentaPSRTotal), 0)
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRPropiosDiasABN"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            'N = dr("N")
            VentaPSRPropios = dr("VentaPSR")
            Dias = dr("DIAS")
        Next
        'Tenemos que hacer un bucle sumando la VentaCaminante proyectada desde N+1 hasta fin de mes
        'es decir desde N+1 hasta N+Dias
        'VentaCaminante proyectada es Y = A + B X (N)
        For i = 1 To Dias
            VentaPSRPropios = VentaPSRPropios + A + (B * (40 - Dias + i))
        Next
        If VentaPSRPropios > VentaPSRTotal Then
            VentaPSRPropios = VentaPSRTotal
        End If
        'lblRecaudacionPSR.Text = FormatNumber(CInt(VentaPSRPropios), 0)
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRSubAgentesDiasABN"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            'N = dr("N")
            VentaPSRSubAgentes = dr("VentaPSR")
            Dias = dr("DIAS")
        Next
        'Tenemos que hacer un bucle sumando la VentaCaminante proyectada desde N+1 hasta fin de mes
        'es decir desde N+1 hasta N+Dias
        'VentaCaminante proyectada es Y = A + B X (N)
        For i = 1 To Dias
            VentaPSRSubAgentes = VentaPSRSubAgentes + A + (B * (40 - Dias + i))
        Next
        If VentaPSRSubAgentes < 0 Then
            VentaPSRSubAgentes = 0
        End If
        'lblRecaudacionSubAgentes.Text = FormatNumber(CInt(VentaPSRSubAgentes), 0)
        'Finalmente insertamos los valores en la tabla Proyecciones

        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Proyecciones"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count = 0 Then
            'Insertamos
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Proyecciones (ICBMes, VentasCaminantes, VentasPSRTotal, VentasPSRPropios, VentasPSRSubAgentes) VALUES ('" + CInt(ICB).ToString + "', '" + CInt(VentaCaminante).ToString + "', '" + CInt(VentaPSRTotal).ToString + "', '" + CInt(VentaPSRPropios).ToString + "', '" + CInt(VentaPSRSubAgentes).ToString + "')"
            SqlDataSourceSeleccion.Insert()
        Else
            'Actualizamos
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Proyecciones SET ICBMes = '" + CInt(ICB).ToString + "', VentasCaminantes = '" + CInt(VentaCaminante).ToString + "', VentasPSRTotal = '" + CInt(VentaPSRTotal).ToString + "', VentasPSRPropios = '" + CInt(VentaPSRPropios).ToString + "', VentasPSRSubAgentes = '" + CInt(VentaPSRSubAgentes).ToString + "'"
            SqlDataSourceSeleccion.Update()
        End If

    End Sub
    Private Function ICBTotalProyectado() As String
        Dim A As Double = "0.0"
        Dim B As Double = "0.0"
        Dim ICB As Double = "0.0"
        Dim Dias As Integer = 0
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ICBDiasABN"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            ICB = dr("ICB")
            Dias = dr("Dias")
        Next
        'Tenemos que hacer un bucle sumando el ICB proyectado desde N+1 hasta fin de mes
        'es decir desde N+1 hasta N+Dias
        'ICB proyectado es Y = A + B X (N)
        For i = 1 To Dias
            ICB = ICB + A + (B * (40 - Dias + i))
        Next
        'Actualizamos el ICB Proyectado en el ICB actual
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE ICBTotal SET ICB = '" + CInt(ICB).ToString + "' WHERE ICB IN (SELECT TOP 1 ICB FROM ICBTotal)"
        SqlDataSourceSeleccion.Update()
        'Devolvemos el ICB
        Return ICB
    End Function
    Private Sub ICBTotalProyectadoCaminantes()
        Dim A As Double = "0.0"
        Dim B As Double = "0.0"
        Dim ICB As Double = "0.0"
        Dim Dias As Integer = 0
        Dim idCaminante As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ICBDiasABNCaminantes"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            ICB = dr("ICB")
            Dias = dr("Dias")
            idCaminante = dr("idPersonal").ToString
            'Tenemos que hacer un bucle sumando el ICB proyectado desde N+1 hasta fin de mes
            'es decir desde N+1 hasta N+Dias
            'ICB proyectado es Y = A + B X (N)
            For i = 1 To Dias
                ICB = ICB + A + (B * (40 - Dias + i))
            Next
            'Actualizamos el ICB Proyectado en el ICB actual
            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE ICBCaminantes SET ICB = '" + CInt(ICB).ToString + "' WHERE Orden = '4' AND idCaminante = '" + idCaminante + "'"
            SqlDataSourceSeleccion1.Update()
        Next
    End Sub

    Private Sub ICBTotalProyectadoTerritorios()
        Dim A As Double = "0.0"
        Dim B As Double = "0.0"
        Dim ICB As Double = "0.0"
        Dim Dias As Integer = 0
        Dim idTerritorio As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ICBDiasABNTerritorios"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            A = dr("A")
            B = dr("B")
            ICB = dr("ICB")
            Dias = dr("Dias")
            idTerritorio = dr("idTerritorio").ToString
            'Tenemos que hacer un bucle sumando el ICB proyectado desde N+1 hasta fin de mes
            'es decir desde N+1 hasta N+Dias
            'ICB proyectado es Y = A + B X (N)
            For i = 1 To Dias
                ICB = ICB + A + (B * (40 - Dias + i))
            Next
            'Actualizamos el ICB Proyectado en el ICB actual
            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE ICBTerritorios SET ICB = '" + CInt(ICB).ToString + "' WHERE Orden = '4' AND idTerritorio = '" + idTerritorio + "'"
            SqlDataSourceSeleccion1.Update()
        Next
    End Sub

    Private Sub ActualizarICBTotalNew()
        Dim dv As DataView
        'Primero eliminamos los datos de la tabla 
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ICBTotal"
        SqlDataSourceSeleccion.Delete()
        Dim datos As String = ""
        Dim campos As String = "AÑO, MES, ICB, Orden"
        Dim A As String = ""
        Dim B As String = ""
        Dim X As String = ""
        Dim ICBActual As String = ""
        Dim ICBProyectado As String = "0"
        Dim i As Integer = "0"
        'Introducimos los datos de los últimos 4 meses provenientes de la Vista_ICBTotal
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 24 * FROM Vista_ICBTotal ORDER BY AÑO DESC, MES DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            i = dv.Table.Rows.Count
            For Each dr As DataRow In dv.Table.Rows
                datos = "'" + dr("AÑO").ToString + "', '" + dr("MES").ToString + "', '" + dr("ICB").ToString + "', '" + i.ToString + "'"
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTotal (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                SqlDataSourceSeleccion1.Insert()
                i = i - 1
            Next
        End If

    End Sub

    Private Sub ActualizarICBCaminantesNew()
        Dim dv As DataView
        Dim dv1 As DataView
        Dim dv2 As DataView
        'Primero eliminamos los datos de la tabla
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ICBCaminantes"
        SqlDataSourceSeleccion.Delete()
        Dim campos As String = "idCaminante, Caminante, AÑO, MES, ICB, Orden, Supervisor, Apellido"
        Dim Caminante As String = ""
        Dim Supervisor As String = ""
        Dim Apellido As String = ""
        Dim filas As Integer = 0
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim CountX As Integer = 0
        Dim SumXY As Integer = 0
        Dim SumX As Integer = 0
        Dim SumY As Integer = 0
        Dim SumX2 As Integer = 0
        Dim Pendiente As Double = 0
        Dim A As Double = 0
        Dim ICBActual As Integer = 0
        Dim ICBProyectado As String = "0"
        Dim datos As String = ""
        Dim idCaminante As String = ""
        Dim ANIO As String = ""
        Dim MES As String = ""
        'Hacemos un bucle para generar la matriz para cada Caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, Caminante, Supervisor, Apellido FROM Vista_SupervisoresCaminantes WHERE Situacion = 'Activo' ORDER BY Caminante"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                Caminante = dr("Caminante").ToString
                idCaminante = dr("idCaminante").ToString
                Supervisor = dr("Supervisor").ToString
                Apellido = dr("Apellido").ToString
                ''Borramos los datos de icb del caminante
                'SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM ICBCaminantes WHERE idCaminante = '" + idCaminante + "'"
                'SqlDataSourceSeleccion1.Delete()
                'Introducimos los datos de los últimos 2 meses provenientes de la Vista_ICBCaminantes
                SqlDataSourceSeleccion1.SelectCommand = "SELECT TOP 4 * FROM Vista_ICBCaminantes WHERE Caminante = '" + Caminante + "' ORDER BY AÑO DESC, MES DESC"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                If dv1.Table.Rows.Count > 0 Then
                    i = dv1.Table.Rows.Count
                    j = i + 1
                    For Each dr1 As DataRow In dv1.Table.Rows
                        If i = dv1.Table.Rows.Count Then
                            ANIO = CStr(CInt(dr1("AÑO").ToString) - 1)
                            MES = dr1("MES").ToString
                            SqlDataSourceSeleccion2.SelectCommand = "SELECT ICB FROM Vista_ICBCaminantes WHERE Caminante = '" + Caminante + "' AND AÑO = '" + ANIO + "' AND MES = '" + MES + "'"
                            dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                            For Each dr2 As DataRow In dv2.Table.Rows
                                datos = "'" + idCaminante + "', '" + Caminante + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "', '" + Supervisor + "', '" + dr1("Apellido").ToString + "'"
                                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion1.Insert()
                            Next
                            j = j - 1
                            i = i - 1
                        End If
                        datos = "'" + idCaminante + "', '" + Caminante + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "', '" + Supervisor + "', '" + dr1("Apellido").ToString + "'"
                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        SqlDataSourceSeleccion1.Insert()
                        j = j - 1
                    Next
                End If
            Next
        End If
    End Sub

    Protected Sub CmdITECPSRFrecuencia_Click(sender As Object, e As EventArgs) Handles cmdITECPSRFrecuencia.Click
        labelMessage.Text = ""
        ObtenerUsuario()
        'Procesamos la selección realizada        
        'Dim postData As String = "Username=AGED032140&Password=I9UijvM8PuW"
        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        ' Declarar el contenedor de cookies y la codificación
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
            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los productos vendidos
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=True&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=True&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrFrecuency&FilenamePrefix=PsrFrecuencia&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&PsrAddress=&PsrCode=&POPMaterial=todos&PointOfSaleStateEnumId=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/PsrFrecuency"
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
            'Obtenemos el siguiente string: {"filename":"PsrNoVisitado_2016120919123666.csv","success":true}
            'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
            'GET /Reports/Download?filename=PsrNoVisitado_2016120919123666.csv
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 34)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrFrecuency", "PSRFrecuencia")
            If Left(resultado, 5) = "Error" Then
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Frecuencia', '0', '0', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Frecuencia', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
        'Mostramos finalmente los datos importados
        ActualizarImportaciones()
    End Sub

    Private Function ImportarPSRFrecuencia(ByVal results As String) As String
        Dim resultado As String = ""
        Dim datos As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actualizados As Integer = 0
        Dim agregados As Integer = 0
        Dim actual As String = ""
        Dim dv As DataView
        Dim PSR As String = ""
        Dim idPSR As String = ""
        Dim Lunes As Boolean = False
        Dim Martes As Boolean = False
        Dim Miercoles As Boolean = False
        Dim Jueves As Boolean = False
        Dim Viernes As Boolean = False
        Dim Sabado As Boolean = False
        Dim Dias As String = ""
        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    Lunes = False
                    Martes = False
                    Miercoles = False
                    Jueves = False
                    Viernes = False
                    Sabado = False
                    Dias = ""
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    If Len(PSR) < 15 Then
                        For j = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(14)).ToString.Contains("Si") Then
                        Lunes = True
                        Dias = "LUN "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(15)).ToString.Contains("Si") Then
                        Martes = True
                        Dias = Dias + "MAR "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(16)).ToString.Contains("Si") Then
                        Miercoles = True
                        Dias = Dias + "MIE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(17)).ToString.Contains("Si") Then
                        Jueves = True
                        Dias = Dias + "JUE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(18)).ToString.Contains("Si") Then
                        Viernes = True
                        Dias = Dias + "VIE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(19)).ToString.Contains("Si") Then
                        Sabado = True
                        Dias = Dias + "SAB"
                    End If
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        'Actualizamos datos
                        actual = "Lunes='" + Lunes.ToString + "',Martes='" + Martes.ToString + "',Miercoles='" + Miercoles.ToString + "',Jueves='" + Jueves.ToString + "',Viernes='" + Viernes.ToString + "',Sabado='" + Sabado.ToString + "',Dias='" + Dias + "'"
                        'Actualizamos el PSR
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                        SqlDataSourceSeleccion.Update()
                        actualizados = actualizados + 1
                    End If
                End If
            Next
            resultado = lineas.Count.ToString + " registros procesados"
            'Verificamos ahora si hay PSR importados activos que no tengan frecuencia para advertir
            SqlDataSourceSeleccion.SelectCommand = "SELECT CodigoPSR FROM Vista_PSR WHERE Dias IS NULL AND Activo = 'SI'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                resultado = resultado + ". PSR sin Frecuencia de Visita:"
                For Each dr As DataRow In dv.Table.Rows
                    resultado = resultado + " " + dr("CodigoPSR").ToString
                Next
            End If
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Frecuencia', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Importación PSR Frecuencia - Correcta"
        Catch ex As Exception
            resultado = "Error datos: " + ex.ToString
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Frecuencia', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + resultado + "')"
            SqlDataSourceSeleccion.Insert()
            Return "Error datos"
        End Try
    End Function

    Protected Sub CmdITECProdVendidos_Click(sender As Object, e As EventArgs) Handles cmdITECProdVendidos.Click
        labelMessage.Text = ""
        ObtenerUsuario()
        'Verificamos primero que las fechas estén en orden
        If txtDesdeProdVendidos.Text = "" Or txtDesdeProdVendidos.Text = " " Or txtHastaProdVendidos.Text = "" Or txtHastaProdVendidos.Text = " " Then
            labelMessage.Text = "Verifique las fechas de Primera Recarga"
            Exit Sub
        End If
        If CDate(txtHastaProdVendidos.Text) < CDate(txtDesdeProdVendidos.Text) Then
            labelMessage.Text = "Verifique las fechas de Productos Vendidos"
            Exit Sub
        End If
        'Procesamos la selección realizada
        Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
        ObtenerUsuario()
        ' Configurar el protocolo TLS
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        ' Declarar el contenedor de cookies y la codificación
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

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los productos vendidos
            'Formato de fecha de búsqueda = 13%2F11%2F2019&SaleDateTo=13%2F12%2F2019&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=&ProductId=
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=True&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=True&ShouldFilterByProductType=True&ShouldFilterByWarehouse=True&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=ProductSold&FilenamePrefix=ProductosVendidos&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=True&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&SaleDateFrom="
            data = data + Mid(txtDesdeProdVendidos.Text, 1, 2) + "%2F" + Mid(txtDesdeProdVendidos.Text, 4, 2) + "%2F" + Mid(txtDesdeProdVendidos.Text, 7, 4) + "&SaleDateTo="
            data = data + Mid(txtHastaProdVendidos.Text, 1, 2) + "%2F" + Mid(txtHastaProdVendidos.Text, 4, 2) + "%2F" + Mid(txtHastaProdVendidos.Text, 7, 4) + "&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=&ProductId="
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/ProductSold"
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
            'Obtenemos el siguiente string: {"filename":"ProductosVendidos_2016120919123666.csv","success":true}
            'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
            'GET /Reports/Download?filename=PsrNoVisitado_2016120919123666.csv
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 38)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/ProductSold", "ItecProductosVendidos")
            If Left(resultado, 5) = "Error" Then
                Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
                Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Productos Vendidos', '0', '0', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            Dim desde As String = CDate(txtDesdePrimeraRecarga.Text).Year.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Month.ToString + "-" + CDate(txtDesdePrimeraRecarga.Text).Day.ToString
            Dim hasta As String = CDate(txtHastaPrimeraRecarga.Text).Year.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Month.ToString + "-" + CDate(txtHastaPrimeraRecarga.Text).Day.ToString
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Productos Vendidos', '0', '0', '" + desde + "', '" + hasta + "', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
        'Mostramos finalmente los datos importados
        ActualizarImportaciones()
    End Sub

    Public Function ObtenerOperatorIds(ByVal todos As String) As String
        'Dim data As String = "operatorId=260256&operatorId=267728&operatorId=212786&operatorId=231291&operatorId=166960&operatorId=160650&operatorId=259352&operatorId=168505&operatorId=137607&operatorId=259666&operatorId=218174&operatorId=166952&operatorId=212861&operatorId=125898&operatorId=160646&operatorId=137732&operatorId=137721&operatorId=125872&operatorId=259665&operatorId=125897&operatorId=166957&operatorId=134791&operatorId=120014&operatorId=82797&operatorId=82894&operatorId=212900&operatorId=116413&operatorId=253592&operatorId=137723&operatorId=134792&operatorId=116414&operatorId=134793&operatorId=133733&operatorId=82076&operatorId=133796&operatorId=137611&operatorId=133772&operatorId=120012&operatorId=160649&operatorId=134782&operatorId=261576&operatorId=134788&operatorId=239121&operatorId=256072&operatorId=217899&operatorId=133687&operatorId=161905&operatorId=212919&operatorId=259663&operatorId=267745&operatorId=147619&operatorId=134832&operatorId=137734&operatorId=137714&operatorId=211249&operatorId=258385&operatorId=203462&operatorId=242888&operatorId=160651&operatorId=149149&operatorId=224853&operatorId=82075&operatorId=253619&operatorId=257626&operatorId=250185&operatorId=137716&operatorId=203461&operatorId=147608&operatorId=266193&operatorId=120013&operatorId=168002&operatorId=212666&operatorId=208832&operatorId=166941&operatorId=82800&operatorId=146290&operatorId=192530&operatorId=247249&operatorId=252589&operatorId=116415&operatorId=260716&operatorId=212887&operatorId=252821&operatorId=133753&operatorId=221555&operatorId=149172&operatorId=212904&operatorId=206186&operatorId=188513&operatorId=133689&operatorId=166949&operatorId=166966&operatorId=257592&operatorId=125876&operatorId=162559&operatorId=203459&operatorId=166947&operatorId=149166&operatorId=211616&operatorId=257660&operatorId=230472&operatorId=82074&operatorId=203189&operatorId=174433&operatorId=239945&operatorId=159780&operatorId=257598&operatorId=253860&operatorId=137735&operatorId=133732&operatorId=257100&operatorId=254578&operatorId=214884&operatorId=260100&operatorId=268124&operatorId=137720&operatorId=162557&operatorId=82798&operatorId=134776&operatorId=254602&operatorId=257596&operatorId=154562&operatorId=240774&operatorId=125892&operatorId=216153&operatorId=82801&operatorId=226033&operatorId=212779&operatorId=229434&operatorId=242654&operatorId=135214&operatorId=160951&operatorId=233958&operatorId=159180&operatorId=120034&operatorId=187757&operatorId=137733&operatorId=134812&operatorId=160461&operatorId=257599&operatorId=149148&operatorId=133682&operatorId=133721&operatorId=168506&operatorId=256068&operatorId=204968&operatorId=137715&operatorId=175352&operatorId=159179&operatorId=255516&operatorId=199530&operatorId=225590&operatorId=259659&operatorId=257370&operatorId=168504&operatorId=134794&operatorId=257601&operatorId=236781&operatorId=231412&operatorId=200613&operatorId=257602&operatorId=212804&operatorId=212696&operatorId=228872&operatorId=134786&operatorId=134775&operatorId=159177&operatorId=212871&operatorId=212775&operatorId=137752&operatorId=133755&operatorId=133685&operatorId=116382&operatorId=133773&operatorId=134779&operatorId=116383&operatorId=197385&operatorId=203340&operatorId=233254&operatorId=202135&operatorId=257324&operatorId=116384&operatorId=133735&operatorId=253918&operatorId=253912&operatorId=212709&operatorId=252563&operatorId=254579&operatorId=258577&operatorId=259660&operatorId=259657&operatorId=261108&operatorId=256070&operatorId=256067&operatorId=196156&operatorId=124372&operatorId=212703&operatorId=166945&operatorId=190692&operatorId=257600&operatorId=231714&operatorId=203460&operatorId=124373&operatorId=256065&operatorId=134780&operatorId=254603&operatorId=120015&operatorId=238574&operatorId=166943&operatorId=166963&operatorId=255224&operatorId=212793&operatorId=166968&operatorId=116412&operatorId=212878&startDay="
        Dim resultado As String = "operatorId="
        'Selección para comenzar split: <select name="operatorId" multiple="multiple">
        'Selección para finalizar split: <font class="text">Seleccione la fecha de inicio:</font> 
        'Selección para dividir dentro del split: <option value=
        Dim operatorId As String = ""
        Dim lineas() As String = Nothing
        Dim datos() As String = Nothing
        Dim splitoperatorId As String = "<select name=""operatorId"" multiple=""multiple"">"
        Dim splitoperadores As String = "</option></select>"
        Dim splitdatos As String = "<option value="""
        Dim splitfinal As String = """>"
        'Hacemos el primer split para separar las líneas
        Dim operadores() As String
        Dim final() As String = Nothing
        lineas = Regex.Split(todos, splitoperatorId)
        For i = 1 To lineas.Count - 1
            operadores = Regex.Split(lineas(1), splitoperadores)
            datos = Regex.Split(operadores(0), splitdatos)
            For j = 1 To datos.Count - 1
                final = Regex.Split(datos(j), splitfinal)
                resultado = resultado + final(0).ToString
                If j < datos.Count - 1 Then
                    resultado = resultado + "&operatorId="
                End If
            Next
            resultado = resultado + "&startDay="
        Next
        Return resultado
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

    Protected Sub cmdProyecciones_Click(sender As Object, e As EventArgs) Handles cmdProyecciones.Click
        ActualizarProyecciones()
    End Sub
End Class