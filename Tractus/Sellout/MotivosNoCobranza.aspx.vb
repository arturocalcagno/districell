Public Class MotivosNoCobranza
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMotivosNoCobranza.Click
        SqlDataSourceDatosMotivosNoCobranza.SelectCommand = "SELECT * FROM MotivosSelloutNoCobranza WHERE Motivo like '%" + CStr(txtBuscarMotivosNoCobranza.Text) + "%' "
        GridViewDatosMotivosNoCobranza.DataBind()
        txtTotalConsultaMotivosNoCobranza.Text = GridViewDatosMotivosNoCobranza.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosMotivosNoCobranza.Click
        txtBuscarMotivosNoCobranza.Text = ""
        txtTotalConsultaMotivosNoCobranza.Text = ""
        ActualizarGrillaDatosMotivosNoCobranza()
    End Sub

    Private Sub ActualizarGrillaDatosMotivosNoCobranza()
        SqlDataSourceDatosMotivosNoCobranza.SelectCommand = "SELECT * FROM MotivosSelloutNoCobranza ORDER BY Motivo"
        GridViewDatosMotivosNoCobranza.DataBind()
    End Sub

    Protected Sub GridViewDatosMotivosNoCobranza_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosMotivosNoCobranza.SelectedIndexChanged
        hideidMotivosNoCobranza.Value = GridViewDatosMotivosNoCobranza.SelectedValue
        labelMessageMotivosNoCobranza.Text = ""
        Dim editable As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM MotivosSelloutNoCobranza WHERE idMotivoSelloutNoCobranza = '" + hideidMotivosNoCobranza.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtMotivosNoCobranza.Text = dr("Motivo").ToString
            editable = dr("Editable").ToString
        Next
        PanelABMMotivosNoCobranza.Enabled = False
        ImgBAgregarMotivosNoCobranza.Enabled = True
        ImgBCancelarMotivosNoCobranza.Enabled = False
        ImgBGuardarMotivosNoCobranza.Enabled = False
        If editable = "SI" Then
            ImgBModificarMotivosNoCobranza.Enabled = True
            ImgBEliminarMotivosNoCobranza.Enabled = True
        Else
            ImgBModificarMotivosNoCobranza.Enabled = False
            ImgBEliminarMotivosNoCobranza.Enabled = False
        End If
        ImgBBorrarMotivosNoCobranza.Enabled = False
    End Sub

    Protected Sub ImgBAgregarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarMotivosNoCobranza.Click
        hidemodificarMotivosNoCobranza.Value = False
        hideidMotivosNoCobranza.Value = ""
        txtMotivosNoCobranza.Text = ""
        txtMotivosNoCobranza.Enabled = True
        PanelABMMotivosNoCobranza.Enabled = True
        ImgBAgregarMotivosNoCobranza.Enabled = False
        ImgBCancelarMotivosNoCobranza.Enabled = True
        ImgBGuardarMotivosNoCobranza.Enabled = True
        ImgBBorrarMotivosNoCobranza.Enabled = True
        ImgBEliminarMotivosNoCobranza.Enabled = False
        labelMessageMotivosNoCobranza.Text = ""
    End Sub

    Protected Sub ImgBCancelarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarMotivosNoCobranza.Click
        PanelABMMotivosNoCobranza.Enabled = False
        ImgBAgregarMotivosNoCobranza.Enabled = True
        ImgBCancelarMotivosNoCobranza.Enabled = False
        ImgBGuardarMotivosNoCobranza.Enabled = False
        ImgBModificarMotivosNoCobranza.Enabled = False
        ImgBBorrarMotivosNoCobranza.Enabled = False
        ImgBEliminarMotivosNoCobranza.Enabled = False
    End Sub

    Protected Sub ImgBGuardarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarMotivosNoCobranza.Click
        GuardarMotivosNoCobranza()
    End Sub

    Private Sub GuardarMotivosNoCobranza()
        labelMessageMotivosNoCobranza.Text = ""
        If Page.IsValid Then
            If txtMotivosNoCobranza.Text = "" Or txtMotivosNoCobranza.Text = " " Then
                labelMessageMotivosNoCobranza.Text = "Debe ingresar un Motivos de No Cobranza"
                Exit Sub
            End If
            'Verificamos si el código existe
            If hidemodificarMotivosNoCobranza.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT Motivo FROM MotivosSelloutNoCobranza WHERE Motivo = '" + txtMotivosNoCobranza.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT Motivo FROM MotivosSelloutNoCobranza WHERE Motivo = '" + txtMotivosNoCobranza.Text + "' AND idMotivoSelloutNoCobranza <> '" + hideidMotivosNoCobranza.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageMotivosNoCobranza.Text = "El Motivo de No Cobranza ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarMotivosNoCobranza.Value = True Then
                ActualizarMotivosNoCobranza()
                labelMessageMotivosNoCobranza.Text = "El Motivo de No Cobranza ha sido actualizado exitosamente"
            Else
                AgregarMotivosNoCobranza()
                labelMessageMotivosNoCobranza.Text = "El Motivos de No Cobranza ha sido agregado exitosamente"
            End If
        End If
        ImgBAgregarMotivosNoCobranza.Enabled = True
        ImgBBorrarMotivosNoCobranza.Enabled = False
        ImgBGuardarMotivosNoCobranza.Enabled = False
        ImgBModificarMotivosNoCobranza.Enabled = False
        ImgBEliminarMotivosNoCobranza.Enabled = False
        PanelABMMotivosNoCobranza.Enabled = False
        ActualizarGrillaDatosMotivosNoCobranza()
    End Sub

    Private Sub ActualizarMotivosNoCobranza()
        Dim actual As String = ""
        actual = "Motivo='" + txtMotivosNoCobranza.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE MotivosSelloutNoCobranza SET " + CStr(actual) + " WHERE idMotivoSelloutNoCobranza = '" + CStr(hideidMotivosNoCobranza.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarMotivosNoCobranza()
        Dim campos As String
        Dim datos As String
        campos = "Motivo, Editable"
        datos = " '" + txtMotivosNoCobranza.Text + "', 'SI'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO MotivosSelloutNoCobranza (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idMotivoSelloutNoCobranza FROM MotivosSelloutNoCobranza WHERE Motivo = '" + txtMotivosNoCobranza.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidMotivosNoCobranza.Value = dr("idMotivoSelloutNoCobranza").ToString
        Next
    End Sub

    Protected Sub ImgBModificarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarMotivosNoCobranza.Click
        hidemodificarMotivosNoCobranza.Value = True
        PanelABMMotivosNoCobranza.Enabled = True
        txtMotivosNoCobranza.Enabled = True
        ImgBAgregarMotivosNoCobranza.Enabled = True
        ImgBCancelarMotivosNoCobranza.Enabled = False
        ImgBModificarMotivosNoCobranza.Enabled = False
        ImgBBorrarMotivosNoCobranza.Enabled = False
        ImgBGuardarMotivosNoCobranza.Enabled = True
        ImgBEliminarMotivosNoCobranza.Enabled = False
    End Sub

    Protected Sub ImgBBorrarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarMotivosNoCobranza.Click
        txtMotivosNoCobranza.Text = ""
    End Sub

    Protected Sub ImgBEliminarMotivosNoCobranza_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarMotivosNoCobranza.Click
        'Verificamos si el MotivosNoCobranza está asociado a algún Caminante
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idMotivoSelloutNoCobranza FROM SelloutMovimientos WHERE idMotivoSelloutNoCobranza = '" + hideidMotivosNoCobranza.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageMotivosNoCobranza.Text = "El Motivo de No Cobranza está asociada a una Hoja de Ruta, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM MotivosSelloutNoCobranza WHERE idMotivoSelloutNoCobranza = '" + hideidMotivosNoCobranza.Value + "' "
        SqlDataSourceSeleccion.Delete()
        txtMotivosNoCobranza.Text = ""
        ActualizarGrillaDatosMotivosNoCobranza()
        ImgBAgregarMotivosNoCobranza.Enabled = True
        ImgBCancelarMotivosNoCobranza.Enabled = False
        ImgBBorrarMotivosNoCobranza.Enabled = False
        ImgBGuardarMotivosNoCobranza.Enabled = False
        ImgBModificarMotivosNoCobranza.Enabled = False
        ImgBEliminarMotivosNoCobranza.Enabled = False
        labelMessageMotivosNoCobranza.Text = "El Motivo de No Cobranza ha sido eliminado exitosamente"
    End Sub

End Class