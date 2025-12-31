Imports System.IO
Imports System.Net   'HttpWeb functions
Imports ExcelDataReader
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports System.Security.Cryptography
Imports System.Text

Public Class Actualizacion
        Inherits System.Web.UI.Page
        Public Usuario As String = ""
        Public Password As String = ""
        Public postData As String = ""
        Public ICBTotal As String = ""

    Private Sub Actualizacion_Init(sender As Object, e As EventArgs) Handles Me.Init
        lblResultado.Text = ""

        'ActualizarRecargas()


        'ActualizacionFeco
        ActualizarFeco()
        'Eliminamos por las dudas movimientos de Sellout duplicados
        EliminarDuplicadosSellout()
        'Comenzamos con las actualizaciones automática
        'Actualizamos los PSR
        ActualizarITECPSRAgencia()
        'Actualizamos la frecuencia de visita a los PSR
        ActualizarITECPSRFrecuencia()
        'A continuación calculamos la próxima visita en función de la última (de PSR) y la próxima fecha que sigue (de PSRFrecuencia)
        ActualizarProximaVisita()
        'Acá se registran los NSE entregados
        ActualizarITECProductosVendidos()
        'Acá se registran las recargas de los NSE, si fue primera o no
        ActualizarITECPrimeraRecarga()
        ActualizarBajasNSE()
        ActualizarICBTotalNew()
        ActualizarICBCaminantesNew2()
        ActualizarICBTerritoriosNew()
        ActualizarProyecciones()
        ActualizarVentasMensualesCaminantesPSR()
        'Generamos las hojas de ruta del día
        'Como dependen de sellout y los datos se importan manualmente no tiene sentido el cálculo previo a la importación sino que junto con la misma...
        'GenerarHojasdeRuta()
        lblResultado.Text = "Fin Actualización"
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Async Sub ActualizarRecargas()
        Dim resultado As String
        Try
            Using client As New HttpClient()

                Dim usuario As String = "DIS193409"
                Dim clave As String = "Lunes.31"

                ' Simulación de encriptado - reemplazá con lógica real
                Dim encryptedBody As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(usuario & ":" & clave))

                Dim payload = New With {
                    .encryptedBody = encryptedBody
                }

                Dim json As String = JsonConvert.SerializeObject(payload)
                Dim content As New StringContent(json, Encoding.UTF8, "application/json")

                Dim requestUrl As String = "https://recargas.claro.com.ar/pretups/rstapi/v1/login?..."

                ' Headers necesarios
                client.DefaultRequestHeaders.Clear()
                client.DefaultRequestHeaders.Add("language", "es")
                client.DefaultRequestHeaders.Add("country", "AR")
                client.DefaultRequestHeaders.Add("client-id", "a")
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0")

                ' Realizar el POST
                Dim response As HttpResponseMessage = Await client.PostAsync(requestUrl, content)

                If response.IsSuccessStatusCode Then
                    Dim result As String = Await response.Content.ReadAsStringAsync()
                    resultado = "Login exitoso: " & result
                Else
                    resultado = "Error al iniciar sesión: " & response.StatusCode.ToString()
                End If

            End Using

        Catch ex As Exception
            resultado = "Excepción: " & ex.Message
        End Try
    End Sub


    Private Function EncryptAES(plainText As String, key As String, iv As String) As String
        Dim keyBytes = Encoding.UTF8.GetBytes(key.PadRight(16, " "c))
        Dim ivBytes = Encoding.UTF8.GetBytes(iv.PadRight(16, " "c))

        Using aes As Aes = Aes.Create()
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            aes.Key = keyBytes
            aes.IV = ivBytes

            Using encryptor = aes.CreateEncryptor()
                Dim inputBytes = Encoding.UTF8.GetBytes(plainText)
                Dim encryptedBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length)
                Return Convert.ToBase64String(encryptedBytes)
            End Using
        End Using
    End Function

    Private Sub ActualizarFeco()

        'Eliminamos los archivos en la carpeta
        Dim carpeta As String = Server.MapPath("~/Actualizacion/Archivo")
        Dim archivos() As String = System.IO.Directory.GetFiles(carpeta)
        For Each archivo In archivos
            System.IO.File.Delete(archivo)
        Next

        'Generar archivo de texto
        Dim contenido As String = ""
        Dim horatotal As String = ""
        Dim horasplit() As String
        Dim hora As String = ""
        Dim minutos As String = ""
        Dim name As String = "FecoApp" + DateTime.Now().AddDays(-1).ToString("ddMMyy") & ".txt"
        Dim rutaArchivo As String = Server.MapPath("~/Actualizacion/Archivo/" + name)

        'Recorremos los datos para generar el archivo
        'NroCarga;Boca;NroComprobante;AN8;Fecha;Hora
        SqlDataSourceSeleccionFeco.SelectCommand = "SELECT Carga, Boca, Remito, RazonSocial, Registro, Indice FROM Remitos WHERE Registro < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL) ORDER BY Registro"
        Dim dv As DataView = CType(SqlDataSourceSeleccionFeco.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                contenido = contenido + dr("Carga").ToString + ";"
                contenido = contenido + dr("Boca").ToString + ";"
                contenido = contenido + dr("Remito").ToString + ";"
                contenido = contenido + dr("RazonSocial").ToString + ";"
                'Fecha en formato DDMMAAAA, viene 21/05/2023 12:25:36
                contenido = contenido + Left(dr("Registro").ToString, 2)
                contenido = contenido + Mid(dr("Registro").ToString, 4, 2)
                contenido = contenido + Mid(dr("Registro").ToString, 7, 4) + ";"
                'Hora con formato HHMM
                horatotal = Mid(dr("Registro"), 12, dr("Registro").ToString.Length)
                horasplit = horatotal.Split(":")
                hora = horasplit(0).ToString
                If hora.Length = 1 Then
                    hora = "0" + hora
                End If
                minutos = horasplit(1).ToString
                If minutos.Length = 1 Then
                    minutos = "0" + minutos
                End If
                contenido = contenido + hora + minutos
                'agregamos un salto de línea
                contenido = contenido & vbCrLf
            Next

            'Guardamos el archivo con el contenido correspondiente
            System.IO.File.WriteAllText(rutaArchivo, contenido)

            'Enviar archivo de texto por FTP
            Dim uri As String = "ftp://190.220.150.162/" + name
            Dim usuario As String = "fecoapp"
            Dim password As String = "F3c0.$4pp"

            Try
                Dim ftpRequest As System.Net.FtpWebRequest = DirectCast(System.Net.WebRequest.Create(uri), System.Net.FtpWebRequest)
                ftpRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile
                ftpRequest.Credentials = New System.Net.NetworkCredential(usuario, password)

                Dim fileContents() As Byte = System.IO.File.ReadAllBytes(rutaArchivo)
                ftpRequest.ContentLength = fileContents.Length

                Dim ftpStream As System.IO.Stream = ftpRequest.GetRequestStream()
                ftpStream.Write(fileContents, 0, fileContents.Length)
                ftpStream.Close()

                'En este punto el envío ha sido correcto por lo cual cambiamos el estado 
                SqlDataSourceSeleccionFeco.UpdateCommand = "UPDATE Remitos SET Enviado = 1 WHERE Registro < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL)"
                SqlDataSourceSeleccionFeco.Update()
            Catch ex As Exception
            End Try
        End If

        TransferirVisitas()
        TransferirRecoleccion()

    End Sub

    Private Sub TransferirVisitas()
        'Eliminamos los archivos en la carpeta
        Dim carpeta As String = Server.MapPath("~/Actualizacion/ArchivoVisitas")
        Dim archivos() As String = System.IO.Directory.GetFiles(carpeta)
        For Each archivo In archivos
            System.IO.File.Delete(archivo)
        Next

        'Generar archivo de texto
        Dim contenido As String = ""
        Dim name As String = "FecoGeolocalizacion" + DateTime.Now().AddDays(-1).ToString("ddMMyyyy") & ".txt"
        Dim rutaArchivo As String = Server.MapPath("~/Actualizacion/ArchivoVisitas/" + name)

        'Recorremos los datos para generar el archivo
        SqlDataSourceSeleccionFeco.SelectCommand = "SELECT CodUNegocio, Fecha, Hora, Solicitante, AN8Gerente, AN8Vendedor, CodCte, Motivo, FechaConclusion, HoraConclusion, Conclusiones, Detalle, Direccion, Ciudad, Provincia, Pais, Distancia, UltimaVisita FROM Ven_Vista_AgendaConclusiones WHERE FechaConclusion < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL) ORDER BY Fecha, Hora"
        Dim dv As DataView = CType(SqlDataSourceSeleccionFeco.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                contenido = contenido + dr("CodUNegocio").ToString + ";"
                'Fecha en formato DDMMAAAA, viene 21/05/2023 12:25:36
                contenido = contenido + Left(dr("Fecha").ToString, 2) + "/"
                contenido = contenido + Mid(dr("Fecha").ToString, 4, 2) + "/"
                contenido = contenido + Mid(dr("Fecha").ToString, 7, 4) + ";"
                contenido = contenido + dr("Hora").ToString + ";"
                contenido = contenido + dr("Solicitante").ToString + ";"
                contenido = contenido + dr("AN8Gerente").ToString + ";"
                contenido = contenido + dr("AN8Vendedor").ToString + ";"
                contenido = contenido + dr("CodCte").ToString + ";"
                contenido = contenido + dr("Motivo").ToString + ";"
                contenido = contenido + Left(dr("FechaConclusion").ToString, 2) + "/"
                contenido = contenido + Mid(dr("FechaConclusion").ToString, 4, 2) + "/"
                contenido = contenido + Mid(dr("FechaConclusion").ToString, 7, 4) + ";"
                contenido = contenido + dr("HoraConclusion").ToString + ";"
                contenido = contenido + dr("Conclusiones").ToString + ";"
                contenido = contenido + dr("Detalle").ToString + ";"
                contenido = contenido + dr("Direccion").ToString + ";"
                contenido = contenido + dr("Ciudad").ToString + ";"
                contenido = contenido + dr("Provincia").ToString + ";"
                contenido = contenido + dr("Pais").ToString + ";"
                contenido = contenido + dr("Distancia").ToString + ";"
                contenido = contenido + dr("UltimaVisita").ToString
                'agregamos un salto de línea
                contenido = contenido & vbCrLf
            Next

            'Guardamos el archivo con el contenido correspondiente
            System.IO.File.WriteAllText(rutaArchivo, contenido)

            'Enviar archivo de texto por FTP
            'Prueba
            'Dim uri As String = "ftp://dallas167.arvixeshared.com/" + name
            'Dim usuario As String = "acalcagnoar@arturocalcagno.com.ar"
            'Dim password As String = "Adi%2023Bcar"
            'Fecovita
            Dim uri As String = "ftp://190.220.150.162/" + name
            Dim usuario As String = "fecoapp"
            Dim password As String = "F3c0.$4pp"

            Try
                Dim ftpRequest As System.Net.FtpWebRequest = DirectCast(System.Net.WebRequest.Create(uri), System.Net.FtpWebRequest)
                ftpRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile
                ftpRequest.Credentials = New System.Net.NetworkCredential(usuario, password)

                Dim fileContents() As Byte = System.IO.File.ReadAllBytes(rutaArchivo)
                ftpRequest.ContentLength = fileContents.Length

                Dim ftpStream As System.IO.Stream = ftpRequest.GetRequestStream()
                ftpStream.Write(fileContents, 0, fileContents.Length)
                ftpStream.Close()

                ''En este punto el envío ha sido correcto por lo cual cambiamos el estado 
                ''SqlDataSourceSeleccion.UpdateCommand = "UPDATE Remitos SET Enviado = 1 WHERE Registro < '2022-08-23'"
                SqlDataSourceSeleccionFeco.UpdateCommand = "UPDATE Ven_AgendaConclusiones SET Enviado = 1 WHERE FechaConclusion < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL)"
                SqlDataSourceSeleccionFeco.Update()
                lblResultado.Text = "Archivo enviado exitosamente"
            Catch ex As Exception
                lblResultado.Text = "Error al enviar el archivo: " & ex.Message
            End Try

        End If

    End Sub

    Private Sub TransferirRecoleccion()
        'Eliminamos los archivos en la carpeta
        Dim carpeta As String = Server.MapPath("~/Actualizacion/ArchivoRecoleccion")
        Dim archivos() As String = System.IO.Directory.GetFiles(carpeta)
        For Each archivo In archivos
            System.IO.File.Delete(archivo)
        Next

        'Generar archivo de texto
        Dim contenido As String = ""
        Dim name As String = "FecoPrecios" + DateTime.Now().AddDays(-1).ToString("ddMMyyyy") & ".txt"
        Dim rutaArchivo As String = Server.MapPath("~/Actualizacion/ArchivoRecoleccion/" + name)

        'Recorremos los datos para generar el archivo
        SqlDataSourceSeleccionFeco.SelectCommand = "SELECT * FROM Ven_Vista_RecoleccionesExportar WHERE Fecha < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL) ORDER BY Fecha, idRecoleccionArticulo"
        Dim dv As DataView = CType(SqlDataSourceSeleccionFeco.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                contenido = contenido + Left(dr("Fecha").ToString, 2) + "/"
                contenido = contenido + Mid(dr("Fecha").ToString, 4, 2) + "/"
                contenido = contenido + Mid(dr("Fecha").ToString, 7, 4) + ";"
                contenido = contenido + dr("TipoPtoVenta").ToString + ";"
                contenido = contenido + dr("Nombre").ToString + ";"
                contenido = contenido + dr("Direccion").ToString + ";"
                contenido = contenido + dr("Ciudad").ToString + ";"
                contenido = contenido + dr("Provincia").ToString + ";"
                contenido = contenido + dr("Pais").ToString + ";"
                contenido = contenido + Replace(dr("Observaciones").ToString, ";", "") + ";"
                contenido = contenido + dr("Rol").ToString + ";"
                contenido = contenido + dr("Apellido").ToString + ";"
                contenido = contenido + dr("Legajo").ToString + ";"
                contenido = contenido + dr("UNegocio").ToString + ";"
                contenido = contenido + dr("Gerente").ToString + ";"
                contenido = contenido + dr("Segmento").ToString + ";"
                contenido = contenido + dr("Codigo").ToString + ";"
                contenido = contenido + dr("Articulo").ToString + ";"
                contenido = contenido + dr("Propio").ToString + ";"
                contenido = contenido + dr("Habilitado").ToString + ";"
                contenido = contenido + dr("Disponible").ToString + ";"
                contenido = contenido + dr("Precio").ToString
                'agregamos un salto de línea
                contenido = contenido & vbCrLf
            Next

            'Guardamos el archivo con el contenido correspondiente
            System.IO.File.WriteAllText(rutaArchivo, contenido)

            'Enviar archivo de texto por FTP
            'Prueba
            'Dim uri As String = "ftp://dallas167.arvixeshared.com/" + name
            'Dim usuario As String = "acalcagnoar@arturocalcagno.com.ar"
            'Dim password As String = "Adi%2023Bcar"
            'Fecovita
            Dim uri As String = "ftp://190.220.150.162/" + name
            Dim usuario As String = "fecoapp"
            Dim password As String = "F3c0.$4pp"

            Try
                Dim ftpRequest As System.Net.FtpWebRequest = DirectCast(System.Net.WebRequest.Create(uri), System.Net.FtpWebRequest)
                ftpRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile
                ftpRequest.Credentials = New System.Net.NetworkCredential(usuario, password)

                Dim fileContents() As Byte = System.IO.File.ReadAllBytes(rutaArchivo)
                ftpRequest.ContentLength = fileContents.Length

                Dim ftpStream As System.IO.Stream = ftpRequest.GetRequestStream()
                ftpStream.Write(fileContents, 0, fileContents.Length)
                ftpStream.Close()

                ''En este punto el envío ha sido correcto por lo cual cambiamos el estado 
                ''SqlDataSourceSeleccion.UpdateCommand = "UPDATE Remitos SET Enviado = 1 WHERE Registro < '2022-08-23'"
                SqlDataSourceSeleccionFeco.UpdateCommand = "UPDATE Ven_RecoleccionesArticulos SET Enviado = 1 WHERE idRecoleccionArticulo IN (SELECT idRecoleccionArticulo FROM Ven_Vista_RecoleccionesExportar WHERE Fecha < CONVERT(date, GETDATE(), 102) AND (Enviado = 0 OR Enviado IS NULL))"
                SqlDataSourceSeleccionFeco.Update()
                lblResultado.Text = "Archivo enviado exitosamente"
            Catch ex As Exception
                lblResultado.Text = "Error al enviar el archivo: " & ex.Message
            End Try

        End If

    End Sub

    Private Sub CerrarHojasRutaAbiertas()
            'Verificamos las hojas de ruta abierta con otras abiertas anteriormente para el mismo caminante
            SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, COUNT(*) AS Total FROM Vista_HojasdeRutaResumen WHERE Estado = 'Abierta' GROUP BY idCaminante HAVING count(*) > 1"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            Dim idCaminante As String = ""
            Dim total As Integer = 0
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    idCaminante = dr("idCaminante").ToString
                    total = CInt(dr("Total").ToString) - 1
                    'Para este índice tengo que cambiar el estado a Cerrada para las anteriores a la última fecha
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE Hrutas SET Estado = 'Cerrada' WHERE idHruta IN (SELECT TOP " + CStr(total) + " idHruta FROM Vista_HojasdeRutaResumen WHERE idCaminante = '" + idCaminante + "' AND Estado = 'Abierta' ORDER BY Fecha)"
                    SqlDataSourceSeleccion1.Update()
                Next
            End If
        End Sub

        Private Sub ActualizarNSE14Dias()
            'Tenemos que ver las NSE con fin comercial menor a 14 días y agruparlas para el mismo PSR
            Dim idPSR As String = ""
            Dim nse As String = ""
            'Los PSR que no están asociados a NSE Disponibles coloco DiasFin sin datos
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET NSEFin = '' WHERE idPSR NOT IN (SELECT idPSR FROM Vista_NSEDisponibles)"
            SqlDataSourceSeleccion.Update()
            'Ahora hago lo mismo para los que tienen el campo DiasFin = 'NO'
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET NSEFin = '' WHERE idPSR IN (SELECT idPSR FROM Vista_NSEDisponibles WHERE DiasFin = 'NO')"
            SqlDataSourceSeleccion.Update()
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE Activo = '1' AND idPSR IN (SELECT idPSR FROM Vista_NSEDisponibles WHERE DiasFin = 'SI') ORDER BY idCaminante, idPSR"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                idPSR = dr("idPSR").ToString
                nse = ""
                SqlDataSourceSeleccion1.SelectCommand = "SELECT NSE FROM Vista_NSEDisponibles14dias WHERE idPSR = '" + idPSR + "' ORDER BY FechaFinComercial DESC"
                Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                If dv1.Table.Rows.Count > 0 Then
                    For Each dr1 As DataRow In dv1.Table.Rows
                        If nse = "" Then
                            nse = dr1("NSE").ToString
                        Else
                            nse = nse + " - " + dr1("NSE").ToString
                        End If
                    Next
                    'Finalmente guardamos el texto en el PSR
                    SqlDataSourceSeleccion2.UpdateCommand = "UPDATE PSR SET NSEFin = '" + nse + "' WHERE idPSR = '" + idPSR + "'"
                    SqlDataSourceSeleccion2.Update()
                End If
            Next
        End Sub

        Private Sub ActualizarProyecciones()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarProyecciones', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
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
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarProyecciones', 'Fin')"
            SqlDataSourceSeleccion.Insert()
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
    Private Sub EliminarDuplicadosSellout()
        'Busco los registros de venta (concepto 4) duplicados
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'EliminarDuplicadosSellout', 'Inicio')"
        SqlDataSourceSeleccion.Insert()
        SqlDataSourceSeleccion.SelectCommand = "SELECT Indice, count(*) AS Total FROM SelloutMovimientos WHERE Indice IS NOT NULL AND Concepto = '4' AND Fecha > '2017-11-01' GROUP BY Indice HAVING count(*) > 1"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim indice As String = ""
        Dim total As Integer = 0
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                indice = dr("Indice").ToString
                total = CInt(dr("Total").ToString) - 1
                'Para este índice tengo que eliminar del segundo registro en adelante
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento IN (SELECT TOP " + CStr(total) + " idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + indice + "' ORDER BY idSelloutMovimiento DESC)"
                SqlDataSourceSeleccion1.Delete()
            Next
            'Hacemos lo mismo con los DepositosTickets
            SqlDataSourceSeleccion2.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento IS NOT NULL AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutMovimientos)"
            SqlDataSourceSeleccion2.Delete()
        End If
        'Busco los registros de venta (concepto 9) duplicados
        SqlDataSourceSeleccion.SelectCommand = "SELECT Indice, count(*) AS Total FROM SelloutMovimientos WHERE Indice IS NOT NULL AND Concepto = '9' AND Fecha > '2017-11-01' GROUP BY Indice HAVING count(*) > 1"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        indice = ""
        total = 0
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                indice = dr("Indice").ToString
                total = CInt(dr("Total").ToString) - 1
                'Para este índice tengo que eliminar del segundo registro en adelante
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento IN (SELECT TOP " + CStr(total) + " idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + indice + "' ORDER BY idSelloutMovimiento DESC)"
                SqlDataSourceSeleccion1.Delete()
            Next
        End If
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'EliminarDuplicadosSellout', 'Fin')"
        SqlDataSourceSeleccion.Insert()
    End Sub

    Private Sub GenerarHojasdeRuta()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'GenerarHojasdeRuta', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            'Generamos para el día actual las hojas de ruta de los caminantes activos siempre que no sea domingo
            'Tenemos que tomar de aca el día de la semana actual
            Dim diasemana As Integer = Weekday(CDate(Today).ToShortDateString, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
            If diasemana < 7 Then
                'El código de la hoja de ruta está conformado por año+mes(2 dígitos)+día(2 dígitos)+4 últimos celular
                Dim hruta As String
                hruta = Today.Year.ToString
                If Today.Month.ToString.Length = 1 Then
                    hruta = hruta + "0" + Today.Month.ToString
                Else
                    hruta = hruta + Today.Month.ToString
                End If
                If Today.Day.ToString.Length = 1 Then
                    hruta = hruta + "0" + Today.Day.ToString
                Else
                    hruta = hruta + Today.Day.ToString
                End If
                Dim hrutapersonal As String
                Dim idpersonal As String
                Dim idhruta As String = ""
                Dim dv As DataView
                Dim dv1 As DataView
                Dim dv2 As DataView
                Dim consulta As String = ""
                Dim porvisitar As String = ""
                Dim porcobrar As String = ""
                If diasemana = 1 Then
                    consulta = "P.Lunes = '1'"
                Else
                    If diasemana = 2 Then
                        consulta = "P.Martes = '1'"
                    Else
                        If diasemana = 3 Then
                            consulta = "P.Miercoles = '1'"
                        Else
                            If diasemana = 4 Then
                                consulta = "P.Jueves = '1'"
                            Else
                                If diasemana = 5 Then
                                    consulta = "P.Viernes = '1'"
                                Else
                                    If diasemana = 6 Then
                                        consulta = "P.Sabado = '1'"
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
                'Recorremos los caminantes activos
                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal AS idCaminante, Celular FROM Vista_Caminantes WHERE idCaminante IN (SELECT idCaminante FROM Vista_PSRActivos) ORDER BY idCaminante"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr As DataRow In dv.Table.Rows
                    hrutapersonal = hruta + Right(dr("Celular").ToString, 4)
                    idpersonal = dr("idCaminante").ToString
                    'Si la Hoja de ruta no existe la generamos
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv1.Table.Rows.Count = 0 Then
                    SqlDataSourceSeleccion2.InsertCommand = "INSERT INTO Hrutas (Hruta, Estado, Fecha, idCaminante) VALUES ('" + hrutapersonal + "', 'Abierta', GETDATE(), '" + idpersonal + "')"
                    SqlDataSourceSeleccion2.Insert()
                        'Buscamos el idHruta
                        SqlDataSourceSeleccion2.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                        dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr2 As DataRow In dv2.Table.Rows
                            idhruta = dr2("idHruta").ToString
                        Next
                        'Calculamos el resumen para insertar (TotalPSR a visitar hoy, PorCobrar)
                        SqlDataSourceSeleccion2.SelectCommand = "SELECT COUNT(P.idPSR) AS PorVisitar, SUM(S.DeudaTotal) AS PorCobrar FROM PSR AS P JOIN Vista_SelloutPSRDeudaTotalNew AS S ON S.idPSR = P.idPSR WHERE P.Activo = '1' AND P.idCaminante = '" + idpersonal + "' AND " + consulta + ""
                        dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr2 As DataRow In dv2.Table.Rows
                            porvisitar = dr2("PorVisitar").ToString
                            porcobrar = Replace(dr2("PorCobrar").ToString, ",", ".")
                        Next
                        'Actualizamos los datos en la tabla Hrutas
                        SqlDataSourceSeleccion2.UpdateCommand = "UPDATE Hrutas SET TotalPSR = '" + porvisitar + "', PorCobrar = '" + porcobrar + "' WHERE idHruta = '" + idhruta + "'"
                        SqlDataSourceSeleccion2.Update()
                    Else
                        'Buscamos el idHruta
                        SqlDataSourceSeleccion2.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                        dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr2 As DataRow In dv2.Table.Rows
                            idhruta = dr2("idHruta").ToString
                        Next
                        'Calculamos el resumen para insertar (TotalPSR a visitar hoy, PorCobrar)
                        SqlDataSourceSeleccion2.SelectCommand = "SELECT COUNT(P.idPSR) AS PorVisitar, SUM(S.DeudaTotal) AS PorCobrar FROM PSR AS P JOIN Vista_SelloutPSRDeudaTotalNew AS S ON S.idPSR = P.idPSR WHERE P.Activo = '1' AND P.idCaminante = '" + idpersonal + "' AND " + consulta + ""
                        dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr2 As DataRow In dv2.Table.Rows
                            porvisitar = dr2("PorVisitar").ToString
                            porcobrar = Replace(dr2("PorCobrar").ToString, ",", ".")
                        Next
                        If porcobrar = "" Then
                            porcobrar = "0"
                        End If
                        'Actualizamos los datos en la tabla Hrutas
                        SqlDataSourceSeleccion2.UpdateCommand = "UPDATE Hrutas SET TotalPSR = '" + porvisitar + "', PorCobrar = '" + porcobrar + "' WHERE idHruta = '" + idhruta + "'"
                        SqlDataSourceSeleccion2.Update()
                    End If
                Next
            End If
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'GenerarHojasdeRuta', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

        Private Sub EliminarDuplicadosDepositos()
            'Busco los depósitos con índice duplicado
            Dim dv1 As DataView
            SqlDataSourceSeleccion.SelectCommand = "SELECT IndiceDeposito, count(*) AS Total, idDeposito FROM DepositosTickets GROUP BY IndiceDeposito, idDeposito HAVING count(*) > 1"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            Dim indicedeposito As String = ""
            Dim idDeposito As String = ""
            Dim observaciones As String = ""
            Dim total As Integer = 0
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    observaciones = ""
                    indicedeposito = dr("IndiceDeposito").ToString
                    idDeposito = dr("idDeposito").ToString
                    total = CInt(dr("Total").ToString) - 1
                    'Para este índice tengo que eliminar del segundo registro en adelante
                    SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM DepositosTickets WHERE idDepositoTicket IN (SELECT TOP " + CStr(total) + " idDepositoTicket FROM DepositosTickets WHERE IndiceDeposito = '" + indicedeposito + "' ORDER BY idDepositoTicket DESC)"
                    SqlDataSourceSeleccion1.Delete()
                    'Finalmente actualizamos el campo Observaciones de Depositos para poder hacer comparaciones con SelloutMovimientos
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT Observaciones FROM Vista_DepositosTickets WHERE idDeposito = '" + idDeposito + "'"
                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr1 As DataRow In dv1.Table.Rows
                        If observaciones <> "" Then
                            observaciones = observaciones + ", "
                        End If
                        observaciones = observaciones + dr1("Observaciones").ToString
                    Next
                    'Finalmente actualizamos
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE Depositos SET Observaciones = '" + observaciones + "' WHERE idDeposito = '" + idDeposito + "'"
                    SqlDataSourceSeleccion1.Update()
                Next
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

    Private Sub ActualizarProximaVisita()
        Dim idPSR As String = ""
        Dim proximodia As Integer
        Dim proximavisita As String = ""
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarProximaVisita', 'Inicio')"
        SqlDataSourceSeleccion.Insert()
        'Tenemos que tomar de aca el día de la semana actual
        Dim diasemana As Integer = Weekday(CDate(Today).ToShortDateString, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, Lunes, Martes, Miercoles, Jueves, Viernes, Sabado FROM PSR WHERE Activo = '1' ORDER BY UltimaVisita"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idPSR = dr("idPSR").ToString
            'Primer bucle del día de la última visita hasta el sábado si es menor
            If diasemana = 1 Then
                If dr("Martes").ToString = True Then
                    proximodia = 1
                Else
                    If dr("Miercoles").ToString = True Then
                        proximodia = 2
                    Else
                        If dr("Jueves").ToString = True Then
                            proximodia = 3
                        Else
                            If dr("Viernes").ToString = True Then
                                proximodia = 4
                            Else
                                If dr("Sabado").ToString = True Then
                                    proximodia = 5
                                Else
                                    proximodia = 7
                                End If
                            End If
                        End If
                    End If
                End If
            Else
                If diasemana = 2 Then
                    If dr("Miercoles").ToString = True Then
                        proximodia = 1
                    Else
                        If dr("Jueves").ToString = True Then
                            proximodia = 2
                        Else
                            If dr("Viernes").ToString = True Then
                                proximodia = 3
                            Else
                                If dr("Sabado").ToString = True Then
                                    proximodia = 4
                                Else
                                    If dr("Lunes").ToString = True Then
                                        proximodia = 6
                                    Else
                                        proximodia = 7
                                    End If
                                End If
                            End If
                        End If
                    End If
                Else
                    If diasemana = 3 Then
                        If dr("Jueves").ToString = True Then
                            proximodia = 1
                        Else
                            If dr("Viernes").ToString = True Then
                                proximodia = 2
                            Else
                                If dr("Sabado").ToString = True Then
                                    proximodia = 3
                                Else
                                    If dr("Lunes").ToString = True Then
                                        proximodia = 5
                                    Else
                                        If dr("Martes").ToString = True Then
                                            proximodia = 6
                                        Else
                                            proximodia = 7
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    Else
                        If diasemana = 4 Then
                            If dr("Viernes").ToString = True Then
                                proximodia = 1
                            Else
                                If dr("Sabado").ToString = True Then
                                    proximodia = 2
                                Else
                                    If dr("Lunes").ToString = True Then
                                        proximodia = 4
                                    Else
                                        If dr("Martes").ToString = True Then
                                            proximodia = 5
                                        Else
                                            If dr("Miercoles").ToString = True Then
                                                proximodia = 6
                                            Else
                                                proximodia = 7
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        Else
                            If diasemana = 5 Then
                                If dr("Sabado").ToString = True Then
                                    proximodia = 1
                                Else
                                    If dr("Lunes").ToString = True Then
                                        proximodia = 3
                                    Else
                                        If dr("Martes").ToString = True Then
                                            proximodia = 4
                                        Else
                                            If dr("Miercoles").ToString = True Then
                                                proximodia = 5
                                            Else
                                                If dr("Jueves").ToString = True Then
                                                    proximodia = 6
                                                Else
                                                    proximodia = 7
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            Else
                                If diasemana = 6 Then
                                    If dr("Lunes").ToString = True Then
                                        proximodia = 2
                                    Else
                                        If dr("Martes").ToString = True Then
                                            proximodia = 3
                                        Else
                                            If dr("Miercoles").ToString = True Then
                                                proximodia = 4
                                            Else
                                                If dr("Jueves").ToString = True Then
                                                    proximodia = 5
                                                Else
                                                    If dr("Viernes").ToString = True Then
                                                        proximodia = 6
                                                    Else
                                                        proximodia = 7
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            'Ultimavisita + proximodia nos va a dar la próxima visita
            proximavisita = DateAdd(DateInterval.Day, proximodia, Today.Date).ToString
            'Actualizamos la base de datos
            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE PSR SET ProximaVisita = '" + proximavisita + "' WHERE idPSR = '" + idPSR + "'"
            SqlDataSourceSeleccion1.Update()
        Next
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarProximaVisita', 'Fin')"
        SqlDataSourceSeleccion.Insert()
    End Sub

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
            Dim celpos() As String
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
        Dim operadores() As String = Nothing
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

    Private Sub ActualizarITECPSRAgencia()
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRAgencia', 'Incio')"
        SqlDataSourceSeleccion.Insert()
        'Procesamos la selección realizada
        ObtenerUsuario()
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

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los PSR
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=True&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=True&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrAgency&FilenamePrefix=PsrAgencia&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&ShouldFilterByCreationDate=false&CreationDateFrom=31%2F10%2F2016&CreationDateTo=30%2F11%2F2016&PsrAddress=&PsrCode=&POPMaterial=todos&PointOfSaleStateEnumId=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/PsrAgency"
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
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRAGencia', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        Catch ex As Exception
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRAGencia', 'Error " + ex.ToString + "')"
            SqlDataSourceSeleccion.Insert()
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Agencia', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
    End Sub

        Private Sub ActualizarITECPrimeraRecarga()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPrimeraRecarga', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            'Procesamos la selección realizada
            ObtenerUsuario()
        Dim ayer As Date = DateAdd(DateInterval.Day, -3, Today.Date)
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
                'postReq.Referer = "https://itec.claro.com.ar/Reports/FirstLoad"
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
                'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar las primeras recargas
                Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=False&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=False&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=True&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=FirstLoad&FilenamePrefix=PrimeraRecarga&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=True&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&TerritoryId=&PsrCode=&SerialNumber=&FirstLoadDateFrom="
                'Formato de fecha de búsqueda = FirstLoadDateFrom=08%2F12%2F2016&FirstLoadDateTo=09%2F12%2F2016
                data = data + ayer.Day.ToString + "%2F" + ayer.Month.ToString + "%2F" + ayer.Year.ToString + "&FirstLoadDateTo="
                data = data + Today.Day.ToString + "%2F" + Today.Month.ToString + "%2F" + Today.Year.ToString
                Dim bdata As Byte() = encoding.GetBytes(data)
                Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
                request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
                request.Method = "POST"
                request.KeepAlive = True
                request.CookieContainer = container
                request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
                request.Referer = "https://itec.claro.com.ar/Reports/FirstLoad"
                request.ContentLength = bdata.Length
                request.Timeout() = 3600000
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
                    Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                    Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                    'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                    Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                    ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                    'Finalmente registramos en la tabla Importaciones la actualización realizada
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                    SqlDataSourceSeleccion.Insert()
                End If
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPrimeraRecarga', 'Fin')"
                SqlDataSourceSeleccion.Insert()
            Catch ex As Exception
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPrimeraRecarga', 'Error " + ex.ToString + "')"
                SqlDataSourceSeleccion.Insert()
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '0', '0', '" + desde + "', '" + hasta + "', 'Error Acceso ITEC')"
                SqlDataSourceSeleccion.Insert()
            End Try
        End Sub

        Private Sub ActualizarITECPSRNoVisitados()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRNoVisitados', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            'Procesamos la selección realizada  
            ObtenerUsuario()
            Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
        Dim proximasemana As Date = DateAdd(DateInterval.Day, 6, Today.Date)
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
                'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar los productos vendidos
                Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=True&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=True&ShouldFilterByFrecuency=True&ShouldFilterByPointOfSaleType=True&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=True&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=False&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=True&ShouldFilterByProduct=False&ShouldFilterByProductType=False&ShouldFilterByWarehouse=False&ShouldFilterByZone=True&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=PsrNotVisited&FilenamePrefix=PsrNoVisitado&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=True&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&RegionId=&RouteDateFrom="
                'Formato de fecha de búsqueda = 09%2F11%2F2016&RouteDateTo=09%2F12%2F2016&PsrAddress=&PsrCode=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false
                data = data + ayer.Day.ToString + "%2F" + ayer.Month.ToString + "%2F" + ayer.Year.ToString + "&RouteDateTo="
                data = data + proximasemana.Day.ToString + "%2F" + proximasemana.Month.ToString + "%2F" + proximasemana.Year.ToString + "&PsrAddress=&PsrCode=&PsrTypeEnumId=&FrecuencyToVisitEnumId=&PointOfSaleTypeId=&ZoneId=&IsPsrActive=true&IsPsrActive=false"
                Dim bdata As Byte() = encoding.GetBytes(data)
                Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
                request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
                request.Method = "POST"
                request.KeepAlive = True
                request.CookieContainer = container
                request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
                request.Referer = "https://itec.claro.com.ar/Reports/PsrNotVisited"
                request.ContentLength = bdata.Length
                request.Timeout() = 3600000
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
                Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/PsrNotVisited", "PSRNoVisitados")
                If Left(resultado, 5) = "Error" Then
                    Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                    Dim hasta As String = proximasemana.Year.ToString + "-" + proximasemana.Month.ToString + "-" + proximasemana.Day.ToString
                    'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                    Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                    ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                    'Finalmente registramos en la tabla Importaciones la actualización realizada
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR No Visitados', '0', '0', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                    SqlDataSourceSeleccion.Insert()
                End If
            Catch ex As Exception
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = proximasemana.Year.ToString + "-" + proximasemana.Month.ToString + "-" + proximasemana.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR No Visitados', '0', '0', '" + desde + "', '" + hasta + "', 'Error Acceso ITEC')"
                SqlDataSourceSeleccion.Insert()
            End Try
        End Sub

    Private Sub ActualizarITECPSRFrecuencia()
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRFrecuencia', 'Inicio')"
        SqlDataSourceSeleccion.Insert()
        'Procesamos la selección realizada  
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
            request.Timeout() = 3600000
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
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRFrecuencia', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        Catch ex As Exception
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRFrecuencia', 'Error " + ex.ToString + "')"
            SqlDataSourceSeleccion.Insert()
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Frecuencia', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
    End Sub

    Private Sub ActualizarITECProductosVendidos()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECProductosVendidos', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            'Procesamos la selección realizada
            Dim ayer As Date = DateAdd(DateInterval.Day, -30, Today.Date)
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
                data = data + ayer.Day.ToString + "%2F" + ayer.Month.ToString + "%2F" + ayer.Year.ToString + "&SaleDateTo="
                data = data + Today.Day.ToString + "%2F" + Today.Month.ToString + "%2F" + Today.Year.ToString + "&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=&ProductId="
                Dim bdata As Byte() = encoding.GetBytes(data)
                Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
                request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
                request.Method = "POST"
                request.KeepAlive = True
                request.CookieContainer = container
                request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
                request.Referer = "https://itec.claro.com.ar/Reports/ProductSold"
                request.ContentLength = bdata.Length
                request.Timeout() = 3600000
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
                    'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                    Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                    ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                    'Finalmente registramos en la tabla Importaciones la actualización realizada
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Productos Vendidos', '0', '0', '" + resultado + "')"
                    SqlDataSourceSeleccion.Insert()
                End If
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECProductosVendidos', 'Fin')"
                SqlDataSourceSeleccion.Insert()
            Catch ex As Exception
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECProductosVendidos', 'Error " + ex.ToString + "')"
                SqlDataSourceSeleccion.Insert()
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR Productos Vendidos', '0', '0', 'Error Acceso ITEC')"
                SqlDataSourceSeleccion1.Insert()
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
            Else
                If Importacion = "PrimeraRecarga" Then
                        resultado = ImportarPrimeraRecarga(results)
                    Return resultado
                Else
                        If Importacion = "ProductosVendidos" Then
                            resultado = ImportarProductosVendidos(results)
                            'Verificamos si no ingresaron duplicados
                            VerificarDuplicadosProductosVendidos()
                        Return resultado
                    Else
                        If Importacion = "ItecProductosVendidos" Then
                            resultado = ImportarItecProductosVendidos(results)
                            Return resultado
                        Else
                            If Importacion = "PSRFrecuencia" Then
                                    resultado = ImportarPSRFrecuencia(results)
                                    Return resultado
                                End If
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
            'Repetimos actualizamos los campos Actividad30d8as a partir de la Vista_PSRActividad30dias
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE PS SET Actividad30dias = AM.Actividad FROM PSR PS JOIN Vista_PSRActividad30dias AM ON PS.idPSR = AM.idPSR"
            SqlDataSourceSeleccion.Update()
        Catch ex As Exception
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRAGencia', 'Error ImportarPSR " + ex.ToString + "')"
            SqlDataSourceSeleccion.Insert()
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

    Private Function ImportarPrimeraRecarga(ByVal results As String) As String
            Dim resultado As String = ""
            Dim lineas() As String = Nothing
            Dim datoslinea() As String = Nothing
            Dim actualizados As Integer = 0
            Dim agregados As Integer = 0
            'Dim campos As String = "idRecarga, NIM, NSE, Promo, "
            'campos = campos + "NombreEntidad, FechaAcreditacion, Monto, PrimerCarga, CodigoPSR, idNSE, idPSR"
            Dim campos As String = "idRecarga, NIM, NSE, FechaAcreditacion, Monto, PrimerCarga, CodigoPSR, idNSE, idPSR"
            Dim linea As String = ""
            Dim datos As String = ""
            Dim actual As String = ""
            Dim dv As DataView
            Dim idRecarga As String = ""
            Dim CodigoPSR As String = ""
            Dim NIM As String = ""
            Dim NSE As String = ""
            Dim idNSE As String = ""
            Dim idPSR As String = ""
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
                                'campos = campos + "FechaAcreditacion, Monto, PrimerCarga, CodigoPSR, idNSE, idPSR"
                                'datos = "'" + idRecarga + "', '" + NIM + "', '" + NSE + "', '" + "', '"
                                'datos = datos + acreditacion + "', '" + Monto + "', '" + PrimerCarga + "', '" + CodigoPSR + "', '" + idNSE + "', '" + idPSR + "'"
                                datos = "'" + idRecarga + "', '" + NIM + "', '" + NSE + "', '" + acreditacion + "', '" + Monto + "', '" + PrimerCarga + "', '" + CodigoPSR + "', '" + idNSE + "', '" + idPSR + "'"
                                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Recargas (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion.Insert()
                                agregados = agregados + 1
                            Else
                                'Actualizamos el CodigoPSR
                                SqlDataSourceSeleccion.UpdateCommand = "UPDATE Recargas SET CodigoPSR = '" + CodigoPSR + "', idPSR = '" + idPSR + "' WHERE idNSE = '" + idNSE + "' AND NIM = '" + NIM + "' AND PrimerCarga = '1' AND FechaAcreditacion = '" + acreditacion + "'"
                                SqlDataSourceSeleccion.Update()
                            End If
                        End If
                    End If
                Next
            resultado = lineas.Count.ToString + " registros procesados"
            Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                'ActualizarICBTotalNew()
                'ActualizarICBCaminantesNew()
                Return "Importación Primera Recarga - Correcta"
            Catch ex As Exception
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPrimeraRecarga', 'Error ImportarPrimeraRecarga " + ex.ToString + "')"
                SqlDataSourceSeleccion.Insert()
                resultado = "Error datos: " + ex.ToString
                Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Primera Recarga', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Error datos"
            End Try
        End Function

        Private Function ImportarProductosVendidos(ByVal results As String) As String
            Dim resultado As String = ""
            Dim datos As String = ""
            Dim lineas() As String = Nothing
            Dim datoslinea() As String = Nothing
            Dim actualizados As Integer = 0
            Dim agregados As Integer = 0
            Dim actual As String = ""
            Dim dv As DataView
            Dim NSE As String = ""
            Dim PSR As String = ""
            Dim idPSR As String = ""
            Dim pospsr As String = ""
            Dim Caminante As String = ""
            Dim idCaminante As String = ""
            Dim fechaEntrega As String = ""
            Dim entrega As String = ""
            Dim RemitoCaminante As String = ""
            Dim fechaRtoCaminante As String = ""
            Dim fechaCaminante As String = ""
            Dim celcaminante As String = ""
            Dim hora As String = ""
            Dim Agrupamiento As String = "4"
            Dim idRemitoCaminante As String = ""
            Dim importe As String = ""
            Dim indice As String = ""
            Dim dv1 As DataView
            Try
                'Recorro el String
                Dim y As Integer = 0
                lineas = results.Split(Chr(13) + Chr(10))
                For i = 1 To lineas.Count - 1
                    datoslinea = lineas(i).Split(";")
                    If datoslinea.Count > 1 Then
                        'Tomamos los datos del PSR
                        NSE = HttpUtility.HtmlDecode(datoslinea(11)).ToString
                        Caminante = Replace(HttpUtility.HtmlDecode(datoslinea(8)).ToString, "'", " ")
                        fechaEntrega = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        entrega = Mid(fechaEntrega, 8, 4) + "-" + Mid(fechaEntrega, 5, 2) + "-" + Mid(fechaEntrega, 2, 2)
                        fechaRtoCaminante = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        fechaCaminante = Mid(fechaRtoCaminante, 8, 4) + "-" + Mid(fechaRtoCaminante, 5, 2) + "-" + Mid(fechaRtoCaminante, 2, 2)
                        hora = CDate(fechaRtoCaminante).Hour.ToString + ":" + CDate(fechaRtoCaminante).Minute.ToString + ":" + CDate(fechaRtoCaminante).Second.ToString
                        RemitoCaminante = HttpUtility.HtmlDecode(datoslinea(16)).ToString
                        importe = HttpUtility.HtmlDecode(datoslinea(13)).ToString
                        PSR = Left(HttpUtility.HtmlDecode(datoslinea(1)).ToString, 15)
                        If Len(PSR) < 15 Then
                            For j = 1 To (15 - Len(PSR))
                                PSR = "0" + PSR
                            Next
                        End If
                        'Buscamos el caminante
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idCaminante = dr("idPersonal").ToString
                                celcaminante = dr("Celular").ToString
                            Next
                        End If
                        'Buscamos el PSR
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, NroPOS FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                                pospsr = dr("NroPOS").ToString
                            Next
                        End If
                        If NSE <> "" Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM NSE WHERE NSE = '" + NSE + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            idRemitoCaminante = ""
                            For Each dr As DataRow In dv.Table.Rows
                                If dr("idRemitoCaminante").ToString = "" Then
                                    'Ingresamos el Remito
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO RemitosCaminantes (RemitoCaminante, idPersonal, FechaRtoCaminante, Agrupamiento) VALUES ('" + RemitoCaminante + "', '" + idCaminante + "', '" + fechaCaminante + "', '" + Agrupamiento + "')"
                                    SqlDataSourceSeleccion1.Insert()
                                    'Buscamos el idRemitoCaminante
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT idRemitoCaminante FROM RemitosCaminantes WHERE RemitoCaminante = '" + RemitoCaminante + "' AND idPersonal = '" + idCaminante + "'"
                                    dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    For Each dr1 As DataRow In dv1.Table.Rows
                                        idRemitoCaminante = dr1("idRemitoCaminante").ToString
                                    Next
                                End If
                            Next
                            'Actualizamos datos
                            actual = "FechaEntrega='" + entrega + "', idPersonal='" + idCaminante + "', idPSR = '" + idPSR + "'"
                            If idRemitoCaminante <> "" Then
                                actual = actual + ", idRemitoCaminante = '" + idRemitoCaminante + "'"
                            End If
                            'Actualizamos el NSE
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET " + CStr(actual) + " WHERE NSE = '" + NSE + "'"
                            SqlDataSourceSeleccion.Update()
                            agregados = agregados + 1
                        Else
                            'Guardo los NSE que no están ingresados
                            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO NSE_Faltantes (NSE, Caminante, FechaEntrega, CodigoPSR) VALUES ('" + NSE + "', '" + Caminante + "', '" + entrega + "', '" + PSR + "')"
                            SqlDataSourceSeleccion.Insert()
                        End If
                    End If
                    End If
                Next
                resultado = lineas.Count.ToString + " registros procesados"
                Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Importación Productos Vendidos - Correcta"
            Catch ex As Exception
                resultado = "Error datos: " + ex.ToString
                Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Error datos"
            End Try
        End Function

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
                resultado = lineas.Count.ToString + " registros procesados"
                Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Importación ITEC Productos Vendidos - Correcta"
            Catch ex As Exception
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECProductosVendidos', 'Error ImportarItecProductosVendidos " + ex.ToString + "')"
                SqlDataSourceSeleccion.Insert()
                resultado = "Error datos: " + ex.ToString
                Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Productos Vendidos', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Error datos"
            End Try
        End Function

        Private Function ImportarPSRNoVisitados(ByVal results As String) As String
            Dim resultado As String = ""
            Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
            Dim proximasemana As Date = DateAdd(DateInterval.Day, 6, Today.Date)
            Dim datos As String = ""
            Dim lineas() As String = Nothing
            Dim datoslinea() As String = Nothing
            Dim actualizados As Integer = 0
            Dim agregados As Integer = 0
            Dim actual As String = ""
            Dim dv As DataView
            Dim PSR As String = ""
            Dim idPSR As String = ""
            Dim fechaProximaVisita As String = ""
            Dim proximavisita As String = ""
            Dim diasemana As Integer
            Dim visita As String = ""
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
                        fechaProximaVisita = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        proximavisita = Mid(fechaProximaVisita, 8, 4) + "-" + Mid(fechaProximaVisita, 5, 2) + "-" + Mid(fechaProximaVisita, 2, 2)
                        'Tenemos que tomar de aca el día de la semana al que corresponde
                        diasemana = Weekday(CDate(proximavisita).ToShortDateString, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
                        If diasemana = 1 Then
                            visita = "LUN"
                        Else
                            If diasemana = 2 Then
                                visita = "MAR"
                            Else
                                If diasemana = 3 Then
                                    visita = "MIE"
                                Else
                                    If diasemana = 4 Then
                                        visita = "JUE"
                                    Else
                                        If diasemana = 5 Then
                                            visita = "VIE"
                                        Else
                                            If diasemana = 6 Then
                                                visita = "SAB"
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            'Actualizamos datos
                            actual = "ProximaVisita='" + proximavisita + "',Visita='" + visita + "' "
                            'Actualizamos el PSR
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                            SqlDataSourceSeleccion.Update()
                            actualizados = actualizados + 1
                        End If
                    End If
                Next
                resultado = lineas.Count.ToString + " registros procesados"
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = proximasemana.Year.ToString + "-" + proximasemana.Month.ToString + "-" + proximasemana.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR No Visitados', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Importación PSR No Visitados - Correcta"
            Catch ex As Exception
                resultado = "Error datos: " + ex.ToString
                Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
                Dim hasta As String = proximasemana.Year.ToString + "-" + proximasemana.Month.ToString + "-" + proximasemana.Day.ToString
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Desde, Hasta, Resultado) VALUES ('" + ahora + "', 'ITEC', 'PSR No Visitados', '" + actualizados.ToString + "', '" + agregados.ToString + "', '" + desde + "', '" + hasta + "', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
                Return "Error datos"
            End Try
        End Function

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
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarITECPSRFrecuencia', 'Error ImportarPSRFrecuencia " + ex.ToString + "')"
                SqlDataSourceSeleccion.Insert()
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

        Private Sub ActualizarBajasNSE()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarBajasNSE', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
        'Colocamos en estado de baja todas las NSE cuya fecha de fin comercial ya pasó y están activas
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET Baja = 'True' WHERE idNSE IN (SELECT idNSE FROM NSE WHERE Baja = 'False' AND FechaFinComercial < '" + Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString + "')"
            SqlDataSourceSeleccion.Update()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarBajasNSE', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

        Private Sub ActualizarICBTotalNew()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBTotalNew', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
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
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBTotalNew', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

        Private Sub ActualizarICBCaminantesNew()
            Dim dv As DataView
            Dim dv1 As DataView
            Dim dv2 As DataView
            'Dim dv2 As DataView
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
                                    datos = "'" + idCaminante + "', '" + Caminante + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "', '" + dr1("Supervisor").ToString + "', '" + dr1("Apellido").ToString + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                Next
                                j = j - 1
                                i = i - 1
                            End If
                            datos = "'" + idCaminante + "', '" + Caminante + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "', '" + dr1("Supervisor").ToString + "', '" + dr1("Apellido").ToString + "'"
                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                            SqlDataSourceSeleccion1.Insert()
                            j = j - 1
                        Next
                    End If
                Next
            End If
        End Sub

        Private Sub ActualizarICBCaminantesNew2()
            Dim dv As DataView
            Dim dv1 As DataView
            Dim dv2 As DataView
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBCaminantesNew2', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            'Primero eliminamos los datos de la tabla
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ICBCaminantes"
            SqlDataSourceSeleccion.Delete()
            'Dim campos As String = "idCaminante, Caminante, AÑO, MES, ICB, Orden, Supervisor, Apellido"
            Dim campos As String = "idCaminante, Caminante, AÑO, MES, ICB, Orden"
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
            'SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, Caminante, Supervisor, Apellido FROM Vista_SupervisoresCaminantes WHERE Situacion = 'Activo' ORDER BY Caminante"
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Caminante FROM Vista_Caminantes WHERE Situacion = 'Activo' ORDER BY Caminante"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    Caminante = dr("Caminante").ToString
                    idCaminante = dr("idPersonal").ToString
                    'Supervisor = dr("Supervisor").ToString
                    'Apellido = dr("Apellido").ToString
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
                                    'datos = "'" + idCaminante + "', '" + Caminante + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "', '" + dr1("Supervisor").ToString + "', '" + dr1("Apellido").ToString + "'"
                                    datos = "'" + idCaminante + "', '" + Caminante + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                Next
                                j = j - 1
                                i = i - 1
                            End If
                            'datos = "'" + idCaminante + "', '" + Caminante + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "', '" + dr1("Supervisor").ToString + "', '" + dr1("Apellido").ToString + "'"
                            datos = "'" + idCaminante + "', '" + Caminante + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "'"
                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                            SqlDataSourceSeleccion1.Insert()
                            j = j - 1
                        Next
                    End If
                Next
            End If
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBCaminantesNew2', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

    Private Sub ActualizarICBTotal()
        Dim dv As DataView
        'Primero eliminamos los datos de la tabla 
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ICBTotal"
        SqlDataSourceSeleccion.Delete()
        Dim datos As String = ""
        Dim campos As String = "AÑO, MES, ICB, Orden"
        Dim A As String = ""
        Dim B As String = ""
        Dim X As String = ""
        'Dim Y As String = ""
        Dim Dias As String = ""
        Dim ICBActual As String = ""
        Dim ICBProyectado As String = "0"
        'Introducimos los datos de los últimos 4 meses provenientes de la Vista_ICBTotal
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ICBTotal WHERE AÑO = YEAR(GETDATE()) AND (MES = MONTH(GETDATE()) OR MES = MONTH(DATEADD(MONTH, -1, GETDATE())) OR MES = MONTH(DATEADD(MONTH, -2, GETDATE())) OR MES = MONTH(DATEADD(MONTH, -3, GETDATE()))) ORDER BY AÑO, MES"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 1
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                datos = "'" + dr("AÑO").ToString + "', '" + dr("MES").ToString + "', '" + dr("ICB").ToString + "', '" + i.ToString + "'"
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTotal (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                SqlDataSourceSeleccion1.Insert()
                i = i + 1
            Next
        End If
        ''A continuación calculamos la proyección de ICB del mes actual
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ICBProyectado2"
        'dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        'If dv.Table.Rows.Count > 0 Then
        '    For Each dr As DataRow In dv.Table.Rows
        '        B = dr("PENDIENTE").ToString
        '        A = dr("A").ToString
        '        X = dr("PRIMERDIA").ToString
        '        Dias = dr("DIAS").ToString
        '    Next
        '    'Obtenemos el ICB estimado para el primer día del mes y sumamos para el total de días del mismo
        '    For i = 0 To Dias - 1
        '        Y = CDbl(A + (B * (X + i)))
        '        ICBProyectado = CDbl(ICBProyectado) + CDbl(Y)
        '    Next
        '    'Finalmente agregamos los datos a la tabla
        '    datos = "'" + Today.Year.ToString + "', 'Proyectado', '" + CInt(Math.Truncate(CDbl(ICBProyectado))).ToString + "', '" + i.ToString + "'"
        '    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTotal (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        '    SqlDataSourceSeleccion1.Insert()
        'End If

        'A continuación calculamos la proyección de ICB del mes actual
        Dim j As Integer = 0
        Dim CountX As Integer = 0
        Dim SumXY As Integer = 0
        Dim SumX As Integer = 0
        Dim SumY As Integer = 0
        Dim SumX2 As Integer = 0
        Dim FechaInicial As Date
        Dim FechaFinal As Date
        Dim PrimerDia As Integer = 0
        Dim Pendiente As Double = 0
        SqlDataSourceSeleccion1.SelectCommand = "SELECT DISTINCT FechaAcreditacion, COUNT(PrimerCarga) AS Y, Rank() OVER (ORDER BY FechaAcreditacion) AS X, POWER(Rank() OVER (ORDER BY FechaAcreditacion), 2) AS X2, (Rank() OVER (ORDER BY FechaAcreditacion) " _
        & " * COUNT(PrimerCarga)) AS XY FROM Vista_Recargas WHERE PrimerCarga = 'True' AND FechaAcreditacion >= (GETDATE() - 30) GROUP BY FechaAcreditacion "
        dv = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            Dim filas As Integer = 0
            filas = CInt(dv.Table.Rows.Count)
            Dim Matriz(filas, 5) As String
            j = 1
            ICBActual = 0
            For Each dr As DataRow In dv.Table.Rows
                If j = 1 Then
                    'Obtenemos de la Fecha el primer día
                    FechaInicial = CDate(dr("FechaAcreditacion").ToString).ToShortDateString
                    PrimerDia = CInt(CDate(dr("FechaAcreditacion").ToString).Day.ToString)
                End If
                SumX = SumX + CInt(dr("X").ToString)
                SumY = SumY + CInt(dr("Y").ToString)
                SumXY = SumXY + CInt(dr("XY").ToString)
                SumX2 = SumX2 + CInt(dr("X2").ToString)
                If CDate(dr("FechaAcreditacion").ToString).Month = Today.Month Then
                    ICBActual = CDbl(ICBActual) + CDbl(dr("Y").ToString)
                End If
                j = j + 1
                If j = dv.Table.Rows.Count + 1 Then
                    'Obtenemos la última Fecha
                    FechaFinal = CDate(dr("FechaAcreditacion").ToString).ToShortDateString
                End If
            Next
            'Ahora tenemos que calular: Pendiente, A, PrimerDia y Dias
            Pendiente = ((filas * SumXY) - (SumX * SumY)) / ((filas * SumX2) - (SumX * SumX2))
            'A = (SumY - (filas * SumXY - SumX * SumY) / (filas * SumX2 - SumX * SumX) * SumX) / (filas)                    
            A = ((SumY * SumX2) - (SumX * SumXY)) / ((filas * SumX2) - (SumX * SumX))
            'Dias = CInt(DateDiff(DateInterval.Day, DateAdd(DateInterval.Day, -30, Today.Date), Today.Date))
            'A los días a partir de los que se calculó la pendiente hay que sumarles los que restan para terminar el mes
            'Dias = Dias + CInt(DateSerial(Year(Today), Month(Today) + 1, 0).Day) - CInt(FechaFinal.Day)
            'El ICB Estimado va a ser la suma de los ICB desde principio de mes + lo que resta del mes
            Dias = CInt(DateSerial(Year(Today), Month(Today) + 1, 0).Day) - CInt(FechaFinal.Day)
            'Obtenemos el ICB estimado para el primer día del mes y sumamos para el total de días del mismo
            ICBProyectado = "0"
            Dim PromedioActual As Integer = CInt(Math.Truncate(ICBActual / CInt(Today.Day)))
            For j = 1 To Dias
                'Dim Y As Double = CDbl(A + (Pendiente * (PrimerDia + j)))
                'Revisar si no hay que tomar el valor absoluto si es negativo, a ver qué resultados obtengo
                Dim Y As Double = CDbl(A + (Pendiente * j))
                If Y > 0 Then
                    ICBProyectado = CDbl(ICBProyectado) + CDbl(Y)
                Else
                    ICBProyectado = CDbl(ICBProyectado) + CDbl(PromedioActual)
                End If
            Next
            ICBProyectado = CDbl(ICBProyectado) + CDbl(ICBActual)
            'Finalmente agregamos los datos a la tabla
            datos = "'" + Today.Year.ToString + "', 'Proyectado', '" + CInt(Math.Truncate(CDbl(ICBProyectado))).ToString + "', '" + i.ToString + "'"
            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTotal (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
            SqlDataSourceSeleccion1.Insert()
        End If
    End Sub

    'Private Sub ActualizarWara()
    '    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarWara', 'Incio')"
    '    SqlDataSourceSeleccion.Insert()
    '    'Primero tenemos que ver si existe un archivo en la carpeta
    '    Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/WARA/")
    '    For Each archivo As String In Directory.GetFiles(myFilePath)
    '        Dim reader As IExcelDataReader
    '        Dim stream = File.Open(archivo, FileMode.Open, FileAccess.Read)
    '        reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream)
    '        Dim conf = New ExcelDataSetConfiguration With {
    '                        .ConfigureDataTable = Function(__) New ExcelDataTableConfiguration With {
    '                        .UseHeaderRow = True
    '                        }
    '    }
    '        Dim dataSet = reader.AsDataSet(conf)
    '        Dim dataTable = dataSet.Tables(0)
    '        Dim psr As String
    '        Dim latitud As String
    '        Dim longitud As String
    '        For Each row As DataRow In dataTable.Rows
    '            psr = row(2).ToString
    '            If psr <> "" And psr <> "Abreviatura" Then
    '                latitud = row(3).ToString
    '                longitud = row(4).ToString
    '                'Actualizamos para el PSR la latitud y longitud actuales
    '                SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET Latitud = '" + latitud + "', Longitud = '" + longitud + "' WHERE CodigoPSR = '0" + psr + "'"
    '                SqlDataSourceSeleccion.Update()
    '            End If
    '        Next
    '        'Al final eliminamos el archivo
    '        File.Delete(archivo)
    '    Next
    '    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarWara', 'Fin')"
    '    SqlDataSourceSeleccion.Insert()
    'End Sub

    Private Sub VerificarDuplicadosProductosVendidos()
            Dim ayer As Date = DateAdd(DateInterval.Day, -1, Today.Date)
            Dim desde As String = ayer.Year.ToString + "-" + ayer.Month.ToString + "-" + ayer.Day.ToString
            Dim indice As String = ""
            Dim pospsr As String = ""
            Dim importe As String = ""
            Dim total As Integer = 0
            Dim dv As DataView
            Dim dv1 As DataView
            SqlDataSourceSeleccion.SelectCommand = "SELECT Indice, count(*) AS Total FROM SelloutMovimientos WHERE Concepto = '1' AND Observaciones IS NULL AND Fecha >= '" + desde + "' GROUP BY Indice HAVING count(*) > 1 ORDER BY Total"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                indice = dr("Indice").ToString
                SqlDataSourceSeleccion1.SelectCommand = "SELECT NroPosPSR, Importe, count(*) AS Total FROM SelloutMovimientos WHERE Indice = '" + indice + "' GROUP BY NroPosPSR, Importe HAVING count(*) > 1 ORDER BY Total"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr1 As DataRow In dv1.Table.Rows
                    pospsr = dr1("NroPosPSR").ToString
                    importe = dr1("Importe").ToString
                    total = CInt(dr1("Total").ToString)
                    'Eliminamos entonces lo movimientos de Sellout con el índice, pospsr e importe por el total - 1
                    SqlDataSourceSeleccion2.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE iSelloutMovimiento IN (SELECT TOP " + total - 1 + " FROM SelloutMovimientos WHERE Indice = '" + indice + "' AND NroPosPSR = '" + pospsr + "' AND Importe = '" + importe + "' ORDER BY idSelloutMovimiento DESC)"
                    SqlDataSourceSeleccion2.Delete()
                Next
            Next
            'Hacemos lo mismo con los DepositosTickets
            SqlDataSourceSeleccion2.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento IS NOT NULL AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutMovimientos)"
            SqlDataSourceSeleccion2.Delete()
        End If
    End Sub

        Private Sub ActualizarICBTerritorios()
            Dim dv As DataView
            Dim dv1 As DataView
            Dim dv2 As DataView
            'Dim dv2 As DataView
            'Primero eliminamos los datos de la tabla
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ICBTerritorios"
            SqlDataSourceSeleccion.Delete()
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
            Dim A As Double = 0
            Dim ICBActual As Integer = 0
            Dim ICBProyectado As String = "0"
            Dim datos As String = ""
            Dim idTerritorio As String = ""
            'Dim Territorio As String = ""
            Dim ANIO As String = ""
            Dim MES As String = ""
            'Hacemos un bucle para generar la matriz para cada Territorio
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT idTerritorio, Territorio FROM Vista_ICBTerritorios GROUP BY idTerritorio, Territorio ORDER BY Territorio"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    idTerritorio = dr("idTerritorio").ToString
                    'Introducimos los datos de los últimos 4 meses provenientes de la Vista_ICBCaminantes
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
                                    datos = "'" + idTerritorio + "', '" + dr1("Territorio").ToString + "', '" + ANIO + "', '" + dr1("MES").ToString + "', '" + dr2("ICB").ToString + "', '" + j.ToString + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTerritorios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                Next
                                j = j - 1
                                i = i - 1
                            End If
                            datos = "'" + idTerritorio + "', '" + dr1("Territorio").ToString + "', '" + dr1("AÑO").ToString + "', '" + dr1("MES").ToString + "', '" + dr1("ICB").ToString + "', '" + j.ToString + "'"
                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO ICBTerritorios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                            SqlDataSourceSeleccion1.Insert()
                            j = j - 1
                        Next
                    End If
                Next
            End If
        End Sub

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

            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBTerritoriosNew', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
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
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarICBTerritoriosNew', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

        Private Sub ActualizarVentasMensualesCaminantesPSR()
            'Si no está el mes actual en la tabla SelloutVentasCaminantes lo agrego, sino actualizo
            Dim existe As Boolean = False
            Dim idPersonal As String = ""
            Dim idPSR As String = ""
            Dim ANO As String = ""
            Dim MES As String = ""
            Dim DIA As String = ""
            Dim VentaPSR As String = ""
            Dim idSelloutVentaCaminante As String = ""
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarVentasMensualesCaminantesPSR', 'Inicio')"
            SqlDataSourceSeleccion.Insert()
            Dim hoy As Integer = CInt(Today.Day.ToString)
            For j = (hoy - 15) To hoy
                SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 idSelloutVentaCaminantePSR FROM SelloutVentasCaminantesPSR WHERE AÑO = YEAR(GETDATE()) AND MES = MONTH(GETDATE()) AND DIA = '" + j.ToString + "'"
                Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    existe = True
                Else
                    existe = False
                End If
                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, idPSR, YEAR(Fecha) AS AÑO, MONTH(Fecha) AS MES, DAY(Fecha) AS DIA, CAST(SUM(Importe) / 1.04 AS numeric(18, 0)) AS VentaPSR " _
                                    & "FROM dbo.SelloutMovimientos WHERE Concepto = '1' AND YEAR(Fecha) = YEAR(GETDATE()) AND MONTH(Fecha) = MONTH(GETDATE()) AND DAY(Fecha) = '" + j.ToString + "' GROUP BY idPersonal, idPSR, YEAR(Fecha), MONTH(Fecha), DAY(Fecha)"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    For Each dr As DataRow In dv.Table.Rows
                        idPersonal = dr("idPersonal").ToString
                        idPSR = dr("idPSR").ToString
                        ANO = dr("AÑO").ToString
                        MES = dr("MES").ToString
                        DIA = dr("DIA").ToString
                        VentaPSR = dr("VentaPSR").ToString
                        If existe = True Then
                            'Actualizo los valores
                            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasCaminantesPSR SET VentaPSR = '" + VentaPSR + "' WHERE idPersonal='" + idPersonal + "' AND AÑO='" + ANO + "' AND MES='" + MES + "' AND DIA='" + DIA + "' AND idPSR = '" + idPSR + "'"
                            SqlDataSourceSeleccion1.Update()
                        Else
                            'Agrego
                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasCaminantesPSR (idPersonal, idPSR, AÑO, MES, DIA, VentaPSR) VALUES ('" + idPersonal + "', '" + idPSR + "', '" + ANO + "', '" + MES + "', '" + DIA + "', '" + VentaPSR + "')"
                            SqlDataSourceSeleccion1.Insert()
                        End If
                    Next
                End If
            Next
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'ActualizarVentasMensualesCaminantesPSR', 'Fin')"
            SqlDataSourceSeleccion.Insert()
        End Sub

        Private Sub ActualizarVentasMensualesCaminantesPSR31122019()
            'Si no está el mes actual en la tabla SelloutVentasCaminantes lo agrego, sino actualizo
            Dim existe As Boolean = False
            Dim idPersonal As String = ""
            Dim idPSR As String = ""
            Dim ANO As String = ""
            Dim MES As String = ""
            Dim DIA As String = ""
            Dim VentaPSR As String = ""
            Dim idSelloutVentaCaminante As String = ""
            SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 idSelloutVentaCaminantePSR FROM SelloutVentasCaminantesPSR WHERE AÑO = '2019' AND MES = '12' AND DIA = '31'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                existe = True
            Else
                existe = False
            End If
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, idPSR, YEAR(Fecha) AS AÑO, MONTH(Fecha) AS MES, DAY(Fecha) AS DIA, CAST(SUM(Importe) / 1.04 AS numeric(18, 0)) AS VentaPSR " _
                                    & "FROM dbo.SelloutMovimientosOld WHERE Concepto = '1' AND YEAR(Fecha) = '2019' AND MONTH(Fecha) = '12' AND DAY(Fecha) = '31' GROUP BY idPersonal, idPSR, YEAR(Fecha), MONTH(Fecha), DAY(Fecha)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    idPersonal = dr("idPersonal").ToString
                    idPSR = dr("idPSR").ToString
                    ANO = dr("AÑO").ToString
                    MES = dr("MES").ToString
                    DIA = dr("DIA").ToString
                    VentaPSR = dr("VentaPSR").ToString
                    If existe = True Then
                        'Actualizo los valores
                        SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasCaminantesPSR SET VentaPSR = '" + VentaPSR + "' WHERE idPersonal='" + idPersonal + "' AND AÑO='" + ANO + "' AND MES='" + MES + "' AND DIA='" + DIA + "' AND idPSR = '" + idPSR + "'"
                        SqlDataSourceSeleccion1.Update()
                    Else
                        'Agrego
                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasCaminantesPSR (idPersonal, idPSR, AÑO, MES, DIA, VentaPSR) VALUES ('" + idPersonal + "', '" + idPSR + "', '" + ANO + "', '" + MES + "', '" + DIA + "', '" + VentaPSR + "')"
                        SqlDataSourceSeleccion1.Insert()
                    End If
                Next
            End If
        End Sub

    End Class