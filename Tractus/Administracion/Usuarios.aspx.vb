Public Class Usuarios
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarGrillaDatosUsuarios()
        SqlDataSourceDatosUsuarios.SelectCommand = "SELECT * FROM Vista_UsuariosImportacion ORDER BY Aplicacion, Usuario"
        GridViewDatosUsuarios.DataBind()
    End Sub

    Private Sub GuardarUsuario()
        labelMessageUsuario.Text = ""
        If txtUsuario.Text = "" Or txtUsuario.Text = " " Then
            labelMessageUsuario.Text = "Debe ingresar el Usuario"
            Exit Sub
        End If
        If txtPassword.Text = "" Or txtPassword.Text = " " Then
            labelMessageUsuario.Text = "Debe ingresar la Contraseña"
            Exit Sub
        End If
        If rbORGA.Checked = True And hideidCaminante.Value = "" Then
            labelMessageUsuario.Text = "Seleccione el Caminante"
            Exit Sub
        End If
        'Verificamos si el usuario existe
        If hidemodificarUsuario.Value = False Then
            If rbITEC.Checked = True Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT Usuario FROM Usuarios WHERE Aplicacion = 'Itec'"
            Else
                If rbClaroRecargas.Checked = True Then
                    SqlDataSourceSeleccion.SelectCommand = "SELECT Usuario FROM Usuarios WHERE Aplicacion = 'Claro Recargas'"
                Else
                    SqlDataSourceSeleccion.SelectCommand = "SELECT Usuario FROM Usuarios WHERE (Usuario = '" + txtUsuario.Text + "' OR idPersonal = '" + hideidCaminante.Value + "') AND Aplicacion = 'Orga'"
                End If
            End If
        Else
            If rbITEC.Checked = True Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Usuario = '" + txtUsuario.Text + "' AND Aplicacion = 'Itec' AND idUsuario <> '" + hideidUsuario.Value + "'"
            Else
                If rbClaroRecargas.Checked = True Then
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Usuario = '" + txtUsuario.Text + "' AND Aplicacion = 'Claro Recargas' AND idUsuario <> '" + hideidUsuario.Value + "'"
                Else
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Usuario = '" + txtUsuario.Text + "' AND Aplicacion = 'Orga' AND idUsuario <> '" + hideidUsuario.Value + "'"
                End If
            End If
        End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
            labelMessageUsuario.Text = "El Usuario ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
        If hidemodificarUsuario.Value = True Then
            ActualizarUsuario()
            labelMessageUsuario.Text = "El Usuario ha sido actualizado exitosamente"
        Else
            AgregarUsuario()
            labelMessageUsuario.Text = "El Usuario ha sido agregado exitosamente"
        End If
        ImgBAgregarUsuario.Enabled = True
        ImgBBorrarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = False
        ImgBEliminarUsuario.Enabled = False
        PanelABMUsuario.Enabled = False
        ActualizarGrillaDatosUsuarios()
    End Sub

    Private Sub ActualizarUsuario()
        Dim actual As String = ""
        actual = "Usuario='" + txtUsuario.Text + "',"
        actual = actual + "Password='" + txtPassword.Text + "', Observaciones='" + txtObservaciones.Text + "'"
        If rbORGA.Checked = True Then
            actual = actual + ", idPersonal='" + hideidCaminante.Value + "'"
        End If
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Usuarios SET " + CStr(actual) + " WHERE idUsuario = '" + CStr(hideidUsuario.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarUsuario()
        Dim campos As String
        Dim datos As String
        campos = "Aplicacion, Usuario, Password, Observaciones"
        If rbITEC.Checked = True Then
            datos = " 'Itec', '"
        Else
            If rbClaroRecargas.Checked = True Then
                datos = " 'Claro Recargas', '"
            Else
                campos = campos + ", idPersonal"
                datos = " 'Orga', '"
            End If            
        End If
        datos = datos + txtUsuario.Text + "', '" + txtPassword.Text + "', '" + txtObservaciones.Text + "'"
        If rbORGA.Checked = True Then
            datos = datos + ", '" + hideidCaminante.Value + "'"
        End If
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Usuarios (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        If rbITEC.Checked = True Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Aplicacion = 'Itec' AND Usuario = '" + txtUsuario.Text + "' "
        Else
            If rbClaroRecargas.Checked = True Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Aplicacion = 'Claro Recargas' AND Usuario = '" + txtUsuario.Text + "' "
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT idUsuario FROM Usuarios WHERE Aplicacion = 'Orga' AND Usuario = '" + txtUsuario.Text + "' "
            End If
        End If
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidUsuario.Value = dr("idUsuario").ToString
        Next
    End Sub

    Protected Sub ImgBAgregarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarUsuario.Click
        hidemodificarUsuario.Value = False
        hideidUsuario.Value = ""
        txtUsuario.Text = ""
        txtPassword.Text = ""
        If rbITEC.Checked = True Then
            DropDownListCaminantes.SelectedIndex = -1
            hideidCaminante.Value = ""
            DropDownListCaminantes.Enabled = False
        End If
        PanelABMUsuario.Enabled = True
        ImgBAgregarUsuario.Enabled = False
        ImgBCancelarUsuario.Enabled = True
        ImgBGuardarUsuario.Enabled = True
        ImgBBorrarUsuario.Enabled = True
        ImgBEliminarUsuario.Enabled = False
        labelMessageUsuario.Text = ""
    End Sub

    Protected Sub ImgBCancelarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarUsuario.Click
        PanelABMUsuario.Enabled = False
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = False
        ImgBBorrarUsuario.Enabled = False
        ImgBEliminarUsuario.Enabled = False
    End Sub

    Protected Sub ImgBGuardarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarUsuario.Click
        GuardarUsuario()
    End Sub

    Protected Sub ImgBModificarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarUsuario.Click
        hidemodificarUsuario.Value = True
        PanelABMUsuario.Enabled = True
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = False
        ImgBBorrarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = True
        ImgBEliminarUsuario.Enabled = False
    End Sub

    Protected Sub ImgBBorrarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarUsuario.Click
        txtUsuario.Text = ""
        txtPassword.Text = ""
    End Sub

    Protected Sub ImgBEliminarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarUsuario.Click
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Usuarios WHERE idUsuario = '" + hideidUsuario.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosUsuarios()
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBBorrarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = False
        ImgBEliminarUsuario.Enabled = False
        labelMessageUsuario.Text = "El Usuario ha sido eliminado exitosamente"
    End Sub

    Protected Sub GridViewDatosUsuarios_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosUsuarios.SelectedIndexChanged
        hideidUsuario.Value = GridViewDatosUsuarios.SelectedValue
        labelMessageUsuario.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Usuarios WHERE idUsuario = '" + hideidUsuario.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            If dr("Aplicacion").ToString = "Itec" Then
                rbITEC.Checked = True
                rbORGA.Checked = False
                DropDownListCaminantes.Enabled = False
                DropDownListCaminantes.SelectedIndex = -1
                hideidCaminante.Value = ""
            Else
                If dr("Aplicacion").ToString = "Claro Recargas" Then
                    rbITEC.Checked = False
                    rbClaroRecargas.Checked = True
                    rbORGA.Checked = False
                    DropDownListCaminantes.Enabled = False
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidCaminante.Value = ""
                Else
                    rbITEC.Checked = False
                    rbORGA.Checked = True
                    hideidCaminante.Value = dr("idPersonal").ToString
                    If hideidCaminante.Value <> "" And hideidCaminante.Value <> "NULL" Then
                        DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(hideidCaminante.Value))
                    End If
                    DropDownListCaminantes.Enabled = True
                End If                
            End If
            txtUsuario.Text = dr("Usuario").ToString
            txtPassword.Text = dr("Password").ToString
        Next
        PanelABMUsuario.Enabled = False
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = True
        ImgBBorrarUsuario.Enabled = False
        ImgBEliminarUsuario.Enabled = True
    End Sub

    Protected Sub rbORGA_CheckedChanged(sender As Object, e As EventArgs) Handles rbORGA.CheckedChanged
        If rbORGA.Checked = True Then
            rbITEC.Checked = False
            rbClaroRecargas.Checked = False
            DropDownListCaminantes.Enabled = True
            DropDownListCaminantes.SelectedIndex = -1
            hideidCaminante.Value = ""
        End If
    End Sub

    Protected Sub rbITEC_CheckedChanged(sender As Object, e As EventArgs) Handles rbITEC.CheckedChanged
        If rbITEC.Checked = True Then
            rbClaroRecargas.Checked = False
            rbORGA.Checked = False
            DropDownListCaminantes.Enabled = False
            DropDownListCaminantes.SelectedIndex = -1
            hideidCaminante.Value = ""
        End If
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
    End Sub

    Protected Sub rbClaroRecargas_CheckedChanged(sender As Object, e As EventArgs) Handles rbClaroRecargas.CheckedChanged
        If rbClaroRecargas.Checked = True Then
            rbITEC.Checked = False
            rbORGA.Checked = False
            DropDownListCaminantes.Enabled = False
            DropDownListCaminantes.SelectedIndex = -1
            hideidCaminante.Value = ""
        End If
    End Sub
End Class