Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class Depositos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarGrillaDatosDepositosPendientes()
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        If hideidCaminante.Value = "Todos" Then
            SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '5' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        Else
            SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '5' AND idPersonal = '" + hideidCaminante.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        End If
        GridViewDatosDepositosPendientes.DataBind()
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
    End Sub

    Protected Sub ImgBBuscarPendientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarPendientes.Click
        ActualizarGrillaDatosDepositosPendientes()
    End Sub

    Protected Sub ImgBTodosPendientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosPendientes.Click
        DropDownListCaminantes.SelectedIndex = -1
        SqlDataSourceDatosDepositosPendientes.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '5' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDepositosPendientes.DataBind()
    End Sub

    Protected Sub GridViewDatosDepositosPendientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosPendientes.SelectedIndexChanged
        labelMessageDeposito.Text = ""
        hideidSelloutMovimiento.Value = GridViewDatosDepositosPendientes.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFecha.Text = dr("Fecha").ToString
            txtHora.Text = dr("Hora").ToString
            txtCaminante.Text = dr("Caminante").ToString
            If dr("CodigoPSR").ToString <> "" Then
                txtPSR.Text = dr("CodigoPSR").ToString + "-" + dr("NombrePSR").ToString
            End If
            txtMonto.Text = dr("Importe").ToString
            hideidPersonal.Value = dr("idPersonal").ToString
            hideidPSR.Value = dr("idPSR").ToString
            hidecelcaminante.Value = dr("CelCaminante").ToString
            hidenropos.Value = dr("NroPOSPSR").ToString
        Next
        txtFechaDeposito.Text = ""
        txtHoraDeposito.Text = ""
        txtMontoDeposito.Text = "0"
        txtOperacion.Text = ""
        PanelABMDeposito.Enabled = False
        ImgBAgregarDeposito.Enabled = True
        ImgBCancelarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = False
        ImgBEliminarDeposito.Enabled = False
    End Sub

    Protected Sub ImgBAgregarDeposito_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarDeposito.Click
        hidemodificarDeposito.Value = False
        txtFechaDeposito.Text = CDate(Now.Date).ToShortDateString
        txtHoraDeposito.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
        PanelABMDeposito.Enabled = True
        ImgBAgregarDeposito.Enabled = False
        ImgBCancelarDeposito.Enabled = True
        ImgBGuardarDeposito.Enabled = True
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
        If txtMontoDeposito.Text = "" Or txtMontoDeposito.Text = " " Or txtMontoDeposito.Text = "0" Then
            labelMessageDeposito.Text = "Ingrese el Monto"
            Exit Sub
        End If
        If txtOperacion.Text = "" Or txtOperacion.Text = " " Then
            labelMessageDeposito.Text = "Ingrese la Transacción"
            Exit Sub
        End If
        hidefecha.Value = CDate(txtFechaDeposito.Text.ToString).Year.ToString + "-" + CDate(txtFechaDeposito.Text.ToString).Month.ToString + "-" + CDate(txtFechaDeposito.Text.ToString).Day.ToString
        hideindice.Value = CDate(txtFecha.Text.ToString).Year.ToString + CDate(txtFecha.Text.ToString).Month.ToString + CDate(txtFecha.Text.ToString).Day.ToString
        hideindice.Value = hideindice.Value + CDate(txtHora.Text.ToString).Hour.ToString + CDate(txtHora.Text.ToString).Minute.ToString + CDate(txtHora.Text.ToString).Second.ToString
        hideindice.Value = hideindice.Value + "8" + Right(hidecelcaminante.Value, 4)
        If hidemodificarDeposito.Value = False Then
            AgregarDeposito()
            labelMessageDeposito.Text = "Los datos han sido agregados exitosamente"
        Else
            ActualizarDeposito()
        End If
        ImgBAgregarDeposito.Enabled = False
        ImgBGuardarDeposito.Enabled = False
        ImgBModificarDeposito.Enabled = True
        ImgBEliminarDeposito.Enabled = False
        PanelABMDeposito.Enabled = False
        PanelGrillaSelloutDepositos.Visible = False
        ActualizarGrillaDatosDepositosPendientes()
    End Sub

    Private Sub AgregarDeposito()
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice"
        Dim datos As String = "'" + hidefecha.Value + "', '" + txtHoraDeposito.Text + "', '8', '" + Replace(CDbl(txtMonto.Text.ToString).ToString, ",", ".") + "', '"
        datos = datos + hidecelcaminante.Value + "', '" + hideidPersonal.Value + "', '" + hidenropos.Value + "', '" + hideidPSR.Value + "', '"
        datos = datos + "Transacción N° " + txtOperacion.Text + "', '" + hideindice.Value + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Obtenemos el id para insertar en la tabla SelloutDepositos
        SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "' AND idPersonal = '" + hideidPersonal.Value + "' AND Concepto = '8'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidSelloutMovimiento8.Value = dr("idSelloutMovimiento").ToString
        Next
        'Ahora guardamos los datos
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutDepositos (idSelloutMovimiento, idSelloutMovimiento8) VALUES ('" + hideidSelloutMovimiento.Value + "', '" + hideidSelloutMovimiento8.Value + "')"
        SqlDataSourceSeleccion.Insert()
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
            txtFecha.Text = dr("Fecha").ToString
            txtHora.Text = dr("Hora").ToString
            txtCaminante.Text = dr("Caminante").ToString
            txtPSR.Text = dr("CodigoPSR").ToString + "-" + dr("NombrePSR").ToString
            txtMonto.Text = dr("Importe").ToString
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
End Class