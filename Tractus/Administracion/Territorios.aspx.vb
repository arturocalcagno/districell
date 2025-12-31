Public Class Territorios
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarTerritorio.Click
        SqlDataSourceDatosTerritorios.SelectCommand = "SELECT * FROM Territorios WHERE Territorio like '%" + CStr(txtBuscarTerritorio.Text) + "%' "
        GridViewDatosTerritorios.DataBind()
        txtTotalConsultaTerritorio.Text = GridViewDatosTerritorios.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosTerritorio.Click
        txtBuscarTerritorio.Text = ""
        txtTotalConsultaTerritorio.Text = ""
        ActualizarGrillaDatosTerritorio()
    End Sub

    Private Sub ActualizarGrillaDatosTerritorio()
        SqlDataSourceDatosTerritorios.SelectCommand = "SELECT * FROM Territorios ORDER BY Territorio"
        GridViewDatosTerritorios.DataBind()
    End Sub

    Protected Sub GridViewDatosTerritorios_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosTerritorios.SelectedIndexChanged
        hideidTerritorio.Value = GridViewDatosTerritorios.SelectedValue
        labelMessageTerritorio.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Territorios WHERE idTerritorio = '" + hideidTerritorio.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTerritorio.Text = dr("Territorio").ToString
        Next
        PanelABMTerritorio.Enabled = False
        ImgBAgregarTerritorio.Enabled = True
        ImgBCancelarTerritorio.Enabled = False
        ImgBGuardarTerritorio.Enabled = False
        ImgBModificarTerritorio.Enabled = True
        ImgBBorrarTerritorio.Enabled = False
        ImgBEliminarTerritorio.Enabled = True
    End Sub

    Protected Sub ImgBAgregarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarTerritorio.Click
        hidemodificarTerritorio.Value = False
        hideidTerritorio.Value = ""
        txtTerritorio.Text = ""
        txtTerritorio.Enabled = True
        PanelABMTerritorio.Enabled = True
        ImgBAgregarTerritorio.Enabled = False
        ImgBCancelarTerritorio.Enabled = True
        ImgBGuardarTerritorio.Enabled = True
        ImgBBorrarTerritorio.Enabled = True
        ImgBEliminarTerritorio.Enabled = False
        labelMessageTerritorio.Text = ""
    End Sub

    Protected Sub ImgBCancelarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarTerritorio.Click
        PanelABMTerritorio.Enabled = False
        ImgBAgregarTerritorio.Enabled = True
        ImgBCancelarTerritorio.Enabled = False
        ImgBGuardarTerritorio.Enabled = False
        ImgBModificarTerritorio.Enabled = False
        ImgBBorrarTerritorio.Enabled = False
        ImgBEliminarTerritorio.Enabled = False
    End Sub

    Protected Sub ImgBGuardarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarTerritorio.Click
        GuardarTerritorio()
    End Sub

    Private Sub GuardarTerritorio()
        labelMessageTerritorio.Text = ""
        If Page.IsValid Then
            If txtTerritorio.Text = "" Or txtTerritorio.Text = " " Then
                labelMessageTerritorio.Text = "Debe ingresar un Territorio"
                Exit Sub
            End If
            'Verificamos si el código existe
            If hidemodificarTerritorio.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT Territorio FROM Territorios WHERE Territorio = '" + txtTerritorio.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT Territorio FROM Territorios WHERE Territorio = '" + txtTerritorio.Text + "' AND idTerritorio <> '" + hideidTerritorio.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageTerritorio.Text = "El Territorio ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarTerritorio.Value = True Then
                ActualizarTerritorio()
                labelMessageTerritorio.Text = "El Territorio ha sido actualizado exitosamente"
            Else
                AgregarTerritorio()
                labelMessageTerritorio.Text = "El Territorio ha sido agregado exitosamente"
            End If
        End If
        ImgBAgregarTerritorio.Enabled = True
        ImgBBorrarTerritorio.Enabled = False
        ImgBGuardarTerritorio.Enabled = False
        ImgBModificarTerritorio.Enabled = False
        ImgBEliminarTerritorio.Enabled = False
        PanelABMTerritorio.Enabled = False
        ActualizarGrillaDatosTerritorio()
    End Sub

    Private Sub ActualizarTerritorio()
        Dim actual As String = ""
        actual = "Territorio='" + txtTerritorio.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Territorios SET " + CStr(actual) + " WHERE idTerritorio = '" + CStr(hideidTerritorio.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarTerritorio()
        Dim campos As String
        Dim datos As String
        campos = "Territorio"
        datos = " '" + txtTerritorio.Text + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Territorios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idTerritorio FROM Territorios WHERE Territorio = '" + txtTerritorio.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidTerritorio.Value = dr("idTerritorio").ToString
        Next
    End Sub

    Protected Sub ImgBModificarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarTerritorio.Click
        hidemodificarTerritorio.Value = True
        PanelABMTerritorio.Enabled = True
        txtTerritorio.Enabled = True
        ImgBAgregarTerritorio.Enabled = True
        ImgBCancelarTerritorio.Enabled = False
        ImgBModificarTerritorio.Enabled = False
        ImgBBorrarTerritorio.Enabled = False
        ImgBGuardarTerritorio.Enabled = True
        ImgBEliminarTerritorio.Enabled = False
    End Sub

    Protected Sub ImgBBorrarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarTerritorio.Click
        txtTerritorio.Text = ""
    End Sub

    Protected Sub ImgBEliminarTerritorio_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarTerritorio.Click
        'Verificamos si el territorio está asociado a algún Caminante
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE idTerritorio = '" + hideidTerritorio.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageTerritorio.Text = "El Territorio está asociado a una Persona, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Territorios WHERE idTerritorio = '" + hideidTerritorio.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosTerritorio()
        ImgBAgregarTerritorio.Enabled = True
        ImgBCancelarTerritorio.Enabled = False
        ImgBBorrarTerritorio.Enabled = False
        ImgBGuardarTerritorio.Enabled = False
        ImgBModificarTerritorio.Enabled = False
        ImgBEliminarTerritorio.Enabled = False
        labelMessageTerritorio.Text = "El Territorio ha sido eliminado exitosamente"
    End Sub

End Class