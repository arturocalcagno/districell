Public Class RegistroUsuarios
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBAgregarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarUsuario.Click
        'Estamos agregando un usuario nuevo, entonces limpiamos los datos ingresados
        hideidUsuario.Value = ""
        hideidRol.Value = ""
        hidepwd.Value = ""
        hidemodificarUsuario.Value = False
        txtUsuario.Text = ""
        txtDescripcion.Text = ""
        txtEmailUsuario.Text = ""
        txtPwd1.Text = ""
        txtPwd2.Text = ""
        ImgBCancelarUsuario.Enabled = True
        ImgBGuardarUsuario.Enabled = True
        ImgBModificarUsuario.Enabled = False
        txtUsuario.Enabled = True
        txtEstadoUsuario.Text = "Activo"
        rbDesbloquearUsuario.Checked = True
        rbBloquearUsuario.Checked = False
        'Tenemos que destildar todos los roles para lo cual cargamos nuevamente la grilla
        ToggleCheckState(False, GridViewDatosRoles)
        PanelABMUsuarios.Enabled = True
    End Sub

    Private Sub ChequearGrillaRoles()
        Dim i As Integer
        Dim row As GridViewRow
        Dim rol As String
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosRoles.Rows.Count - 1
            row = GridViewDatosRoles.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                rol = GridViewDatosRoles.DataKeys(row.RowIndex).Value.ToString
                ch = row.FindControl("chkSeleccion")
                If hideidRol.Value = rol.ToString Then
                    ch.Checked = True
                End If
            End If
        Next i
    End Sub

    Protected Sub ImgBGuardarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarUsuario.Click
        Dim i As Integer, j As Integer
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim dv As DataView
        'Dim campos As String = "Usuario, Apellido, Nombre, Hombre, Domicilio, Provincia, Pais, Nacimiento, Documento, Telefono1, Telefono2"
        'Dim datos As String = ""
        Dim newUser As MembershipUser
        Dim userid As String = ""
        Dim rolid As String = ""
        If Page.IsValid Then
            'Verificamos que se haya seleccionado al menos un rol
            j = 0
            For i = 0 To GridViewDatosRoles.Rows.Count - 1
                row = GridViewDatosRoles.Rows(i)
                If row.RowType = DataControlRowType.DataRow Then
                    ch = row.FindControl("chkSeleccion")
                    If ch.Checked = True Then
                        j = j + 1
                    End If
                End If
            Next i
            If j = 0 Then
                labelMessageUsuario.Text = "Seleccione al menos un Rol"
                Exit Sub
            End If
            If txtPwd1.Text = "" Or txtPwd1.Text = " " Or txtPwd2.Text = "" Or txtPwd2.Text = " " Then
                labelMessageUsuario.Text = "Las Contraseñas no pueden estar vacías"
                Exit Sub
            End If
            'Verificamos que la contraseña y su repetición coincidan
            If txtPwd2.Text <> txtPwd1.Text Then
                labelMessageUsuario.Text = "Las Contraseñas ingresadas no coinciden"
                Exit Sub
            End If
            'Verificamos que el usuario no exista en la base de datos
            If hidemodificarUsuario.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Usuarios WHERE Usuario = '" + txtUsuario.Text + "' OR Email = '" + txtEmailUsuario.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Usuarios WHERE (Usuario = '" + txtUsuario.Text + "' OR Email = '" + txtEmailUsuario.Text + "') AND UserId <> '" + hideidUsuario.Value + "'"
            End If
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageUsuario.Text = "Existe un usuario registrado con el mismo nombre o email"
                Exit Sub
            End If
            If hidemodificarUsuario.Value = False Then
                'Finalmente guardamos
                Dim status As MembershipCreateStatus
                Try
                    newUser = Membership.CreateUser(txtUsuario.Text, txtPwd1.Text, txtEmailUsuario.Text, "hola", "hola", True, status)
                    If newUser Is Nothing Then
                        labelMessageUsuario.Text = GetErrorMessage(status)
                        Exit Sub
                    End If
                    newUser.Comment = txtDescripcion.Text
                    Membership.UpdateUser(newUser)
                Catch ex As Exception
                    labelMessageUsuario.Text = "Ocurrión una excepción creando el usuario."
                    Exit Sub
                End Try
            Else
                Try
                    newUser = Membership.GetUser(txtUsuario.Text)
                    newUser.Email = txtEmailUsuario.Text
                    newUser.Comment = txtDescripcion.Text
                    If hidepwd.Value <> txtPwd1.Text Then
                        newUser.ChangePassword(hidepwd.Value, txtPwd1.Text)
                    End If
                    Membership.UpdateUser(newUser)
                    'Falta actualización contraseña y verificar desbloqueo
                    If rbDesbloquearUsuario.Checked = True Then
                        newUser.UnlockUser()
                    End If
                    If rbBloquearUsuario.Checked = True And txtEstadoUsuario.Text = "Desbloqueado" Then
                        'Lo bloqueamos manualmente
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE aspnet_Membership SET IsLockedOut = 'True' WHERE Email = '" + txtEmailUsuario.Text.ToString + "'"
                        SqlDataSourceSeleccion.Update()
                    End If
                    If rbDesbloquearUsuario.Checked = True And txtEstadoUsuario.Text = "Bloqueado" Then
                        'Lo desbloqueamos manualmente
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE aspnet_Membership SET IsLockedOut = 'False' WHERE Email = '" + txtEmailUsuario.Text.ToString + "'"
                        SqlDataSourceSeleccion.Update()
                    End If
                Catch ex As Exception
                    labelMessageUsuario.Text = "Ocurrión una excepción modificando el usuario."
                    Exit Sub
                End Try
            End If
            'Actualizamos los roles
            'Dim usuarios(0) As String
            'usuarios(0) = txtUsuario.Text.ToString
            Dim usuario As String = txtUsuario.Text.ToString
            SqlDataSourceSeleccion.SelectCommand = "SELECT UserId FROM aspnet_Users WHERE UserName = '" + usuario + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                userid = dr("UserId").ToString
            Next
            Dim rol As String = ""
            For i = 0 To GridViewDatosRoles.Rows.Count - 1
                row = GridViewDatosRoles.Rows(i)
                If row.RowType = DataControlRowType.DataRow Then
                    ch = row.FindControl("chkSeleccion")
                    rol = GridViewDatosRoles.DataKeys(row.RowIndex).Value.ToString
                    SqlDataSourceSeleccion.SelectCommand = "SELECT RoleId FROM aspnet_Roles WHERE RoleName = '" + rol + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        rolid = dr("RoleId").ToString
                    Next
                    If ch.Checked = True Then
                        'Agregamos el rol al usuario si no lo tiene
                        SqlDataSourceSeleccion.SelectCommand = "SELECT * from Vista_UsuariosRoles WHERE Usuario = '" + usuario + "' AND RoleName = '" + rol + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count = 0 Then
                            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO aspnet_UsersInRoles (UserId, RoleId) VALUES ('" + userid + "', '" + rolid + "')"
                            SqlDataSourceSeleccion.Insert()
                        End If
                        'If Roles.IsUserInRole(usuario, rol) = False Then
                        '    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO aspnet_UsersInRoles (UserId, RoleId) VALUES ('" + userid + "', '" + rolid + "')"
                        '    SqlDataSourceSeleccion.Insert()
                        '    'Roles.AddUserToRole(usuario, rol)
                        'End If
                    Else
                        'Quitamos el rol al usuario
                        'If Roles.IsUserInRole(txtUsuario.Text, GridViewDatosRoles.DataKeys(row.RowIndex).Value.ToString) = True Then
                        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM aspnet_UsersInRoles WHERE UserId = '" + userid + "' AND RoleId = '" + rolid + "'"
                        SqlDataSourceSeleccion.Delete()
                        'Roles.RemoveUserFromRole(txtUsuario.Text, GridViewDatosRoles.DataKeys(row.RowIndex).Value.ToString)
                        'End If
                    End If
                End If
            Next i
            'Actualizamos la grilla de usuarios
            ActualizarGrillaUsuarios()
            PanelABMUsuarios.Enabled = False
            ImgBAgregarUsuario.Enabled = True
            ImgBCancelarUsuario.Enabled = False
            ImgBGuardarUsuario.Enabled = False
            ImgBModificarUsuario.Enabled = False
            labelMessageUsuario.Text = "El Usuario ha sido registrado/actualizado exitosamente."
        Else
            labelMessageUsuario.Text = "Revise las opciones indicadas"
        End If
    End Sub

    Private Sub ActualizarGrillaUsuarios()
        SqlDataSourceDatosUsuarios.SelectCommand = "SELECT * FROM Vista_Usuarios ORDER BY Usuario"
        GridViewDatosUsuarios.DataBind()
    End Sub

    Protected Sub ImgBCancelarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarUsuario.Click
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = False
        PanelABMUsuarios.Enabled = False
    End Sub

    Public Function GetErrorMessage(status As MembershipCreateStatus) As String
        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "El usuario ingresado existe. Ingrese uno diferente."

            Case MembershipCreateStatus.DuplicateEmail
                Return "El email ingresado existe. Ingrese uno diferente."

            Case MembershipCreateStatus.InvalidPassword
                Return "La contraseña ingresada no es válida."

            Case MembershipCreateStatus.InvalidEmail
                Return "La dirección de email provista es inválida. Ingrese otra."

            Case MembershipCreateStatus.InvalidAnswer
                Return "La respuesta ingresada no corresponde a la Contraseña. Pruebe nuevamente."

            Case MembershipCreateStatus.InvalidQuestion
                Return "La pregunta ingresada no corresponde a la Contraseña. Pruebe nuevamente."

            Case MembershipCreateStatus.InvalidUserName
                Return "El usuario ingresado no es válid. Pruebe nuevamente."

            Case MembershipCreateStatus.ProviderError
                Return "El autenticador regresó un error. Intente nuevamente. Si el problema persiste contacte al Administrador."

            Case MembershipCreateStatus.UserRejected
                Return "Se canceló la creación del usuario. Intente nuevamente. Si el problema persiste contacte al Administrador."

            Case Else
                Return "Ocurrió un error desconocido. Verifique su operación y reintente. Si el problema persiste contacte al Administrador."
        End Select
    End Function

    Protected Sub GridViewDatosUsuarios_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosUsuarios.SelectedIndexChanged
        Dim dv As DataView
        labelMessageUsuario.Text = ""
        PanelABMUsuarios.Enabled = False
        hideidUsuario.Value = GridViewDatosUsuarios.SelectedValue.ToString
        ToggleCheckState(False, GridViewDatosRoles)
        'Cargamos los datos del usuario
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Usuarios WHERE UserId = '" + hideidUsuario.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtUsuario.Text = dr("Usuario").ToString
            txtDescripcion.Text = dr("Descripcion").ToString
            txtEmailUsuario.Text = dr("Email").ToString
            hidepwd.Value = dr("Password").ToString
            txtPwd1.Attributes.Add("Value", hidepwd.Value.ToString)
            txtPwd2.Attributes.Add("Value", hidepwd.Value.ToString)
            If dr("Bloqueado").ToString = "NO" Then
                txtEstadoUsuario.Text = "Desbloqueado"
                rbDesbloquearUsuario.Checked = True
                rbBloquearUsuario.Checked = False
            Else
                txtEstadoUsuario.Text = "Bloqueado"
                rbBloquearUsuario.Checked = True
                rbDesbloquearUsuario.Checked = False
            End If
        Next
        'A continuación chequeamos los roles
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_UsuariosRoles WHERE UserId = '" + hideidUsuario.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidRol.Value = dr("RoleName").ToString
            ChequearGrillaRoles()
        Next
        ImgBAgregarUsuario.Enabled = True
        ImgBCancelarUsuario.Enabled = False
        ImgBGuardarUsuario.Enabled = False
        ImgBModificarUsuario.Enabled = True
    End Sub

    Protected Sub ToggleCheckState(ByVal checkState As Boolean, GridView As System.Web.UI.WebControls.GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkSeleccion")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub ImgBModificarUsuario_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarUsuario.Click
        hidemodificarUsuario.Value = True
        ImgBAgregarUsuario.Enabled = False
        ImgBCancelarUsuario.Enabled = True
        ImgBGuardarUsuario.Enabled = True
        ImgBModificarUsuario.Enabled = False
        txtUsuario.Enabled = False
        rbBloquearUsuario.Enabled = True
        rbDesbloquearUsuario.Enabled = True
        PanelABMUsuarios.Enabled = True
    End Sub

End Class