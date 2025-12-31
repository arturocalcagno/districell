Public Class Bancos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarBancos.Click
        SqlDataSourceDatosBancos.SelectCommand = "SELECT * FROM Vista_Bancos WHERE Banco like '%" + CStr(txtBuscarBanco.Text) + "%' "
        GridViewDatosBancos.DataBind()
        txtTotalConsultaBancos.Text = GridViewDatosBancos.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosBancos.Click
        txtBuscarBanco.Text = ""
        txtTotalConsultaBancos.Text = ""
        ActualizarGrillaDatosBancos()
    End Sub

    Private Sub ActualizarGrillaDatosBancos()
        SqlDataSourceDatosBancos.SelectCommand = "SELECT * FROM Vista_Bancos ORDER BY Editable, Banco"
        GridViewDatosBancos.DataBind()
    End Sub

    Protected Sub GridViewDatosBancos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosBancos.SelectedIndexChanged
        hideidBanco.Value = GridViewDatosBancos.SelectedValue
        labelMessageBancos.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Bancos WHERE idBanco = '" + hideidBanco.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtBanco.Text = dr("Banco").ToString
            hideEditar.Value = dr("Editable").ToString
        Next
        PanelABMBancos.Enabled = False
        ImgBAgregarBanco.Enabled = True
        ImgBCancelarBanco.Enabled = False
        ImgBGuardarBanco.Enabled = False
        If hideEditar.Value = "NO" Then
            ImgBModificarBanco.Enabled = False
            ImgBEliminarBanco.Enabled = False
        Else
            ImgBModificarBanco.Enabled = True
            ImgBEliminarBanco.Enabled = True
        End If
        ImgBBorrarBanco.Enabled = False
    End Sub

    Protected Sub ImgBAgregarBanco_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarBanco.Click
        hidemodificarBanco.Value = False
        hideidBanco.Value = ""
        txtBanco.Text = ""
        txtBanco.Enabled = True
        PanelABMBancos.Enabled = True
        ImgBAgregarBanco.Enabled = False
        ImgBCancelarBanco.Enabled = True
        ImgBGuardarBanco.Enabled = True
        ImgBBorrarBanco.Enabled = True
        ImgBEliminarBanco.Enabled = False
        labelMessageBancos.Text = ""
    End Sub

    Protected Sub ImgBCancelarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarBanco.Click
        PanelABMBancos.Enabled = False
        ImgBAgregarBanco.Enabled = True
        ImgBCancelarBanco.Enabled = False
        ImgBGuardarBanco.Enabled = False
        ImgBModificarBanco.Enabled = False
        ImgBBorrarBanco.Enabled = False
        ImgBEliminarBanco.Enabled = False
    End Sub

    Protected Sub ImgBGuardarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarBanco.Click
        GuardarBancos()
    End Sub

    Private Sub GuardarBancos()
        labelMessageBancos.Text = ""
        If Page.IsValid Then
            If txtBanco.Text = "" Or txtBanco.Text = " " Then
                labelMessageBancos.Text = "Debe ingresar un Banco"
                Exit Sub
            End If
            'Verificamos si el código existe
            If hidemodificarBanco.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT Banco FROM Bancos WHERE Banco = '" + txtBanco.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT Banco FROM Bancos WHERE Banco = '" + txtBanco.Text + "' AND idBanco <> '" + hideidBanco.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageBancos.Text = "El Banco ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarBanco.Value = True Then
                ActualizarBancos()
                labelMessageBancos.Text = "El Banco ha sido actualizado exitosamente"
            Else
                AgregarBancos()
                labelMessageBancos.Text = "El Banco ha sido agregado exitosamente"
            End If
        End If
        ImgBAgregarBanco.Enabled = True
        ImgBBorrarBanco.Enabled = False
        ImgBGuardarBanco.Enabled = False
        ImgBModificarBanco.Enabled = False
        ImgBEliminarBanco.Enabled = False
        PanelABMBancos.Enabled = False
        ActualizarGrillaDatosBancos()
    End Sub

    Private Sub ActualizarBancos()
        Dim actual As String = ""
        actual = "Banco='" + txtBanco.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Bancos SET " + CStr(actual) + " WHERE idBanco = '" + CStr(hideidBanco.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarBancos()
        Dim campos As String
        Dim datos As String
        campos = "Banco, Editable"
        datos = " '" + txtBanco.Text + "', '1'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Bancos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idBanco FROM Bancos WHERE Banco = '" + txtBanco.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidBanco.Value = dr("idBanco").ToString
        Next
    End Sub

    Protected Sub ImgBModificarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarBanco.Click
        hidemodificarBanco.Value = True
        PanelABMBancos.Enabled = True
        txtBanco.Enabled = True
        ImgBAgregarBanco.Enabled = True
        ImgBCancelarBanco.Enabled = False
        ImgBModificarBanco.Enabled = False
        ImgBBorrarBanco.Enabled = False
        ImgBGuardarBanco.Enabled = True
        ImgBEliminarBanco.Enabled = False
    End Sub

    Protected Sub ImgBBorrarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarBanco.Click
        txtBanco.Text = ""
    End Sub

    Protected Sub ImgBEliminarBancos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarBanco.Click
        'Verificamos si el Bancos está asociado a algún Caminante
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idBanco FROM DepositosTickets WHERE idBanco = '" + hideidBanco.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageBancos.Text = "El Banco está asociada a una Depósito, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Bancos WHERE idBanco = '" + hideidBanco.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosBancos()
        ImgBAgregarBanco.Enabled = True
        ImgBCancelarBanco.Enabled = False
        ImgBBorrarBanco.Enabled = False
        ImgBGuardarBanco.Enabled = False
        ImgBModificarBanco.Enabled = False
        ImgBEliminarBanco.Enabled = False
        labelMessageBancos.Text = "El Banco ha sido eliminado exitosamente"
    End Sub

End Class