Public Class TipoSolicitudes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarTipoSolicitud.Click
        SqlDataSourceDatosTipoSolicitud.SelectCommand = "SELECT * FROM TipoSolicitud WHERE TipoSolicitud like '%" + CStr(txtBuscarTipoSolicitud.Text) + "%' "
        GridViewDatosTipoSolicitud.DataBind()
        txtTotalConsultaTipoSolicitud.Text = GridViewDatosTipoSolicitud.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosTipoSolicitud.Click
        txtBuscarTipoSolicitud.Text = ""
        txtTotalConsultaTipoSolicitud.Text = ""
        ActualizarGrillaDatosTipoSolicitud()
    End Sub

    Private Sub ActualizarGrillaDatosTipoSolicitud()
        SqlDataSourceDatosTipoSolicitud.SelectCommand = "SELECT * FROM TipoSolicitud ORDER BY TipoSolicitud"
        GridViewDatosTipoSolicitud.DataBind()
    End Sub

    Protected Sub GridViewDatosTipoSolicitud_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosTipoSolicitud.SelectedIndexChanged
        hideidTipoSolicitud.Value = GridViewDatosTipoSolicitud.SelectedValue
        labelMessageTipoSolicitud.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM TipoSolicitud WHERE idTipoSolicitud = '" + hideidTipoSolicitud.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTipoSolicitud.Text = dr("TipoSolicitud").ToString
        Next
        PanelABMTipoSolicitud.Enabled = False
        ImgBAgregarTipoSolicitud.Enabled = True
        ImgBCancelarTipoSolicitud.Enabled = False
        ImgBGuardarTipoSolicitud.Enabled = False
        ImgBModificarTipoSolicitud.Enabled = True
        ImgBBorrarTipoSolicitud.Enabled = False
        ImgBEliminarTipoSolicitud.Enabled = True
    End Sub

    Protected Sub ImgBAgregarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarTipoSolicitud.Click
        hidemodificarTipoSolicitud.Value = False
        hideidTipoSolicitud.Value = ""
        txtTipoSolicitud.Text = ""
        txtTipoSolicitud.Enabled = True
        PanelABMTipoSolicitud.Enabled = True
        ImgBAgregarTipoSolicitud.Enabled = False
        ImgBCancelarTipoSolicitud.Enabled = True
        ImgBGuardarTipoSolicitud.Enabled = True
        ImgBBorrarTipoSolicitud.Enabled = True
        ImgBEliminarTipoSolicitud.Enabled = False
        labelMessageTipoSolicitud.Text = ""
    End Sub

    Protected Sub ImgBCancelarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarTipoSolicitud.Click
        PanelABMTipoSolicitud.Enabled = False
        ImgBAgregarTipoSolicitud.Enabled = True
        ImgBCancelarTipoSolicitud.Enabled = False
        ImgBGuardarTipoSolicitud.Enabled = False
        ImgBModificarTipoSolicitud.Enabled = False
        ImgBBorrarTipoSolicitud.Enabled = False
        ImgBEliminarTipoSolicitud.Enabled = False
    End Sub

    Protected Sub ImgBGuardarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarTipoSolicitud.Click
        GuardarTipoSolicitud()
    End Sub

    Private Sub GuardarTipoSolicitud()
        labelMessageTipoSolicitud.Text = ""
        If Page.IsValid Then
            If txtTipoSolicitud.Text = "" Or txtTipoSolicitud.Text = " " Then
                labelMessageTipoSolicitud.Text = "Debe ingresar un Tipo de Solicitud"
                Exit Sub
            End If
            'Verificamos si el código existe
            If hidemodificarTipoSolicitud.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT TipoSolicitud FROM TipoSolicitud WHERE TipoSolicitud = '" + txtTipoSolicitud.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT TipoSolicitud FROM TipoSolicitud WHERE TipoSolicitud = '" + txtTipoSolicitud.Text + "' AND idTipoSolicitud <> '" + hideidTipoSolicitud.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageTipoSolicitud.Text = "El Tipo de Solicitud ingresada ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarTipoSolicitud.Value = True Then
                ActualizarTipoSolicitud()
                labelMessageTipoSolicitud.Text = "El Tipo de Solicitud ha sido actualizada exitosamente"
            Else
                AgregarTipoSolicitud()
                labelMessageTipoSolicitud.Text = "El Tipo de Solicitud ha sido agregada exitosamente"
            End If
        End If
        ImgBAgregarTipoSolicitud.Enabled = True
        ImgBBorrarTipoSolicitud.Enabled = False
        ImgBGuardarTipoSolicitud.Enabled = False
        ImgBModificarTipoSolicitud.Enabled = False
        ImgBEliminarTipoSolicitud.Enabled = False
        PanelABMTipoSolicitud.Enabled = False
        ActualizarGrillaDatosTipoSolicitud()
    End Sub

    Private Sub ActualizarTipoSolicitud()
        Dim actual As String = ""
        actual = "TipoSolicitud='" + txtTipoSolicitud.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE TipoSolicitud SET " + CStr(actual) + " WHERE idTipoSolicitud = '" + CStr(hideidTipoSolicitud.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarTipoSolicitud()
        Dim campos As String
        Dim datos As String
        campos = "TipoSolicitud"
        datos = " '" + txtTipoSolicitud.Text + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO TipoSolicitud (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idTipoSolicitud FROM TipoSolicitud WHERE TipoSolicitud = '" + txtTipoSolicitud.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidTipoSolicitud.Value = dr("idTipoSolicitud").ToString
        Next
    End Sub

    Protected Sub ImgBModificarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarTipoSolicitud.Click
        hidemodificarTipoSolicitud.Value = True
        PanelABMTipoSolicitud.Enabled = True
        txtTipoSolicitud.Enabled = True
        ImgBAgregarTipoSolicitud.Enabled = True
        ImgBCancelarTipoSolicitud.Enabled = False
        ImgBModificarTipoSolicitud.Enabled = False
        ImgBBorrarTipoSolicitud.Enabled = False
        ImgBGuardarTipoSolicitud.Enabled = True
        ImgBEliminarTipoSolicitud.Enabled = False
    End Sub

    Protected Sub ImgBBorrarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarTipoSolicitud.Click
        txtTipoSolicitud.Text = ""
    End Sub

    Protected Sub ImgBEliminarTipoSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarTipoSolicitud.Click
        'Verificamos si el TipoSolicitud está asociado a algún Caminante
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idTipoSolicitud FROM Solicitudes WHERE idTipoSolicitud = '" + hideidTipoSolicitud.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageTipoSolicitud.Text = "El Tipo de Solicitud está asociada a una Solicitud, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM TipoSolicitud WHERE idTipoSolicitud = '" + hideidTipoSolicitud.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosTipoSolicitud()
        ImgBAgregarTipoSolicitud.Enabled = True
        ImgBCancelarTipoSolicitud.Enabled = False
        ImgBBorrarTipoSolicitud.Enabled = False
        ImgBGuardarTipoSolicitud.Enabled = False
        ImgBModificarTipoSolicitud.Enabled = False
        ImgBEliminarTipoSolicitud.Enabled = False
        labelMessageTipoSolicitud.Text = "El Tipo de Solicitud ha sido eliminada exitosamente"
    End Sub

End Class