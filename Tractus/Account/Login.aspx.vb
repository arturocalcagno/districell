Public Class Login
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        'RegisterHyperLink.NavigateUrl = "Register.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString("ReturnUrl"))
    End Sub

    Protected Sub Unnamed6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Login_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = CType(Session.Item("MasterPageOrigen"), String)
    End Sub
End Class