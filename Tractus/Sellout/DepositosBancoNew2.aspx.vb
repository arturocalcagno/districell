Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports ExcelDataReader.Log

Public Class DepositosBancoNew2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        PanelTickets.Visible = False
        PanelTicketsConfirmacion.Visible = False
        PanelDatosDeposito.Visible = False
        'PanelAgregarDepositos.Visible = False
        PanelGrillaDepositosPendientes.Visible = False
        PanelTickets.Visible = False
        PanelTicketsConfirmacion.Visible = False
        PanelDatosDeposito.Visible = False
        PanelDatosDepositoEfectivo.Visible = False
        PanelPagosTransferenciasPSR.Visible = False
        If hideidCaminante.Value <> "Seleccionar" Then
            ActualizarGrillaDatosDepositos()
        End If
    End Sub

    Private Sub ActualizarGrillaDatosDepositos()
        'Para pruebas Hrutas abiertas
        'SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT idDeposito, Hruta, FechaHruta, SantanderPendientes, CredicoopPendientes, Operacion, Fecha, Transacciones, Total FROM [Vista_DepositosNew] WHERE idPersonal = '" + hideidCaminante.Value + "' AND Confirmado = 'False' ORDER BY Fecha DESC"
        SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT idDeposito, Hruta, FechaHruta, SantanderPendientes, CredicoopPendientes, Operacion, Fecha, Transacciones, Total FROM [Vista_DepositosNew] WHERE idPersonal = '" + hideidCaminante.Value + "' AND Confirmado = 'False' AND Estado = 'Cerrada' ORDER BY Fecha DESC"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            GridViewDatosDepositosPendientes.SelectedIndex = -1
            PanelTickets.Visible = False
        Else
            PanelGrillaDepositosPendientes.Visible = False
            PanelTickets.Visible = False
            PanelTicketsConfirmacion.Visible = False
        End If
    End Sub

    Protected Sub GridViewDatosDepositosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosPendientes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        txtTransferenciasPSR.Text = "0"
        txtTransferenciasConfirmadas.Text = "0"
        txtTransferenciasRestantes.Text = "0"
        txtTotal.Text = "0"
        txtTransferencias.Text = "0"
        txtDeuda.Text = "0"
        txtDepositos.Text = "0"
        txtDiferencia.Text = "0"
        hideidDeposito.Value = GridViewDatosDepositosPendientes.SelectedValue
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idHruta FROM Depositos WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidHruta.Value = dr("idHruta").ToString
        Next
        'Verificamos si faltan y agregamos DepositosTicketsConfirmacion
        SqlDataSourceSeleccion.SelectCommand = "SELECT idDeposito FROM DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count = 0 Then
            SqlDataSourceSeleccion.UpdateCommand = "INSERT INTO DepositosTicketsConfirmacion (idDeposito, FechaDeposito, idBanco, MontoDeposito, Transaccion) SELECT idDeposito, FechaDeposito, idBanco, MontoDeposito, Transaccion FROM DepositosTickets WHERE idDeposito = '" + hideidDeposito.Value + "' AND idPSR IS NULL"
            SqlDataSourceSeleccion.Update()
        End If
        'Verificamos si quedaron operaciones confirmadas para eliminarlas
        SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento8 FROM SelloutDepositos WHERE idSelloutMovimiento8 IN (SELECT idSelloutMovimiento AS idSelloutMovimiento8 FROM SelloutMovimientos WHERE Concepto = 8 AND idHruta = '" + hideidHruta.Value + "' AND idHruta IN (SELECT idHruta FROM Depositos WHERE idDeposito = '" + hideidDeposito.Value + "'))"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                'Tengo que eliminar en SelloutMovimientos todos los registros con el idSelloutMovimiento de resultado
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + dr("idSelloutMovimiento8").ToString + "'"
                SqlDataSourceSeleccion1.Delete()
                'Tengo que eliminar en SelloutDepositos los movimientos vinculados
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM SelloutDepositos WHERE idSelloutMovimiento8 = '" + dr("idSelloutMovimiento8").ToString + "'"
                SqlDataSourceSeleccion1.Delete()
            Next
        End If
        'Mostramos el total de los depósitos de la hoja de ruta
        'SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS Total FROM DepositosTickets WHERE idDeposito IN (SELECT idDeposito FROM Depositos WHERE idHruta = '" + hideidHruta.Value + "')"
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM SelloutMovimientos WHERE idHruta = '" + hideidHruta.Value + "' AND Concepto = 4"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTotal.Text = dr("Total").ToString
        Next
        'Actualizamos la grilla de depósitos pendientes (bancos)
        ActualizarGrillaDatosDepositosPendientes()
        'Actualizamos la grilla de depósitos en efectivo
        ActualizarGrillaDatosDepositosEfectivo()
        'Actualizamos la grilla de tickets
        PanelTickets.Visible = True
        PanelTicketsConfirmacion.Visible = True
        PanelAgregarDepositos.Visible = True
        LimpiarAgregarDepositos()
        ActualizarGrillaDatosTickets()
        ActualizarGrillaDatosTicketsConfirmacion()
        'Calculamos la diferencia
        CalcularDiferenciaDepositos()
    End Sub

    Protected Sub cmdCalcular_Click(sender As Object, e As EventArgs) Handles cmdCalcular.Click
        CalcularDiferenciaDepositos()
    End Sub

    Protected Sub cmdActualizarTicketsConfirmacion_Click(sender As Object, e As EventArgs) Handles cmdActualizarTicketsConfirmacion.Click
        ActualizarGrillaDatosTicketsConfirmacion()
    End Sub

    Protected Sub cmdActualizarTickets_Click(sender As Object, e As EventArgs) Handles cmdActualizarTickets.Click
        ActualizarGrillaDatosTickets()
    End Sub

    Protected Sub cmdLimpiarDep_Click(sender As Object, e As EventArgs) Handles cmdLimpiarDep.Click
        LimpiarAgregarDepositos()
    End Sub

    Protected Sub cmdAgregarDepositos_Click(sender As Object, e As EventArgs) Handles cmdAgregarDepositos.Click
        cmdAgregarDepositoNuevo.Enabled = True
    End Sub

    Protected Sub cmdPanelConfirmacion_Click(sender As Object, e As EventArgs) Handles cmdPanelConfirmacion.Click
        PanelTicketsConfirmacion.Visible = True
    End Sub

    Protected Sub cmdPanelTickets_Click(sender As Object, e As EventArgs) Handles cmdPanelTickets.Click
        PanelTickets.Visible = True
    End Sub

    Protected Sub cmdEfectivo_Click(sender As Object, e As EventArgs) Handles cmdEfectivo.Click
        ActualizarGrillaDatosDepositosEfectivo()
    End Sub

    Protected Sub cmdPendientes_Click(sender As Object, e As EventArgs) Handles cmdPendientes.Click
        ActualizarGrillaDatosDepositosPendientes()
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientes()
        Dim dv As DataView
        Dim montodeposito As String = ""
        Dim montoconfirmado As String = ""
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        If GridViewDatosDeposito.Rows.Count > 0 Then
            PanelPagosTransferenciasPSR.Visible = True
            PanelDatosDeposito.Visible = True
            cmdGuardarDeposito.Enabled = False
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total, SUM(MontoDeposito) AS MontoDeposito FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                Dim total As String = dr("Total").ToString
                montodeposito = dr("MontoDeposito").ToString
            Next
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS MontoConfirmado FROM DepositosTickets WHERE Confirmado = 'True' AND idDeposito = '" + hideidDeposito.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    montoconfirmado = dr("MontoConfirmado").ToString
                Next
            End If
            If montoconfirmado = "" Then
                montoconfirmado = "0"
            End If
            'txtTotal.Text = total
            txtTransferenciasPSR.Text = montodeposito
            txtTransferenciasConfirmadas.Text = montoconfirmado
            txtTransferenciasRestantes.Text = CStr(CDbl(txtTransferenciasPSR.Text) - CDbl(txtTransferenciasConfirmadas.Text))
            txtTransferencias.Text = montodeposito
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            PanelDatosDeposito.Enabled = True
        Else
            PanelPagosTransferenciasPSR.Visible = False
            PanelDatosDeposito.Visible = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosDepositosEfectivo()
        SqlDataSourceDatosDepositosEfectivo.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idBanco = 4 ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDepositoEfectivo.DataBind()
        If GridViewDatosDepositoEfectivo.Rows.Count > 0 Then
            PanelDatosDepositoEfectivo.Visible = True
        Else
            PanelDatosDepositoEfectivo.Visible = False
        End If
    End Sub

    Private Sub LimpiarAgregarDepositos()
        'Colocamos la fecha de hoy
        txtFechaDepositoNuevo.Text = Today.ToShortDateString
        DdlBancosDepositoNuevo.SelectedIndex = -1
        txtTransaccionDepositoNuevo.Text = ""
        txtMontoDepositoNuevo.Text = ""
    End Sub

    Private Sub ActualizarGrillaDatosTickets()
        SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTickets] WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTickets.DataBind()
    End Sub

    Private Sub ActualizarGrillaDatosTicketsConfirmacion()
        'SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTickets] WHERE idDeposito = '" + hideidDeposito.Value + "' AND Transaccion <> '0000' ORDER BY FechaDeposito, Banco"
        SqlDataSourceDatosTicketsConfirmacion.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTicketsConfirmacion.DataBind()
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS Deposito FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtDepositos.Text = dr("Deposito").ToString
        Next
        'Conformamos el texto txtOperacion.Text
        CalcularTransaccion()
    End Sub

    Private Sub CalcularTransaccion()
        Dim nuevaobservacion As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT Observaciones FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            If nuevaobservacion = "" Then
                nuevaobservacion = dr("Observaciones").ToString
            Else
                nuevaobservacion = nuevaobservacion + ", " + dr("Observaciones").ToString
            End If
        Next
        txtOperacion.Text = nuevaobservacion
    End Sub

    Private Sub CalcularDiferenciaDepositos()
        txtDeuda.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtTransferencias.Text))
        If txtDepositos.Text = "" Then
            txtDepositos.Text = "0"
        End If
        If PanelDatosDeposito.Visible = True Then
            If PanelDatosDepositoEfectivo.Visible = True Then
                'Hay transferencias al banco y pagos efectivo entonces para habilitar el botón de confirmar depósitos
                'Tengo que validar que la resta entre Total H.Ruta $ (txtTotal.Text), las transferencias confirmadas (txtTransferenciasConfirmadas.Text) y el efectivo ingresado
                'es decir Dep.Caminante $ (txtDepositos.Text) sea el resultado de la diferencia, es decir txtDiferencia.Text = 0
                txtDiferencia.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtTransferenciasConfirmadas.Text) - CDbl(txtDepositos.Text))
            Else
                'No hay pagos en efectivo sino únicamente transferencias al banco, entonces txtDiferencia será entre el Total H.Ruta $ (txtTotal.Text)) y las Transferencias Confirmadas
                txtDiferencia.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtTransferenciasConfirmadas.Text))
            End If
        Else
            'No hay transferencias al banco, únicamente efectivo entonces txtDiferencia será entre el Total H.Ruta $ (txtTotal.Text)) Dep.Caminante $ (txtDepositos.Text)
            txtDiferencia.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtDepositos.Text))
        End If
        If txtDiferencia.Text = "0" Then
            cmdGuardarDeposito.Enabled = True
            'cmdAgregarDepositoNuevo.Enabled = False
        Else
            cmdGuardarDeposito.Enabled = False
            'cmdAgregarDepositoNuevo.Enabled = True
        End If
    End Sub

    Private Sub ActualizarListaCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT DISTINCT idPersonal, Caminante FROM Vista_Depositos WHERE Confirmado = 'False' AND Estado = 'Cerrada' GROUP BY idPersonal, Caminante ORDER BY Caminante"
        DropDownListCaminantes.Items.Clear()
        DropDownListCaminantes.Items.Add("Seleccionar")
        DropDownListCaminantes.DataBind()
        DropDownListCaminantes.SelectedIndex = -1
        hideidCaminante.Value = ""
    End Sub

    Protected Sub CmdGuardarDeposito_Click(sender As Object, e As EventArgs) Handles cmdGuardarDeposito.Click
        'Verificamos que todos los DepositosTickets estén confirmados
        labelMessageNuevoDeposito.Text = ""
        If txtTransferenciasRestantes.Text.ToString <> "0" Then
            labelMessageNuevoDeposito.Text = "Las Transferencias Pendientes deben ser igual a 0"
            Exit Sub
        End If
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idSelloutMovimiento) AS SinConfirmar FROM Vista_SelloutMovimientosTickets WHERE idHruta = '" + hideidHruta.Value + "' AND Concepto = '4' AND idBanco <> '4' AND idPSR IS NOT NULL AND Confirmado = 'NO'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                If CInt(dr("SinConfirmar")) > 0 Then
                    labelMessageNuevoDeposito.Text = "Las Transferencias deben estar confirmadas"
                    Exit Sub
                End If
            Next
        End If
        'Finalmente actualizamos el Depósito cambiando el estado, agregando la fecha y usuario
        cmdGuardarDeposito.Enabled = False
        Dim usuario As String = Membership.GetUser.ToString
        Dim fecha As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Depositos SET Confirmado = 'True', FechaConfirmacion = '" + fecha + "', Usuario = '" + usuario + "' WHERE idDeposito = '" + hideidDeposito.Value + "' "
        SqlDataSourceSeleccion.Update()
        labelMessageNuevoDeposito.Text = "El Depósito ha sido registrado exitosamente"
        PanelGrillaDepositosPendientes.Visible = False
        PanelTickets.Visible = False
        PanelTicketsConfirmacion.Visible = False
        PanelDatosDeposito.Visible = False
        PanelDatosDepositoEfectivo.Visible = False
        PanelPagosTransferenciasPSR.Visible = False
        'PanelAgregarDepositos.Visible = False
        'Verificamos si el Caminante seleccionado tiene todavía depósitos pendientes de confirmar para actualizar la grilla
        ActualizarGrillaDatosDepositos()
        If PanelGrillaDepositosPendientes.Visible = False Then
            ActualizarListaCaminantes()
        End If
    End Sub

    Private Sub AgregarDeposito()
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, Usuario, idHruta"
        Dim dv As DataView
        Dim dv1 As DataView
        'Recorremos los datos de los movimientos para agregar la operación de depósito
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Observaciones like '" + hidetransaccion.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idHruta = '" + hideidHruta.Value + "' ORDER BY Caminante, Fecha, Hora"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidSelloutMovimiento.Value = dr("idSelloutMovimiento").ToString
            hidecelcaminante.Value = dr("CelCaminante").ToString
            hideidHruta.Value = dr("idHruta").ToString
            hidefecha.Value = CDate(txtFechaDeposito.Text.ToString).Year.ToString + "-" + CDate(txtFechaDeposito.Text.ToString).Month.ToString + "-" + CDate(txtFechaDeposito.Text.ToString).Day.ToString
            hideindice.Value = CDate(txtFechaDeposito.Text.ToString).Year.ToString
            If CDate(txtFechaDeposito.Text.ToString).Month.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtFechaDeposito.Text.ToString).Month.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtFechaDeposito.Text.ToString).Month.ToString
            End If
            If CDate(txtFechaDeposito.Text.ToString).Day.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtFechaDeposito.Text.ToString).Day.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtFechaDeposito.Text.ToString).Day.ToString
            End If
            If CDate(txtHoraDeposito.Text.ToString).Hour.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtHoraDeposito.Text.ToString).Hour.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtHoraDeposito.Text.ToString).Hour.ToString
            End If
            If CDate(txtHoraDeposito.Text.ToString).Minute.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtHoraDeposito.Text.ToString).Minute.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtHoraDeposito.Text.ToString).Minute.ToString
            End If
            If CDate(txtHoraDeposito.Text.ToString).Second.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtHoraDeposito.Text.ToString).Second.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtHoraDeposito.Text.ToString).Second.ToString
            End If
            hideindice.Value = hideindice.Value + "8" + Right(hidecelcaminante.Value, 4)
            Dim totaldeposito As Double = Int(dr("Importe").ToString)
            Dim datos As String = "'" + hidefecha.Value + "', '" + txtHoraDeposito.Text + "', '8', '" + totaldeposito.ToString + "', '"
            datos = datos + hidecelcaminante.Value + "', '" + hideidCaminante.Value + "', '" + dr("NroPosPSR").ToString + "', '" + dr("idPSR").ToString + "', '"
            datos = datos + "Transacción N° " + txtOperacion.Text.ToString + "', '" + hideindice.Value + "', '" + Membership.GetUser.ToString + "', '" + hideidHruta.Value + "'"
            'Por las dudas antes de guardar verificamos si el dato no existe
            SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE idPersonal = '" + hideidCaminante.Value + "' AND idPSR = '" + dr("idPSR").ToString + "' AND Concepto = '8' AND Indice = '" + hideindice.Value + "'"
            dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv1.Table.Rows.Count = 0 Then
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                SqlDataSourceSeleccion1.Insert()
                'Obtenemos el id para insertar en la tabla SelloutDepositos
                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "' AND idPersonal = '" + hideidCaminante.Value + "' AND Concepto = '8'"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr1 As DataRow In dv1.Table.Rows
                    hideidSelloutMovimiento8.Value = dr1("idSelloutMovimiento").ToString
                Next
                'Ahora guardamos los datos
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutDepositos (idSelloutMovimiento, idSelloutMovimiento8) VALUES ('" + hideidSelloutMovimiento.Value + "', '" + hideidSelloutMovimiento8.Value + "')"
                SqlDataSourceSeleccion1.Insert()
            End If
        Next
    End Sub

    Protected Sub GridViewDatosTicketsConfirmacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosTicketsConfirmacion.SelectedIndexChanged
        'hideidDepositoTicketConfirmacion.Value = GridViewDatosTickets.SelectedValue
    End Sub

    Protected Sub CmdEliminarDeposito_Click(sender As Object, e As EventArgs) Handles cmdEliminarDeposito.Click
        cmdEliminarDeposito.Enabled = False
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTicketsConfirmacion WHERE idDepositoTicketConfirmacion = '" + hideidDepositoTicketConfirmacion.Value + "'"
        SqlDataSourceSeleccion.Delete()
        'Actualizamos la grilla
        ActualizarGrillaDatosTicketsConfirmacion()
    End Sub

    Private Sub GridViewDatosTicketsConfirmacion_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridViewDatosTicketsConfirmacion.RowEditing
        GridViewDatosTicketsConfirmacion.EditIndex = e.NewEditIndex
        Dim indice As Integer = e.NewEditIndex
        hideidDepositoTicketConfirmacion.Value = GridViewDatosTicketsConfirmacion.DataKeys(indice).Value
        'hideidDepositoTicketConfirmacion.Value = GridViewDatosTickets.SelectedValue
        cmdEliminarDeposito.Enabled = True
        SqlDataSourceDatosTicketsConfirmacion.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTicketsConfirmacion.DataBind()
    End Sub

    Private Sub GridViewDatosTicketsConfirmacion_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosTicketsConfirmacion.RowUpdating
        'Acá actualizamos los datos en la tabla y validamos los totales
        Dim iddepositoticketconfirmacion As String
        Dim fechadeposito As TextBox
        Dim banco As DropDownList
        Dim transaccion As TextBox
        Dim monto As TextBox
        Dim obsticketsconfirmacion As TextBox
        'Obtenemos los valores
        Dim row = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex)
        iddepositoticketconfirmacion = GridViewDatosTicketsConfirmacion.DataKeys(e.RowIndex).Value
        fechadeposito = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtFechaDeposito")
        banco = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("DdlBancos")
        transaccion = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtTransaccion")
        monto = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtMontoDeposito")
        obsticketsconfirmacion = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtObsTicketsConfirmacion")
        'Damos formato a la fecha seleccionada
        Dim fechanueva As String = CStr(CDate(fechadeposito.Text).Year) + "-" + CStr(CDate(fechadeposito.Text).Month) + "-" + CStr(CDate(fechadeposito.Text).Day)
        'Actualizamos los valores
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE DepositosTicketsConfirmacion SET FechaDeposito = '" + fechanueva + "', idBanco = '" + banco.Text.ToString + "', MontoDeposito = '" + monto.Text.ToString + "', Transaccion = '" + transaccion.Text.ToString + "', Usuario = '" + Membership.GetUser.ToString + "', Fecha = '" + Now.ToString + "', ObsTicketsConfirmacion = '" + obsticketsconfirmacion.Text.ToString + "' WHERE idDepositoTicketConfirmacion = '" + iddepositoticketconfirmacion + "'"
        SqlDataSourceSeleccion.Update()
        'Cerramos la edición
        GridViewDatosTicketsConfirmacion.EditIndex = -1
        ActualizarGrillaDatosTicketsConfirmacion()
        cmdEliminarDeposito.Enabled = False
        CalcularDiferenciaDepositos()
        e.Cancel = True
    End Sub

    Private Sub GridViewDatosTicketsConfirmacion_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs) Handles GridViewDatosTicketsConfirmacion.RowCancelingEdit
        GridViewDatosTicketsConfirmacion.EditIndex = -1
        cmdEliminarDeposito.Enabled = False
        SqlDataSourceDatosTicketsConfirmacion.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTicketsConfirmacion.DataBind()
        CalcularDiferenciaDepositos()
    End Sub

    Protected Sub CmdAgregarDepositoNuevo_Click(sender As Object, e As EventArgs) Handles cmdAgregarDepositoNuevo.Click
        If CDbl(txtDiferencia.Text.ToString) > 0 Then
            labelMessageNuevoDeposito.Text = ""
            'Verificamos primero si se ingresó información para agregar el nuevo depósito
            If txtFechaDepositoNuevo.Text = "" Or txtFechaDepositoNuevo.Text = " " Then
                labelMessageNuevoDeposito.Text = "Ingrese la fecha del Depósito nuevo"
                Exit Sub
            End If
            If txtMontoDepositoNuevo.Text = "" Or txtMontoDepositoNuevo.Text = " " Or txtMontoDepositoNuevo.Text = "0" Then
                labelMessageNuevoDeposito.Text = "Ingrese el monto del Depósito nuevo"
                Exit Sub
            End If
            If CDbl(txtMontoDepositoNuevo.Text.ToString) > CDbl(txtDiferencia.Text.ToString) Then
                labelMessageNuevoDeposito.Text = "Verifique el monto del Depósito"
                Exit Sub
            End If
            Dim banco As String = DdlBancosDepositoNuevo.SelectedItem.ToString
            Dim idbanconuevo As String = DdlBancosDepositoNuevo.SelectedValue.ToString
            If banco = "Efectivo" Then
                txtTransaccionDepositoNuevo.Text = "0000"
            Else
                If txtTransaccionDepositoNuevo.Text = "" Or txtTransaccionDepositoNuevo.Text = " " Then
                    labelMessageNuevoDeposito.Text = "Ingrese la transacción del Depósito nuevo"
                    Exit Sub
                End If
            End If
            If SubirDeposito() = False Then
                labelMessageNuevoDeposito.Text = "Error: falta archivo o no es .jpg .jpeg .gif o .bmp"
            Else
                labelMessageNuevoDeposito.Text = ""
                'Damos formato a la fecha seleccionada
                Dim fechadepositonuevo As String = CStr(CDate(txtFechaDepositoNuevo.Text).Year) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Month) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Day)
                'Agregamos los valores
                Dim foto As String = Convert.ToBase64String(FileUpload1.FileBytes, 0, FileUpload1.FileBytes.Length)
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTicketsConfirmacion (idDeposito, FechaDeposito, idBanco, MontoDeposito, Transaccion, Usuario, Fecha, FotoComprobante) VALUES ('" + hideidDeposito.Value + "', '" + fechadepositonuevo + "', '" + idbanconuevo + "', '" + txtMontoDepositoNuevo.Text.ToString + "', '" + txtTransaccionDepositoNuevo.Text.ToString + "', '" + Membership.GetUser.ToString + "', '" + Now.ToString + "', '" + foto + "')"
                SqlDataSourceSeleccion.Insert()
                'Actualizamos la Grilla
                ActualizarGrillaDatosTicketsConfirmacion()
                cmdEliminarDeposito.Enabled = False
                CalcularDiferenciaDepositos()
                'Limpiamos la info ingresada
                'LimpiarAgregarDepositos()
            End If
        End If
    End Sub

    Private Function SubirDeposito() As Boolean
        Dim Resultado As Boolean = False
        If IsPostBack = True Then
            Try
                If FileUpload1.HasFile = True Then
                    Dim fileExtension As String = System.IO.Path.GetExtension(FileUpload1.FileName).ToLower()
                    If fileExtension = ".jpg" Or fileExtension = ".gif" Or fileExtension = ".bmp" Or fileExtension = ".jpeg" Then
                        'Significa que estoy importando datos entonces sigo
                        Resultado = True
                    End If
                Else
                    Resultado = False
                End If
            Catch ex As Exception
                labelMessageNuevoDeposito.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        labelMessageExtracto.Text = ""
        If SubirArchivo() = False Then
            labelMessageExtracto.Text = "Error archivo no es .csv o no coincide con el Banco seleccionado"
        Else
            labelMessageExtracto.Text = ""
            ProcesarArchivo()
        End If
    End Sub

    Private Function SubirArchivo()
        Dim Resultado As Boolean = False
        Dim datoslinea() As String
        Dim linea As String
        Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/")
        Dim sr As StreamReader
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    hidearchivo.Value = AFUploader.FileName.ToString
                    Dim fileExtension As String = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If (rbCredicoop.Checked = True And fileExtension = ".csv") Or (rbSantander.Checked = True And fileExtension = ".csv") Then
                        'Significa que estoy importando datos entonces sigo
                        If rbCredicoop.Checked = True Then
                            path += "Credicoop/"
                        Else
                            path += "Santander/"
                        End If
                        Dim archivo As String = path + AFUploader.FileName
                        hidepath.Value = archivo
                        'Eliminamos los archivos en esa carpeta
                        For Each filepath As String In Directory.GetFiles(path)
                            File.Delete(filepath)
                        Next
                        AFUploader.PostedFile.SaveAs(archivo)
                        'Abro el archivo que se importó
                        sr = File.OpenText(archivo)
                        Dim line As String = ""
                        Dim x As Integer = 0
                        'Verificamos si el archivo subido corresponde al banco seleccionado
                        If rbCredicoop.Checked = True Then
                            'Estamos con un .csv separado por comas
                            While sr.Peek() <> -1
                                datoslinea = sr.ReadLine.Split(",")
                                If datoslinea.Length > 1 Then
                                    If (HttpUtility.HtmlDecode(datoslinea(0)).ToString <> "Fecha" And HttpUtility.HtmlDecode(datoslinea(1)).ToString <> "Concepto") Then
                                        'tenemos que cerrar y eliminar el archivo
                                        sr.Close()
                                        'Eliminamos los archivos en esa carpeta
                                        For Each filepath As String In Directory.GetFiles(path)
                                            File.Delete(filepath)
                                        Next
                                        Resultado = False
                                        Return Resultado
                                    Else
                                        Exit While
                                    End If
                                Else
                                    sr.Close()
                                End If
                            End While
                        Else
                            'Verifico para Santander
                            While sr.Peek() <> -1
                                datoslinea = sr.ReadLine.Split(",")
                                If datoslinea(0).Length > 0 Then
                                    linea = HttpUtility.HtmlDecode(datoslinea(0)).ToString()
                                    If InStr(linea, "Movimientos") = 0 Then
                                        ' La palabra "Movimientos" no está presente en la cadena.
                                        'tenemos que cerrar y eliminar el archivo
                                        sr.Close()
                                        'Eliminamos los archivos en esa carpeta
                                        For Each filepath As String In Directory.GetFiles(path)
                                            File.Delete(filepath)
                                        Next
                                        Resultado = False
                                        Return Resultado
                                    Else
                                        sr.Close()
                                        Exit While
                                    End If
                                End If
                            End While
                        End If
                        sr.Close()
                        AFUploader.ClearFileFromPersistedStore()
                        'Habilitamos entonces el procesamiento
                        Resultado = True
                    Else
                        Resultado = False
                    End If
                    Return Resultado
                End If
            Catch ex As Exception
                labelMessageExtracto.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function

    Private Sub ProcesarArchivo()
        'Procesamos la selección realizada
        labelMessageExtracto.Text = ""
        If rbCredicoop.Checked = True Then
            If ImportarCredicoop(hidepath.Value) Then
                labelMessageExtracto.Text = "Archivo " + hidearchivo.Value + " procesado"
            End If
        Else
            'Santander
            If ImportarSantander(hidepath.Value) Then
                labelMessageExtracto.Text = "Archivo " + hidearchivo.Value + " procesado"
            End If
        End If
    End Sub

    Private Function ImportarCredicoop(ByVal archivo As String)
        Dim datoslinea() As String
        Dim isFirstLine As Boolean = True ' Variable para controlar la primera línea
        Dim fecha As String
        Dim concepto As String
        Dim montodeposito As String
        Dim transaccion As String
        Dim idpsr As String = ""
        Dim dv As DataView
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            While (Not sr.EndOfStream)
                Dim line As String = sr.ReadLine()
                If Not isFirstLine Then ' Si no es la primera línea
                    datoslinea = line.Split(",")
                    fecha = datoslinea(0).ToString
                    fecha = Right(fecha, 4) + "-" + Mid(fecha, 4, 2) + "-" + Left(fecha, 2)
                    concepto = datoslinea(1).ToString
                    'Verificar si la primer palabra es "Credito"
                    If (Left(concepto, 7).ToString = "Credito") Then
                        Dim posVAR As Integer = Microsoft.VisualBasic.Strings.InStrRev(concepto, "-VAR")
                        Dim codigos As String = concepto.Substring(posVAR - 10, 8)
                        'concepto = Mid(concepto, 42, 8)
                        transaccion = datoslinea(2).ToString
                        montodeposito = datoslinea(4).ToString
                        'Obtengo el idPSR
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE DNI = '" + codigos + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idpsr = dr("idPSR").ToString
                            Next
                            'Buscamos el Ticket para confirmar
                            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE DepositosTickets SET Confirmado = '1', FechaConfirmacion = CONVERT(DATE, GETDATE()), Usuario = '" + Membership.GetUser.ToString + "', Transaccion = '" + transaccion + "', MontoConfirmacion = '" + montodeposito + "' WHERE FechaDeposito = '" + fecha + "' AND idPSR = '" + idpsr + "' AND (Confirmado = '0' OR Confirmado IS NULL) AND MontoDeposito = '" + montodeposito + "' AND idBanco = '2'"
                            SqlDataSourceSeleccion1.Update()
                        End If
                    End If
                    If sr.EndOfStream Then
                        Exit While
                    End If
                    'If (Left(concepto, 7).ToString = "Credito") Or (concepto.Contains("Transf. Inmediata e/Ctas. Dist. Titular")) And (Not concepto.Contains("Transf. Inmediata e/Ctas. Dist. Titular VAR Cta:")) Then
                    '    If (Left(concepto, 7).ToString = "Credito") Then
                    '        concepto = Mid(concepto, 42, 8)
                    '    Else
                    '        concepto = Replace(concepto, """", "")
                    '        concepto = Mid(concepto, 43, 8)
                    '    End If
                    '    transaccion = datoslinea(2).ToString
                    '    montodeposito = datoslinea(4).ToString
                    '    'Obtengo el idPSR
                    '    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE DNI = '" + concepto + "'"
                    '    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    '    If dv.Table.Rows.Count > 0 Then
                    '        For Each dr As DataRow In dv.Table.Rows
                    '            idpsr = dr("idPSR").ToString
                    '        Next
                    '        'Buscamos el Ticket para confirmar
                    '        SqlDataSourceSeleccion1.UpdateCommand = "UPDATE DepositosTickets SET Confirmado = '1', FechaConfirmacion = CONVERT(DATE, GETDATE()), Usuario = '" + Membership.GetUser.ToString + "', Transaccion = '" + transaccion + "', MontoConfirmacion = '" + montodeposito + "' WHERE FechaDeposito = '" + fecha + "' AND idPSR = '" + idpsr + "' AND (Confirmado = '0' OR Confirmado IS NULL) AND MontoDeposito = '" + montodeposito + "' AND idBanco = '2'"
                    '        SqlDataSourceSeleccion1.Update()
                    '    End If
                    'End If
                    'If sr.EndOfStream Then
                    '    Exit While
                    'End If
                Else
                        isFirstLine = False ' Marcar que ya pasamos la primera línea
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/Credicoop/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageExtracto.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarSantander(ByVal archivo As String)
        Dim datoslinea() As String
        Dim fechacompleta() As String
        Dim fecha As String
        Dim concepto As String
        Dim montodeposito As String
        Dim transaccion As String
        Dim idpsr As String = ""
        Dim dv As DataView
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            While sr.Peek() <> -1
                Dim line As String = sr.ReadLine()
                If line IsNot Nothing Then
                    If line.Contains(";") Then
                        datoslinea = line.Split(";")
                        If (datoslinea.Count > 1) Then
                            If datoslinea(0).ToString <> "Fecha" And Len(datoslinea(0).ToString) > 7 And Len(datoslinea(0).ToString) <= 10 And datoslinea(0).Contains("/") Then
                                fechacompleta = datoslinea(0).Split("/")
                                'Verificar si la fecha trae 2 dígitos para el día o para el mes y cambiar el código para conformar la fecha correspondiente
                                'fecha = Right(fecha, 4) + "-" + Mid(fecha, 4, 2) + "-" + Left(fecha, 2)
                                fecha = fechacompleta(2) + "-" + fechacompleta(1) + "-" + fechacompleta(0)
                                concepto = datoslinea(5).ToString
                                'Verificar si la primer palabra es "Transf"
                                If (Left(concepto, 6).ToString = "Transf") Then
                                    concepto = Right(concepto, 10)
                                    concepto = Left(concepto, 8)
                                    concepto = Replace(concepto, " ", "").ToString
                                    concepto = Replace(concepto, "/", "").ToString
                                    If concepto.Length = 8 Then
                                        transaccion = datoslinea(4).ToString
                                        montodeposito = Replace(datoslinea(6).ToString, ",00", "")
                                        montodeposito = Replace(montodeposito, ".", "")
                                        'Obtengo el idPSR
                                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE DNI = '" + concepto + "'"
                                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                                        If dv.Table.Rows.Count > 0 Then
                                            For Each dr As DataRow In dv.Table.Rows
                                                idpsr = dr("idPSR").ToString
                                            Next
                                            'Buscamos el Ticket para confirmar
                                            'SqlDataSourceSeleccion1.UpdateCommand = "UPDATE DepositosTickets SET Confirmado = '1', FechaConfirmacion = CONVERT(DATE, GETDATE()), Usuario = '" + Membership.GetUser.ToString + "', Transaccion = '" + transaccion + "', MontoConfirmacion = '" + montodeposito + "' WHERE FechaDeposito = '" + fecha + "' AND idPSR = '" + idpsr + "' AND (Confirmado = '0' OR Confirmado IS NULL) AND MontoDeposito = '" + montodeposito + "' AND idBanco = '3'"
                                            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE DepositosTickets SET Confirmado = '1', FechaConfirmacion = CONVERT(DATE, GETDATE()), Usuario = '" + Membership.GetUser.ToString + "', Transaccion = '" + transaccion + "', MontoConfirmacion = '" + montodeposito + "' WHERE FechaDeposito = '" + fecha + "' AND idPSR = '" + idpsr + "' AND MontoDeposito = '" + montodeposito + "' AND idBanco = '3'"
                                            SqlDataSourceSeleccion1.Update()
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/Santander/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageExtracto.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Sub GridViewDatosDeposito_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridViewDatosDeposito.RowEditing
        GridViewDatosDeposito.EditIndex = e.NewEditIndex
        Dim indice As Integer = e.NewEditIndex
        hideidSelloutMovimiento.Value = GridViewDatosDeposito.DataKeys(indice).Value
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
    End Sub

    Private Sub GridViewDatosDeposito_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs) Handles GridViewDatosDeposito.RowCancelingEdit
        GridViewDatosDeposito.EditIndex = -1
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        CalcularDiferenciaDepositos()
    End Sub

    Private Sub GridViewDatosDeposito_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosDeposito.RowUpdating
        'Acá actualizamos los datos en la tabla y validamos los totales
        Dim idselloutmovimiento As String
        Dim iddepositoticket As String = ""
        Dim idpsr As String = ""
        Dim fechadeposito As TextBox
        Dim banco As DropDownList
        Dim confirmacion As DropDownList
        Dim transaccion As TextBox
        Dim monto As TextBox
        Dim obsticketsconfirmacion As TextBox
        'Obtenemos los valores
        Dim index As Integer = e.RowIndex
        Dim row = GridViewDatosDeposito.Rows(index)
        idselloutmovimiento = GridViewDatosDeposito.DataKeys(index).Value
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idDepositoTicket, idPSR FROM [Vista_SelloutMovimientosTickets] WHERE idSelloutMovimiento = '" + idselloutmovimiento + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            iddepositoticket = dr("idDepositoTicket").ToString
            idpsr = dr("idPSR").ToString
        Next
        fechadeposito = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("txtFechaDeposito")
        banco = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("DdlBancos")
        confirmacion = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("DdlConfirmado")
        transaccion = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("txtTransaccion")
        monto = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("txtMontoDeposito")
        obsticketsconfirmacion = GridViewDatosDeposito.Rows(e.RowIndex).FindControl("txtObservaciones")
        'Obtenemos el estado de confirmación para actualizar
        Dim confirmadoValue As String = confirmacion.SelectedValue
        Dim confirmadoBit As Boolean = (confirmadoValue = "SI")
        'Damos formato a la fecha seleccionada
        Dim fechanueva As String = CStr(CDate(fechadeposito.Text).Year) + "-" + CStr(CDate(fechadeposito.Text).Month) + "-" + CStr(CDate(fechadeposito.Text).Day)
        'ARTURO - CÓDIGO PARA HACER PRUEBAS LUEGO ELIMINARLO 
        Dim celcaminante As String = ""
        If iddepositoticket = "0" Then
            'Tengo que agregarlo
            SqlDataSourceSeleccion.SelectCommand = "SELECT Celular FROM Personal WHERE idPersonal = '" + hideidCaminante.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                celcaminante = dr("Celular").ToString
            Next
            Dim indice As String = CStr(CDate(fechadeposito.Text).Year) + CStr(CDate(fechadeposito.Text).Month) + CStr(CDate(fechadeposito.Text).Day) + Now.Hour.ToString + Now.Minute.ToString + Now.Second.ToString + "5" + Right(celcaminante, 4).ToString
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTickets(idDeposito,IndiceDeposito,FechaDeposito,idBanco,MontoDeposito,Transaccion,idPSR,Confirmado,idSelloutMovimiento,Usuario,FechaConfirmacion,Observaciones) 
						VALUES ('" + hideidDeposito.Value + "','" + indice + "','" + fechanueva + "','" + banco.SelectedValue + "','" + monto.Text.ToString + "','" + transaccion.Text.ToString + "','" + idpsr + "','" + confirmadoBit.ToString() + "','" + idselloutmovimiento + "','" + Membership.GetUser.ToString + "','" + Now.ToString("yyyy-MM-dd") + "','" + obsticketsconfirmacion.Text.ToString + "') "
            SqlDataSourceSeleccion.Insert()
        Else
            'Vemos si no está confirmado y dejamos en blanco el usuario
            If confirmadoValue = "SI" Then
                'Actualizamos los valores           
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE DepositosTickets SET FechaDeposito = '" + fechanueva + "', idBanco = '" + banco.SelectedValue + "', MontoDeposito = '" + monto.Text.ToString + "', Transaccion = '" + transaccion.Text.ToString + "', Confirmado = '" + confirmadoBit.ToString() + "', Usuario = '" + Membership.GetUser.ToString + "', FechaConfirmacion = '" + Now.ToString("yyyy-MM-dd") + "', Observaciones = '" + obsticketsconfirmacion.Text.ToString + "' WHERE idDepositoTicket = '" + iddepositoticket + "'"
                SqlDataSourceSeleccion.Update()
            Else
                'Actualizamos los valores           
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE DepositosTickets SET FechaDeposito = '" + fechanueva + "', idBanco = '" + banco.SelectedValue + "', MontoDeposito = '" + monto.Text.ToString + "', Transaccion = '" + transaccion.Text.ToString + "', Confirmado = '" + confirmadoBit.ToString() + "', Usuario = '', FechaConfirmacion = NULL, Observaciones = '" + obsticketsconfirmacion.Text.ToString + "' WHERE idDepositoTicket = '" + iddepositoticket + "'"
                SqlDataSourceSeleccion.Update()
            End If
        End If
        'Cerramos la edición
        GridViewDatosDeposito.EditIndex = -1
        ActualizarGrillaDatosDepositosPendientes()
        'Calculamos la diferencia
        CalcularDiferenciaDepositos()
        e.Cancel = True
    End Sub

    Private Sub GridViewDatosDeposito_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewDatosDeposito.RowDataBound
        If Not IsDBNull(DataBinder.Eval(e.Row.DataItem, "idSelloutMovimiento")) Then
            'ddlSelloutMovimiento.SelectedValue = DataBinder.Eval(e.Row.DataItem, "idSelloutMovimiento").ToString()
        Else
            'ddlSelloutMovimiento.SelectedValue = ""
        End If
    End Sub
End Class