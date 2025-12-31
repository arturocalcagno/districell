Public Class ChangePasswordSuccess
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub

    Private Sub ChangePasswordSuccess_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = CType(Session.Item("MasterPageOrigen"), String)
    End Sub
End Class