Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class DepositosBancoNew
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarGrillaDatosDepositos()
        SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT idDeposito, Hruta, FechaHruta, Operacion, Fecha, Transacciones, Total FROM [Vista_Depositos] WHERE idPersonal = '" + hideidCaminante.Value + "' AND Confirmado = 'False' AND Estado = 'Cerrada' ORDER BY Fecha DESC"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            PanelTickets.Visible = False
        Else
            PanelGrillaDepositosPendientes.Visible = False
            PanelTickets.Visible = False
            PanelTicketsConfirmacion.Visible = False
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

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        PanelTickets.Visible = False
        PanelTicketsConfirmacion.Visible = False
        PanelDatosDeposito.Visible = False
        PanelAgregarDepositos.Visible = False
        If hideidCaminante.Value = "Seleccionar" Then
            PanelGrillaDepositosPendientes.Visible = False
            PanelTickets.Visible = False
            PanelTicketsConfirmacion.Visible = False
            PanelDatosDeposito.Visible = False
            PanelAgregarDepositos.Visible = False
        Else
            ActualizarGrillaDatosDepositos()
        End If
    End Sub

    Protected Sub GridViewDatosDepositosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosPendientes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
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
            'Hacemos lo mismo con los DepositosTickets
            SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento IS NOT NULL AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutMovimientos)"
            SqlDataSourceSeleccion1.Delete()
        End If
        'Actualizamos la grilla de depósitos pendientes
        ActualizarGrillaDatosDepositosPendientesNew()
        'Actualizamos la grilla de tickets
        PanelTickets.Visible = True
        PanelTicketsConfirmacion.Visible = True
        PanelAgregarDepositos.Visible = True
        LimpiarAgregarDepositos()
        ActualizarGrillaDatosTickets()
        ActualizarGrillaDatosTicketsConfirmacion()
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
        'Calculamos la diferencia
        CalcularDiferenciaDepositos()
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
        txtDiferencia.Text = CStr(CDbl(txtDeuda.Text) - CDbl(txtDepositos.Text))
        If txtDiferencia.Text = "0" Then
            cmdGuardarDeposito.Enabled = True
        Else
            cmdGuardarDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientesNew()
        Dim dv As DataView
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        If GridViewDatosDeposito.Rows.Count > 0 Then
            PanelDatosDeposito.Visible = True
            cmdGuardarDeposito.Enabled = False
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            PanelDatosDeposito.Enabled = True
        Else
            PanelDatosDeposito.Visible = False
        End If
    End Sub

    Protected Sub cmdGuardarDeposito_Click(sender As Object, e As EventArgs) Handles cmdGuardarDeposito.Click
        'Finalmente actualizamos el Depósito cambiando el estado, agregando la fecha y usuario
        cmdGuardarDeposito.Enabled = False
        Dim usuario As String = Membership.GetUser.ToString
        Dim fecha As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Depositos SET Confirmado = 'True', FechaConfirmacion = '" + fecha + "', Usuario = '" + usuario + "' WHERE idDeposito = '" + hideidDeposito.Value + "' "
        SqlDataSourceSeleccion.Update()
        'Agregamos el depósito en las tablas de selloutmovimientos
        'AgregarDeposito()
        'PanelGrillaDepositosPendientes.Enabled = False
        labelMessageDeposito.Text = "El Depósito ha sido registrado exitosamente"
        PanelTickets.Visible = False
        PanelDatosDeposito.Visible = False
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

    Protected Sub cmdAgregarDepositoNuevo_Click(sender As Object, e As EventArgs) Handles cmdAgregarDepositoNuevo.Click
        labelMessageDeposito.Text = ""
        'Verificamos primero si se ingresó información para agregar el nuevo depósito
        If txtFechaDepositoNuevo.Text = "" Or txtFechaDepositoNuevo.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la fecha del Depósito nuevo"
            Exit Sub
        End If
        Dim idbanconuevo As String = DdlBancosDepositoNuevo.SelectedValue.ToString
        If txtTransaccionDepositoNuevo.Text = "" Or txtTransaccionDepositoNuevo.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la transacción del Depósito nuevo"
            Exit Sub
        End If
        If txtMontoDepositoNuevo.Text = "" Or txtMontoDepositoNuevo.Text = " " Or txtMontoDepositoNuevo.Text = "0" Then
            labelMessageDeposito.Text = "Ingrese el monto del Depósito nuevo"
            Exit Sub
        End If
        'Damos formato a la fecha seleccionada
        Dim fechadepositonuevo As String = CStr(CDate(txtFechaDepositoNuevo.Text).Year) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Month) + "-" + CStr(CDate(txtFechaDepositoNuevo.Text).Day)
        'Agregamos los valores
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO DepositosTicketsConfirmacion (idDeposito, FechaDeposito, idBanco, MontoDeposito, Transaccion, Usuario, Fecha) VALUES ('" + hideidDeposito.Value + "', '" + fechadepositonuevo + "', '" + idbanconuevo + "', '" + txtMontoDepositoNuevo.Text.ToString + "', '" + txtTransaccionDepositoNuevo.Text.ToString + "', '" + Membership.GetUser.ToString + "', '" + Now.ToString + "')"
        SqlDataSourceSeleccion.Insert()
        'Actualizamos la Grilla
        ActualizarGrillaDatosTicketsConfirmacion()
        cmdEliminarDeposito.Enabled = False
        CalcularDiferenciaDepositos()
        'Limpiamos la info ingresada
        LimpiarAgregarDepositos()
    End Sub
End Class