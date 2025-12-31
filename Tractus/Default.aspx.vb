Public Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub Login1_LoggedIn(sender As Object, e As EventArgs) Handles Login1.LoggedIn
        If Roles.IsUserInRole(Login1.UserName, "Administración") = True Then
            Response.Redirect("~/Administracion/Administracion3.aspx")
        Else
            If (Roles.IsUserInRole(Login1.UserName, "Gestión") = True) Or (Roles.IsUserInRole(Login1.UserName, "Administrador") = True) Then
                Response.Redirect("~/Gestion/Gestion3.aspx")
            Else
                If Roles.IsUserInRole(Login1.UserName, "CallCenter") = True Then
                    Response.Redirect("~/CallCenter/CallCenter.aspx")
                Else
                    If Roles.IsUserInRole(Login1.UserName, "Sellout") = True Then
                        Response.Redirect("~/Sellout/Sellout2.aspx")
                    Else
                        Response.Redirect("~/Default.aspx")
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub _Default_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        If User.Identity.IsAuthenticated = True Then
            If Roles.IsUserInRole(Membership.GetUser.ToString, "Administración") = True Then
                Response.Redirect("~/Administracion/Administracion3.aspx")
            Else
                If Roles.IsUserInRole(Membership.GetUser.ToString, "Gestión") = True Or Roles.IsUserInRole(Membership.GetUser.ToString, "Administrador") = True Then
                    Response.Redirect("~/Gestion/Gestion3.aspx")
                End If
            End If
        End If
    End Sub

End Class