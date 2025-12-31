Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO

<WebService(Namespace:="http://districell.org/")>
Public Class WS
    Inherits System.Web.Services.WebService

    <WebMethod()>
    Public Function MovSellout2021(celular As String, PSR As String, monto As String, indice As String, concepto As String, contacto As String, celcontacto As String, hruta As String, idmotivoselloutnocobranza As String, observaciones As String, fueraruta As String)
        Dim constr As String = ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString
        Dim resultado As Boolean = False
        'Ahora tenemos todos los datos para hacer el INSERT
        Dim campos = "celular, PSR, monto, indice, concepto, contacto, celcontacto, hruta, idmotivoselloutnocobranza, observaciones, fueraruta"
        Dim datos As String = "'" + celular + "', '" + PSR + "', '" + Replace(monto, ",", ".") + "', '" + indice + "', '" + concepto + "', '" + contacto + "', '" + celcontacto + "', '" + hruta + "', '" + idmotivoselloutnocobranza + "', '" + observaciones + "', '" + fueraruta + "'"
        Try
            Using con As New SqlConnection(constr)
                Using cmd As New SqlCommand("INSERT INTO Apppagos  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")")
                    cmd.Connection = con
                    con.Open()
                    cmd.ExecuteNonQuery()
                    con.Close()
                End Using
            End Using
            resultado = True
        Catch
            resultado = False
        End Try
        Return resultado
    End Function

    <WebMethod()>
    Public Function MovSellout2024(
    celular As String, PSR As String, monto As String, indice As String, concepto As String,
    contacto As String, celcontacto As String, hruta As String, idmotivoselloutnocobranza As String,
    observaciones As String, fueraruta As String, latitud As String, longitud As String,
    latitudpsr As String, longitudpsr As String, foto As String, dni As String,
    fechatrans As String, idbancodeposito As String) As Boolean

        Dim constr As String = ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString
        Dim resultado As Boolean = False

        ' 🔍 Validar imagen solo si está comprimida (nueva versión)
        If EsGzip(foto) Then
            ' VALIDACIÓN ANTES DE GUARDAR
            If Not ValidarBase64Gzip(foto) Then
                RegistrarErrorImagenSQL(indice, "Error al validar GZIP o Base64", foto)
                Return False ' ❌ Está comprimida pero dañada → no guardar
            End If
        End If
        ' 🟢 Si no está comprimida, se acepta como antes

        ' INSERT normal
        Dim campos = "celular, PSR, monto, indice, concepto, contacto, celcontacto, hruta, idmotivoselloutnocobranza, observaciones, fueraruta, latitud, longitud, latitudpsr, longitudpsr, foto, dni, fechatrans, idbancodeposito"
        Dim datos = "'" + celular + "', '" + PSR + "', '" + Replace(monto, ",", ".") + "', '" + indice + "', '" + concepto + "', '" + contacto + "', '" + celcontacto + "', '" + hruta + "', '" + idmotivoselloutnocobranza + "', '" + observaciones + "', '" + fueraruta + "', '" + latitud + "', '" + longitud + "', '" + latitudpsr + "', '" + longitudpsr + "', '" + foto + "', '" + dni + "', '" + fechatrans + "', '" + idbancodeposito + "'"

        Try
            Using con As New SqlConnection(constr)
                Using cmd As New SqlCommand("INSERT INTO ApppagosNew (" & campos & ") VALUES (" & datos & ")", con)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            resultado = True
        Catch
            resultado = False
        End Try

        Return resultado
    End Function

    Private Function EsGzip(base64 As String) As Boolean
        Try
            Dim bytes As Byte() = Convert.FromBase64String(base64)
            Return bytes.Length >= 2 AndAlso bytes(0) = &H1F AndAlso bytes(1) = &H8B
        Catch
            Return False
        End Try
    End Function

    Private Function ValidarBase64Gzip(base64 As String) As Boolean
        If String.IsNullOrEmpty(base64) Then Return False
        Try
            Dim bytes As Byte() = Convert.FromBase64String(base64)
            Using msIn As New MemoryStream(bytes)
                Using gzip As New IO.Compression.GZipStream(msIn, IO.Compression.CompressionMode.Decompress)
                    Using msOut As New MemoryStream()
                        gzip.CopyTo(msOut)
                        If msOut.Length < 500 Then Return False
                    End Using
                End Using
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Sub RegistrarErrorImagenSQL(indice As String, descripcion As String, base64 As String)
        Try
            Dim sql As String = "INSERT INTO ErroresWS (Fecha, Indice, Descripcion, Longitud, FragmentoInicio) " &
                            "VALUES (@Fecha, @Indice, @Descripcion, @Longitud, @FragmentoInicio)"
            Using con As New SqlConnection(ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Fecha", DateTime.Now)
                    cmd.Parameters.AddWithValue("@Indice", indice)
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion)
                    cmd.Parameters.AddWithValue("@Longitud", base64.Length)
                    cmd.Parameters.AddWithValue("@FragmentoInicio", Left(base64, Math.Min(100, base64.Length)))
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
            ' Error silencioso para no interrumpir ejecución
        End Try
    End Sub



    <WebMethod()>
    Public Function MovSellout2022(celular As String, PSR As String, monto As String, indice As String, concepto As String, contacto As String, celcontacto As String, hruta As String, idmotivoselloutnocobranza As String, observaciones As String, fueraruta As String, latitud As String, longitud As String, latitudpsr As String, longitudpsr As String)
        Dim constr As String = ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString
        Dim resultado As Boolean = False
        'Ahora tenemos todos los datos para hacer el INSERT
        Dim campos = "celular, PSR, monto, indice, concepto, contacto, celcontacto, hruta, idmotivoselloutnocobranza, observaciones, fueraruta, latitud, longitud, latitudpsr, longitudpsr"
        Dim datos As String = "'" + celular + "', '" + PSR + "', '" + Replace(monto, ",", ".") + "', '" + indice + "', '" + concepto + "', '" + contacto + "', '" + celcontacto + "', '" + hruta + "', '" + idmotivoselloutnocobranza + "', '" + observaciones + "', '" + fueraruta + "', '" + latitud + "', '" + longitud + "', '" + latitudpsr + "', '" + longitudpsr + "'"
        Try
            Using con As New SqlConnection(constr)
                Using cmd As New SqlCommand("INSERT INTO Apppagos  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")")
                    cmd.Connection = con
                    con.Open()
                    cmd.ExecuteNonQuery()
                    con.Close()
                End Using
            End Using
            resultado = True
        Catch
            resultado = False
        End Try
        Return resultado
    End Function

    <WebMethod()>
    Public Function Depositos2021(celular As String, fechadeposito As String, importe As String, indice As String, foto As String, deposito As String, idbancodeposito As String, operacion As String, hruta As String)
        Dim constr As String = ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString
        Dim resultado As Boolean = False
        'Ahora tenemos todos los datos para hacer el INSERT
        Dim campos = "celular, fechadeposito, importe, indice, foto, deposito, idbancodeposito, operacion, hruta"
        Dim datos As String = "'" + celular + "', '" + fechadeposito + "', '" + importe + "', '" + indice + "', '" + foto + "', '" + deposito + "', '" + idbancodeposito + "', '" + operacion + "', '" + hruta + "'"
        Try
            Using con As New SqlConnection(constr)
                Using cmd As New SqlCommand("INSERT INTO Appdepositos  (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")")
                    cmd.Connection = con
                    con.Open()
                    cmd.ExecuteNonQuery()
                    con.Close()
                End Using
            End Using
            resultado = True
        Catch
            resultado = False
        End Try
        Return resultado
    End Function

    <WebMethod()>
    Public Function MovCerrarHruta(hruta As String, observaciones As String)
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
            cmdSQL.CommandText = "INSERT INTO AppHrutas (Hruta, Observaciones) VALUES ('" + hruta + "','" + observaciones + "')"
            cmdSQL.CommandType = CommandType.Text
            cmdSQL.ExecuteNonQuery()
            cnnSQL.Close()
            resultado = True
        Catch ex As Exception
            resultado = False
        End Try
        Return resultado
    End Function

End Class