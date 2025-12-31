Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

' Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="https://fecoapp.com.ar/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class FecoAppWS
    Inherits System.Web.Services.WebService

    <WebMethod()>
    Public Function HelloWorld() As String
        Return "Hola a todos"
    End Function


    <WebMethod()>
    Public Function RegistrarRemito(carga As String, boca As String, remito As String, razonsocial As String, registro As String, fotoremito As String)
        Dim ds As New DataSet
        Dim cnnSQL As New SqlConnection()
        Dim cmdSQL As New SqlCommand()
        Dim adaSQL As New SqlDataAdapter()
        Dim resultado As Boolean = False
        'Conexión
        'cnnSQL.ConnectionString = "database=Map_CRM;server=milfoil.arvixe.com;UID=admin09;PWD=Adi+2012;Connect Timeout=999999"
        cnnSQL.ConnectionString = "database=creditos_feco;server=www6.baehost.com;UID=creditos_feco;PWD=Yi$1cp31;Connect Timeout=999999"
        If cnnSQL.State = System.Data.ConnectionState.Closed Then
            cnnSQL.Open()
        End If
        'Creamos el indice como combinación de boca + remito
        Dim indice As String = boca + remito
        'Creamos la fecha y hora a partir del campo registro
        Dim fechahora As String = Left(registro, 4) + "-" + Mid(registro, 5, 2) + "-" + Mid(registro, 7, 2) + " " + Mid(registro, 9, 2) + ":" + Mid(registro, 11, 2) + ":" + Mid(registro, 13, 2)
        'Transacción
        cmdSQL = cnnSQL.CreateCommand()
        'Ahora tenemos que verificar si el remito ya ha sido registrada
        cmdSQL.CommandText = "SELECT idRemito FROM creditos_feco.Remitos WHERE Indice = '" + indice + "'"
        cmdSQL.CommandType = CommandType.Text
        adaSQL.SelectCommand = cmdSQL
        adaSQL.Fill(ds, "Remitos")
        If ds.Tables(0).Rows.Count > 0 Then
            'Actualizamos la foto
            Try
                cmdSQL.CommandText = "UPDATE Remitos SET Registro = '" + fechahora + "' WHERE Indice = '" + indice + "'"
                cmdSQL.ExecuteNonQuery()
                cmdSQL.CommandText = "UPDATE FotosRemitos SET FotoRemito = '" + fotoremito + "' WHERE Indice = '" + indice + "'"
                cmdSQL.ExecuteNonQuery()
                cnnSQL.Close()
                resultado = True
            Catch ex As Exception
                resultado = False
            End Try
        Else
            'Guardamos el remito
            Dim campos = "Carga, Boca, Remito, RazonSocial, Registro, Indice"
            Dim datos As String = "'" + carga + "', '" + boca + "', '" + remito + "', '" + razonsocial + "', '" + fechahora + "', '" + indice + "'"
            Dim campos1 = "Indice, FotoRemito"
            Dim datos1 As String = "'" + indice + "', '" + fotoremito + "'"
            Try
                cmdSQL.CommandText = "INSERT INTO Remitos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                cmdSQL.ExecuteNonQuery()
                cmdSQL.CommandText = "INSERT INTO FotosRemitos (" + CStr(campos1) + ") VALUES (" + CStr(datos1) + ")"
                cmdSQL.ExecuteNonQuery()
                cnnSQL.Close()
                resultado = True
            Catch ex As Exception
                resultado = False
            End Try
        End If
        Return resultado
    End Function

End Class