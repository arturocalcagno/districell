Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml
Imports System.IO
Imports System.Reflection
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class QuiebreSIM
    Inherits System.Web.UI.Page

    Protected Sub chkTodosCaminantes_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosCaminantes.CheckedChanged
        If chkTodosCaminantes.Checked = True Then
            ToggleCheckState(True, GridViewDatosCaminantesQuiebres)
        Else
            ToggleCheckState(False, GridViewDatosCaminantesQuiebres)
        End If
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

    Protected Sub chkTodosNinguno_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosNinguno.CheckedChanged
        If chkTodosNinguno.Checked = True Then
            ToggleCheckState(True, GridViewPSRStock)
        Else
            ToggleCheckState(False, GridViewPSRStock)
        End If
    End Sub

    Protected Sub GridViewDatosCaminantesQuiebres_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosCaminantesQuiebres.SelectedIndexChanged
        hideidpersonal.Value = GridViewDatosCaminantesQuiebres.SelectedValue
        SqlDataSourceDatosPSRStock.SelectCommand = "SELECT * FROM Vista_PSRStockQuiebresNew WHERE idPersonal = '" + hideidpersonal.Value + "' ORDER BY Quiebres DESC, StockReal"
        GridViewPSRStock.DataBind()
    End Sub

    Protected Sub ImgVerMapaCaminantes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgVerMapaCaminantes.Click
        'Verifico los caminantes chequeados y hago una consulta con los mismos para actualizar la grilla de PSR
        Dim i As Integer
        Dim j As Integer = 0
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim consulta As String = ""
        For i = 0 To GridViewDatosCaminantesQuiebres.Rows.Count - 1
            row = GridViewDatosCaminantesQuiebres.Rows(i)
            hideidpersonal.Value = GridViewDatosCaminantesQuiebres.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    If consulta = "" Then
                        consulta = hideidpersonal.Value + "'"
                    Else
                        consulta = consulta + " OR idPersonal = '" + hideidpersonal.Value + "'"
                    End If
                    j = j + 1
                End If
            End If
        Next
        txtTotalCaminantes.Text = j.ToString
        'Si tenemos consulta actualizamos la grilla de PSR
        txtTotalPSR.Text = ""
        If consulta <> "" Then
            SqlDataSourceDatosPSRStock.SelectCommand = "SELECT * FROM Vista_PSRStockQuiebresNew WHERE idPersonal = '" + consulta + " ORDER BY Quiebres DESC, StockReal"
            GridViewPSRStock.DataBind()
            txtTotalPSR.Text = GridViewPSRStock.Rows.Count.ToString
            chkTodosNinguno.Checked = True
            ToggleCheckState(True, GridViewPSRStock)
        End If
    End Sub

    Protected Sub ImgVerMapaPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgVerMapaPSR.Click
        MostrarFiltrado()
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
    End Sub

    Private Sub MostrarFiltrado()
        Dim i As Integer
        Dim j As Integer = 0
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim consulta As String = ""
        For i = 0 To GridViewPSRStock.Rows.Count - 1
            row = GridViewPSRStock.Rows(i)
            hideidpsr.Value = GridViewPSRStock.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    If consulta = "" Then
                        consulta = hideidpsr.Value + "'"
                    Else
                        consulta = consulta + " OR idPSR = '" + hideidpsr.Value + "'"
                    End If
                    j = j + 1
                End If
            End If
        Next
        If j > 0 Then
            hideresultado.Value = ""
            SqlDataSourceSeleccion.SelectCommand = "SELECT Icono, CodigoPSR, NombrePSR, Latitud, Longitud FROM Vista_PSRStockQuiebresNew WHERE idPSR = '" + consulta
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideresultado.Value = hideresultado.Value + "#" + dr("Icono").ToString + ";" + dr("CodigoPSR").ToString + " - " + dr("NombrePSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
            Next
        End If
    End Sub
End Class