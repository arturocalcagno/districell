Imports System
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Reflection
Imports System.Net   'HttpWeb functions
Imports System.Web
Imports Org.BouncyCastle.Crypto

Public Class ActualizacionITECSaldosSelloutPSR
    Inherits System.Web.UI.Page
    Public Usuario As String = ""
    Public Password As String = ""
    Public postData As String = ""

    Private Sub ActualizacionORGASaldosSelloutPSR_Init(sender As Object, e As EventArgs) Handles Me.Init
        lblResultado.Text = ""
        ActualizarITECSaldosSelloutCaminantes()
        ActualizarITECSaldosSelloutPSR()
        'A continuacion actualizamos las cuentas corrientes
        ActualizarCtaCteCaminantes()
        'Actualizamos las ventas mensuales de los caminantes
        ActualizarVentasMensualesCaminantesPSR()
        'Actualizamos las ventas mensuales de los PSR
        ActualizarVentasMensualesPSRNew()
        lblResultado.Text = "Fin Actualización"
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub EliminarDuplicadosSellout()
        'Busco los registros de venta (concepto 4) duplicados
        SqlDataSourceSeleccion.SelectCommand = "SELECT Indice, count(*) AS Total FROM SelloutMovimientos WHERE Indice IS NOT NULL AND Concepto = '4' AND Fecha = CAST(GETDATE() AS Date) GROUP BY Indice HAVING count(*) > 1"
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
    End Sub

    Private Sub ActualizarVentasMensualesCaminantes()
        'Si no está el mes actual en la tabla SelloutVentasCaminantes lo agrego, sino actualizo
        Dim existe As Boolean = False
        Dim idPersonal As String = ""
        Dim ANO As String = ""
        Dim MES As String = ""
        Dim DIA As String = ""
        Dim VentaCaminante As String = ""
        Dim idSelloutVentaCaminante As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 idSelloutVentaCaminante FROM SelloutVentasCaminantes WHERE AÑO = YEAR(GETDATE()) AND MES = MONTH(GETDATE()) AND DIA = DAY(GETDATE())"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            existe = True
        End If
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, YEAR(Fecha) AS AÑO, MONTH(Fecha) AS MES, DAY(Fecha) AS DIA, CAST(SUM(Importe) / 1.04 AS numeric(18, 0)) AS VentaCaminante " _
                        & "FROM dbo.SelloutMovimientos WHERE Concepto = '1' AND YEAR(Fecha) = YEAR(GETDATE()) AND MONTH(Fecha) = MONTH(GETDATE()) AND DAY(Fecha) = DAY(GETDATE()) GROUP BY idPersonal, YEAR(Fecha), MONTH(Fecha), DAY(Fecha)"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idPersonal = dr("idPersonal").ToString
                ANO = dr("AÑO").ToString
                MES = dr("MES").ToString
                DIA = dr("DIA").ToString
                VentaCaminante = dr("VentaCaminante").ToString
                If existe = True Then
                    'Actualizo los valores
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasCaminantes SET VentaCaminante = '" + VentaCaminante + "' WHERE idPersonal='" + idPersonal + "' AND AÑO='" + ANO + "' AND MES='" + MES + "' AND DIA='" + DIA + "'"
                    SqlDataSourceSeleccion1.Update()
                Else
                    'Agrego
                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasCaminantes (idPersonal, AÑO, MES, DIA, VentaCaminante) VALUES ('" + idPersonal + "', '" + ANO + "', '" + MES + "', '" + DIA + "', '" + VentaCaminante + "')"
                    SqlDataSourceSeleccion1.Insert()
                End If
            Next
        End If
    End Sub

    Private Sub ActualizarVentasMensualesCaminantesNew()
        'Si no está el mes actual en la tabla SelloutVentasCaminantes lo agrego, sino actualizo
        Dim existe As Boolean = False
        Dim idPersonal As String = ""
        Dim ANO As String = ""
        Dim MES As String = ""
        Dim DIA As String = ""
        Dim VentaCaminante As String = ""
        Dim idSelloutVentaCaminante As String = ""
        Dim i As Integer = CInt(Today.Month.ToString)
        Dim hoy As Integer = CInt(Today.Day.ToString)
        'For i = (mesactual - 1) To mesactual
        For j = 1 To hoy
            SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 idSelloutVentaCaminante FROM SelloutVentasCaminantes WHERE AÑO = YEAR(GETDATE()) AND MES = '" + i.ToString + "' AND DIA = '" + j.ToString + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                existe = True
            Else
                existe = False
            End If
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, YEAR(Fecha) AS AÑO, MONTH(Fecha) AS MES, DAY(Fecha) AS DIA, CAST(SUM(Importe) / 1.04 AS numeric(18, 0)) AS VentaCaminante " _
                                & "FROM dbo.SelloutMovimientos WHERE Concepto = '1' AND YEAR(Fecha) = YEAR(GETDATE()) AND MONTH(Fecha) = '" + i.ToString + "' AND DAY(Fecha) = '" + j.ToString + "' GROUP BY idPersonal, YEAR(Fecha), MONTH(Fecha), DAY(Fecha)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    idPersonal = dr("idPersonal").ToString
                    ANO = dr("AÑO").ToString
                    MES = dr("MES").ToString
                    DIA = dr("DIA").ToString
                    VentaCaminante = dr("VentaCaminante").ToString
                    If existe = True Then
                        'Actualizo los valores
                        SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasCaminantes SET VentaCaminante = '" + VentaCaminante + "' WHERE idPersonal='" + idPersonal + "' AND AÑO='" + ANO + "' AND MES='" + MES + "' AND DIA='" + DIA + "'"
                        SqlDataSourceSeleccion1.Update()
                    Else
                        'Agrego
                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasCaminantes (idPersonal, AÑO, MES, DIA, VentaCaminante) VALUES ('" + idPersonal + "', '" + ANO + "', '" + MES + "', '" + DIA + "', '" + VentaCaminante + "')"
                        SqlDataSourceSeleccion1.Insert()
                    End If
                Next
            End If
        Next
        'Next
    End Sub

    Private Sub ActualizarVentasMensualesPSR()
        'Si no está el mes actual en la tabla SelloutVentasPSR lo agrego, sino actualizo
        Dim existe As Boolean = False
        Dim idPersonal As String = ""
        Dim idPSR As String = ""
        Dim ANO As String = ""
        Dim MES As String = ""
        Dim VentaPSR As String = ""
        Dim idSelloutVentaPSR As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 idSelloutVentaPSR FROM SelloutVentasPSR WHERE AÑO = YEAR(GETDATE()) AND MES = MONTH(GETDATE())"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            existe = True
        End If
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, idPSR, YEAR(Fecha) AS AÑO, MONTH(Fecha) AS MES, CAST(SUM(Importe) AS numeric(18, 0)) AS VentaPSR " _
                        & "FROM dbo.SelloutMovimientos6 WHERE YEAR(Fecha) = YEAR(GETDATE()) AND MONTH(Fecha) = MONTH(GETDATE()) GROUP BY idPersonal, idPSR, YEAR(Fecha), MONTH(Fecha)"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idPersonal = dr("idPersonal").ToString
                idPSR = dr("idPSR").ToString
                ANO = dr("AÑO").ToString
                MES = dr("MES").ToString
                VentaPSR = dr("VentaPSR").ToString
                If existe = True Then
                    'Actualizo los valores
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasPSR SET VentaPSR = '" + VentaPSR + "' WHERE idPersonal='" + idPersonal + "' AND idPSR='" + idPSR + "' AND AÑO='" + ANO + "' AND MES='" + MES + "'"
                    SqlDataSourceSeleccion1.Update()
                Else
                    'Agrego
                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasPSR (idPersonal, idPSR, AÑO, MES, VentaPSR) VALUES ('" + idPersonal + "', '" + idPSR + "', '" + ANO + "', '" + MES + "', '" + VentaPSR + "')"
                    SqlDataSourceSeleccion1.Insert()
                End If
            Next
        End If
    End Sub

    Private Sub ActualizarVentasMensualesPSRNew()
        'Si no está el mes actual en la tabla SelloutVentasPSR lo agrego, sino actualizo
        Dim idPersonal As String = ""
        Dim idPSR As String = ""
        Dim ANO As String = ""
        Dim MES As String = ""
        Dim VentaPSR As String = ""
        Dim idSelloutVentaPSR As String = ""
        'Dim mesactual As Integer = CInt(Today.Month.ToString)
        Dim i As Integer = CInt(Today.Month.ToString)
        'For i = 1 To mesactual
        SqlDataSourceSeleccion.SelectCommand = "SELECT V.idPersonal, V.idPSR, YEAR(V.Fecha) AS AÑO, MONTH(V.Fecha) AS MES, CAST(SUM(V.Importe) AS numeric(18, 0)) AS VentaPSR FROM dbo.SelloutMovimientos6 V INNER JOIN dbo.PSR P ON P.idPSR = V.idPSR WHERE YEAR(V.Fecha) = YEAR(GETDATE()) AND MONTH(V.Fecha) = '" + i.ToString + "' AND (P.Activo = 'True') GROUP BY V.idPersonal, V.idPSR, YEAR(V.Fecha), MONTH(V.Fecha)"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idPersonal = dr("idPersonal").ToString
                idPSR = dr("idPSR").ToString
                ANO = dr("AÑO").ToString
                MES = dr("MES").ToString
                VentaPSR = dr("VentaPSR").ToString
                SqlDataSourceSeleccion1.SelectCommand = "SELECT TOP 1 idSelloutVentaPSR FROM SelloutVentasPSR WHERE AÑO = '" + ANO + "' AND MES = '" + MES + "' AND idPersonal = '" + idPersonal + "' AND idPSR = '" + idPSR + "'"
                Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                If dv1.Table.Rows.Count > 0 Then
                    'Actualizo los valores
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutVentasPSR SET VentaPSR = '" + VentaPSR + "' WHERE idPersonal='" + idPersonal + "' AND idPSR='" + idPSR + "' AND AÑO='" + ANO + "' AND MES='" + MES + "'"
                    SqlDataSourceSeleccion1.Update()
                Else
                    'Agrego
                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutVentasPSR (idPersonal, idPSR, AÑO, MES, VentaPSR) VALUES ('" + idPersonal + "', '" + idPSR + "', '" + ANO + "', '" + MES + "', '" + VentaPSR + "')"
                    SqlDataSourceSeleccion1.Insert()
                End If
            Next
        End If
        'Next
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

    Public Sub ActualizarITECSaldosSelloutCaminantes()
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

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar Reportes>Agentes>Stock Sucursal            
            Dim Data As String = "ShouldFilterByNationalManager=False&ShouldFilterByRegionalManager=False&ShouldFilterBySupervisor=False&ShouldFilterByAgent=True&ShouldFilterByWalker=False&ShouldFilterByRegion=False&ShouldFilterByTerritory=False&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=False&ShouldFilterByPsrCode=False&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=True&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=True&ShouldFilterByProductType=True&ShouldFilterByWarehouse=True&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=False&Type=WarehouseStock&FilenamePrefix=StockSucursal&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WarehouseId=&ProductTypeEnumId=40&ProductId="
            Dim bdata As Byte() = encoding.GetBytes(Data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/WarehouseStock"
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
            'Obteniendo el nombre del archivo a descargar procedemos a realizarlo con un GET
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 34)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/WarehouseStock", "StockSucursal")
            If Left(resultado, 5) = "Error" Then
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Sucursal', '0', '0', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Sucursal', '0', '0', 'Error Acceso ITEC')"
            SqlDataSourceSeleccion.Insert()
        End Try
    End Sub

    Public Sub ActualizarITECSaldosSelloutPSR()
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

            'Hasta acá tenemos el acceso al sitio de ITEC, ahora vamos a exportar Reportes>Puntos sim y recargas>Stock de Productos seleccionando Carga Virtual            
            Dim data As String = "ShouldFilterByNationalManager=True&ShouldFilterByRegionalManager=True&ShouldFilterBySupervisor=True&ShouldFilterByAgent=True&ShouldFilterByWalker=True&ShouldFilterByRegion=False&ShouldFilterByTerritory=True&ShouldFilterByPsrState=False&ShouldFilterByPsrType=False&ShouldFilterByFrecuency=False&ShouldFilterByPointOfSaleType=False&ShouldFilterByPsrAddress=True&ShouldFilterByPsrCode=True&ShouldFilterByIsPsrActive=False&ShouldFilterByIsDeliveryNoteActive=False&ShouldFilterByPOPMaterial=False&ShouldFilterByWarehouse=True&ShouldFilterBySerialNumber=False&ShouldFilterByDeliveryNoteState=False&ShouldFilterByPsrType=False&ShouldFilterByProduct=True&ShouldFilterByProductType=True&ShouldFilterByWarehouse=True&ShouldFilterByZone=False&ShouldFilterByWeekDay=False&ShouldFilterByNim=True&Type=ProductStock&FilenamePrefix=StockProductos&ShouldFilterByBuyDate=False&ShouldFilterBySaleDate=False&ShouldFilterByCreationDate=False&ShouldFilterByRouteDate=False&ShouldFilterByDeliveryDate=False&ShouldFilterByFirstLoadDate=False&ShouldFilterByBatchState=False&ShouldFilterByProductCategory=False&ShouldFilterByPaymentMovement=False&ShouldFilterByCensus=False&ShouldFilterByPsrSaleType=False&NationalManagerId=&RegionalManagerId=&SupervisorId=&AgentId=338&WalkerId=&TerritoryId=&PsrAddress=&PsrCode=&WarehouseId=&ProductTypeEnumId=40&ProductId=&Nim="
            Dim bdata As Byte() = encoding.GetBytes(data)
            Dim request As HttpWebRequest = DirectCast(WebRequest.Create("https://itec.claro.com.ar/Reports/ExportToCsv"), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 6.1; ru; rv:1.9.2.3) Gecko/20100401 Firefox/4.0 (.NET CLR 3.5.30729)"
            request.Method = "POST"
            request.KeepAlive = True
            request.CookieContainer = container
            request.ContentType = "application/x-www-form-urlencoded; charset=UTF-8"
            request.Referer = "https://itec.claro.com.ar/Reports/ProductStock"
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
            Dim datafile As String = "https://itec.claro.com.ar/Reports/Download?filename=" + Mid(page, 14, 35)
            Dim resultado As String = ObtenerArchivo(datafile, container, "https://itec.claro.com.ar/Reports/ProductStock", "StockProductos")
            If Left(resultado, 5) = "Error" Then
                'Dim ahora As String = Now.Year.ToString + "-" + Now.Month.ToString + "-" + Now.Day.ToString + " "
                Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
                ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
                'Finalmente registramos en la tabla Importaciones la actualización realizada
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Productos', '0', '0', '" + resultado + "')"
                SqlDataSourceSeleccion.Insert()
            End If
        Catch ex As Exception
            Dim ahora As String = Now.Day.ToString + "/" + Now.Month.ToString + "/" + Now.Year.ToString + " "
            ahora = ahora + DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Finalmente registramos en la tabla Importaciones la actualización realizada
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Importaciones (Fecha, Origen, Importacion, Actualizados, Agregados, Resultado) VALUES ('" + ahora + "', 'ITEC', 'Stock Productos', '0', '0', 'Error Acceso ITEC')"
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
            If Importacion = "StockSucursal" Then
                resultado = ImportarStockSucursal(results)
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
        Dim FechaHora As String = FechaActualizacion + " " + Now.Hour.ToString + ":" + Now.Minute.ToString + ":" + Now.Second.ToString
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
                                    SqlDataSourceSeleccion2.UpdateCommand = "UPDATE SelloutSaldosPSR SET Saldo = '" + saldo + "', idCaminante = '" + idCaminante + "', Fecha = CAST(GETDATE() AS Date), FechaHora = GETDATE() WHERE idPSR = '" + idPSR + "'"
                                    SqlDataSourceSeleccion2.Update()
                                    actualizados = actualizados + 1
                                Else
                                    'Agregamos
                                    SqlDataSourceSeleccion2.InsertCommand = "INSERT INTO SelloutSaldosPSR (idPSR, Saldo, idCaminante, Fecha, FechaHora) VALUES ('" + idPSR + "', '" + saldo + "', '" + idCaminante + "', CAST(GETDATE() AS Date), GETDATE())"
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

    Private Function ImportarStockSucursal(ByVal results As String) As String
        Dim resultado As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim agregados As Integer = 0
        Dim actualizados As Integer = 0
        Dim dv As DataView
        Dim dv1 As DataView
        Dim Caminante As String = ""
        Dim idCaminante As String = ""
        Dim saldo As String = ""
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim FechaHora As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString + " " + Now.Hour.ToString + ":" + Now.Minute.ToString + ":" + Now.Second.ToString
        'Eliminamos de la tabla SelloutSaldosCaminantes aquellos que no están activos
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutSaldosCaminantes WHERE idPersonal IN (SELECT idPersonal FROM Personal WHERE Egreso <> '')"
        SqlDataSourceSeleccion.Delete()
        Try
            'Recorro el String
            Dim y As Integer = 0
            lineas = results.Split(Chr(13) + Chr(10))
            For i = 1 To lineas.Count - 1
                datoslinea = lineas(i).Split(";")
                If datoslinea.Count > 1 Then
                    'Tomamos los datos del Caminante
                    Caminante = Replace(HttpUtility.HtmlDecode(datoslinea(7)).ToString, "'", " ")
                    saldo = HttpUtility.HtmlDecode(datoslinea(6)).ToString
                    'Verificamos si el Caminante está activo para continuar o no
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "' AND Situacion = 'Activo'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            idCaminante = dr("idPersonal").ToString
                            'Vemos si el idCaminante está en la tabla actualizamos o de lo contrario agregamos
                            SqlDataSourceSeleccion1.SelectCommand = "SELECT idPersonal FROM SelloutSaldosCaminantes WHERE idPersonal = '" + idCaminante + "'"
                            dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv1.Table.Rows.Count > 0 Then
                                'Actualizamos
                                SqlDataSourceSeleccion2.UpdateCommand = "UPDATE SelloutSaldosCaminantes SET Saldo = '" + saldo + "', Fecha =  GETDATE(), Dia = CAST(GETDATE() AS Date) WHERE idPersonal = '" + idCaminante + "'"
                                SqlDataSourceSeleccion2.Update()
                                actualizados = actualizados + 1
                            Else
                                'Agregamos
                                SqlDataSourceSeleccion2.InsertCommand = "INSERT INTO SelloutSaldosCaminantes (idPersonal, Saldo, Fecha, Dia) VALUES ('" + idCaminante + "', '" + saldo + "', GETDATE(), CAST(GETDATE() AS Date))"
                                SqlDataSourceSeleccion2.Insert()
                                agregados = agregados + 1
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
            Return "Importación Saldos Caminantes - Correcta"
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

    Private Sub ActualizarCtaCteCaminantes()
        'Vamos a analizar 1 a 1 los resultados y guardarlos en la tabla CtaCteCaminante
        'Eliminamos los Caminantes que no están activos actualmente
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM CtaCteCaminantes WHERE idPersonal NOT IN (SELECT idPersonal FROM Personal WHERE idPersonalCategoria = '1' AND Egreso = '')"
        SqlDataSourceSeleccion.Delete()
        'Calculamos el total de PSR
        Dim idPersonal As String = ""
        Dim Caminante As String = ""
        Dim TotalPSR As String = ""
        Dim ADepositar As String = ""
        Dim AConfirmar As String = ""
        Dim DeudaTotal As String = ""
        Dim DeudaVencida As String = ""
        Dim DeudaNoVencida As String = ""
        Dim Actualizacion As Date = DateTime.Now
        SqlDataSourceSeleccion.SelectCommand = "SELECT dbo.Personal.idPersonal, dbo.Personal.Apellido + ', ' + dbo.Personal.Nombre AS Caminante, (SELECT COUNT(idPSR) AS Expr1 FROM dbo.PSR WHERE (idCaminante = dbo.Personal.idPersonal) AND (Activo = '1')) AS TotalPSR, " _
                        & "dbo.Vista_SelloutADepositar.ADepositar, CASE WHEN dbo.Vista_SelloutDepositosAConfirmar.Confirmar IS NULL THEN 0 ELSE dbo.Vista_SelloutDepositosAConfirmar.Confirmar END AS AConfirmar, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaTotal Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaTotal END AS DeudaTotal, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaVencida END AS DeudaVencida, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida END AS DeudaNoVencida " _
                        & "FROM dbo.Personal LEFT OUTER JOIN dbo.Vista_SelloutDepositosAConfirmar ON dbo.Vista_SelloutDepositosAConfirmar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN " _
                        & "dbo.Vista_SelloutADepositar ON dbo.Vista_SelloutADepositar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN dbo.Vista_SelloutCaminantesDeudas ON dbo.Vista_SelloutCaminantesDeudas.idCaminante = dbo.Personal.idPersonal WHERE (dbo.Personal.idPersonalCategoria = '1') AND (dbo.Personal.Egreso = '')"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idPersonal = dr("idPersonal").ToString
            Caminante = dr("Caminante").ToString
            TotalPSR = dr("TotalPSR").ToString
            ADepositar = dr("ADepositar").ToString
            AConfirmar = dr("AConfirmar").ToString
            DeudaTotal = dr("DeudaTotal").ToString
            DeudaVencida = dr("DeudaVencida").ToString
            DeudaNoVencida = dr("DeudaNoVencida").ToString
            'Si ya tenemos datos de personal actualizamos de lo contrario agregamos
            SqlDataSourceSeleccion1.SelectCommand = "SELECT idPersonal FROM CtaCteCaminantes WHERE idPersonal = '" + idPersonal + "'"
            Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv1.Table.Rows.Count > 0 Then
                'Actualizamos
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE CtaCteCaminantes SET TotalPSR = '" + TotalPSR + "', ADepositar = '" + CDbl(ADepositar).ToString + "', AConfirmar = '" + CDbl(AConfirmar).ToString + "', DeudaTotal = '" + CDbl(DeudaTotal).ToString + "', DeudaVencida = '" + CDbl(DeudaVencida).ToString + "', DeudaNoVencida = '" + CDbl(DeudaNoVencida).ToString + "', Actualizacion = '" + Actualizacion + "' WHERE idPersonal = '" + idPersonal + "'"
                SqlDataSourceSeleccion1.Update()
            Else
                'Agregamos
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO CtaCteCaminantes (idPersonal, Caminante, TotalPSR, ADepositar, AConfirmar, DeudaTotal, DeudaVencida, DeudaNoVencida, Actualizacion) VALUES ('" + idPersonal + "', '" + Caminante + "', '" + TotalPSR + "', '" + CDbl(ADepositar).ToString + "', '" + CDbl(AConfirmar).ToString + "', '" + CDbl(DeudaTotal).ToString + "', '" + CDbl(DeudaVencida).ToString + "', '" + CDbl(DeudaNoVencida).ToString + "', '" + Actualizacion + "')"
                SqlDataSourceSeleccion1.Insert()
            End If
        Next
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
        Dim hoy As Integer = CInt(Today.Day.ToString)
        For j = (hoy - 1) To hoy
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
    End Sub

End Class
