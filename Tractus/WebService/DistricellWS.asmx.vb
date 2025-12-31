Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Data.SqlClient

' Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente.
' <System.Web.Script.Services.ScriptService()> _
'<System.Web.Services.WebService(Namespace:="http://tempuri.org/")>
'<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
'<ToolboxItem(False)>
'Public Class Authentication
'    Inherits SoapHeader
'    Public User As String
'    Public PassWord As String
'End Class


Public Class DistricellWS
    Inherits System.Web.Services.WebService

    <WebMethod()>
    Public Function ValidarCaminante(celular As String) As Boolean
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        cmdSQL.CommandText = "SELECT idPersonal FROM Vista_Caminantes WHERE Celular = '" + celular + "' AND Situacion = 'Activo'"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Vista_Caminantes")
        'Consulta resultado de dataset
        If (ds.Tables("Vista_Caminantes").Rows.Count > 0) Then
            Return True
        Else
            Return False
        End If
    End Function

    <WebMethod()>
    Public Function ContactoPSR(celular As String, PSR As String, contacto As String, celcontacto As String)
        Dim idPersonal As String = ""
        Dim idPSR As String = ""
        Dim pospsr As String = ""
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim adaSQL1 As New SqlDataAdapter()
        Dim adaSQL2 As New SqlDataAdapter()
        Dim resultado As Boolean = False
        'Conexión
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Vemos si el CodigoPSR coincide con el caminante para actualizar los datos
        cmdSQL.CommandText = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + PSR + "' AND idCaminante IN (SELECT idPersonal FROM Personal WHERE Celular = '" + celular + "')"
        cmdSQL.CommandType = CommandType.Text
        adaSQL1.SelectCommand = cmdSQL
        adaSQL1.Fill(ds1, "idPSR")
        'Si existe lo actualizamos
        If ds1.Tables(0).Rows.Count > 0 Then
            Try
                cmdSQL.CommandText = "UPDATE PSR SET Contacto = '" + contacto + "', CelContacto = '" + celcontacto + "' WHERE CodigoPSR = '" + PSR + "'"
                cmdSQL.CommandType = CommandType.Text
                cmdSQL.ExecuteNonQuery()
                cnnSQL.Close()
                resultado = True
            Catch ex As Exception
                resultado = False
            End Try
        End If
        Return resultado
    End Function

    <WebMethod()>
    Public Function BajaNSE(nse As String)
        Dim fecha As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        'Dim fecha As String = Today.Day.ToString + "/" + Today.Month.ToString + "/" + Today.Year.ToString
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        'Conexión
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        Dim listnse() = Split(nse, ";")
        For i = 0 To listnse.Length - 1
            cmdSQL.CommandText = "UPDATE NSE SET Baja = 'True', FechaBaja = '" + fecha + "' WHERE NSE = '" + listnse(i).ToString + "'"
            cmdSQL.CommandType = CommandType.Text
            cmdSQL.ExecuteNonQuery()
        Next
        cnnSQL.Close()
        Return True
    End Function

    <WebMethod()>
    Public Function MovDepositosNew(deposito As String)
        Dim indice As String = ""
        Dim observaciones As String = ""
        Dim actualizacion As String = ""
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim resultado As Boolean = False
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=181.118.81.208;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        Dim datoslinea() As String = deposito.Split(";")
        Try
            cmdSQL.CommandText = "UPDATE SelloutMovimientos SET Observaciones = '" + datoslinea(1).ToString + "' WHERE Indice = '" + datoslinea(0).ToString + "'"
            cmdSQL.CommandType = CommandType.Text
            cmdSQL.ExecuteNonQuery()
            resultado = True
        Catch ex As Exception
            resultado = False
        End Try
        Return resultado
    End Function

    <WebMethod()>
    Public Function NSE(celular As String) As DataSet
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Vamos a actualizar todos los nse supuestamente activos en los psr
        cmdSQL.CommandText = "SELECT CodigoPSR, NSE " _
            & "FROM Vista_NSEDisponibles " _
            & "WHERE Celular = '" + celular + "' "
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Vista_NSEDisponibles")
        Return ds
    End Function

    <WebMethod()>
    Public Function MovCerrarHruta(hruta As String)
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL1 As New SqlDataAdapter()
        Dim resultado As Boolean = False
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        cmdSQL = cnnSQL.CreateCommand()
        Try
            'Ahora tenemos que verificar si se han transferido depósitos antes de cerrar la hoja de ruta, si no hay devolver false
            cmdSQL.CommandText = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hruta + "' AND idHruta NOT IN (SELECT idHruta FROM Depositos)"
            cmdSQL.CommandType = CommandType.Text
            adaSQL1.SelectCommand = cmdSQL
            adaSQL1.Fill(ds, "Hrutas")
            If ds.Tables(0).Rows.Count > 0 Then
                resultado = False
            Else
                cmdSQL.CommandText = "UPDATE Hrutas SET Estado = 'Cerrada' WHERE Hruta = '" + hruta + "'"
                cmdSQL.CommandType = CommandType.Text
                cmdSQL.ExecuteNonQuery()
                cnnSQL.Close()
                resultado = True
            End If
        Catch ex As Exception
            resultado = False
        End Try
        Return resultado
    End Function

    <WebMethod()>
    Public Function SaldoPSR(codigopsr As String) As String
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim deudatotal As String = "0"
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Vamos a actualizar todos los psr y no solamente los del día
        cmdSQL.CommandText = "SELECT  DeudaTotal FROM Vista_SelloutPSRResumen " _
            & "WHERE CodigoPSR = '" + codigopsr + "' "
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "DeudaTotal")
        'Consulta resultado de dataset
        For Each row As DataRow In ds.Tables(0).Rows
            deudatotal = row("DeudaTotal").ToString
        Next
        Return deudatotal
    End Function

    <WebMethod()>
    Public Function PSRNew(celular As String) As DataSet
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión SERVERDISTRICELL\SQL2017DEV
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95,14567;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Vamos a actualizar todos los psr y no solamente los del día
        cmdSQL.CommandText = "SELECT  CodigoPSR, NombrePSR, Calle, Altura, Localidad, Provincia, Latitud, Longitud, DeudaTotal, Visita, OrdenUltimaVisita, NroPOS, Contacto, CelContacto, Icono, Saldo, DiasStock, DiasProximaVenta, VtaSugerida " _
            & ", Actividad, ICBM3, ICBM2, ICBM1, ICB, Stock, CASE WHEN Reponer IS NULL THEN '0' ELSE Reponer END AS Reponer, Activo, Celular, Itec, DNI " _
            & "FROM Vista_SelloutPSRVentaSugeridaNew WHERE Celular = '" + celular + "' AND Activo = 'SI' AND Visita IS NOT NULL"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Vista_PSRActivos")
        'Consulta resultado de dataset
        'If (ds.Tables("Vista_PSRActivos").Rows.Count > 0) Then
        Return ds
        'End If
    End Function

    <WebMethod()>
    Public Function TipoSolicitud() As DataSet
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        cmdSQL = cnnSQL.CreateCommand()
        cmdSQL.CommandText = "SELECT idTipoSolicitud, TipoSolicitud FROM TipoSolicitud ORDER BY TipoSolicitud"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "TipoSolicitud")
        Return ds
    End Function

    <WebMethod()>
    Public Function RecibirSolicitud(celular As String, nueva As String, estado As String, codigosolicitud As String, idtiposolicitud As String, fechasolicitud As String, cantidadsolicitud As String, detallesolicitud As String, fecharecepcion As String)
        Dim idCaminante As String = ""
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim adaSQL1 As New SqlDataAdapter()
        Dim adaSQL2 As New SqlDataAdapter()
        Dim resultado As Boolean = False
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Vemos si el celular coincide con un caminante activo para insertar los datos
        cmdSQL.CommandText = "SELECT idPersonal FROM Vista_Caminantes WHERE Celular = '" + celular + "' AND Situacion = 'Activo'"
        cmdSQL.CommandType = CommandType.Text
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "idPersonal")
        'Si existe verificamos si la solicitud fue incorporada anteriormente
        If ds.Tables(0).Rows.Count > 0 Then
            For Each row As DataRow In ds.Tables(0).Rows
                idCaminante = row("idPersonal").ToString
            Next
            If nueva = "SI" And estado = "2" Then
                'Estoy ingresando una solicitud nueva, igualmente verifico que no esté duplicada en el sistema
                cmdSQL.CommandText = "SELECT idSolicitud FROM Solicitudes WHERE Solicitud = '" + codigosolicitud + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL1.SelectCommand = cmdSQL
                adaSQL1.Fill(ds1, "idSolicitud")
                If ds1.Tables(0).Rows.Count = 0 Then
                    'Ahora tenemos todos los datos para hacer el INSERT
                    Dim campos = "Solicitud, idTipoSolicitud, FechaSolicitud, Cantidad, Detalle, idCaminante, Estado, Semaforo"
                    Dim datos As String = "'" + codigosolicitud + "', '" + idtiposolicitud + "', '" + fechasolicitud + "', '" + cantidadsolicitud + "', '" + detallesolicitud + "', '" + idCaminante + "', '" + estado + "', '~/Images/Icons/rojo.png'"
                    Try
                        cmdSQL.CommandText = "INSERT INTO Solicitudes  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        cmdSQL.CommandType = CommandType.Text
                        cmdSQL.ExecuteNonQuery()
                        cnnSQL.Close()
                        resultado = True
                    Catch ex As Exception
                        resultado = False
                    End Try
                Else
                    resultado = True
                End If
            Else
                If nueva = "NO" And estado = "4" Then
                    'Estoy confirmando que recibí lo solicitado
                    'Tengo que ver si la Solicitud había sido cancelada, es decir si el estado era 5 generar un nuevo estado 6
                    cmdSQL.CommandText = "SELECT idSolicitud FROM Solicitudes WHERE Solicitud = '" + codigosolicitud + "' AND Estado = '5'"
                    cmdSQL.CommandType = CommandType.Text
                    adaSQL1.SelectCommand = cmdSQL
                    adaSQL1.Fill(ds1, "idSolicitud")
                    If ds1.Tables(0).Rows.Count = 0 Then
                        'Significa que el estado no es 5 así que actualizo
                        Try
                            cmdSQL.CommandText = "UPDATE Solicitudes SET Estado = 4, Semaforo = '~/Images/Icons/verde.png', FechaRecepcion = '" + fecharecepcion + "' WHERE Solicitud = '" + codigosolicitud + "'"
                            cmdSQL.CommandType = CommandType.Text
                            cmdSQL.ExecuteNonQuery()
                            cnnSQL.Close()
                            resultado = True
                        Catch ex As Exception
                            resultado = False
                        End Try
                    Else
                        'Significa que el estado es 5 así que genero un estado 6 = Cerrada con icono reset-all-gray
                        Try
                            cmdSQL.CommandText = "UPDATE Solicitudes SET Estado = 6, Semaforo = '~/Images/Icons/reset-all-gray.png', FechaRecepcion = '" + fecharecepcion + "' WHERE Solicitud = '" + codigosolicitud + "'"
                            cmdSQL.CommandType = CommandType.Text
                            cmdSQL.ExecuteNonQuery()
                            cnnSQL.Close()
                            resultado = True
                        Catch ex As Exception
                            resultado = False
                        End Try
                    End If
                Else
                    resultado = False
                End If
            End If
        End If
        Return resultado
    End Function

    <WebMethod()>
    Public Function SincronizarSolicitudesNew(celular As String) As DataSet
        Dim idCaminante As String = ""
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Verificamos primero que el celular esté habilitado
        cmdSQL = cnnSQL.CreateCommand()
        cmdSQL.CommandText = "SELECT idPersonal FROM Vista_Caminantes WHERE Celular = '" + celular + "' AND Situacion = 'Activo'"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Vista_Caminantes")
        'Consulta resultado de dataset
        If (ds.Tables("Vista_Caminantes").Rows.Count > 0) Then
            'Buscamos los datos
            For Each row As DataRow In ds.Tables(0).Rows
                idCaminante = row("idPersonal").ToString
            Next
            cmdSQL.CommandText = "SELECT * FROM Vista_Solicitudes WHERE (Estado = '2' OR Estado = '3' OR Estado = '5') AND idCaminante = '" + idCaminante + "'"
            cmdSQL.CommandType = CommandType.Text
            'El resultado lo llevamos a un dataset
            'Primero lo vaciamos 
            adaSQL.SelectCommand = cmdSQL
            adaSQL.Fill(ds1, "Solicitud")
            Return ds1
        Else
            Return ds
        End If
    End Function

    <WebMethod()>
    Public Function Bancos() As DataSet
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        cmdSQL = cnnSQL.CreateCommand()
        cmdSQL.CommandText = "SELECT idBanco, Banco, Editable FROM Vista_Bancos ORDER BY Editable, Banco"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Banco")
        Return ds
    End Function

    <WebMethod()>
    Public Function MotivosNoCobranza() As DataSet
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=99999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        cmdSQL = cnnSQL.CreateCommand()
        cmdSQL.CommandText = "SELECT idMotivoSelloutNoCobranza, Motivo FROM MotivosSelloutNoCobranza ORDER BY Motivo"
        cmdSQL.CommandType = CommandType.Text
        'El resultado lo llevamos a un dataset
        'Primero lo vaciamos 
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "MotivoSelloutNoCobranza")
        Return ds
    End Function

    <WebMethod()>
    Public Function Depositos2021Old(celular As String, fechadeposito As String, importe As String, indice As String, foto As String, deposito As String, idbancodeposito As String, operacion As String, hruta As String)
        Dim idPersonal As String = ""
        Dim idPSR As String = ""
        Dim pospsr As String = ""
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet
        Dim ds3 As New DataSet
        Dim ds4 As New DataSet
        Dim ds5 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim adaSQL1 As New SqlDataAdapter()
        Dim adaSQL2 As New SqlDataAdapter()
        Dim adaSQL3 As New SqlDataAdapter()
        Dim adaSQL4 As New SqlDataAdapter()
        Dim adaSQL5 As New SqlDataAdapter()
        Dim resultado As Boolean = False
        Dim campos As String = ""
        Dim datos As String = ""
        Dim fecha As String = ""
        Dim idDeposito As String = ""
        Dim observaciones As String = ""
        Dim idHruta As String = ""
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        Try
            'Verificamos primero si la Operación de depósito existe
            cmdSQL.CommandText = "SELECT idDeposito FROM Depositos WHERE Operacion = '" + operacion + "'"
            cmdSQL.CommandType = CommandType.Text
            adaSQL.SelectCommand = cmdSQL
            adaSQL.Fill(ds, "Depositos")
            If ds.Tables(0).Rows.Count = 0 Then
                'Tenemos que buscar el idPersonal del Caminante
                cmdSQL.CommandText = "SELECT idPersonal FROM Vista_Caminantes WHERE Celular = '" + celular + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL1.SelectCommand = cmdSQL
                adaSQL1.Fill(ds1, "Caminante")
                For Each row As DataRow In ds1.Tables(0).Rows
                    idPersonal = row("idPersonal").ToString
                Next
                'Obtenemos la fecha del campo Operacion
                fecha = operacion.Substring(0, 4) + "-" + operacion.Substring(4, 2) + "-" + operacion.Substring(6, 2)
                'Buscamos la hoja de ruta
                cmdSQL.CommandText = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hruta + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL5.SelectCommand = cmdSQL
                adaSQL5.Fill(ds5, "Hruta")
                For Each row As DataRow In ds5.Tables(0).Rows
                    idHruta = row("idHruta").ToString
                Next
                'Agregamos el Depósito
                campos = "Fecha, idPersonal, Operacion, Confirmado, idHruta"
                datos = "'" + fecha + "', '" + idPersonal + "', '" + operacion + "', '0', '" + idHruta + "'"
                cmdSQL.CommandText = "INSERT INTO Depositos  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                cmdSQL.ExecuteNonQuery()
                'Tenemos que buscar el idDeposito
                cmdSQL.CommandText = "SELECT idDeposito FROM Depositos WHERE Operacion = '" + operacion + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL2.SelectCommand = cmdSQL
                adaSQL2.Fill(ds2, "Depositos")
                For Each row As DataRow In ds2.Tables(0).Rows
                    idDeposito = row("idDeposito").ToString
                Next
            Else
                For Each row As DataRow In ds.Tables(0).Rows
                    idDeposito = row("idDeposito").ToString
                Next
            End If
            'Ahora tenemos que verificar si el índice (ticket) existe en la tabla DepositosTickets
            cmdSQL.CommandText = "SELECT idDepositoTicket FROM DepositosTickets WHERE IndiceDeposito = '" + indice + "' AND idDeposito = '" + idDeposito + "'"
            cmdSQL.CommandType = CommandType.Text
            adaSQL3.SelectCommand = cmdSQL
            adaSQL3.Fill(ds3, "DepositosTickets")
            If ds3.Tables(0).Rows.Count > 0 Then
                resultado = True
            Else
                'Ahora tenemos todos los datos para hacer el INSERT
                campos = "idDeposito, IndiceDeposito, FechaDeposito, Transaccion, idBanco, FotoComprobante, MontoDeposito"
                datos = "'" + idDeposito + "', '" + indice + "', '" + fechadeposito + "', '" + deposito + "', '" + idbancodeposito + "', '" + foto + "', '" + Replace(importe, ",", ".") + "'"
                cmdSQL.CommandText = "INSERT INTO DepositosTickets  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                cmdSQL.ExecuteNonQuery()
                resultado = True
            End If
            If resultado = True Then
                'Finalmente actualizamos el campo Observaciones de Depositos para poder hacer comparaciones con SelloutMovimientos
                cmdSQL.CommandText = "SELECT Observaciones FROM Vista_DepositosTickets WHERE idDeposito = '" + idDeposito + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL4.SelectCommand = cmdSQL
                adaSQL4.Fill(ds4, "VistaDepositosTickets")
                For Each row As DataRow In ds4.Tables(0).Rows
                    If observaciones <> "" Then
                        observaciones = observaciones + ", "
                    End If
                    observaciones = observaciones + row("Observaciones").ToString
                Next
                'Finalmente actualizamos
                cmdSQL.CommandText = "UPDATE Depositos SET Observaciones = '" + observaciones + "' WHERE idDeposito = '" + idDeposito + "'"
                cmdSQL.ExecuteNonQuery()
            End If
        Catch ex As Exception
            resultado = False
        End Try
        cnnSQL.Close()
        Return resultado
    End Function

    <WebMethod()>
    Public Function Depositos2021(celular As String, fechadeposito As String, importe As String, indice As String, foto As String, deposito As String, idbancodeposito As String, operacion As String, hruta As String)
        Dim idPersonal As String = ""
        Dim idPSR As String = ""
        Dim pospsr As String = ""
        Dim ds As New DataSet
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet
        Dim ds3 As New DataSet
        Dim ds4 As New DataSet
        Dim ds5 As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim adaSQL1 As New SqlDataAdapter()
        Dim adaSQL2 As New SqlDataAdapter()
        Dim adaSQL3 As New SqlDataAdapter()
        Dim adaSQL4 As New SqlDataAdapter()
        Dim adaSQL5 As New SqlDataAdapter()
        Dim resultado As Boolean = False
        Dim campos As String = ""
        Dim datos As String = ""
        Dim fecha As String = ""
        Dim idDeposito As String = ""
        Dim observaciones As String = ""
        Dim idHruta As String = ""
        'Conexión
        'cnnSQL.ConnectionString = "database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        'cnnSQL.ConnectionString = "database=Districell;server=190.15.194.95;UID=admin09;PWD=Distri#2017;Connect Timeout=999999" '"database=Districell;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=Districell;server=SERVERDISTRICELL\SQL2017DEV;UID=admin09;PWD=Distri#2017;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        Try
            'Verificamos primero si la Operación de depósito existe
            cmdSQL.CommandText = "SELECT idDeposito FROM Depositos WHERE Operacion = '" + operacion + "'"
            cmdSQL.CommandType = CommandType.Text
            adaSQL.SelectCommand = cmdSQL
            adaSQL.Fill(ds, "Depositos")
            If ds.Tables(0).Rows.Count = 0 Then
                'Obtenemos la fecha del campo Operacion
                fecha = operacion.Substring(0, 4) + "-" + operacion.Substring(4, 2) + "-" + operacion.Substring(6, 2)
                'Agregamos el Depósito
                campos = "Fecha, idPersonal, Operacion, Confirmado, idHruta"
                datos = "'" + fecha + "', (SELECT idPersonal FROM Personal WHERE Celular = '" + celular + "'), '" + operacion + "', '0', (SELECT idHruta FROM Hrutas WHERE Hruta = '" + hruta + "')"
                cmdSQL.CommandText = "INSERT INTO Depositos  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                cmdSQL.ExecuteNonQuery()
                'Tenemos que buscar el idDeposito
                cmdSQL.CommandText = "SELECT idDeposito FROM Depositos WHERE Operacion = '" + operacion + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL2.SelectCommand = cmdSQL
                adaSQL2.Fill(ds2, "Depositos")
                For Each row As DataRow In ds2.Tables(0).Rows
                    idDeposito = row("idDeposito").ToString
                Next
            Else
                For Each row As DataRow In ds.Tables(0).Rows
                    idDeposito = row("idDeposito").ToString
                Next
            End If
            'Ahora tenemos que verificar si el índice (ticket) existe en la tabla DepositosTickets
            cmdSQL.CommandText = "SELECT idDepositoTicket FROM DepositosTickets WHERE IndiceDeposito = '" + indice + "' AND idDeposito = '" + idDeposito + "'"
            cmdSQL.CommandType = CommandType.Text
            adaSQL3.SelectCommand = cmdSQL
            adaSQL3.Fill(ds3, "DepositosTickets")
            If ds3.Tables(0).Rows.Count > 0 Then
                resultado = True
            Else
                'Ahora tenemos todos los datos para hacer el INSERT
                campos = "idDeposito, IndiceDeposito, FechaDeposito, Transaccion, idBanco, FotoComprobante, MontoDeposito"
                datos = "'" + idDeposito + "', '" + indice + "', '" + fechadeposito + "', '" + deposito + "', '" + idbancodeposito + "', '" + foto + "', '" + Replace(importe, ",", ".") + "'"
                cmdSQL.CommandText = "INSERT INTO DepositosTickets  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                cmdSQL.ExecuteNonQuery()
                resultado = True
            End If
            If resultado = True Then
                'Finalmente actualizamos el campo Observaciones de Depositos para poder hacer comparaciones con SelloutMovimientos
                cmdSQL.CommandText = "SELECT Observaciones FROM Vista_DepositosTickets WHERE idDeposito = '" + idDeposito + "'"
                cmdSQL.CommandType = CommandType.Text
                adaSQL4.SelectCommand = cmdSQL
                adaSQL4.Fill(ds4, "VistaDepositosTickets")
                For Each row As DataRow In ds4.Tables(0).Rows
                    If observaciones <> "" Then
                        observaciones = observaciones + ", "
                    End If
                    observaciones = observaciones + row("Observaciones").ToString
                Next
                'Finalmente actualizamos
                cmdSQL.CommandText = "UPDATE Depositos SET Observaciones = '" + observaciones + "' WHERE idDeposito = '" + idDeposito + "'"
                cmdSQL.ExecuteNonQuery()
            End If
        Catch ex As Exception
            resultado = False
        End Try
        cnnSQL.Close()
        Return resultado
    End Function

End Class