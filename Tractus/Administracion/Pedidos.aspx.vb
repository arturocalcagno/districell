Public Class Pedidos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            CalcularTotales()
        End If
    End Sub

    Private Sub CalcularTotales()
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Pedido) AS Pedidos, SUM(Cantidad) AS Total, SUM(Cajas) AS Cajas FROM Vista_Pedidos"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTotales.Text = dr("Pedidos").ToString + " Pedidos, " + dr("Cajas").ToString + " Cajas y " + dr("Total").ToString + " SIMs"
        Next
    End Sub

    Protected Sub GridViewDatosPedido_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosPedido.SelectedIndexChanged
        hideidPedido.Value = GridViewDatosPedido.SelectedValue
        labelMessagePedido.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Pedidos WHERE idPedido = '" + hideidPedido.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFechaPedido.Text = CDate(dr("FechaPedido").ToString).ToShortDateString.ToString
            txtPedido.Text = dr("Pedido").ToString
            hidePedido.Value = txtPedido.Text
            hideidProducto.Value = dr("idProducto").ToString
            DropDownListProducto.SelectedIndex = DropDownListProducto.Items.IndexOf(DropDownListProducto.Items.FindByValue(hideidProducto.Value))
            txtCantidad.Text = dr("Cantidad").ToString
            txtPrecioUnitario.Text = dr("PrecioUnitario").ToString
            hideUnidadLogistica.Value = dr("UnidadLogistica").ToString
        Next
        PanelABMPedido.Enabled = False
        ImgBAgregarPedido.Enabled = True
        ImgBCancelarPedido.Enabled = False
        ImgBGuardarPedido.Enabled = False
        ImgBModificarPedido.Enabled = True
        ImgBBorrarPedido.Enabled = False
        ImgBEliminarPedido.Enabled = True
    End Sub

    Protected Sub ImgBBuscarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarPedido.Click
        SqlDataSourceDatosPedido.SelectCommand = "SELECT * FROM Vista_Pedidos WHERE Pedido like '%" + CStr(txtBuscarPedido.Text) + "%' ORDER BY FechaPedido DESC"
        GridViewDatosPedido.DataBind()
        txtTotalConsultaPedido.Text = GridViewDatosPedido.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosPedido.Click
        txtBuscarPedido.Text = ""
        txtTotalConsultaPedido.Text = ""
        ActualizarGrillaDatosPedido()
    End Sub

    Private Sub ActualizarGrillaDatosPedido()
        SqlDataSourceDatosPedido.SelectCommand = "SELECT * FROM Vista_Pedidos ORDER BY FechaPedido DESC"
        GridViewDatosPedido.DataBind()
    End Sub

    Protected Sub ImgBAgregarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarPedido.Click
        hidemodificarPedido.Value = False
        hideidPedido.Value = ""
        BorrarPedido()
        PanelABMPedido.Enabled = True
        ImgBAgregarPedido.Enabled = False
        ImgBCancelarPedido.Enabled = True
        ImgBGuardarPedido.Enabled = True
        ImgBBorrarPedido.Enabled = True
        ImgBEliminarPedido.Enabled = False
        labelMessagePedido.Text = ""
    End Sub

    Protected Sub ImgBCancelarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarPedido.Click
        PanelABMPedido.Enabled = False
        ImgBAgregarPedido.Enabled = True
        ImgBCancelarPedido.Enabled = False
        ImgBGuardarPedido.Enabled = False
        ImgBModificarPedido.Enabled = False
        ImgBBorrarPedido.Enabled = False
        ImgBEliminarPedido.Enabled = False
    End Sub

    Protected Sub ImgBModificarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarPedido.Click
        hidemodificarPedido.Value = True
        PanelABMPedido.Enabled = True
        labelMessagePedido.Text = ""
        'Si ya se ingresaron remitos vinculados al pedido solamente permitimos que se modifique la cantidad y el precio
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_RemitosIngreso WHERE idPedido = '" + hideidPedido.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                hideCajas.Value = dr("Cajas").ToString
                hideCajasPendientes.Value = dr("CajasPendientes").ToString
                hideCantidad.Value = dr("Cantidad").ToString
            Next
            txtFechaPedido.Enabled = False
            txtPedido.Enabled = False
            DropDownListProducto.Enabled = False
            labelMessagePedido.Text = "Existen Ingresos vinculados al Pedido"
        Else
            txtFechaPedido.Enabled = True
            txtPedido.Enabled = True
            DropDownListProducto.Enabled = True
        End If
        ImgBAgregarPedido.Enabled = True
        ImgBCancelarPedido.Enabled = True
        ImgBModificarPedido.Enabled = False
        ImgBBorrarPedido.Enabled = False
        ImgBGuardarPedido.Enabled = True
        ImgBEliminarPedido.Enabled = False
    End Sub

    Protected Sub ImgBBorrarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarPedido.Click
        BorrarPedido()        
    End Sub

    Private Sub BorrarPedido()
        txtFechaPedido.Text = Today.Date.ToShortDateString
        txtPedido.Text = ""
        DropDownListProducto.SelectedIndex = -1
        hideidProducto.Value = ""
        txtCantidad.Text = "1000"
        txtPrecioUnitario.Text = "1"
    End Sub

    Protected Sub ImgBGuardarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarPedido.Click
        GuardarPedido()
    End Sub

    Private Sub GuardarPedido()
        labelMessagePedido.Text = ""
        If Page.IsValid Then
            If txtFechaPedido.Text = "" Or txtFechaPedido.Text = " " Then
                labelMessagePedido.Text = "Ingrese la Fecha del Pedido"
                Exit Sub
            End If
            If CDate(txtFechaPedido.Text) > Today Then
                labelMessagePedido.Text = "Verifique la Fecha del Pedido"
                Exit Sub
            End If
            If txtPedido.Text = "" Or txtPedido.Text = " " Then
                labelMessagePedido.Text = "Ingrese el Pedido"
                Exit Sub
            End If
            If hideidProducto.Value = "" Then
                labelMessagePedido.Text = "Seleccione el Producto"
                Exit Sub
            End If
            If Len(txtPedido.Text) > 10 Then
                labelMessagePedido.Text = "Pedido = máximo 10 dígitos"
                Exit Sub
            End If
            Dim proporcion As Double = CDbl(txtCantidad.Text) / hideUnidadLogistica.Value
            If (proporcion - Fix(proporcion)) <> "0" Then
                labelMessagePedido.Text = "La Cantidad debe ser proporcional a " + hideUnidadLogistica.Value
                Exit Sub
            End If
            'Agregamos dígitos si tiene menos de 10
            hidePedido.Value = txtPedido.Text
            If Len(hidePedido.Value) < 10 Then
                For i = 1 To (10 - Len(hidePedido.Value))
                    hidePedido.Value = "0" + hidePedido.Value
                Next
            End If
            'Verificamos si el Pedido existe
            If hidemodificarPedido.Value = False Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT Pedido FROM Pedidos WHERE Pedido = '" + hidePedido.Value + "'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT Pedido FROM Pedidos WHERE Pedido = '" + hidePedido.Value + "' AND idPedido <> '" + hideidPedido.Value + "'"
            End If
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessagePedido.Text = "El Pedido ingresado ya existe"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarPedido.Value = True Then
                ActualizarPedido()          
            Else
                AgregarPedido()
                labelMessagePedido.Text = "El Pedido ha sido agregado exitosamente"
            End If
        Else
            Exit Sub
        End If
        ImgBAgregarPedido.Enabled = True
        ImgBBorrarPedido.Enabled = False
        ImgBGuardarPedido.Enabled = False
        ImgBModificarPedido.Enabled = False
        ImgBEliminarPedido.Enabled = False
        PanelABMPedido.Enabled = False
        ActualizarGrillaDatosPedido()
    End Sub

    Protected Sub DropDownListProducto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListProducto.SelectedIndexChanged
        hideidProducto.Value = DropDownListProducto.SelectedValue
        'Obtenemos la Unidad Logística del Producto seleccionado
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Productos WHERE idProducto = '" + hideidProducto.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideUnidadLogistica.Value = dr("UnidadLogistica").ToString
        Next
    End Sub

    Private Sub ActualizarPedido()
        Dim actual As String = ""
        Dim newCajasPendientes As String = ""
        If DropDownListProducto.Enabled = False Then
            'Tenemos que verificar si la cantidad presente es igual o mayor que la actual, y si es menor
            'ver si hay cajas pendientes de ingresar y cuantas serían para aplicar la modificación
            If (CInt(txtCantidad.Text) < CInt(hideCantidad.Value)) And hideCajasPendientes.Value = 0 Then
                labelMessagePedido.Text = "No se puede disminuir la cantidad ya que se han ingresado todas las Cajas"
                Exit Sub
            End If
            hideNewCajasPendientes.Value = (CInt(txtCantidad.Text) / CInt(hideUnidadLogistica.Value)) - (CInt(hideCajas.Value) - CInt(hideCajasPendientes.Value))
            If CInt(hideNewCajasPendientes.Value) < 0 Then
                labelMessagePedido.Text = "Mínima Cantidad posible = " + CStr((CInt(hideCajas.Value) - CInt(hideCajasPendientes.Value)) * CInt(hideUnidadLogistica.Value))
                Exit Sub
            End If
            'Finalmente adaptamos los valores para actualizar
            actual = "Cantidad='" + txtCantidad.Text + "', PrecioUnitario='" + Replace(CDbl(txtPrecioUnitario.Text.ToString).ToString, ",", ".") + "'"
            'Actualizamos Pedidos
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Pedidos SET " + CStr(actual) + " WHERE idPedido = '" + CStr(hideidPedido.Value) + "'"
            SqlDataSourceSeleccion.Update()
            'Actualizamos CajasPendientes
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosIngreso SET CajasPendientes = '" + hideNewCajasPendientes.Value + "' WHERE idPedido = '" + CStr(hideidPedido.Value) + "'"
            SqlDataSourceSeleccion.Update()
            Exit Sub
        End If
        Dim fechaPedido As String = CDate(txtFechaPedido.Text.ToString).Year.ToString + "-" + CDate(txtFechaPedido.Text.ToString).Month.ToString + "-" + CDate(txtFechaPedido.Text.ToString).Day.ToString
        actual = "FechaPedido='" + fechaPedido + "',"
        actual = actual + "Pedido='" + hidePedido.Value + "',"
        actual = actual + "idProducto='" + hideidProducto.Value + "',"
        actual = actual + "Cantidad='" + txtCantidad.Text + "',"
        actual = actual + "PrecioUnitario='" + Replace(CDbl(txtPrecioUnitario.Text.ToString).ToString, ",", ".") + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Pedidos SET " + CStr(actual) + " WHERE idPedido = '" + CStr(hideidPedido.Value) + "'"
        SqlDataSourceSeleccion.Update()
        labelMessagePedido.Text = "El Pedido ha sido modificado exitosamente"
    End Sub

    Private Sub AgregarPedido()
        Dim campos As String
        Dim datos As String
        Dim fechaPedido As String = CDate(txtFechaPedido.Text.ToString).Year.ToString + "-" + CDate(txtFechaPedido.Text.ToString).Month.ToString + "-" + CDate(txtFechaPedido.Text.ToString).Day.ToString
        campos = "FechaPedido, Pedido, idProducto, Cantidad, PrecioUnitario"
        datos = " '" + fechaPedido + "', '" + hidePedido.Value + "', '" + hideidProducto.Value + "', '"
        datos = datos + txtCantidad.Text + "', '" + Replace(CDbl(txtPrecioUnitario.Text.ToString).ToString, ",", ".") + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Pedidos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPedido FROM Pedidos WHERE Pedido = '" + hidePedido.Value + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidPedido.Value = dr("idPedido").ToString
        Next
    End Sub

    Protected Sub ImgBEliminarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarPedido.Click
        'Verifico primero si el Pedido tiene un Remito Asociado
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM RemitosIngreso WHERE idPedido = '" + hideidPedido.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePedido.Text = "El Pedido está asociado a un Remito, no se puede eliminar"
            Exit Sub
        End If
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Pedidos WHERE idPedido = '" + hideidPedido.Value + "' "
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosPedido()
        ImgBAgregarPedido.Enabled = True
        ImgBCancelarPedido.Enabled = False
        ImgBBorrarPedido.Enabled = False
        ImgBGuardarPedido.Enabled = False
        ImgBModificarPedido.Enabled = False
        ImgBEliminarPedido.Enabled = False
        labelMessagePedido.Text = "El Pedido ha sido eliminado exitosamente"
    End Sub
End Class