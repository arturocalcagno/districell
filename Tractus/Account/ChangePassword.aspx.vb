Public Class ChangePassword
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub

    Protected Sub ChangePassword_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ChangePassword_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = CType(Session.Item("MasterPageOrigen"), String)
    End Sub
End Class