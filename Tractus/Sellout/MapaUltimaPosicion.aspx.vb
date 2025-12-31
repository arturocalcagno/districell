Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml
Imports System.IO
Imports System.Reflection
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class MapaUltimaPosicion
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ClientScript.RegisterStartupScript(Me.GetType(), "MyScript", "clickbtn();", True)
        'If IsPostBack = False Then
        '    MostrarUltimasPosiciones()
        'End If
    End Sub

    Protected Sub ToggleCheckState(ByVal checkState As Boolean, Grid As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In Grid.Rows
            cb = row.FindControl("chk")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Private Sub MostrarUltimasPosiciones()
        SqlDataSourceUltimaPosicion.SelectCommand = "SELECT * From Vista_UltimaPosicionCaminante ORDER BY FechaHora DESC"
        GridViewDatosUltimaPosicion.DataBind()
        Dim dv As DataView
        'Agregamos los PSR al string hideresultado.Value si es la primera vez que se abre la pantalla
        If hideresultado.Value = "" Then
            MostrarPSR()
        End If
        'Agregamos última posición de Caminantes
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, FechaHora, Icono, Apellido, CodigoPSR, Latitud, Longitud, LatitudPSR, LongitudPSR FROM Vista_UltimaPosicionCaminante WHERE Latitud IS NOT NULL AND Latitud <> '0' AND (LatitudPSR IS NOT NULL)"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            'hideresultado.Value = hideresultado.Value + "#" + dr("Icono").ToString + ";" + dr("Caminante").ToString + " - " + dr("NroPosPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
            hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoCaminante.png;Caminante;" + dr("idPersonal").ToString + ";" + dr("Apellido").ToString + ";" + dr("FechaHora").ToString + " - " + dr("CodigoPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
            'hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png; ;" + dr("Apellido").ToString + " - " + dr("CodigoPSR").ToString + ";" + Replace(dr("LatitudPSR").ToString, ",", ".") + ";" + Replace(dr("LongitudPSR").ToString, ",", ".")
        Next
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
    End Sub

    Private Sub MostrarPSR()
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, CodigoPSR, Latitud, Longitud FROM PSR WHERE Activo = '1'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png;PSR;" + dr("idPSR").ToString + "; ;" + dr("CodigoPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
        Next
    End Sub

    Protected Sub cmdUltimaPosicion_Click(sender As Object, e As EventArgs) Handles cmdUltimaPosicion.Click
        MostrarUltimasPosiciones()
    End Sub
End Class