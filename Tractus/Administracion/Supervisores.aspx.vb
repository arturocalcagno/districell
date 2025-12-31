
Public Class Supervisores
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            SqlDataSourceDatosSupervisores.SelectCommand = "SELECT * FROM Vista_Supervisores ORDER BY Supervisor"
            DropDownListSupervisores.Items.Clear()
            DropDownListSupervisores.Items.Add("Seleccionar")
            DropDownListSupervisores.DataBind()
            hideidSupervisor.Value = ""
            PanelGrillaSupervisores.Visible = False
        End If
    End Sub

    Protected Sub ToggleCheckStateCaminantesDisponibles(ByVal checkState As Boolean, ByRef GridView As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkCaminantePendiente")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub ToggleCheckStateCaminantesAsignados(ByVal checkState As Boolean, ByRef GridView As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkCaminanteAsignado")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub ImgBTodosPendientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosPendientes.Click
        ToggleCheckStateCaminantesDisponibles(True, GridViewDatosCaminantesDisponibles)
    End Sub

    Protected Sub ImgBNingunoPendientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBNingunoPendientes.Click
        ToggleCheckStateCaminantesDisponibles(False, GridViewDatosCaminantesDisponibles)
    End Sub

    Protected Sub ImgBTodosAsignados_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosAsignados.Click
        ToggleCheckStateCaminantesAsignados(True, GridViewDatosCaminantesAsignados)
    End Sub

    Protected Sub ImgBNingunoAsignados_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBNingunoAsignados.Click
        ToggleCheckStateCaminantesAsignados(False, GridViewDatosCaminantesAsignados)
    End Sub

    Protected Sub DropDownListSupervisores_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListSupervisores.SelectedIndexChanged
        hideidSupervisor.Value = DropDownListSupervisores.SelectedValue
        RefrescarCaminantesPendientes()
        RefrescarCaminantesAsignados()
        PanelGrillaSupervisores.Visible = True
    End Sub

    Private Sub RefrescarCaminantesPendientes()
        SqlDataSourceDatosCaminantesDisponibles.SelectCommand = "SELECT idCaminante, Caminante FROM Vista_Caminantes WHERE idCaminante NOT IN (SELECT idCaminante FROM SupervisoresCaminantes)"
        GridViewDatosCaminantesDisponibles.DataBind()
    End Sub

    Private Sub RefrescarCaminantesAsignados()
        SqlDataSourceDatosCaminantesAsignados.SelectCommand = "SELECT idSupervisorCaminante, Caminante FROM Vista_SupervisoresCaminantes WHERE idSupervisor = '" + hideidSupervisor.Value + "'"
        GridViewDatosCaminantesAsignados.DataBind()
    End Sub

    Protected Sub ImgBAsignarCaminante_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAsignarCaminante.Click
        Dim dv As DataView
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosCaminantesDisponibles.Rows.Count - 1
            row = GridViewDatosCaminantesDisponibles.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chkCaminantePendiente")
                If ch.Checked = True Then
                    'Buscamos los datos para insertarlos en la tabla
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante FROM Vista_Caminantes WHERE Caminante = '" + CStr(HttpUtility.HtmlDecode(row.Cells(2).Text.ToString).ToString) + "' "
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideidCaminante.Value = dr("idCaminante").ToString
                    Next
                    'Agregamos los datos
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SupervisoresCaminantes (idSupervisor, idCaminante) VALUES ('" + hideidSupervisor.Value + "', '" + hideidCaminante.Value + "')"
                    SqlDataSourceSeleccion.Insert()
                End If
            End If
        Next
        'Finalmente actualizamos la grilla para mostrar los datos listos para exportar
        RefrescarCaminantesPendientes()
        RefrescarCaminantesAsignados()
    End Sub

    Protected Sub ImgBQuitarCaminante_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBQuitarCaminante.Click
        Dim dv As DataView
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosCaminantesAsignados.Rows.Count - 1
            row = GridViewDatosCaminantesAsignados.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chkCaminanteAsignado")
                If ch.Checked = True Then
                    'Buscamos los datos para insertarlos en la tabla
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idSupervisorCaminante FROM Vista_SupervisoresCaminantes WHERE Caminante = '" + CStr(row.Cells(2).Text.ToString) + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideidSupervisorCaminante.Value = dr("idSupervisorCaminante").ToString
                    Next
                    'Eliminamos los datos
                    SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SupervisoresCaminantes WHERE idSupervisorCaminante = '" + hideidSupervisorCaminante.Value + "'"
                    SqlDataSourceSeleccion.Delete()
                End If
            End If
        Next
        'Finalmente actualizamos las grillas
        RefrescarCaminantesPendientes()
        RefrescarCaminantesAsignados()
    End Sub
End Class