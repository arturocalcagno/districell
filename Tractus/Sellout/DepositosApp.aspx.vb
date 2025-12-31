Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class DepositosApp
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Verificamos las fechas inicial y final para las que existen movimientos
        SqlDataSourceSeleccion.SelectCommand = "SELECT (SELECT TOP 1 Fecha FROM Vista_SelloutDepositoBanco ORDER BY Fecha ASC) AS Fecha UNION SELECT (SELECT TOP 1 Fecha FROM Vista_SelloutDepositoBanco ORDER BY Fecha DESC) AS Fecha"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        For Each dr As DataRow In dv.Table.Rows
            If i = 0 Then
                txtFechaDesde.Text = CDate(dr("Fecha").ToString).ToShortDateString
                i = i + 1
            Else
                txtFechaHasta.Text = CDate(dr("Fecha").ToString).ToShortDateString
            End If
        Next
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientes()
        Dim dv As DataView
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Observaciones like '" + hidetransaccion.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            ImgBGuardarDeposito.Enabled = True
            'cmdGuardarDeposito.Enabled = True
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
            PanelGrillaDepositosPendientes.Visible = False
            ImgBGuardarDeposito.Enabled = False
            cmdGuardarDeposito.Enabled = False
            txtDeuda.Text = "0"
            txtFechaDeposito.Text = ""
            txtHoraDeposito.Text = ""
            txtOperacion.Text = ""
            PanelDatosDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarListaCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT DISTINCT idPersonal, Caminante FROM Vista_SelloutMovimientos WHERE Observaciones IS NOT NULL AND Observaciones NOT LIKE '' AND Observaciones NOT LIKE 'NULL' AND Observaciones NOT LIKE 'AJUSTE' AND Concepto = '4' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) GROUP BY idPersonal, Caminante ORDER BY Caminante"
        DropDownListCaminantes.Items.Clear()
        DropDownListCaminantes.Items.Add("Seleccionar")
        DropDownListCaminantes.DataBind()
        DropDownListCaminantes.SelectedIndex = -1
        hideidCaminante.Value = ""
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        If hideidCaminante.Value <> "Seleccionar" Then
            ActualizarListaTransaccion()
        End If
    End Sub

    Private Sub ActualizarListaTransaccion()
        SqlDataSourceDatosTransaccion.SelectCommand = "SELECT DISTINCT CAST(Observaciones as varchar(max)) AS Observaciones, convert(varchar, Fecha, 106) + ' - ' + CAST(Observaciones as varchar(max)) AS Detalle FROM Vista_SelloutMovimientos WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Fecha <> '2019-12-31' AND Observaciones IS NOT NULL AND Observaciones NOT LIKE '' AND Observaciones NOT LIKE 'NULL' AND Observaciones NOT LIKE 'AJUSTE' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Observaciones"
        DropDownListTransaccion.Items.Clear()
        DropDownListTransaccion.Items.Add("Seleccionar")
        DropDownListTransaccion.DataBind()
        DropDownListTransaccion.SelectedIndex = -1
        hidetransaccion.Value = ""
        If DropDownListTransaccion.Items.Count > 0 Then
            DropDownListTransaccion.Enabled = True
        Else
            DropDownListTransaccion.Enabled = False
        End If
    End Sub

    Protected Sub GridViewDatosDepositosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosPendientes.SelectedIndexChanged
    End Sub

    Protected Sub ImgBAgregarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarDeposito.Click
        'hidemodificarDeposito.Value = False  
        ActualizarListaCaminantes()
        PanelGrillaDepositosPendientes.Visible = False
        txtDeuda.Text = "0"
        txtFechaDeposito.Text = ""
        txtHoraDeposito.Text = ""
        PanelDatosDeposito.Enabled = False
        PanelABMDeposito.Enabled = True
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = True
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub ImgBModificarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarDeposito.Click
        hidemodificarDeposito.Value = True
        PanelABMDeposito.Enabled = True
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = True
        ImgBModificarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = True
        'cmdGuardarDeposito.Enabled = True
        ImgBEliminarDeposito.Enabled = False
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub ImgBCancelarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarDeposito.Click
        PanelABMDeposito.Enabled = False
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub ImgBEliminarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarDeposito.Click
        'Borramos la relación
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutDepositos WHERE idSelloutDeposito = '" + hideidSelloutDeposito.Value + "' "
        SqlDataSourceSeleccion.Delete()
        'Borramos los movimientos
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento8.Value + "' "
        SqlDataSourceSeleccion.Delete()
        'Hacemos lo mismo con los DepositosTickets
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento IS NOT NULL AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutMovimientos)"
        SqlDataSourceSeleccion.Delete()
        ActualizarGrillaDatosDepositosPendientes()
        PanelGrillaSelloutDepositos.Visible = False
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
        labelMessageDeposito.Text = "Los datos han sido eliminados exitosamente"
    End Sub

    Protected Sub ImgBGuardarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarDeposito.Click
        'Hacemos las validaciones para luego guardar
        If txtFechaDeposito.Text = "" Or txtFechaDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Fecha"
            Exit Sub
        End If
        If txtHoraDeposito.Text = "" Or txtHoraDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Hora"
            Exit Sub
        End If
        ''El monto del depósito no puede ser mayor que la Deuda
        'If CDbl(txtMontoDeposito.Text) > CDbl(txtDeuda.Text) Then
        '    labelMessageDeposito.Text = "Verifique el monto del Depósito"
        '    Exit Sub
        'End If
        If txtOperacion.Text = "" Or txtOperacion.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Transacción"
            Exit Sub
        End If
        AgregarDeposito()
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
        PanelABMDeposito.Enabled = False
        PanelGrillaSelloutDepositos.Visible = False
        labelMessageDeposito.Text = "El Depósito ha sido registrado exitosamente"
    End Sub

    Private Sub AgregarDeposito()
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, Usuario"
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
            datos = datos + "Transacción N° " + txtOperacion.Text.ToString + "', '" + hideindice.Value + "', '" + Membership.GetUser.ToString + "'"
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

    Protected Sub ImgBBuscarSelloutDepositos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarSelloutDepositos.Click
        Dim consulta As String = ""
        'Validamos los datos para hacer la búsqueda
        If CDate(txtFechaDesde.Text.ToString) > CDate(txtFechaHasta.Text.ToString) Then
            labelMessageConsulta.Text = "Revise la secuencia de las Fechas"
            Exit Sub
        End If
        consulta = "Fecha >= '" + CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString + "'"
        consulta = consulta + " AND Fecha <= '" + CDate(txtFechaHasta.Text).Year.ToString + "-" + CDate(txtFechaHasta.Text).Month.ToString + "-" + CDate(txtFechaHasta.Text).Day.ToString + "' ORDER BY Fecha"
        SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT * FROM Vista_SelloutDepositoBanco WHERE " + DropDownListSelloutDepositos.SelectedValue.ToString + " like '%" + txtSelloutDepositos.Text.ToString + "%' AND " + consulta
        GridViewSelloutDepositos.DataBind()
        txtTotalSelloutDepositos.Text = GridViewSelloutDepositos.Rows.Count.ToString
        If GridViewSelloutDepositos.Rows.Count > "0" Then
            PanelGrillaSelloutDepositos.Visible = True
        Else
            PanelGrillaSelloutDepositos.Visible = False
        End If
    End Sub

    Protected Sub GridViewSelloutDepositos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewSelloutDepositos.SelectedIndexChanged
        hideidSelloutDeposito.Value = GridViewSelloutDepositos.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutDepositoBanco WHERE idSelloutDeposito = '" + hideidSelloutDeposito.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidSelloutMovimiento.Value = dr("idSelloutMovimiento").ToString
            hideidSelloutMovimiento8.Value = dr("idSelloutMovimiento8").ToString
            'txtFecha.Text = dr("Fecha").ToString
            'txtHora.Text = dr("Hora").ToString
            'txtCaminante.Text = dr("Caminante").ToString
            'txtPSR.Text = dr("CodigoPSR").ToString + "-" + dr("NombrePSR").ToString
            'txtMonto.Text = dr("Importe").ToString
            txtFechaDeposito.Text = dr("FechaDeposito").ToString
            txtHoraDeposito.Text = dr("HoraDeposito").ToString
            txtDeuda.Text = dr("Deposito").ToString
            txtOperacion.Text = Mid(dr("Transaccion").ToString, 15)
        Next
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = True
        ImgBEliminarDeposito.Enabled = True
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub DropDownListTransaccion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListTransaccion.SelectedIndexChanged
        hidetransaccion.Value = DropDownListTransaccion.SelectedValue
        If hidetransaccion.Value <> "Seleccionar" Then
            ActualizarGrillaDatosDepositosPendientes()
        End If
    End Sub

    Protected Sub ImgBActualizarServicios_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBActualizarServicios.Click
        SqlDataSourceSeleccion.SelectCommand = "SELECT S8.idSelloutMovimiento, S4.Importe FROM Vista_SelloutMovimientos8 AS S8 INNER JOIN Vista_SelloutMovimientos4 AS S4 ON S8.Observaciones = S4.Observaciones AND S8.idPSR = S4.idPSR where S8.T = 'T' ORDER BY S8.Observaciones"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            'Actualizamos los datos
            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutMovimientos SET Importe = '" + Replace(dr("Importe").ToString, ",", ".") + "' WHERE idSelloutMovimiento = '" + dr("idSelloutMovimiento").ToString + "'"
            SqlDataSourceSeleccion1.Update()
        Next
    End Sub

    Protected Sub CmdGuardarDeposito_Click(sender As Object, e As EventArgs) Handles cmdGuardarDeposito.Click
        'Hacemos las validaciones para luego guardar
        If txtFechaDeposito.Text = "" Or txtFechaDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Fecha"
            Exit Sub
        End If
        If txtHoraDeposito.Text = "" Or txtHoraDeposito.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Hora"
            Exit Sub
        End If
        ''El monto del depósito no puede ser mayor que la Deuda
        'If CDbl(txtMontoDeposito.Text) > CDbl(txtDeuda.Text) Then
        '    labelMessageDeposito.Text = "Verifique el monto del Depósito"
        '    Exit Sub
        'End If
        If txtOperacion.Text = "" Or txtOperacion.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Transacción"
            Exit Sub
        End If
        AgregarDeposito()
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        cmdGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
        PanelABMDeposito.Enabled = False
        PanelGrillaSelloutDepositos.Visible = False
        labelMessageDeposito.Text = "El Depósito ha sido registrado exitosamente"
    End Sub
End Class