Public Class Productos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarProducto.Click
        SqlDataSourceDatosProducto.SelectCommand = "SELECT * FROM Productos WHERE CodigoProducto like '%" + CStr(txtBuscarProducto.Text) + "%' "
        GridViewDatosProducto.DataBind()
        txtTotalConsultaProducto.Text = GridViewDatosProducto.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosProducto.Click
        txtBuscarProducto.Text = ""
        txtTotalConsultaProducto.Text = ""
        ActualizarGrillaDatosProducto()
    End Sub

    Private Sub ActualizarGrillaDatosProducto()
        SqlDataSourceDatosProducto.SelectCommand = "SELECT * FROM Productos ORDER BY CodigoProducto"
        GridViewDatosProducto.DataBind()
    End Sub

    Protected Sub GridViewDatosProducto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosProducto.SelectedIndexChanged
        hideidProducto.Value = GridViewDatosProducto.SelectedValue
        labelMessageProducto.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Productos WHERE idProducto = '" + hideidProducto.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtCodigoProducto.Text = dr("CodigoProducto").ToString
            txtProducto.Text = dr("Producto").ToString
            txtUnidadLogistica.Text = dr("UnidadLogistica").ToString
        Next
        PanelABMProducto.Enabled = False
        ImgBAgregarProducto.Enabled = True
        ImgBCancelarProducto.Enabled = False
        ImgBGuardarProducto.Enabled = False
        ImgBModificarProducto.Enabled = True
        ImgBBorrarProducto.Enabled = False
        ImgBEliminarProducto.Enabled = True
    End Sub

    Protected Sub ImgBAgregarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarProducto.Click
        hidemodificarProducto.Value = False
        hideidProducto.Value = ""
        txtCodigoProducto.Enabled = True
        PanelABMProducto.Enabled = True
        ImgBAgregarProducto.Enabled = False
        ImgBCancelarProducto.Enabled = True
        ImgBGuardarProducto.Enabled = True
        ImgBBorrarProducto.Enabled = True
        ImgBEliminarProducto.Enabled = False
        labelMessageProducto.Text = ""
    End Sub

    Protected Sub ImgBCancelarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarProducto.Click
        PanelABMProducto.Enabled = False
        ImgBAgregarProducto.Enabled = True
        ImgBCancelarProducto.Enabled = False
        ImgBGuardarProducto.Enabled = False
        ImgBModificarProducto.Enabled = False
        ImgBBorrarProducto.Enabled = False
        ImgBEliminarProducto.Enabled = False
    End Sub

    Protected Sub ImgBGuardarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarProducto.Click
        GuardarProducto()
    End Sub

    Private Sub GuardarProducto()
        labelMessageProducto.Text = ""
        If Page.IsValid Then
            If txtCodigoProducto.Text = "" Or txtCodigoProducto.Text = " " Then
                labelMessageProducto.Text = "Debe ingresar un Código de Producto"
                Exit Sub
            End If
            If txtUnidadLogistica.Text = "" Or txtUnidadLogistica.Text = " " Then
                labelMessageProducto.Text = "Ingrese la Unidad Logística"
            End If
            'Verificamos si el código existe
            If hidemodificarProducto.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT CodigoProducto FROM Productos WHERE CodigoProducto = '" + txtCodigoProducto.Text + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT CodigoProducto FROM Productos WHERE CodigoProducto = '" + txtCodigoProducto.Text + "' AND idProducto <> '" + hideidProducto.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageProducto.Text = "El Código ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarProducto.Value = True Then
                ActualizarProducto()
                labelMessageProducto.Text = "El Producto ha sido actualizado exitosamente"
            Else
                AgregarProducto()
                labelMessageProducto.Text = "El Producto ha sido agregado exitosamente"
            End If
        End If
        ImgBAgregarProducto.Enabled = True
        ImgBBorrarProducto.Enabled = False
        ImgBGuardarProducto.Enabled = False
        ImgBModificarProducto.Enabled = False
        ImgBEliminarProducto.Enabled = False
        PanelABMProducto.Enabled = False
        ActualizarGrillaDatosProducto()
    End Sub

    Private Sub ActualizarProducto()
        Dim actual As String
        Dim idPedido As String
        Dim cantidad As String
        Dim cajaspendientes As String = ""
        Dim dv As DataView
        Dim dv1 As DataView
        actual = "CodigoProducto='" + txtCodigoProducto.Text + "',"
        actual = actual + "Producto='" + txtProducto.Text + "',"
        actual = actual + "UnidadLogistica='" + txtUnidadLogistica.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Productos SET " + CStr(actual) + " WHERE idProducto = '" + CStr(hideidProducto.Value) + "'"
        SqlDataSourceSeleccion.Update()
        'A continuación tenemos que actualizar la celda CajasPendientes de la tabla RemitosIngreso
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPedido, Cantidad FROM Pedidos WHERE idProducto = '" + hideidProducto.Value + "' AND idPedido IN (SELECT idPedido FROM RemitosIngreso WHERE CajasPendientes > 0)"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idPedido = dr("idPedido").ToString
            cantidad = dr("Cantidad").ToString
            SqlDataSourceSeleccion1.SelectCommand = "SELECT COUNT(idNSE) AS TotalNSE FROM NSE WHERE idPedido = '" + idPedido + "'"
            dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr1 As DataRow In dv1.Table.Rows
                cajaspendientes = CStr((CInt(cantidad) - CInt(dr1("TotalNSE").ToString)) / CInt(txtUnidadLogistica.Text))
            Next
            If CDbl(cajaspendientes) > 0 And CDbl(cajaspendientes) < 1 Then
                cajaspendientes = "0"
            End If
            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE RemitosIngreso SET CajasPendientes = '" + cajaspendientes + "' WHERE idPedido = '" + idPedido + "'"
            SqlDataSourceSeleccion1.Update()
        Next
    End Sub

    Private Sub AgregarProducto()
        Dim campos As String
        Dim datos As String
        campos = "CodigoProducto, Producto, UnidadLogistica"
        datos = " '" + txtCodigoProducto.Text + "', '" + txtProducto.Text + "', '" + txtUnidadLogistica.Text + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Productos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idProducto FROM Productos WHERE CodigoProducto = '" + txtCodigoProducto.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidProducto.Value = dr("idProducto").ToString
        Next
    End Sub

    Protected Sub ImgBModificarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarProducto.Click
        hidemodificarProducto.Value = True
        PanelABMProducto.Enabled = True
        txtCodigoProducto.Enabled = False
        ImgBAgregarProducto.Enabled = True
        ImgBCancelarProducto.Enabled = False
        ImgBModificarProducto.Enabled = False
        ImgBBorrarProducto.Enabled = False
        ImgBGuardarProducto.Enabled = True
        ImgBEliminarProducto.Enabled = False
    End Sub

    Protected Sub ImgBBorrarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarProducto.Click
        txtCodigoProducto.Text = ""
        txtProducto.Text = ""
        txtUnidadLogistica.Text = "100"
    End Sub

    Protected Sub ImgBEliminarProducto_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarProducto.Click
        'Verifico primero si este código ha sido utilizado
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Pedidos WHERE idProducto = '" + hideidProducto.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageProducto.Text = "El Producto está asociado a un Pedido, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Productos WHERE idProducto = '" + hideidProducto.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosProducto()
        ImgBAgregarProducto.Enabled = True
        ImgBCancelarProducto.Enabled = False
        ImgBBorrarProducto.Enabled = False
        ImgBGuardarProducto.Enabled = False
        ImgBModificarProducto.Enabled = False
        ImgBEliminarProducto.Enabled = False
        labelMessageProducto.Text = "El Producto ha sido eliminado exitosamente"
    End Sub

    Protected Sub ImgBBuscarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarBloques.Click
        SqlDataSourceDatosBloques.SelectCommand = "SELECT * FROM Bloques WHERE Bloque LIKE '%" + CStr(txt_BuscarBloques.Text) + "%'"
        GridViewDatosBloques.DataBind()
        txtTotalConsultaBloques.Text = GridViewDatosBloques.Rows.Count.ToString
        ImgBAgregarBloques.Enabled = True
        ImgBCancelarBloques.Enabled = False
        ImgBGuardarBloques.Enabled = False
        ImgBModificarBloques.Enabled = False
        ImgBBorrarBloques.Enabled = False
        ImgBEliminarBloques.Enabled = False
    End Sub

    Protected Sub ImgBTodosBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosBloques.Click
        txt_BuscarBloques.Text = ""
        txtTotalConsultaBloques.Text = ""
        ActualizarGrillaBloques()
    End Sub

    Private Sub ActualizarGrillaBloques()
        SqlDataSourceDatosBloques.SelectCommand = "SELECT * FROM Bloques ORDER BY Bloque"
        GridViewDatosBloques.DataBind()
    End Sub

    Protected Sub GridViewDatosBloques_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosBloques.SelectedIndexChanged
        hideidBloque.Value = GridViewDatosBloques.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Bloques WHERE idBloque = '" + hideidBloque.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtCodigoArea.Text = dr("CodigoArea").ToString
            txtCaracteres.Text = dr("Caracteres").ToString
            txtBloque.Text = dr("Bloque").ToString
        Next
        labelMessageBloques.Text = ""
        ImgBAgregarBloques.Enabled = True
        ImgBCancelarBloques.Enabled = False
        ImgBGuardarBloques.Enabled = False
        ImgBModificarBloques.Enabled = True
        ImgBBorrarBloques.Enabled = False
        ImgBEliminarBloques.Enabled = True
        PanelABMBloques.Enabled = False
    End Sub

    Protected Sub ImgBAgregarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarBloques.Click
        txtCodigoArea.Text = ""
        txtCaracteres.Text = ""
        txtBloque.Text = ""
        hideidBloque.Value = ""
        hidemodificarBloque.Value = False
        PanelABMBloques.Enabled = True
        ImgBCancelarBloques.Enabled = True
        ImgBGuardarBloques.Enabled = True
        ImgBModificarBloques.Enabled = False
        ImgBBorrarBloques.Enabled = True
        ImgBEliminarBloques.Enabled = False
        labelMessageBloques.Text = ""
    End Sub

    Protected Sub ImgBCancelarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarBloques.Click
        PanelABMBloques.Enabled = False
        ImgBAgregarBloques.Enabled = True
        ImgBCancelarBloques.Enabled = False
        ImgBGuardarBloques.Enabled = False
        ImgBModificarBloques.Enabled = False
        ImgBBorrarBloques.Enabled = False
        ImgBEliminarBloques.Enabled = False
    End Sub

    Protected Sub ImgBGuardarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarBloques.Click
        Dim dv As DataView
        Dim existe As Boolean = False
        If Page.IsValid Then
            'Significa que los valores ingresados son válidos pero todavía no compruebo que ya exista
            If txtCodigoArea.Text = "" Then
                labelMessageBloques.Text = "Ingrese el Código de área"
                Exit Sub
            End If
            If txtBloque.Text = "" Or txtBloque.Text = " " Then
                labelMessageBloques.Text = "Ingrese el Bloque"
                Exit Sub
            End If
            If hidemodificarBloque.Value = True Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT * From Bloques WHERE Bloque = '" + txtBloque.Text.ToString + "' OR CodigoArea = '" + txtCodigoArea.Text.ToString + "' "
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT * From Bloques "
            End If
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For i = 0 To dv.Table.Rows.Count - 1
                If hidemodificarBloque.Value = True Then
                    If txtBloque.Text.ToString = dv.Table.Rows(i)("Bloque").ToString Or txtCodigoArea.Text.ToString = dv.Table.Rows(i)("CodigoArea").ToString Then
                        existe = True
                    End If
                Else
                    If (txtBloque.Text.ToString = dv.Table.Rows(i)("Bloque").ToString Or txtCodigoArea.Text.ToString = dv.Table.Rows(i)("CodigoArea").ToString) Then
                        existe = True
                    End If
                End If
            Next i
            Dim datos As String = ""
            Dim actual As String = ""
            'Configuramos los datos a agregar
            Dim campos As String = "CodigoArea, Caracteres, Bloque"
            datos = "'" + txtCodigoArea.Text.ToString + "','" + txtCaracteres.Text.ToString + "', '" + txtBloque.Text.ToString + "'"
            actual = "CodigoArea='" + txtCodigoArea.Text.ToString + "',Caracteres='" + txtCaracteres.Text.ToString + "',Bloque='" + txtBloque.Text.ToString + "'"
            'Guardamos los datos si no existen o estamos actualizando
            If existe = True And hidemodificarBloque.Value = False Then
                labelMessageBloques.Text = "BLOQUE EXISTENTE - NO SE GUARDARÁ"
            Else
                'Guardamos o actualizamos
                If hidemodificarBloque.Value = False Then
                    'Agregamos
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Bloques (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                    SqlDataSourceSeleccion.Insert()
                    labelMessageBloques.Text = "Los nuevos valores han sido agregados"
                    'Obenemos el idBloque
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Bloques WHERE CodigoArea = '" + txtCodigoArea.Text.ToString + "' AND Bloque = '" + txtBloque.Text.ToString + "' "
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideidBloque.Value = dr("idBloque").ToString
                    Next
                Else
                    'Actualizamos
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE Bloques SET " + CStr(actual) + " WHERE idBloque = '" + CStr(hideidBloque.Value) + "'"
                    SqlDataSourceSeleccion.Update()
                    labelMessageBloques.Text = "Los valores han sido actualizados"
                End If
                'Reconfiguramos los controles
                PanelABMBloques.Enabled = False
                ImgBAgregarBloques.Enabled = True
                ImgBCancelarBloques.Enabled = False
                ImgBGuardarBloques.Enabled = False
                ImgBModificarBloques.Enabled = False
                ImgBBorrarBloques.Enabled = False
                ImgBEliminarBloques.Enabled = False
                'Actualizamos la grilla
                ActualizarGrillaBloques()
            End If
        End If
    End Sub

    Protected Sub ImgBModificarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarBloques.Click
        hidemodificarBloque.Value = True
        PanelABMBloques.Enabled = True
        ImgBAgregarBloques.Enabled = False
        ImgBCancelarBloques.Enabled = True
        ImgBGuardarBloques.Enabled = True
        ImgBModificarBloques.Enabled = False
        ImgBBorrarBloques.Enabled = True
        ImgBEliminarBloques.Enabled = False
    End Sub

    Protected Sub ImgBBorrarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarBloques.Click
        txtCodigoArea.Text = ""
        txtCaracteres.Text = ""
        txtBloque.Text = ""
    End Sub

    Protected Sub ImgBEliminarBloques_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarBloques.Click
        Dim dv As DataView
        'Verificamos si el Bloque ha sido utilizado
        SqlDataSourceSeleccion.SelectCommand = "SELECT idBloque FROM BloquesObjetivos WHERE idBloque = " + CStr(hideidBloque.Value)
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageBloques.Text = "El Bloque está en uso, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Bloques WHERE idBloque = " + CStr(hideidBloque.Value)
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaBloques()
        ImgBAgregarBloques.Enabled = True
        ImgBCancelarBloques.Enabled = False
        ImgBGuardarBloques.Enabled = False
        ImgBModificarBloques.Enabled = False
        ImgBBorrarBloques.Enabled = False
        ImgBEliminarBloques.Enabled = False
        PanelABMBloques.Enabled = False
        labelMessageBloques.Text = "El Bloque ha sido eliminado exitosamente"
    End Sub

    Protected Sub TxtCodigoArea_TextChanged(sender As Object, e As EventArgs) Handles txtCodigoArea.TextChanged
        txtCaracteres.Text = Len(txtCodigoArea.Text.ToString)
    End Sub


End Class