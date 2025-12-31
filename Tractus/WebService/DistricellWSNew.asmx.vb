Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel

' Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class MyHeader
    Inherits SoapHeader
    Public User As String
    Public PassWord As String
End Class

Public Class DistricellWSNew
    Inherits System.Web.Services.WebService

    Public authentication As MyHeader

    <WebMethod()> _
    Public Function ValidUser() As Boolean
        'If User.IsInRole("Customer") Then
        '    Return "User is in role customer"
        'End If
        If User.Identity.IsAuthenticated Then
            Return True
        Else
            Return False
        End If
    End Function 'ValidUser
    ', SoapHeader("authentication")


    <WebMethod()> _
    Public Function HelloWorld() As String
        Return "Hello World"
    End Function

    <WebMethod()> _
    Public Function suma(numero1 As Integer, numero2 As Integer) As String
        Return (numero1 + numero2).ToString
        'If User.Identity.IsAuthenticated Then
        '    Return (numero1 + numero2).ToString
        'Else
        '    Return "Usuario no válido"
        'End If
    End Function

    <WebMethod()> _
    Public Function EsUsuarioValido(username As String, password As String) As Boolean
        Return Membership.ValidateUser(username, password)
    End Function

End Class