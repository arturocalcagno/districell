Imports System.Data.SqlClient
Imports System.Xml

Public Class Personal
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'BindDropDownList()
            'BindTitles()
            'Imagetitlebind()
        End If
    End Sub

    Private Sub Imagetitlebind()
        SqlDataSourceDatosIconos.SelectCommand = "SELECT * FROM IconosCaminantes"
        DropDownListIcono.DataTextField = "idIconoCaminante"
        DropDownListIcono.DataValueField = "IconoCaminante"
        DropDownListIcono.DataBind()
        If DropDownListIcono.Items.Count > 1 Then
            For Each li As ListItem In DropDownListIcono.Items
                li.Attributes.Add("title", "~/Images/Icons/" + li.Value)
            Next
        End If
    End Sub

    Protected Sub BindTitles()
        If DropDownListIcono IsNot Nothing Then
            For Each li As ListItem In DropDownListIcono.Items
                ' setting text value of item as tooltip
                li.Attributes("title") = "~/Images/Icons/" & li.Value
            Next
        End If
    End Sub

    Protected Sub BindDropDownList()
        Dim con As New SqlConnection("Data Source=190.15.194.95,14567;Initial Catalog=Districell;Persist Security Info=True;User ID=admin09;Password=Distri#2017;Connection Timeout=360000000")
        con.Open()
        Dim cmd As New SqlCommand("SELECT * FROM IconosCaminantes", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet()
        da.Fill(ds)
        DropDownListIcono.DataTextField = "idIconoCaminante"
        DropDownListIcono.DataValueField = "IconoCaminante"
        DropDownListIcono.DataSource = ds
        DropDownListIcono.DataBind()
        con.Close()
    End Sub


    Private Sub ActualizarGrillaDatosPersonal()
        SqlDataSourceDatosPersonal.SelectCommand = "Select * FROM Vista_Personal ORDER BY Codigo"
        GridViewDatosPersonal.DataBind()
    End Sub

    Protected Sub ImgBAgregarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarPersonal.Click
        If DropDownListCategoria.Items.Count = 0 Then
            labelMessagePersonal.Text = "Debe ingresar Categorías de Personal"
            Exit Sub
        End If
        'Dim dv As DataView
        hidemodificarPersonal.Value = False
        AFUploader.Enabled = True
        PanelABMPersonal.Enabled = True
        ImgBAgregarPersonal.Enabled = False
        ImgBCancelarPersonal.Enabled = True
        ImgBGuardarPersonal.Enabled = True
        ImgBModificarPersonal.Enabled = False
        ImgBBorrarPersonal.Enabled = True
        ImgBEliminarPersonal.Enabled = False
        BorrarPersonal()
        hideidPersonal.Value = ""
        hideidPersonalCategoria.Value = ""
        hideidTerritorio.Value = ""
    End Sub

    Private Sub BorrarPersonal()
        labelMessagePersonal.Text = ""
        txtCodigo.Text = ""
        txtApellido.Text = ""
        txtNombre.Text = ""
        DropDownListCategoria.SelectedIndex = -1
        DropDownListCategoria.Text = "Seleccionar"
        DropDownListTerritorio.SelectedIndex = -1
        DropDownListTerritorio.Text = "Seleccionar"
        imgPersonal.ImageUrl = "~/Images/Icons/chofer.png"
        hidefoto.Value = ""
        txtFechaNacimiento.Text = ""
        txtDocumento.Text = ""
        txtCUIT.Text = ""
        txtDomicilio.Text = ""
        txtLocalidad.Text = ""
        txtProvincia.Text = ""
        txtEmail.Text = ""
        txtTelefono.Text = "0"
        txtCelular.Text = "0"
        txtFechaIngreso.Text = ""
        txtFechaEgreso.Text = ""
    End Sub

    Protected Sub ImgBTodosApellido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosApellido.Click
        txt_BuscarApellido.Text = ""
        txtTotalConsultaApellido.Text = ""
        ActualizarGrillaDatosPersonal()
    End Sub

    Protected Sub GridViewDatosPersonal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosPersonal.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosPersonal.SelectedValue
        hidefoto.Value = ""
        PanelABMPersonal.Enabled = False
        CompletarTabPersonal(hideidPersonal.Value)
    End Sub

    Private Sub CompletarTabPersonal(ByVal idFila As String)
        Dim fechaIngreso As DateTime
        Dim fechaNacimiento As DateTime
        Dim fechaEgreso As DateTime
        Dim icono As String
        hideEgreso.Value = False
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Personal WHERE idPersonal = '" + CStr(idFila) + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtCodigo.Text = dr("Codigo").ToString
            txtApellido.Text = dr("Apellido").ToString
            txtNombre.Text = dr("Nombre").ToString
            If dr("Nacimiento").ToString <> "" Then
                fechaNacimiento = FormatDateTime(dr("Nacimiento").ToString, DateFormat.ShortDate)
                If fechaNacimiento.Year <> 1900 Then
                    txtFechaNacimiento.Text = fechaNacimiento.ToString("dd/MM/yyyy")
                Else
                    txtFechaNacimiento.Text = ""
                End If
            Else
                txtFechaNacimiento.Text = ""
            End If
            'Posicionar categoria y funcion
            hideidPersonalCategoria.Value = dr("idPersonalCategoria").ToString
            DropDownListCategoria.SelectedIndex = DropDownListCategoria.Items.IndexOf(DropDownListCategoria.Items.FindByValue(hideidPersonalCategoria.Value))
            DropDownListCategoria.Enabled = True
            'Icono
            If hideidPersonalCategoria.Value = 1 Then
                icono = dr("Icono").ToString
                DropDownListIcono.SelectedIndex = DropDownListIcono.Items.IndexOf(DropDownListIcono.Items.FindByValue(icono))
                DropDownListIcono.Enabled = True
            Else
                DropDownListIcono.Enabled = False
            End If
            'Posicionar territorio
            hideidTerritorio.Value = dr("idTerritorio").ToString
            If hideidTerritorio.Value <> "" Then
                DropDownListTerritorio.SelectedIndex = DropDownListTerritorio.Items.IndexOf(DropDownListTerritorio.Items.FindByValue(hideidTerritorio.Value))
            Else
                DropDownListTerritorio.SelectedIndex = -1
            End If
            txtDocumento.Text = dr("Documento").ToString
            txtCUIT.Text = dr("CUIT").ToString
            txtDomicilio.Text = dr("Domicilio").ToString
            txtLocalidad.Text = dr("Localidad").ToString
            txtProvincia.Text = dr("Provincia").ToString
            txtPais.Text = dr("Pais").ToString
            txtEmail.Text = dr("Email").ToString
            txtTelefono.Text = dr("Telefono").ToString
            txtCelular.Text = dr("Celular").ToString
            If dr("Ingreso").ToString <> "" Then
                fechaIngreso = FormatDateTime(dr("Ingreso").ToString, DateFormat.ShortDate)
                txtFechaIngreso.Text = fechaIngreso.ToString("dd/MM/yyyy")
                If dr("Egreso").ToString <> "" Then
                    fechaEgreso = FormatDateTime(dr("Egreso").ToString, DateFormat.ShortDate)
                    If fechaEgreso.Year <> 1900 Then
                        txtFechaEgreso.Text = fechaEgreso.ToString("dd/MM/yyyy")
                        hideEgreso.Value = True
                    Else
                        txtFechaEgreso.Text = ""
                    End If
                End If
            End If
            'Verificamos si tiene una foto ingresada
            SqlDataSourceSeleccion1.SelectCommand = "SELECT Foto FROM Personal WHERE idPersonal = '" + CStr(idFila) + "' "
            Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv1.Table.Rows.Count > 0 Then
                For Each dr1 As DataRow In dv1.Table.Rows
                    If dr1("Foto").ToString IsNot DBNull.Value And dr1("Foto").ToString <> "" Then
                        hidefoto.Value = dr1("Foto").ToString
                        imgPersonal.ImageUrl = "data:image/png;base64," + hidefoto.Value
                        imgPersonal.Visible = True
                        IBEliminarFoto.Enabled = True
                    Else
                        imgPersonal.ImageUrl = "~/Images/Icons/chofer.png"
                        IBEliminarFoto.Enabled = False
                    End If
                Next
            Else
                imgPersonal.ImageUrl = "~/Images/Icons/chofer.png"
                IBEliminarFoto.Enabled = False
            End If
        Next
        labelMessagePersonal.Text = ""
        ImgBAgregarPersonal.Enabled = True
        ImgBCancelarPersonal.Enabled = False
        ImgBGuardarPersonal.Enabled = False
        ImgBModificarPersonal.Enabled = True
        ImgBBorrarPersonal.Enabled = False
        ImgBEliminarPersonal.Enabled = True
    End Sub

    Protected Sub SubirFoto()
        Dim fileOk As Boolean = False
        Dim fileExtension As String = ""
        'Dim fileuploadreceive1 As String = AFUploader.PostedFile.FileName
        Try
            fileExtension = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
            If fileExtension = ".jpg" Or fileExtension = ".gif" Or fileExtension = ".bmp" Then
                'Significa que estoy impotando datos entonces sigo
                fileOk = True
            End If
            If fileOk = True Then
                hidefoto.Value = Convert.ToBase64String(AFUploader.FileBytes, 0, AFUploader.FileBytes.Length)
                imgPersonal.ImageUrl = "data:image/png;base64," + hidefoto.Value
                imgPersonal.Visible = True
                IBEliminarFoto.Enabled = True
            Else
                labelMessagePersonal.Text = "Error, solamente se aceptan archivos .jpg .gif y .bmp"
                IBEliminarFoto.Enabled = False
            End If
        Catch ex As Exception
            labelMessagePersonal.Text = ex.ToString
        End Try
    End Sub

    Protected Sub ImgBBuscarApellido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarApellido.Click
        SqlDataSourceDatosPersonal.SelectCommand = "SELECT * FROM Vista_Personal WHERE Apellido like '%" + CStr(txt_BuscarApellido.Text) + "%' "
        GridViewDatosPersonal.DataBind()
        txtTotalConsultaApellido.Text = GridViewDatosPersonal.Rows.Count.ToString
        ImgBAgregarPersonal.Enabled = True
        ImgBCancelarPersonal.Enabled = False
        ImgBGuardarPersonal.Enabled = False
        ImgBModificarPersonal.Enabled = False
        ImgBBorrarPersonal.Enabled = False
        ImgBEliminarPersonal.Enabled = False
    End Sub

    Protected Sub ImgBCancelarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarPersonal.Click
        PanelABMPersonal.Enabled = False
        ImgBAgregarPersonal.Enabled = True
        ImgBCancelarPersonal.Enabled = False
        ImgBGuardarPersonal.Enabled = False
        ImgBModificarPersonal.Enabled = False
        ImgBBorrarPersonal.Enabled = False
        ImgBEliminarPersonal.Enabled = False
    End Sub

    Protected Sub ImgBGuardarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarPersonal.Click
        Dim existe As Boolean = False
        labelMessagePersonal.Text = ""
        'Dim dv As DataView
        If Page.IsValid Then
            If txtCodigo.Text.ToString = "" Then
                labelMessagePersonal.Text = "Ingrese el Código"
                Exit Sub
            End If
            If txtFechaIngreso.Text = "" Or txtFechaIngreso.Text = " " Then
                labelMessagePersonal.Text = "Seleccione la Fecha de Ingreso"
                Exit Sub
            End If
            If txtApellido.Text.ToString = "" Then
                labelMessagePersonal.Text = "Ingrese el Apellido"
                Exit Sub
            End If
            If txtNombre.Text.ToString = "" Then
                labelMessagePersonal.Text = "Ingrese el Nombre"
                Exit Sub
            End If
            If hideidPersonalCategoria.Value = "" Then
                labelMessagePersonal.Text = "Ingrese la Categoría"
                Exit Sub
            End If
            If txtTelefono.Text = "" Then
                labelMessagePersonal.Text = "Ingrese el Teléfono"
                Exit Sub
            End If
            If txtCelular.Text = "" Then
                labelMessagePersonal.Text = "Ingrese el Celular"
                Exit Sub
            End If
            If txtFechaEgreso.Text <> "" And txtFechaEgreso.Text <> " " Then
                'Valido si es mayor a la fecha de ingreso
                If CDate(txtFechaEgreso.Text.ToString) < CDate(txtFechaIngreso.Text.ToString) Then
                    labelMessagePersonal.Text = "La Fecha de Egreso no puede ser menor que la de Ingreso"
                    Exit Sub
                End If
            End If
            'Finalmente guardamos
            If hidemodificarPersonal.Value = True Then
                ActualizarPersonal()
            Else
                AgregarPersonal()
            End If
            'Verificamos si la Categoría es Caminante para agregar el saldo inicial de Sellout
            If DropDownListCategoria.SelectedItem.Text = "Caminante" Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM SelloutSaldosInicialesCaminantes WHERE idPersonal = '" + hideidPersonal.Value + "'"
                Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count = 0 Then
                    'Agregamos los valores en la tabla con datos = 0
                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutSaldosInicialesCaminantes (idPersonal, ADepositar, SaldoOK, SinDistribuir) VALUES ('" + hideidPersonal.Value + "','0','0','0')"
                    SqlDataSourceSeleccion1.Insert()
                End If
            End If
        End If
        'Reconfiguramos los controles
        PanelABMPersonal.Enabled = False
        AFUploader.Enabled = False
        ImgBAgregarPersonal.Enabled = True
        ImgBCancelarPersonal.Enabled = False
        ImgBGuardarPersonal.Enabled = False
        If hidemodificarPersonal.Value = True Then
            ImgBModificarPersonal.Enabled = True
        Else
            ImgBModificarPersonal.Enabled = False
        End If
        ImgBBorrarPersonal.Enabled = False
        ImgBEliminarPersonal.Enabled = False
        'Actualizamos las grillas
        ActualizarGrillaDatosPersonal()
    End Sub

    Private Sub ActualizarPersonal()
        Dim actual As String = ""
        Dim fechaIngreso As String = ""
        Dim fechaEgreso As String = ""
        Dim fechaNacimiento As String = ""
        Dim dv As DataView
        fechaIngreso = CDate(txtFechaIngreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Day.ToString
        If txtFechaEgreso.Text <> "" And txtFechaEgreso.Text <> " " Then
            fechaEgreso = CDate(txtFechaEgreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaEgreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaEgreso.Text.ToString).Day.ToString
        End If
        If txtFechaNacimiento.Text <> "" Then
            fechaNacimiento = CDate(txtFechaNacimiento.Text.ToString).Year.ToString + "-" + CDate(txtFechaNacimiento.Text.ToString).Month.ToString + "-" + CDate(txtFechaNacimiento.Text.ToString).Day.ToString
        End If
        'Primero verificamos que el Legajo no exista (si se modificó el valor que no haya otro igual)
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Codigo = '" + txtCodigo.Text + "' AND idPersonal <> '" + CStr(hideidPersonal.Value) + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El Código seleccionado pertenece a otra persona, no se modificará"
            Exit Sub
        End If
        'Luego verifico que el documento no pertenezca a otra persona
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Documento = '" + txtDocumento.Text + "' AND idPersonal <> '" + CStr(hideidPersonal.Value) + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El Documento seleccionado pertenece a otra persona, no se modificará"
            Exit Sub
        End If
        'Analizar qué pasa si actualizamos el lugar o régimen de trabajo para el armado del Roster
        actual = "Codigo='" + txtCodigo.Text + "',"
        actual = actual + "Apellido='" + txtApellido.Text + "',"
        actual = actual + "Nombre='" + txtNombre.Text + "',"
        If fechaNacimiento <> "NULL" And fechaNacimiento <> "" Then
            actual = actual + "Nacimiento='" + fechaNacimiento + "',"
        Else
            actual = actual + "Nacimiento='',"
        End If
        actual = actual + "idPersonalCategoria='" + hideidPersonalCategoria.Value + "',"
        'Vemos si tiene un territorio asociado
        If hideidTerritorio.Value <> "" Then
            If hideidTerritorio.Value = "Seleccionar" Then
                actual = actual + "idTerritorio='',"
            Else
                actual = actual + "idTerritorio='" + hideidTerritorio.Value + "',"
            End If
        End If
        actual = actual + "Documento='" + txtDocumento.Text + "',"
        actual = actual + "CUIT='" + txtCUIT.Text + "',"
        actual = actual + "Domicilio='" + txtDomicilio.Text + "',"
        actual = actual + "Localidad='" + txtLocalidad.Text + "',"
        actual = actual + "Provincia='" + txtProvincia.Text + "',"
        actual = actual + "Pais='" + txtPais.Text + "',"
        actual = actual + "Email='" + txtEmail.Text + "',"
        actual = actual + "Telefono='" + txtTelefono.Text + "',"
        actual = actual + "Celular='" + txtCelular.Text + "',"
        actual = actual + "Ingreso='" + fechaIngreso + "',"
        If fechaEgreso <> "NULL" And fechaEgreso <> "" Then
            actual = actual + "Egreso='" + fechaEgreso + "',"
        Else
            actual = actual + "Egreso='',"
        End If
        'Vemos si hay una imagen ingresada
        If hidefoto.Value <> "" Then
            actual = actual + "Foto='" + hidefoto.Value + "',"
        Else
            actual = actual + "Foto='',"
        End If
        'Icono para mapa
        If hideidPersonalCategoria.Value = 1 Then
            actual = actual + "Icono='" + DropDownListIcono.SelectedValue.ToString + "'"
        Else
            actual = actual + "Icono='NULL'"
        End If

        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Personal SET " + CStr(actual) + " WHERE idPersonal = '" + CStr(hideidPersonal.Value) + "'"
        SqlDataSourceSeleccion.Update()
        'Si la categoría cambió de supervisor a caminante tenemos que agregar el saldo inicial
        'Si falta algún caminante en la tabla lo agrego directamente
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE idPersonal NOT IN (SELECT idPersonal FROM SelloutSaldosInicialesCaminantes) AND idPersonalCategoria = '1' ORDER BY idPersonal"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            'Tengo que agregar
            For Each dr As DataRow In dv.Table.Rows
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutSaldosInicialesCaminantes (idPersonal, ADepositar, SaldoOk, SinDistribuir) VALUES ('" + dr("idPersonal").ToString + "', '0', '0', '0')"
                SqlDataSourceSeleccion1.Insert()
            Next
        End If
    End Sub

    Private Sub AgregarPersonal()
        Dim campos As String
        Dim datos As String
        Dim fechaIngreso As String = ""
        Dim fechaEgreso As String = ""
        Dim fechaNacimiento As String = ""
        'Primero verificamos que el Legajo no exista
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Codigo = '" + txtCodigo.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El Código seleccionado ya existe, no se agregará"
            Exit Sub
        End If
        'Luego verificamos que el Apellido y Nombre no coincidan
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Apellido = '" + txtApellido.Text + "' AND Nombre = '" + txtNombre.Text + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El Apellido y Nombre ya existen, no se agregará"
            Exit Sub
        End If
        'Luego verificamos que el Documento no exista
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Documento = '" + txtDocumento.Text + "' "
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El Documento ingresado ya existe, no se agregará"
            Exit Sub
        End If
        fechaIngreso = CDate(txtFechaIngreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Day.ToString
        If txtFechaEgreso.Text <> "" And txtFechaEgreso.Text <> " " Then
            fechaEgreso = CDate(txtFechaEgreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaEgreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaEgreso.Text.ToString).Day.ToString
        End If
        If txtFechaNacimiento.Text <> "" Then
            fechaNacimiento = CDate(txtFechaNacimiento.Text.ToString).Year.ToString + "-" + CDate(txtFechaNacimiento.Text.ToString).Month.ToString + "-" + CDate(txtFechaNacimiento.Text.ToString).Day.ToString
        End If
        campos = "Codigo, Apellido, Nombre, Nacimiento, "
        campos = campos + "idPersonalCategoria, Documento, CUIT, Domicilio, Localidad, Provincia, Pais, "
        campos = campos + "Email, Telefono, Celular, Ingreso, Egreso, Foto"
        datos = " '" + txtCodigo.Text + "', '" + txtApellido.Text + "', '" + txtNombre.Text + "', '"
        datos = datos + fechaNacimiento + "', '"
        datos = datos + hideidPersonalCategoria.Value + "', '" + txtDocumento.Text + "', '" + txtCUIT.Text + "', '"
        datos = datos + txtDomicilio.Text + "', '" + txtLocalidad.Text + "', '" + txtProvincia.Text + "', '" + txtPais.Text + "', '"
        datos = datos + txtEmail.Text + "', '" + txtTelefono.Text + "', '" + txtCelular.Text + "', '"
        datos = datos + fechaIngreso + "', '" + fechaEgreso + "', '" + hidefoto.Value + "'"
        If hideidTerritorio.Value <> "" Then
            campos = campos + ", idTerritorio"
            datos = datos + ", '" + hideidTerritorio.Value + "'"
        End If
        'Icono para mapa
        If hideidPersonalCategoria.Value = 1 Then
            campos = campos + ", Icono"
            datos = datos + ", '" + DropDownListIcono.SelectedValue.ToString + "'"
        Else
            campos = campos + ", Icono"
            datos = datos + ", 'NULL'"
        End If
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Personal (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Codigo = '" + txtCodigo.Text + "' "
        Dim dv1 As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr1 As DataRow In dv1.Table.Rows
            hideidPersonal.Value = dr1("idPersonal").ToString
        Next
        'Si la categoría es Caminante tenemos que agregar los saldos iniciales
        If hideidPersonalCategoria.Value = "1" Then
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutSaldosInicialesCaminantes (idPersonal, ADepositar, SaldoOk, SinDistribuir) VALUES ('" + hideidPersonal.Value + "', '0', '0', '0')"
            SqlDataSourceSeleccion.Insert()
        End If
    End Sub

    Protected Sub ImgBModificarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarPersonal.Click
        hidemodificarPersonal.Value = True
        PanelABMPersonal.Enabled = True
        AFUploader.Enabled = True
        ImgBAgregarPersonal.Enabled = False
        ImgBCancelarPersonal.Enabled = True
        ImgBGuardarPersonal.Enabled = True
        ImgBModificarPersonal.Enabled = False
        ImgBBorrarPersonal.Enabled = False
        ImgBEliminarPersonal.Enabled = False
    End Sub

    Protected Sub ImgBBorrarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarPersonal.Click
        BorrarPersonal()
    End Sub

    Protected Sub ImgBEliminarPersonal_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarPersonal.Click
        Dim dv As DataView
        'Luego verificamos también si tiene historial de remitos asociados si es Caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPersonal = '" + hideidPersonal.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El personal registra Remitos asociados, no se puede eliminar"
            Exit Sub
        End If
        'Verificamos si no hay asociación entre Supervisor y Caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idSupervisorCaminante FROM SupervisoresCaminantes WHERE idSupervisor = '" + hideidPersonal.Value + "' OR idCaminante = '" + hideidPersonal.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePersonal.Text = "El personal registra asociación Supervisor-Caminante, no se puede eliminar"
            Exit Sub
        End If
        'Finalmente eliminamos el personal
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Personal WHERE idPersonal = " + CStr(hideidPersonal.Value)
        SqlDataSourceSeleccion.Delete()
        'Actualizamos las grillas
        BorrarPersonal()
        ActualizarGrillaDatosPersonal()
    End Sub

    Protected Sub IBAgregarFoto_Click(sender As Object, e As ImageClickEventArgs) Handles IBAgregarFoto.Click
        MostrarFoto()
    End Sub

    Private Sub MostrarFoto()
        Dim fileExtension As String = ""
        Dim fileOk As Boolean = False
        labelMessagePersonal.Text = ""
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    fileExtension = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If fileExtension = ".jpg" Or fileExtension = ".gif" Or fileExtension = ".bmp" Then
                        'Significa que estoy impotando datos entonces sigo
                        fileOk = True
                    End If
                End If
                If fileOk = True Then
                    hidefoto.Value = Convert.ToBase64String(AFUploader.FileBytes, 0, AFUploader.FileBytes.Length)
                    imgPersonal.ImageUrl = "data:image/png;base64," + hidefoto.Value
                    imgPersonal.Visible = True
                    IBEliminarFoto.Enabled = True
                Else
                    labelMessagePersonal.Text = "Error, solamente se aceptan archivos .jpg .gif y .bmp"
                    IBEliminarFoto.Enabled = False
                End If
            Catch ex As Exception
                labelMessagePersonal.Text = ex.ToString
            End Try

        End If
    End Sub

    Protected Sub IBEliminarFoto_Click(sender As Object, e As ImageClickEventArgs) Handles IBEliminarFoto.Click
        imgPersonal.ImageUrl = "~/Images/Icons/chofer.png"
        hidefoto.Value = ""
    End Sub

    Protected Sub DropDownListCategoria_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCategoria.SelectedIndexChanged
        hideidPersonalCategoria.Value = DropDownListCategoria.SelectedValue
        If hideidPersonalCategoria.Value = 1 Then
            DropDownListIcono.Enabled = True
        Else
            DropDownListIcono.Enabled = False
        End If
    End Sub

    Protected Sub DropDownListTerritorio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListTerritorio.SelectedIndexChanged
        hideidTerritorio.Value = DropDownListTerritorio.SelectedValue
    End Sub

    Protected Sub DropDownListIcono_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListIcono.SelectedIndexChanged
        BindTitles()
    End Sub
End Class