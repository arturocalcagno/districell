Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class DepositosNew
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientes()
        Dim dv As DataView
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            ImgBGuardarDeposito.Enabled = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos)"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
                txtMontoDeposito.Text = dr("Total").ToString
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            txtOperacion.Text = ""
            PanelDatosDeposito.Enabled = True
        Else
            PanelGrillaDepositosPendientes.Visible = False
            ImgBGuardarDeposito.Enabled = False
            txtDeuda.Text = "0"
            txtFechaDeposito.Text = ""
            txtHoraDeposito.Text = ""
            txtMontoDeposito.Text = "0"
            txtOperacion.Text = ""
            PanelDatosDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientesNew()
        Dim dv As DataView
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND Observaciones IS NULL ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDepositosPendientes.DataBind()
        If GridViewDatosDepositosPendientes.Rows.Count > 0 Then
            PanelGrillaDepositosPendientes.Visible = True
            ImgBGuardarDeposito.Enabled = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idPersonal = '" + hideidCaminante.Value + "' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) AND Observaciones IS NULL"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtDeuda.Text = dr("Total").ToString
                txtMontoDeposito.Text = dr("Total").ToString
            Next
            txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
            txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            txtOperacion.Text = ""
            PanelDatosDeposito.Enabled = True
        Else
            PanelGrillaDepositosPendientes.Visible = False
            ImgBGuardarDeposito.Enabled = False
            txtDeuda.Text = "0"
            txtFechaDeposito.Text = ""
            txtHoraDeposito.Text = ""
            txtMontoDeposito.Text = "0"
            txtOperacion.Text = ""
            PanelDatosDeposito.Enabled = False
        End If
    End Sub

    Private Sub ActualizarListaCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT DISTINCT idPersonal, Caminante FROM Vista_SelloutMovimientos WHERE Concepto = '4' AND Fecha <> '2019-12-31' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) GROUP BY idPersonal, Caminante ORDER BY Caminante"
        DropDownListCaminantes.Items.Clear()
        DropDownListCaminantes.Items.Add("Seleccionar")
        DropDownListCaminantes.DataBind()
        DropDownListCaminantes.SelectedIndex = -1
        hideidCaminante.Value = ""
    End Sub

    Private Sub ActualizarDeposito()
        Dim actual As String = "Fecha='" + hidefecha.Value + "',Hora='" + txtHoraDeposito.Text + "',Importe='" + Replace(CDbl(txtMontoDeposito.Text.ToString).ToString, ",", ".") + "',"
        actual = actual + "Observaciones='Transacción N° " + txtOperacion.Text + "',Indice='" + hideindice.Value + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientos SET " + CStr(actual) + " WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento8.Value + "'"
        SqlDataSourceSeleccion.Update()
        labelMessageDeposito.Text = "Los datos han sido modificados exitosamente"
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        ActualizarGrillaDatosDepositosPendientesNew()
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
        txtMontoDeposito.Text = "0"
        PanelDatosDeposito.Enabled = False
        PanelABMDeposito.Enabled = True
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = True
        ImgBGuardarDeposito.Enabled = False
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
        ImgBEliminarDeposito.Enabled = False
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub ImgBCancelarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarDeposito.Click
        PanelABMDeposito.Enabled = False
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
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
        'El monto del depósito no puede ser mayor que la Deuda
        If CDbl(txtMontoDeposito.Text) > CDbl(txtDeuda.Text) Then
            labelMessageDeposito.Text = "Verifique el monto del Depósito"
            Exit Sub
        End If
        If txtOperacion.Text = "" Or txtOperacion.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Transacción"
            Exit Sub
        End If        
        AgregarDeposito()
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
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
        'Primero busco los datos del Caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT Celular FROM Personal WHERE idPersonal = '" + hideidCaminante.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hidecelcaminante.Value = dr("Celular").ToString
        Next
        'Recorro toda la grilla para agregar 1 depósito para cada PSR
        Dim row As GridViewRow
        Dim deposito As System.Web.UI.WebControls.TextBox
        Dim codigoPSR As System.Web.UI.WebControls.Label
        Dim selloutmovimiento As System.Web.UI.WebControls.Label
        Dim codPSR As String = ""
        Dim totaldeposito As Double = 0
        Dim depositado As String = ""
        Dim transaccion As String = ""
        For i = 0 To GridViewDatosDepositosPendientes.Rows.Count - 1
            row = GridViewDatosDepositosPendientes.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                deposito = row.FindControl("txtDepositoPSR")
                totaldeposito = Math.Round(Val(Replace(deposito.Text.ToString, ",", ".")), 2)
                If totaldeposito > 0 Then
                    codigoPSR = row.FindControl("LabelCodigoPSR")
                    codPSR = codigoPSR.Text.ToString
                    selloutmovimiento = row.FindControl("LabelidSelloutMovimiento")
                    hideidSelloutMovimiento.Value = selloutmovimiento.Text.ToString
                    'Buscamos los datos del PSR
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, NroPOS FROM PSR WHERE CodigoPSR = '" + codPSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideidPSR.Value = dr("idPSR").ToString
                        hidenropos.Value = dr("NroPOS").ToString
                    Next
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
                    depositado = Replace(totaldeposito.ToString, ",", ".")
                    transaccion = "Transacción N° " + txtOperacion.Text
                    datos = "'" + hidefecha.Value + "', '" + txtHoraDeposito.Text + "', '8', '" + depositado + "', '"
                    datos = datos + hidecelcaminante.Value + "', '" + hideidCaminante.Value + "', '" + hidenropos.Value + "', '" + hideidPSR.Value + "', '"
                    datos = datos + transaccion + "', '" + hideindice.Value + "', '" + Membership.GetUser.ToString + "'"
                    'Actualizamos en el movimiento de sellout agregando en Observaciones la transacción correspondiente
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientos SET Observaciones = '" + transaccion + "' WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
                    SqlDataSourceSeleccion.Update()
                    'A continuación insertamos el movimiento de concepto 8
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                    SqlDataSourceSeleccion.Insert()
                    'Obtenemos el id para insertar en la tabla SelloutDepositos
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "' AND idPersonal = '" + hideidCaminante.Value + "' AND Concepto = '8'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideidSelloutMovimiento8.Value = dr("idSelloutMovimiento").ToString
                    Next
                    'Ahora guardamos los datos
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutDepositos (idSelloutMovimiento, idSelloutMovimiento8) VALUES ('" + hideidSelloutMovimiento.Value + "', '" + hideidSelloutMovimiento8.Value + "')"
                    SqlDataSourceSeleccion.Insert()
                End If               
            End If
        Next
    End Sub

    Protected Sub ImgBBuscarSelloutDepositos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarSelloutDepositos.Click
        SqlDataSourceDatosSelloutDepositos.SelectCommand = "SELECT * FROM Vista_SelloutDepositoBanco WHERE " + DropDownListSelloutDepositos.SelectedValue.ToString + " like '%" + txtSelloutDepositos.Text.ToString + "%'"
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
            txtMontoDeposito.Text = dr("Deposito").ToString
            txtOperacion.Text = Mid(dr("Transaccion").ToString, 15)
        Next
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = True
        ImgBEliminarDeposito.Enabled = True
        labelMessageDeposito.Text = ""
    End Sub

    Protected Sub ImgBRecalcularDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBRecalcularDeposito.Click
        'Recorro toda la grilla para calcular el Total a Depositar
        Dim row As GridViewRow
        Dim deposito As System.Web.UI.WebControls.TextBox
        Dim totaldeposito As Double = 0
        For i = 0 To GridViewDatosDepositosPendientes.Rows.Count - 1
            row = GridViewDatosDepositosPendientes.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                deposito = row.FindControl("txtDepositoPSR")
                totaldeposito = totaldeposito + Math.Round(Val(Replace(deposito.Text.ToString, ",", ".")), 2)
            End If
        Next
        txtMontoDeposito.Text = totaldeposito.ToString
    End Sub
End Class