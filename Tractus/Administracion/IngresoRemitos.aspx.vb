Public Class IngresoRemitos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            CalcularTotales()
        End If
    End Sub

    Private Sub CalcularTotales()
        Dim Totales As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idNSE) AS Total FROM NSE"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            Totales = dr("Total").ToString
        Next
        'SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Remito) AS Remitos, SUM(Cantidad) AS Total, SUM(Cajas) AS Cajas, SUM(CajasPendientes) AS Pendientes FROM Vista_RemitosIngreso"
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Remito) AS Remitos, SUM(Cajas) AS Cajas, SUM(CajasPendientes) AS Pendientes FROM Vista_RemitosIngreso"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTotales.Text = dr("Remitos").ToString + " Remitos, " + Totales + " SIMs, " + dr("Cajas").ToString + " Cajas y " + dr("Pendientes").ToString + " Pendientes"
        Next
        'Vamos a generar una rutina que arregle diferencias de cajas pendientes en la tabla RemitosIngreso
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE R SET R.CajasPendientes = C.CajasPedidas - C.CajasAsignadas FROM RemitosIngreso AS R " _
            & "INNER JOIN Vista_CajasDiferencias AS C ON R.idRemitoIngreso = C.idRemitoIngreso " _
            & "WHERE C.CajasPendientes > 0 And C.CajasPendientes > C.CajasPedidas - C.CajasAsignadas"
        SqlDataSourceSeleccion.Update()
    End Sub

    Protected Sub DropDownListPedidosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPedidosPendientes.SelectedIndexChanged
        labelMessageRemito.Text = ""
        hideidPedido.Value = DropDownListPedidosPendientes.SelectedValue
        'Buscamos los datos del Pedido y completamos los textbox
        SqlDataSourceSeleccion.SelectCommand = "Select * FROM Vista_Pedidos WHERE idPedido = '" + hideidPedido.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtProducto.Text = dr("CodigoProducto").ToString
            txtCantidadPedido.Text = dr("Cantidad").ToString
            txtUnidadLogistica.Text = dr("UnidadLogistica").ToString
            hideUnidadLogistica.Value = dr("UnidadLogistica").ToString
            txtCajas.Text = dr("Cajas").ToString
            txtTotalNSECaja.Text = hideUnidadLogistica.Value
        Next
        If txtPrimerNSE.Text <> "" Then CalcularNSE()
    End Sub

    Protected Sub ImgBAgregarRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarRemito.Click
        hidemodificarRemito.Value = False
        hideidRemito.Value = ""
        BorrarRemito()
        PanelEncabezadoRemito.Enabled = True
        PanelABMRemito.Enabled = True
        cmdAgregarCaja.Enabled = True
        DropDownListPedidosPendientes.Enabled = True
        ImgBAgregarRemito.Enabled = False
        ImgBCancelarRemito.Enabled = True
        ImgBGuardarRemito.Enabled = True
        ImgBBorrarRemito.Enabled = True
        ImgBEliminarRemito.Enabled = False
        labelMessageRemito.Text = ""
        PanelGrillaCajasRemito.Visible = False
    End Sub

    Private Sub BorrarRemito()
        labelMessageRemito.Text = ""
        txtFechaIngreso.Text = Today.Date.ToShortDateString
        txtFechaRemito.Text = ""
        txtRemito.Text = ""
        SqlDataSourceDatosPedidosPendientes.SelectCommand = "SELECT * FROM Vista_PedidosPendientes ORDER BY FechaPedido DESC"
        DropDownListPedidosPendientes.Items.Clear()
        DropDownListPedidosPendientes.Items.Add("Seleccionar")
        DropDownListPedidosPendientes.DataBind()
        hideidPedido.Value = ""
        txtProducto.Text = ""
        txtCantidadPedido.Text = ""
        txtUnidadLogistica.Text = ""
        txtCajas.Text = ""
        txtNSECaja.Text = ""
        txtPrimerNSE.Text = ""
        txtUltimoNSE.Text = ""
        cmdAgregarCaja.Enabled = True
        PanelGrillaCajasRemito.Visible = False
    End Sub

    Protected Sub txtNSECaja_TextChanged(sender As Object, e As EventArgs) Handles txtNSECaja.TextChanged
        'Verificamos antes que nada que se hayan ingresado la cantidad de caracteres que debe tener el código de la caja, es decir 16
        If Len(txtNSECaja.Text) <> 16 Then
            labelMessageRemito.Text = "Revise que el Código de la Caja tenga 16 dígitos"
            Exit Sub
        End If
        'A continuación conformamos los códigos del primer y último NSE
        Dim primerNSE As String = "8" + txtNSECaja.Text.ToString + "0"
        txtPrimerNSE.Text = LuhnAlgorithm.AddChkDigiToNum(primerNSE)
        Dim ultimoNSE As String = Left(primerNSE, 14) + CStr(CInt(Right(primerNSE, 4)) + CInt(hideUnidadLogistica.Value))
        txtUltimoNSE.Text = LuhnAlgorithm.AddChkDigiToNum(ultimoNSE)
    End Sub

    Protected Sub txtPrimerNSE_TextChanged(sender As Object, e As EventArgs) Handles txtPrimerNSE.TextChanged
        CalcularNSE()
        'cmdAgregarCaja.Focus()
    End Sub

    Private Sub CalcularNSE()
        labelMessageRemito.Text = ""
        If hideUnidadLogistica.Value = "" Then
            labelMessageRemito.Text = "Seleccione el Pedido"
            Exit Sub
        End If
        'Verificamos antes que nada que se hayan ingresado la cantidad de caracteres que debe tener el código, es decir 19
        If Len(txtPrimerNSE.Text) < 18 Or Len(txtPrimerNSE.Text) > 19 Then
            labelMessageRemito.Text = "Revise que el Primer NSE Caja tenga 18 ó 19 dígitos"
            Exit Sub
        End If
        'Si tiene 19 dígitos comprobamos que el verificador sea correcto
        Dim primerNSE As String = ""
        Dim ultimoNSE As String = ""
        If Len(txtPrimerNSE.Text) = 19 Then
            If LuhnAlgorithm.ValidateNum(txtPrimerNSE.Text) = False Then
                labelMessageRemito.Text = "Verifique el Primer NSE ingresado"
                Exit Sub
            End If
            primerNSE = Left(txtPrimerNSE.Text, 18)
        End If
        'Si tiene 18 dígitos agregamos el código de verificación
        If Len(txtPrimerNSE.Text) = 18 Then
            primerNSE = txtPrimerNSE.Text
            txtPrimerNSE.Text = LuhnAlgorithm.AddChkDigiToNum(txtPrimerNSE.Text)
        End If
        If txtTotalNSECaja.Text = "" Or txtTotalNSECaja.Text = " " Or txtTotalNSECaja.Text = "0" Or (CInt(txtTotalNSECaja.Text) > CInt(hideUnidadLogistica.Value)) Then
            labelMessageRemito.Text = "Verifique los NSEs de la Caja"
            Exit Sub
        End If
        'Obtenemos el código de la Caja
        txtNSECaja.Text = Mid(txtPrimerNSE.Text, 2, 16)
        'Obtenemos el último NSE de la Caja
        'ultimoNSE = Suma2(primerNSE, CStr(CInt(hideUnidadLogistica.Value) - 1))
        ultimoNSE = Suma2(primerNSE, CStr(CInt(txtTotalNSECaja.Text) - 1))
        txtUltimoNSE.Text = LuhnAlgorithm.AddChkDigiToNum(ultimoNSE)       
    End Sub

    Private Sub ActualizarGrillaRemitos()
        SqlDataSourceDatosRemito.SelectCommand = "SELECT * FROM Vista_RemitosIngreso ORDER BY FechaRemito DESC"
        GridViewDatosRemito.DataBind()
        GridViewDatosRemito.SelectedIndex = -1
    End Sub

    Private Sub ActualizarGrillaCajasRemito()
        SqlDataSourceDatosCajasRemito.SelectCommand = "SELECT * FROM Vista_Cajas WHERE idRemitoIngreso = '" + hideidRemito.Value + "' ORDER BY Caja"
        GridViewDatosCajasRemito.DataBind()
        GridViewDatosCajasRemito.SelectedIndex = -1
        If GridViewDatosCajasRemito.Rows.Count > 0 Then
            PanelGrillaCajasRemito.Visible = True
        Else
            PanelGrillaCajasRemito.Visible = False
        End If
    End Sub

    Private Sub AgregarRemitoIngreso()
        Dim campos As String
        Dim datos As String
        Dim fechaRecepcion As String = CDate(txtFechaIngreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Day.ToString
        Dim fechaRemito As String = CDate(txtFechaRemito.Text.ToString).Year.ToString + "-" + CDate(txtFechaRemito.Text.ToString).Month.ToString + "-" + CDate(txtFechaRemito.Text.ToString).Day.ToString
        campos = "FechaRecepcion, FechaRemito, Remito, idPedido, CajasPendientes"
        datos = " '" + fechaRecepcion + "', '" + fechaRemito + "', '" + txtRemito.Text + "', '"
        datos = datos + hideidPedido.Value + "', '" + txtCajas.Text + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO RemitosIngreso (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoIngreso FROM RemitosIngreso WHERE idPedido = '" + hideidPedido.Value + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidRemito.Value = dr("idRemitoIngreso").ToString
        Next
        hideCajasPendientes.Value = txtCajas.Text.ToString
    End Sub

    Private Sub AgregarCaja()
        Dim campos As String
        Dim datos As String
        campos = "Caja, idRemitoIngreso, idPedido, PrimerNSE, UltimoNSE, Cantidad, Activada"
        datos = " '" + txtNSECaja.Text + "', '" + hideidRemito.Value + "', '" + hideidPedido.Value + "', '"
        'datos = datos + txtPrimerNSE.Text + "', '" + txtUltimoNSE.Text + "', '" + hideUnidadLogistica.Value + "', 'False'"
        datos = datos + txtPrimerNSE.Text + "', '" + txtUltimoNSE.Text + "', '" + hideTotalNSECaja.Value + "', 'False'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Cajas (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaja FROM Cajas WHERE Caja = '" + txtNSECaja.Text + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidCaja.Value = dr("idCaja").ToString
        Next        
    End Sub

    Private Sub AgregarNSE()
        Dim campos As String
        Dim datos As String
        campos = "NSE, idPedido, idCaja, Estado, Baja"
        Dim primerNSE As String = Left(txtPrimerNSE.Text, 18)
        Dim NSE As String = ""
        'For i = 0 To CInt(hideUnidadLogistica.Value) - 1
        For i = 0 To CInt(hideTotalNSECaja.Value) - 1
            'Dim NSE As String = primerNSE + CStr(CInt(primerNro) + i)
            If i = 0 Then
                NSE = primerNSE
            Else
                NSE = Suma2(primerNSE, CStr(i))
            End If
            datos = " '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "', '" + hideidPedido.Value + "', '" + hideidCaja.Value + "', 'PENDIENTE', 'False'"
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO NSE (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
            SqlDataSourceSeleccion.Insert()
        Next
    End Sub

    Protected Sub ImgBTodosRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosRemito.Click
        txtBuscarPedido.Text = ""
        txtTotalConsultaRemito.Text = ""
        ActualizarGrillaRemitos()
    End Sub

    Protected Sub ImgBModificarRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarRemito.Click
        PanelABMRemito.Enabled = True
        PanelEncabezadoRemito.Enabled = True
        DropDownListPedidosPendientes.Enabled = False
        hidemodificarRemito.Value = True
        ImgBAgregarRemito.Enabled = True
        ImgBCancelarRemito.Enabled = True
        ImgBModificarRemito.Enabled = False
        ImgBBorrarRemito.Enabled = False
        ImgBGuardarRemito.Enabled = True
        ImgBEliminarRemito.Enabled = False
    End Sub

    Protected Sub ImgBCancelarRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarRemito.Click
        PanelABMRemito.Enabled = False
        ImgBAgregarRemito.Enabled = True
        ImgBCancelarRemito.Enabled = False
        ImgBGuardarRemito.Enabled = False
        ImgBModificarRemito.Enabled = False
        ImgBBorrarRemito.Enabled = False
        ImgBEliminarRemito.Enabled = False
    End Sub

    Protected Sub ImgBGuardarRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarRemito.Click
        'Permite modificar los datos del encabezado
        Dim dv As DataView
        If txtFechaIngreso.Text = "" Or txtFechaIngreso.Text = " " Then
            labelMessageRemito.Text = "Ingese la Fecha de Ingreso"
            Exit Sub
        End If
        If txtFechaRemito.Text = "" Or txtFechaRemito.Text = " " Then
            labelMessageRemito.Text = "Ingese la Fecha del Remito"
            Exit Sub
        End If
        If CDate(txtFechaRemito.Text).ToShortDateString > CDate(txtFechaIngreso.Text).ToShortDateString Then
            labelMessageRemito.Text = "La Fecha del Remito no puede ser mayor a " + CDate(txtFechaIngreso.ToString).ToShortDateString
            Exit Sub
        End If
        If txtRemito.Text = "" Or txtRemito.Text = " " Then
            labelMessageRemito.Text = "Ingrese el Remito"
            Exit Sub
        End If
        If hideidRemito.Value = "" Then
            If hideidPedido.Value = "" Then
                labelMessageRemito.Text = "Seleccione el Pedido"
                Exit Sub
            End If
            'Verificamos si el Remito fue ingresado anteriormente
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoIngreso FROM RemitosIngreso WHERE Remito = '" + txtRemito.Text + "'"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoIngreso FROM RemitosIngreso WHERE Remito = '" + txtRemito.Text + "' AND idRemitoIngreso <> '" + hideidRemito.Value + "'"
        End If
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageRemito.Text = "El Remito ingresado ya existe, no se agregará"
            Exit Sub
        End If
        'A continuación agregamos o actualizamos
        If hideidRemito.Value = "" Then
            AgregarRemitoIngreso()
            labelMessageRemito.Text = "Se agregó el Remito, recuerde ingresar las Cajas"
        Else
            ActualizarRemitoIngreso()
            labelMessageRemito.Text = "El Remito se actualizó correctamente"
        End If
        ActualizarGrillaRemitos()
        PanelABMRemito.Enabled = False
        ImgBAgregarRemito.Enabled = True
        ImgBBorrarRemito.Enabled = False
        ImgBGuardarRemito.Enabled = False
        ImgBModificarRemito.Enabled = False
        ImgBEliminarRemito.Enabled = False
        PanelABMRemito.Enabled = False
    End Sub

    Private Sub ActualizarRemitoIngreso()
        Dim actual As String = ""
        Dim fechaRecepcion As String = CDate(txtFechaIngreso.Text.ToString).Year.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Month.ToString + "-" + CDate(txtFechaIngreso.Text.ToString).Day.ToString
        Dim fechaRemito As String = CDate(txtFechaRemito.Text.ToString).Year.ToString + "-" + CDate(txtFechaRemito.Text.ToString).Month.ToString + "-" + CDate(txtFechaRemito.Text.ToString).Day.ToString
        actual = "FechaRecepcion='" + fechaRecepcion + "',"
        actual = actual + "FechaRemito='" + fechaRemito + "',"
        actual = actual + "Remito='" + txtRemito.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosIngreso SET " + CStr(actual) + " WHERE idRemitoIngreso = '" + CStr(hideidRemito.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Protected Sub GridViewDatosRemito_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosRemito.SelectedIndexChanged
        hideidRemito.Value = GridViewDatosRemito.SelectedValue
        BorrarRemito()
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM RemitosIngreso WHERE idRemitoIngreso = '" + hideidRemito.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFechaIngreso.Text = CDate(dr("FechaRecepcion").ToString).ToShortDateString.ToString
            txtFechaRemito.Text = CDate(dr("FechaRemito").ToString).ToShortDateString.ToString
            txtRemito.Text = dr("Remito").ToString
            hideidPedido.Value = dr("idPedido").ToString
            'hideCajasPendientes.Value = dr("CajasPendientes").ToString
            SqlDataSourceDatosPedidosPendientes.SelectCommand = "SELECT * FROM Pedidos WHERE idPedido = '" + hideidPedido.Value + "'"
            DropDownListPedidosPendientes.Items.Clear()
            DropDownListPedidosPendientes.DataBind()
            DropDownListPedidosPendientes.SelectedIndex = DropDownListPedidosPendientes.Items.IndexOf(DropDownListPedidosPendientes.Items.FindByValue(hideidPedido.Value))
        Next
        'Buscamos los datos del Pedido y completamos los textbox
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Pedidos WHERE idPedido = '" + hideidPedido.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtProducto.Text = dr("CodigoProducto").ToString
            txtCantidadPedido.Text = dr("Cantidad").ToString
            txtUnidadLogistica.Text = dr("UnidadLogistica").ToString
            hideUnidadLogistica.Value = dr("UnidadLogistica").ToString
            txtTotalNSECaja.Text = hideUnidadLogistica.Value
            hideTotalNSECaja.Value = hideUnidadLogistica.Value
            txtCajas.Text = dr("Cajas").ToString
        Next
        'Obtenemos las cajas pendientes como (cantidad pedido - cant. ingresada) / unidad logística
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idNSE) AS TotalNSE FROM NSE WHERE idPedido = '" + hideidPedido.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideCajasPendientes.Value = CStr((CInt(txtCantidadPedido.Text) - CInt(dr("TotalNSE").ToString)) / CInt(hideUnidadLogistica.Value))
        Next
        'Refrescamos la grilla de las Cajas del Remito
        ActualizarGrillaCajasRemito()
        PanelABMRemito.Enabled = False
        ImgBAgregarRemito.Enabled = True
        ImgBCancelarRemito.Enabled = False
        ImgBGuardarRemito.Enabled = False
        ImgBModificarRemito.Enabled = True
        ImgBBorrarRemito.Enabled = False
        If CInt(hideCajasPendientes.Value) = CInt(txtCajas.Text) Then
            ImgBEliminarRemito.Enabled = True
            cmdAgregarCaja.Enabled = True
        Else
            ImgBEliminarRemito.Enabled = False
            If CInt(hideCajasPendientes.Value) = 0 Then
                cmdAgregarCaja.Enabled = False
            Else
                cmdAgregarCaja.Enabled = True
            End If
        End If
    End Sub

    Protected Sub ImgBEliminarRemito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarRemito.Click
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM RemitosIngreso WHERE idRemitoIngreso = '" + hideidRemito.Value + "' "
        SqlDataSourceSeleccion.Delete()
        BorrarRemito()
        hideidRemito.Value = ""
        ActualizarGrillaRemitos()
        ImgBAgregarRemito.Enabled = True
        ImgBCancelarRemito.Enabled = False
        ImgBBorrarRemito.Enabled = False
        ImgBGuardarRemito.Enabled = False
        ImgBModificarRemito.Enabled = False
        ImgBEliminarRemito.Enabled = False
        labelMessageRemito.Text = "El Remito ha sido eliminado exitosamente"
    End Sub


    Public Function Suma2(ByVal ParamArray nums() As String) As String
        Dim ad() As String

        ReDim ad(nums.Length - 1)
        For i As Integer = 0 To nums.Length - 1
            ad(i) = nums(i)
        Next
        '
        Return sumarFilas(ad)
    End Function

    Private Function sumarFilas(ByVal ad() As String) As String
        Dim m As Integer = 0
        Dim n As Integer = ad.Length - 1
        '
        ' m será el número de mayor longitud
        For k As Integer = 0 To n
            If ad(k).Length > m Then m = ad(k).Length
        Next
        '
        ' sumar las filas obtenidas
        Dim resto As String = "0"
        Dim total As String = ""
        Dim res As String = ""
        '
        For k As Integer = 0 To n
            ad(k) = Right(New String(" "c, m) & ad(k), m)
        Next
        For k As Integer = m - 1 To 0 Step -1
            res = resto
            For i As Integer = 0 To n
                res = (CInt(res) + CInt("0" & ad(i).Substring(k, 1))).ToString
            Next
            total = Right(res, 1) & total
            If res.Length - 1 < 1 Then
                resto = "0"
            Else
                resto = res.Substring(0, res.Length - 1)
            End If
        Next
        If resto <> "0" Then
            total = resto & total
        End If
        '
        Return total
    End Function

    Protected Sub cmdAgregarCaja_Click(sender As Object, e As EventArgs) Handles cmdAgregarCaja.Click
        'Comenzamos con la validación de los datos antes de ingresar el Remito
        labelMessageRemito.Text = ""
        Dim dv As DataView
        If hideidRemito.Value = "" Then
            'Es la primera caja que se ingresa del Remito
            If txtFechaIngreso.Text = "" Or txtFechaIngreso.Text = " " Then
                labelMessageRemito.Text = "Ingese la Fecha de Ingreso"
                Exit Sub
            End If
            If txtFechaRemito.Text = "" Or txtFechaRemito.Text = " " Then
                labelMessageRemito.Text = "Ingese la Fecha del Remito"
                Exit Sub
            End If
            If CDate(txtFechaRemito.Text) > CDate(txtFechaIngreso.Text) Then
                labelMessageRemito.Text = "La Fecha del Remito no puede ser mayor a " + txtFechaIngreso.Text.ToString
                Exit Sub
            End If
            If txtRemito.Text = "" Or txtRemito.Text = " " Then
                labelMessageRemito.Text = "Ingrese el Remito"
                Exit Sub
            End If
            If hideidPedido.Value = "" Then
                labelMessageRemito.Text = "Seleccione el Pedido"
                Exit Sub
            End If
            'Verificamos si el Remito fue ingresado anteriormente
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoIngreso FROM RemitosIngreso WHERE Remito = '" + txtRemito.Text + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageRemito.Text = "El Remito ingresado ya existe, no se agregará"
                Exit Sub
            End If
        End If
        'Continuamos el resto de las validaciones
        If txtNSECaja.Text = "" Or txtPrimerNSE.Text = "" Or txtUltimoNSE.Text = "" Then
            labelMessageRemito.Text = "Revise los códigos de la Caja y primer NSE"
            Exit Sub
        End If
        If txtTotalNSECaja.Text = "" Or txtTotalNSECaja.Text = " " Or txtTotalNSECaja.Text = "0" Or (CInt(txtTotalNSECaja.Text) > CInt(hideUnidadLogistica.Value)) Then
            labelMessageRemito.Text = "Verifique los NSEs de la Caja"
            Exit Sub
        End If
        hideTotalNSECaja.Value = txtTotalNSECaja.Text
        'If Len(txtNSECaja.Text) <> 16 Then
        '    labelMessageRemito.Text = "Revise que el Código de la Caja tenga 16 dígitos"
        '    Exit Sub
        'End If
        If Len(txtPrimerNSE.Text) <> 19 Then
            labelMessageRemito.Text = "Revise que el Código del Primer NSE Caja tenga 19 dígitos"
            Exit Sub
        End If
        'Verificamos el dígito de validación del Primer NSE
        'Finalmente agregamos el Remito si no existe
        If hideidRemito.Value = "" Then
            AgregarRemitoIngreso()
            labelMessageRemito.Text = "El Remito se agregó correctamente"
        End If
        PanelEncabezadoRemito.Enabled = False
        'A continuación agregamos la Caja
        'Verificamos si la misma existe
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaja FROM Cajas WHERE Caja = '" + txtNSECaja.Text + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageRemito.Text = "La Caja ingresada ya existe, no se agregará"
            Exit Sub
        End If
        'Verificamos si el primero o último NSE existen
        'Para esto volvemos a calcular el último NSE en caso de haber modificado la cantidad 
        Dim ultimoNSE As String = Suma2(Left(txtPrimerNSE.Text, 18), CStr(CInt(txtTotalNSECaja.Text) - 1))
        txtUltimoNSE.Text = LuhnAlgorithm.AddChkDigiToNum(ultimoNSE)
        SqlDataSourceSeleccion.SelectCommand = "SELECT idNSE FROM NSE WHERE NSE = '" + txtPrimerNSE.Text + "' OR NSE = '" + txtUltimoNSE.Text + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageRemito.Text = "El NSE inicial o final ya existen, verifique los datos"
            Exit Sub
        End If
        AgregarCaja()
        'Luego de la caja agregamos uno a uno los NSE o tarjetas SIM
        AgregarNSE()
        'Actualizamos ahora las cajas pendientes
        hideCajasPendientes.Value = CInt(hideCajasPendientes.Value) - 1
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosIngreso SET CajasPendientes = '" + hideCajasPendientes.Value + "' WHERE idRemitoIngreso = '" + hideidRemito.Value + "'"
        SqlDataSourceSeleccion.Update()
        txtPrimerNSE.Text = ""
        txtUltimoNSE.Text = ""
        txtNSECaja.Text = ""
        If hideCajasPendientes.Value = 0 Then
            cmdAgregarCaja.Enabled = False
        End If
        'Finalmente refrescamos las grillas
        ActualizarGrillaCajasRemito()
        ActualizarGrillaRemitos()
    End Sub

    Protected Sub ImgBBuscarPedido_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarPedido.Click
        SqlDataSourceDatosRemito.SelectCommand = "SELECT * FROM Vista_RemitosIngreso WHERE Pedido like '%" + CStr(txtBuscarPedido.Text) + "%' ORDER BY FechaRemito DESC"
        GridViewDatosRemito.DataBind()
        txtTotalConsultaRemito.Text = GridViewDatosRemito.Rows.Count.ToString
    End Sub

    Protected Sub GridViewDatosCajasRemito_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosCajasRemito.SelectedIndexChanged
        'Colocamos los datos en los campos correspondientes y habilitamos la eliminación siempre y cuando no esté activada
        hideidCaja.Value = GridViewDatosCajasRemito.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Cajas WHERE idCaja = '" + hideidCaja.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtPrimerNSE.Text = dr("PrimerNSE").ToString
            txtUltimoNSE.Text = dr("UltimoNSE").ToString
            txtNSECaja.Text = dr("Caja").ToString
            txtTotalNSECaja.Text = dr("Cantidad").ToString
            hideTotalNSECaja.Value = hideUnidadLogistica.Value
            If dr("Activada").ToString = True Then
                ImgBEliminarCaja.Enabled = False
            Else
                ImgBEliminarCaja.Enabled = True
            End If
        Next
    End Sub

    Protected Sub ImgBEliminarCaja_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarCaja.Click
        'Eliminamos los NSE, la caja del Pedido y restamos la cantidad ingresada para el Remito correspondiente
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM NSE WHERE idCaja = '" + hideidCaja.Value + "'"
        SqlDataSourceSeleccion.Delete()
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Cajas WHERE idCaja = '" + hideidCaja.Value + "'"
        SqlDataSourceSeleccion.Delete()
        hideCajasPendientes.Value = CInt(hideCajasPendientes.Value) + 1
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosIngreso SET CajasPendientes = '" + hideCajasPendientes.Value + "' WHERE idRemitoIngreso = '" + hideidRemito.Value + "'"
        SqlDataSourceSeleccion.Update()
        txtPrimerNSE.Text = ""
        txtUltimoNSE.Text = ""
        txtNSECaja.Text = ""
        cmdAgregarCaja.Enabled = True
        'Finalmente refrescamos las grillas
        ActualizarGrillaCajasRemito()
        ActualizarGrillaRemitos()
    End Sub
End Class