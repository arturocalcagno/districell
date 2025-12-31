Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports iTextSharp.text.pdf.codec.wmf

Public Class CerrarHrutas
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarGrillaDatosHrutas()
        SqlDataSourceDatosHrutas.SelectCommand = "SELECT * FROM Vista_HojasdeRutaResumen WHERE Estado = 'Abierta' ORDER BY Caminante, Fecha"
        GridViewDatosHrutas.DataBind()
        PanelPagosEfectivoHruta.Visible = False
    End Sub

    Protected Sub GridViewDatosHrutas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosHrutas.SelectedIndexChanged
        labelMessageHruta.Text = ""
        hideidHruta.Value = GridViewDatosHrutas.SelectedValue
        hideidDeposito.Value = ""
        cmdEliminarHruta.Enabled = False
        'Caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, Celular, FechaHruta FROM Vista_Hrutas WHERE idHruta = '" + hideidHruta.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidCaminante.Value = dr("idCaminante").ToString
            hideCelular.Value = dr("Celular").ToString
            hideFechaHruta.Value = dr("FechaHruta").ToString
        Next
        'Actualizamos psr y permitimos el ingreso de pagos la grilla de pagos registrados y si hay tickets
        ActualizarPSR()
        ActualizarGrillaDatosPagosTransferencia()
        ActualizarGrillaDatosPagosEfectivo()
    End Sub

    Private Sub ActualizarPSR()
        SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE idCaminante = '" + hideidCaminante.Value + "' AND Activo = 'SI' ORDER BY DetallePSR"
        DropDownListPSR.Items.Clear()
        DropDownListPSR.DataBind()
        DropDownListPSR.Items.Add("Seleccione PSR")
        DropDownListPSR.Enabled = True
        txtFechaPago.Text = Today.ToShortDateString
        txtFechaPago.Enabled = True
        DropDownListBancosPagos.SelectedIndex = -1
        DropDownListBancosPagos.Enabled = True
        txtTransaccionPago.Text = ""
        txtTransaccionPago.Enabled = True
        txtMontoPago.Text = ""
        txtMontoPago.Enabled = True
    End Sub

    Private Sub LimpiarAgregarDepositos()
        'Colocamos la fecha de hoy
        txtFechaDepositoNuevo.Text = Today.ToShortDateString
        DdlBancosDepositoNuevo.SelectedIndex = -1
        txtTransaccionDepositoNuevo.Text = ""
        txtMontoDepositoNuevo.Text = ""
    End Sub

    Private Sub ActualizarGrillaDatosTickets()
        SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTicketsConfirmacion] WHERE idHruta = '" + hideidHruta.Value + "' AND Usuario IS NULL ORDER BY FechaDeposito, Banco"
        GridViewDatosTickets.DataBind()
        If GridViewDatosTickets.Rows.Count > 0 Then
            PanelTickets.Visible = True
            'Buscamos el idDeposito
            SqlDataSourceSeleccion.SelectCommand = "SELECT idDeposito FROM Depositos WHERE idHruta = '" + hideidHruta.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidDeposito.Value = dr("idDeposito").ToString
            Next
            ActualizarGrillaDatosTicketsConfirmacion()
        Else
            'PanelTickets.Visible = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosTicketsConfirmacion()
        'SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTickets] WHERE idDeposito = '" + hideidDeposito.Value + "' AND Transaccion <> '0000' ORDER BY FechaDeposito, Banco"
        SqlDataSourceDatosTicketsConfirmacion.SelectCommand = "SELECT * FROM [Vista_DepositosTicketsConfirmacion] WHERE idHruta = '" + hideidHruta.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTicketsConfirmacion.DataBind()
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS Deposito FROM Vista_DepositosTickets WHERE idHruta = '" + hideidHruta.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count = 0 Then
            txtDepositos.Text = "0"
        Else
            For Each dr As DataRow In dv.Table.Rows
                If dr("Deposito").ToString <> "" Then
                    txtDepositos.Text = dr("Deposito").ToString
                Else
                    txtDepositos.Text = "0"
                End If
            Next
        End If
        'Conformamos el texto txtOperacion.Text
        CalcularTransaccion()
        'Calculamos la diferencia
        CalcularDiferenciaDepositos()
        LimpiarAgregarDepositos()
    End Sub

    Private Sub CalcularTransaccion()
        Dim nuevaobservacion As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT Observaciones FROM Vista_DepositosTicketsConfirmacion WHERE idHruta = '" + hideidHruta.Value + "' ORDER BY FechaDeposito, Banco"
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
        txtDiferencia.Text = CStr(CDbl(txtDeuda.Text) - CDbl(txtDepositos.Text))
        If txtDiferencia.Text = "0" Then
            cmdCerrarHruta.Enabled = True
        Else
            cmdCerrarHruta.Enabled = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosPagosTransferencia()
        Dim dv As DataView
        Dim montodeposito As String = ""
        SqlDataSourceDatosPagosTransferenciaHruta.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosPagosTransferenciaHruta.DataBind()
        If GridViewDatosPagosTransferenciaHruta.Rows.Count > 0 Then
            PanelDatosPagosTransferenciaHruta.Visible = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total, SUM(MontoDeposito) AS MontoDeposito FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco <> '4'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                Dim total As String = dr("Total").ToString
                montodeposito = dr("MontoDeposito").ToString
                txtTransferenciasPSR.Text = montodeposito
            Next
        Else
            txtTransferenciasPSR.Text = "0"
        End If
    End Sub

    Private Sub ActualizarGrillaDatosPagosEfectivo()
        Dim dv As DataView
        SqlDataSourceDatosPagosEfectivoHruta.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco = '4' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosPagosEfectivoHruta.DataBind()
        If GridViewDatosPagosEfectivoHruta.Rows.Count > 0 Then
            PanelPagosEfectivoHruta.Visible = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND idBanco = '4'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            'Actualizamos la grilla de tickets          
            ActualizarGrillaDatosTickets()
            cmdEliminarHruta.Enabled = False
            'Habilitamos el panel para agregar depósitos
            txtFechaDepositoNuevo.Enabled = True
            DdlBancosDepositoNuevo.Enabled = True
            txtTransaccionDepositoNuevo.Enabled = True
            txtMontoDepositoNuevo.Enabled = True
            LimpiarAgregarDepositos()
            PanelTicketsConfirmacion.Visible = True
        Else
            txtDeuda.Text = "0"
            PanelPagosEfectivoHruta.Visible = False
            PanelTickets.Visible = False
            txtFechaDepositoNuevo.Enabled = False
            DdlBancosDepositoNuevo.Enabled = False
            txtTransaccionDepositoNuevo.Enabled = False
            txtMontoDepositoNuevo.Enabled = False
            PanelTicketsConfirmacion.Visible = False
            'Verificamos si el mismo Caminante tiene hojas de ruta posteriores a la actual y en ese caso permitimos que se elimine
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idHruta) FROM Hrutas WHERE Fecha > '" + hideFechaHruta.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                cmdEliminarHruta.Enabled = True
            End If
        End If
        ActualizarGrillaDatosTicketsConfirmacion()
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

    Protected Sub cmdEliminarDeposito_Click(sender As Object, e As EventArgs) Handles cmdEliminarDeposito.Click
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
        SqlDataSourceDatosTicketsConfirmacion.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE idHruta = '" + hideidHruta.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTicketsConfirmacion.DataBind()
    End Sub

    Private Sub GridViewDatosTicketsConfirmacion_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosTicketsConfirmacion.RowUpdating
        'Acá actualizamos los datos en la tabla y validamos los totales
        Dim iddepositoticketconfirmacion As String
        Dim fechadeposito As TextBox
        Dim banco As DropDownList
        Dim transaccion As TextBox
        Dim monto As TextBox
        'Obtenemos los valores
        Dim row = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex)
        iddepositoticketconfirmacion = GridViewDatosTicketsConfirmacion.DataKeys(e.RowIndex).Value
        fechadeposito = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtFechaDeposito")
        banco = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("DdlBancos")
        transaccion = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtTransaccion")
        monto = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex).FindControl("txtMontoDeposito")
        'Damos formato a la fecha seleccionada
        Dim fechanueva As String = CStr(CDate(fechadeposito.Text).Year) + "-" + CStr(CDate(fechadeposito.Text).Month) + "-" + CStr(CDate(fechadeposito.Text).Day)
        'Actualizamos los valores
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE DepositosTicketsConfirmacion SET FechaDeposito = '" + fechanueva + "', idBanco = '" + banco.Text.ToString + "', MontoDeposito = '" + monto.Text.ToString + "', Transaccion = '" + transaccion.Text.ToString + "', Usuario = '" + Membership.GetUser.ToString + "', Fecha = '" + Now.ToString + "' WHERE idDepositoTicketConfirmacion = '" + iddepositoticketconfirmacion + "'"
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

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        labelMessageDeposito.Text = ""
        If txtFechaDepositoNuevo.Enabled = False Then
            labelMessageDeposito.Text = "Seleccione una Hoja de Ruta"
            Exit Sub
        End If
        'Verificamos primero si se ingresó información para agregar el nuevo depósito
        If txtFechaDepositoNuevo.Text = "" Or txtFechaDepositoNuevo.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la fecha del Depósito nuevo"
            Exit Sub
        End If
        If txtMontoDepositoNuevo.Text = "" Or txtMontoDepositoNuevo.Text = " " Or txtMontoDepositoNuevo.Text = "0" Then
            labelMessageDeposito.Text = "Ingrese el monto del Depósito nuevo"
            Exit Sub
        End If
        If CDbl(txtMontoDepositoNuevo.Text.ToString) > CDbl(txtDiferencia.Text.ToString) Then
            labelMessageDeposito.Text = "Verifique el monto del Depósito"
            Exit Sub
        End If
        Dim banco As String = DdlBancosDepositoNuevo.SelectedItem.ToString
        Dim idbanconuevo As String = DdlBancosDepositoNuevo.SelectedValue.ToString
        If banco = "Efectivo" Then
            txtTransaccionDepositoNuevo.Text = "0000"
        Else
            If txtTransaccionDepositoNuevo.Text = "" Or txtTransaccionDepositoNuevo.Text = " " Then
                labelMessageDeposito.Text = "Ingrese la transacción del Depósito nuevo"
                Exit Sub
            End If
        End If
        If SubirArchivo() = False Then
            labelMessageDeposito.Text = "Error: falta archivo o no es .jpg .jpeg .gif o .bmp"
        Else
            labelMessageDeposito.Text = ""
            'Damos formato a la fecha seleccionada
            Dim fechadepositonuevo As String = CStr(CDate(txtFechaDepositoNuevo.Text).Year) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Month) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Day)
            'Buscamos el idDeposito
            SqlDataSourceSeleccion.SelectCommand = "SELECT idDeposito FROM Depositos WHERE idHruta = '" + hideidHruta.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidDeposito.Value = dr("idDeposito").ToString
            Next
            If hideidDeposito.Value = "" Then
                'Agregamos el depósito
                Dim operacion As String = CDate(txtFechaDepositoNuevo.Text).Year.ToString + CDate(txtFechaDepositoNuevo.Text).Month.ToString + CDate(txtFechaDepositoNuevo.Text).Day.ToString + "0000019" + Right(hideCelular.Value, 4).ToString
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Depositos (Fecha, Confirmado, idPersonal, Operacion, idHruta) VALUES ('" + fechadepositonuevo + "', '0', '" + hideidCaminante.Value + "', '" + operacion + "', '" + hideidHruta.Value + "')"
                SqlDataSourceSeleccion.Insert()
                SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Depositos WHERE Operacion = '" + operacion + "'"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr As DataRow In dv.Table.Rows
                    hideidDeposito.Value = dr("idDeposito").ToString
                Next
            End If
            'Agregamos el ticket
            Dim foto As String = Convert.ToBase64String(AFUploader.FileBytes, 0, AFUploader.FileBytes.Length)
            Dim indicedeposito As String = CDate(txtFechaDepositoNuevo.Text).Year.ToString + CDate(txtFechaDepositoNuevo.Text).Month.ToString + CDate(txtFechaDepositoNuevo.Text).Day.ToString + Now.Hour.ToString + Now.Minute.ToString + Now.Second.ToString + "5" + Right(hideCelular.Value, 4).ToString
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTickets (idDeposito, IndiceDeposito, FechaDeposito, Transaccion, idBanco, MontoDeposito, FotoComprobante) VALUES ('" + hideidDeposito.Value + "', '" + indicedeposito + "', '" + fechadepositonuevo + "', '" + txtTransaccionDepositoNuevo.Text.ToString + "', '" + idbanconuevo + "', '" + txtMontoDepositoNuevo.Text.ToString + "', '" + foto + "')"
            SqlDataSourceSeleccion.Insert()
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTicketsConfirmacion (idDeposito, FechaDeposito, idBanco, MontoDeposito, Transaccion, Usuario, Fecha, FotoComprobante) VALUES ('" + hideidDeposito.Value + "', '" + fechadepositonuevo + "', '" + idbanconuevo + "', '" + txtMontoDepositoNuevo.Text.ToString + "', '" + txtTransaccionDepositoNuevo.Text.ToString + "', '" + Membership.GetUser.ToString + "', '" + Now.ToString + "', '" + foto + "')"
            SqlDataSourceSeleccion.Insert()
            'Actualizamos la Grilla
            ActualizarGrillaDatosTicketsConfirmacion()
            cmdEliminarDeposito.Enabled = False
        End If
    End Sub

    Private Function SubirArchivo() As Boolean
        Dim Resultado As Boolean = False
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    Dim fileExtension As String = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If fileExtension = ".jpg" Or fileExtension = ".gif" Or fileExtension = ".bmp" Or fileExtension = ".jpeg" Then
                        'Significa que estoy importando datos entonces sigo
                        Resultado = True
                    End If
                Else
                    Resultado = False
                End If
            Catch ex As Exception
                labelMessageDeposito.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function

    Protected Sub IBProcesarArchivoPago_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivoPago.Click
        labelMessagePago.Text = ""
        If txtFechaPago.Enabled = False Then
            labelMessageDeposito.Text = "Seleccione una Hoja de Ruta"
            Exit Sub
        End If
        'Verificamos primero si se ingresó información para agregar el nuevo depósito
        If txtFechaPago.Text = "" Or txtFechaPago.Text = " " Then
            labelMessagePago.Text = "Ingrese la fecha del Pago nuevo"
            Exit Sub
        End If
        If txtMontoPago.Text = "" Or txtMontoPago.Text = " " Or txtMontoPago.Text = "0" Then
            labelMessagePago.Text = "Ingrese el monto del Pago nuevo"
            Exit Sub
        End If
        Dim psr As String = DropDownListPSR.SelectedItem.ToString
        Dim idPSR As String = DropDownListPSR.SelectedValue.ToString
        Dim posPSR As String = ""
        If psr = "Seleccione PSR" Then
            labelMessagePago.Text = "Seleccione el PSR"
            Exit Sub
        Else
            'Con el ID del PSR obtento el NroPOS
            SqlDataSourceSeleccion.SelectCommand = "SELECT NroPOS FROM PSR WHERE idPSR = '" + idPSR + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                posPSR = dr("NroPOS").ToString
            Next
        End If
        Dim banco As String = DropDownListBancosPagos.SelectedItem.ToString
        Dim idbanconuevo As String = DropDownListBancosPagos.SelectedValue.ToString
        If banco = "Efectivo" Then
            txtTransaccionPago.Text = "0000"
        Else
            If txtTransaccionPago.Text = "" Or txtTransaccionPago.Text = " " Then
                labelMessagePago.Text = "Ingrese la transacción del Pago nuevo"
                Exit Sub
            End If
        End If
        If SubirArchivoPago() = False Then
            labelMessagePago.Text = "Error: falta archivo o no es .jpg .jpeg .gif o .bmp"
        Else
            labelMessagePago.Text = ""
            'Damos formato a la fecha seleccionada
            Dim fechapagonuevo As String = CStr(CDate(txtFechaPago.Text).Year) + "-" + CStr(CDate(txtFechaPago.Text).Month) + "-" + CStr(CDate(txtFechaPago.Text).Day)
            Dim horaActual As Date = Now
            Dim horapagonuevo As String = Format(horaActual, "HH:mm:ss")
            Dim indice As String = CStr(CDate(txtFechaPago.Text).Year) + CStr(CDate(txtFechaPago.Text).Month) + CStr(CDate(txtFechaPago.Text).Day) + Format(horaActual, "HHmmss") + "49999"
            Dim campos As String = "Fecha,Hora,Importe,CelCaminante,idPersonal,NroPosPSR,idPSR,Observaciones,Indice,NIM,Concepto,Usuario,IndicePretups,Latitud,Longitud,idHruta,idMotivoSelloutNoCobranza,Fueraruta,FechaHora,GeoSellout"
            Dim datos As String = "'" + fechapagonuevo + "', '" + horapagonuevo + "', '" + txtMontoPago.Text.ToString + "', '" + hideCelular.Value + "', '" + hideidCaminante.Value + "', '" + posPSR + "', '" + idPSR + "', '', '" + indice + "', '', '4', '" + Membership.GetUser.ToString + "', '', '-32.8950432692819', '-68.84678412552829', '" + hideidHruta.Value + "', '0', '0', CONVERT(datetime, '" + fechapagonuevo + " " + horapagonuevo + "', 120), geography::Point(-32.8950432692819,-68.84678412552829,4326)"
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO dbo.SelloutMovimientos (" + campos + ") VALUES (" + datos + ")"
            SqlDataSourceSeleccion.Insert()
            'Buscamos el idSelloutMovimiento
            Dim idselloutmovimiento As String = ""
            SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + indice + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                idselloutmovimiento = dr("idSelloutMovimiento").ToString
            Next
            'Verificamos si existe algún depósito
            Dim iddeposito As String = ""
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Depositos WHERE idHruta = '" + hideidHruta.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                iddeposito = dr("idDeposito").ToString
            Next
            If iddeposito = "" Then
                'Agregamos el depósito
                Dim operacion As String = CDate(txtFechaDepositoNuevo.Text).Year.ToString + CDate(txtFechaDepositoNuevo.Text).Month.ToString + CDate(txtFechaDepositoNuevo.Text).Day.ToString + "00000199999"
                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Depositos (Fecha, Confirmado, idPersonal, Operacion, idHruta) VALUES ('" + fechapagonuevo + "', '0', '" + hideidCaminante.Value + "', '" + operacion + "', '" + hideidHruta.Value + "')"
                SqlDataSourceSeleccion.Insert()
                SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Depositos WHERE Operacion = '" + operacion + "'"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr As DataRow In dv.Table.Rows
                    iddeposito = dr("idDeposito").ToString
                Next
            End If
            'Agregamos el ticket
            Dim foto As String = Convert.ToBase64String(AFUploaderPago.FileBytes, 0, AFUploaderPago.FileBytes.Length)
            Dim indicedeposito As String = CDate(txtFechaDepositoNuevo.Text).Year.ToString + CDate(txtFechaDepositoNuevo.Text).Month.ToString + CDate(txtFechaDepositoNuevo.Text).Day.ToString + Now.Hour.ToString + Now.Minute.ToString + Now.Second.ToString + "59999"
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTickets (idDeposito, IndiceDeposito, FechaDeposito, idBanco, MontoDeposito, FotoComprobante, idPSR, idSelloutMovimiento) VALUES ('" + iddeposito + "', '" + indicedeposito + "', '" + fechapagonuevo + "', '" + idbanconuevo + "', '" + txtMontoPago.Text.ToString + "', '" + foto + "', '" + idPSR + "', '" + idselloutmovimiento + "')"
            SqlDataSourceSeleccion.Insert()
            'Actualizamos psr y permitimos el ingreso de pagos la grilla de pagos registrados y si hay tickets
            ActualizarPSR()
            ActualizarGrillaDatosPagosTransferencia()
            ActualizarGrillaDatosPagosEfectivo()
        End If
    End Sub

    Private Function SubirArchivoPago() As Boolean
        Dim Resultado As Boolean = False
        If IsPostBack = True Then
            Try
                If AFUploaderPago.HasFile = True Then
                    Dim fileExtension As String = System.IO.Path.GetExtension(AFUploaderPago.FileName).ToLower()
                    If fileExtension = ".jpg" Or fileExtension = ".gif" Or fileExtension = ".bmp" Or fileExtension = ".jpeg" Then
                        'Significa que estoy importando datos entonces sigo
                        Resultado = True
                    End If
                Else
                    Resultado = False
                End If
            Catch ex As Exception
                labelMessageDeposito.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function
    Protected Sub cmdCerrarHruta_Click(sender As Object, e As EventArgs) Handles cmdCerrarHruta.Click
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Hrutas SET Estado = 'Cerrada' WHERE idHruta = '" + hideidHruta.Value + "'"
        SqlDataSourceSeleccion.Update()
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Depositos SET Observaciones = '" + txtOperacion.Text.ToString + "' WHERE idHruta = '" + hideidHruta.Value + "'"
        SqlDataSourceSeleccion.Update()
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientos SET Observaciones = '" + txtOperacion.Text.ToString + "' WHERE idHruta = '" + hideidHruta.Value + "' AND Concepto = '4'"
        SqlDataSourceSeleccion.Update()
        'Finalmente ocultamos los paneles y refrescamos la grilla de hojas de ruta
        PanelDatosPagosTransferenciaHruta.Visible = False
        PanelPagosEfectivoHruta.Visible = False
        txtFechaPago.Enabled = False
        DropDownListPSR.Enabled = False
        DropDownListBancosPagos.Enabled = False
        txtTransaccionPago.Enabled = False
        txtMontoPago.Enabled = False
        PanelTickets.Visible = False
        txtFechaDepositoNuevo.Enabled = False
        DdlBancosDepositoNuevo.Enabled = False
        txtTransaccionDepositoNuevo.Enabled = False
        txtMontoDepositoNuevo.Enabled = False
        PanelTicketsConfirmacion.Visible = False
        SqlDataSourceDatosHrutas.SelectCommand = "Select * From Vista_HojasdeRutaResumen Where Estado = 'Abierta' ORDER BY Caminante, Fecha"
        GridViewDatosHrutas.DataBind()
    End Sub

    Private Sub GridViewDatosTicketsConfirmacion_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles GridViewDatosTicketsConfirmacion.RowDeleting
        Dim row = GridViewDatosTicketsConfirmacion.Rows(e.RowIndex)
        Dim iddepositoticketconfirmacion As String = GridViewDatosTicketsConfirmacion.DataKeys(e.RowIndex).Value
        Dim iddeposito As String = ""
        Dim idbanco As String = ""
        Dim montodeposito As String = ""
        Dim transaccion As String = ""
        'Buscamos el depósito asociado
        SqlDataSourceSeleccion.SelectCommand = "SELECT idDeposito, idBanco, MontoDeposito, Transaccion FROM Vista_DepositosTicketsConfirmacion WHERE idDepositoTicketConfirmacion = '" + iddepositoticketconfirmacion + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            iddeposito = dr("idDeposito").ToString
            idbanco = dr("idBanco").ToString
            montodeposito = dr("MontoDeposito").ToString
            transaccion = dr("Transaccion").ToString
        Next
        'Buscamos y Eliminamos
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTicketsConfirmacion WHERE idDeposito = '" + iddeposito + "' AND idBanco = '" + idbanco + "' AND MontoDeposito = '" + montodeposito + "' AND Transaccion = '" + transaccion + "'"
        SqlDataSourceSeleccion.Delete()
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTickets WHERE idDeposito = '" + iddeposito + "' AND idBanco = '" + idbanco + "' AND MontoDeposito = '" + montodeposito + "' AND Transaccion = '" + transaccion + "'"
        SqlDataSourceSeleccion.Delete()
        'Si no quedan tickets eliminamos la tabla depositos
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idDeposito) AS Depositos FROM DepositosTickets WHERE idDeposito = '" + iddeposito + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                If dr("Depositos").ToString = "0" Then
                    SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM Depositos WHERE idDeposito = '" + iddeposito + "'"
                    SqlDataSourceSeleccion1.Delete()
                End If
            Next
        End If
        GridViewDatosTicketsConfirmacion.EditIndex = -1
        'Actualizamos las Grillas
        ActualizarGrillaDatosTickets()
        ActualizarGrillaDatosTicketsConfirmacion()
        e.Cancel = True
    End Sub

    Protected Sub cmdEliminarHruta_Click(sender As Object, e As EventArgs) Handles cmdEliminarHruta.Click
        cmdEliminarHruta.Enabled = False
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Hrutas WHERE idHruta = '" + hideidHruta.Value + "'"
        SqlDataSourceSeleccion.Delete()
        labelMessageHruta.Text = "H. de Ruta Eliminada"
        'Finalmente ocultamos los paneles y refrescamos la grilla de hojas de ruta
        PanelPagosEfectivoHruta.Visible = False
        PanelTickets.Visible = False
        txtFechaDepositoNuevo.Enabled = False
        DdlBancosDepositoNuevo.Enabled = False
        txtTransaccionDepositoNuevo.Enabled = False
        txtMontoDepositoNuevo.Enabled = False
        PanelTicketsConfirmacion.Visible = False
        SqlDataSourceDatosHrutas.SelectCommand = "Select * From Vista_HojasdeRutaResumen Where Estado = 'Abierta' ORDER BY Caminante, Fecha"
        GridViewDatosHrutas.DataBind()
    End Sub
End Class