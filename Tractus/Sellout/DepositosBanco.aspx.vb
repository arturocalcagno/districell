Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class DepositosBanco
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack Then
            'EliminarDuplicadosDepositos()
            'CerrarHojasRutaAbiertas()
        End If
    End Sub

    Private Sub EliminarDuplicadosDepositos()
        'Busco los depósitos con índice duplicado
        Dim dv1 As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT IndiceDeposito, count(*) AS Total, idDeposito FROM DepositosTickets GROUP BY IndiceDeposito, idDeposito HAVING count(*) > 1"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim indicedeposito As String = ""
        Dim idDeposito As String = ""
        Dim observaciones As String = ""
        Dim total As Integer = 0
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                observaciones = ""
                indicedeposito = dr("IndiceDeposito").ToString
                idDeposito = dr("idDeposito").ToString
                total = CInt(dr("Total").ToString) - 1
                'Para este índice tengo que eliminar del segundo registro en adelante
                SqlDataSourceSeleccion1.DeleteCommand = "DELETE FROM DepositosTickets WHERE idDepositoTicket IN (SELECT TOP " + CStr(total) + " idDepositoTicket FROM DepositosTickets WHERE IndiceDeposito = '" + indicedeposito + "' ORDER BY idDepositoTicket DESC)"
                SqlDataSourceSeleccion1.Delete()
                'Finalmente actualizamos el campo Observaciones de Depositos para poder hacer comparaciones con SelloutMovimientos
                SqlDataSourceSeleccion1.SelectCommand = "SELECT Observaciones FROM Vista_DepositosTickets WHERE idDeposito = '" + idDeposito + "'"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr1 As DataRow In dv1.Table.Rows
                    If observaciones <> "" Then
                        observaciones = observaciones + ", "
                    End If
                    observaciones = observaciones + dr1("Observaciones").ToString
                Next
                'Finalmente actualizamos
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE Depositos SET Observaciones = '" + observaciones + "' WHERE idDeposito = '" + idDeposito + "'"
                SqlDataSourceSeleccion1.Update()
            Next
        End If
    End Sub
    Private Sub CerrarHojasRutaAbiertas()
        'Verificamos las hojas de ruta abierta con otras abiertas anteriormente para el mismo caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, COUNT(*) AS Total FROM Vista_HojasdeRutaResumen WHERE Estado = 'Abierta' GROUP BY idCaminante HAVING count(*) > 1"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim idCaminante As String = ""
        Dim total As Integer = 0
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idCaminante = dr("idCaminante").ToString
                total = CInt(dr("Total").ToString) - 1
                'Para este índice tengo que cambiar el estado a Cerrada para las anteriores a la última fecha
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE Hrutas SET Estado = 'Cerrada' WHERE idHruta IN (SELECT TOP " + CStr(total) + " idHruta FROM Vista_HojasdeRutaResumen WHERE idCaminante = '" + idCaminante + "' AND Estado = 'Abierta' ORDER BY Fecha)"
                SqlDataSourceSeleccion1.Update()
            Next
        End If
    End Sub
    Private Sub ActualizarGrillaDatosDepositos()
        SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT idDeposito, Hruta, FechaHruta, Operacion, Fecha, Transacciones, Total FROM [Vista_Depositos] WHERE idPersonal = '" + hideidCaminante.Value + "' AND Confirmado = 'False' AND Estado = 'Cerrada' ORDER BY Fecha DESC"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            PanelTickets.Visible = False
            'ImgBGuardarDeposito.Enabled = False
        Else
            PanelGrillaDepositosPendientes.Visible = False
            PanelTickets.Visible = False
            'ImgBGuardarDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarListaCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT DISTINCT idPersonal, Caminante FROM Vista_Depositos WHERE Confirmado = 'False' AND Estado = 'Cerrada' GROUP BY idPersonal, Caminante ORDER BY Caminante"
        DropDownListCaminantes.Items.Clear()
        DropDownListCaminantes.Items.Add("Seleccionar")
        DropDownListCaminantes.DataBind()
        DropDownListCaminantes.SelectedIndex = -1
        hideidCaminante.Value = ""
        'If DropDownListCaminantes.Items.Count > 1 Then
        '    PanelGrillaDepositosPendientes.Enabled = True
        'Else
        '    PanelGrillaDepositosPendientes.Enabled = False
        'End If
    End Sub

    Private Sub ActualizarDeposito()
        'Dim actual As String = "Fecha='" + hidefecha.Value + "',Hora='" + txtHoraDeposito.Text + "',Importe='" + Replace(CDbl(txtMontoDeposito.Text.ToString).ToString, ",", ".") + "',"
        'actual = actual + "Observaciones='Transacción N° " + txtOperacion.Text + "',Indice='" + hideindice.Value + "'"
        ''Actualizamos
        'SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientos SET " + CStr(actual) + " WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento8.Value + "'"
        'SqlDataSourceSeleccion.Update()
        'labelMessageDeposito.Text = "Los datos han sido modificados exitosamente"
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        PanelTickets.Visible = False
        PanelDatosDeposito.Visible = False
        If hideidCaminante.Value = "Seleccionar" Then
            PanelGrillaDepositosPendientes.Visible = False
            PanelTickets.Visible = False
            PanelDatosDeposito.Visible = False
        Else
            ActualizarGrillaDatosDepositos()
        End If
    End Sub

    Protected Sub GridViewDatosDepositosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosPendientes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        hideidDeposito.Value = GridViewDatosDepositosPendientes.SelectedValue
        'Actualizamos la grilla de tickets
        PanelTickets.Visible = True
        ActualizarGrillaDatosTickets()
        'Actualizamos la grilla de depósitos pendientes
        ActualizarGrillaDatosDepositosPendientesNew()
    End Sub

    Private Sub ActualizarGrillaDatosTickets()
        'SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTickets] WHERE idDeposito = '" + hideidDeposito.Value + "' AND Transaccion <> '0000' ORDER BY FechaDeposito, Banco"
        SqlDataSourceDatosTickets.SelectCommand = "SELECT * FROM [Vista_DepositosTickets] WHERE idDeposito = '" + hideidDeposito.Value + "' ORDER BY FechaDeposito, Banco"
        GridViewDatosTickets.DataBind()
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientes()
        Dim dv As DataView
        Dim observaciones As String = ""
        Dim idHruta As String = ""
        'Primero creamos el string de comparacion
        SqlDataSourceSeleccion.SelectCommand = "SELECT Observaciones FROM Vista_DepositosTickets WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            If observaciones <> "" Then
                observaciones = observaciones + ", "
            End If
            observaciones = observaciones + dr("Observaciones").ToString
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT idHruta FROM Depositos WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idHruta = dr("idHruta").ToString
        Next
        hidetransaccion.Value = observaciones
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Observaciones like '" + hidetransaccion.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        If GridViewDatosDeposito.Rows.Count > 0 Then
            PanelDatosDeposito.Visible = True
            cmdGuardarDeposito.Enabled = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Observaciones like '" + hidetransaccion.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
                txtOperacion.Text = hidetransaccion.Value
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            PanelDatosDeposito.Enabled = True
        Else
            PanelDatosDeposito.Visible = False
            'PanelGrillaDepositosDetalle.Visible = False
            'cmdGuardarDeposito.Enabled = False
            'txtDeuda.Text = "0"
            'txtFechaDeposito.Text = ""
            'txtHoraDeposito.Text = ""
            'txtOperacion.Text = ""
            'PanelDatosDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientesNew()
        Dim dv As DataView
        Dim idHruta As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT idHruta, Observaciones FROM Depositos WHERE idDeposito = '" + hideidDeposito.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idHruta = dr("idHruta").ToString
            hidetransaccion.Value = dr("Observaciones").ToString
        Next
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + idHruta + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        If GridViewDatosDeposito.Rows.Count > 0 Then
            PanelDatosDeposito.Visible = True
            cmdGuardarDeposito.Enabled = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + idHruta + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
                txtOperacion.Text = hidetransaccion.Value
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            PanelDatosDeposito.Enabled = True
        Else
            PanelDatosDeposito.Visible = False
        End If
    End Sub

    Protected Sub cmdGuardarDeposito_Click(sender As Object, e As EventArgs) Handles cmdGuardarDeposito.Click
        'Hacemos las validaciones para luego guardar
        If txtFechaDeposito.Text = "" Or txtFechaDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Fecha"
            Exit Sub
        End If
        If txtHoraDeposito.Text = "" Or txtHoraDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Hora"
            Exit Sub
        End If
        If txtOperacion.Text = "" Or txtOperacion.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Transacción"
            Exit Sub
        End If
        'Finalmente actualizamos el Depósito cambiando el estado, agregando la fecha y usuario
        Dim usuario As String = Membership.GetUser.ToString
        Dim fecha As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Depositos SET Confirmado = 'True', FechaConfirmacion = '" + fecha + "', Usuario = '" + usuario + "' WHERE idDeposito = '" + hideidDeposito.Value + "' "
        SqlDataSourceSeleccion.Update()
        'Agregamos el depósito en las tablas de selloutmovimientos
        AgregarDeposito()
        cmdGuardarDeposito.Enabled = False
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
        Dim datos As String = ""
        Dim dv As DataView
        Dim dv1 As DataView
        Dim totaldeposito As Double = 0
        'Recorremos los datos de los movimientos para agregar la operación de depósito
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Observaciones like '" + hidetransaccion.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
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
            'totaldeposito = Math.Round(Val(Replace(txtDeuda.Text.ToString, ",", ".")), 2)
            totaldeposito = Int(dr("Importe").ToString)
            datos = "'" + hidefecha.Value + "', '" + txtHoraDeposito.Text + "', '8', '" + totaldeposito.ToString + "', '"
            datos = datos + hidecelcaminante.Value + "', '" + hideidCaminante.Value + "', '" + dr("NroPosPSR").ToString + "', '" + dr("idPSR").ToString + "', '"
            'datos = datos + "Transacción N° " + dr("Observaciones").ToString + "', '" + hideindice.Value + "'"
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
End Class