Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection
Imports Microsoft.Reporting.WebForms

Public Class ConsultaEliminados
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarSelloutEliminados()
            ActualizarDepositosEliminados()
        End If
    End Sub

    Private Sub ActualizarSelloutEliminados()
        SqlDataSourceDatosMovimientosSellout.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosEliminados ORDER BY FechaElimina DESC"
        GridViewDatosMovimientosSellout.DataBind()
    End Sub

    Private Sub ActualizarDepositosEliminados()
        SqlDataSourceDatosDepositos.SelectCommand = "SELECT * FROM Vista_DepositosEliminados ORDER BY FechaElimina DESC"
        GridViewDatosDepositos.DataBind()
    End Sub

    Protected Sub GridViewDatosDepositos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositos.SelectedIndexChanged
        Dim idDeposito As String = GridViewDatosDepositos.SelectedValue
        SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM Vista_DepositosTicketsEliminados WHERE idDeposito = '" + idDeposito + "'"
        GridViewDatosTickets.DataBind()
    End Sub
End Class