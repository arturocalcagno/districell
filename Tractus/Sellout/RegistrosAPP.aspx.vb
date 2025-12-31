
Public Class RegistrosApp
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
            SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosWS ORDER BY Fecha DESC, Hora DESC"
            GridViewDatosAcreditacion.DataBind()
            txtTotalConsultaAcreditacion.Text = GridViewDatosAcreditacion.Rows.Count.ToString
            If GridViewDatosAcreditacion.Rows.Count > 0 Then
                PanelGrillaAcreditacion.Visible = True
            Else
                PanelGrillaAcreditacion.Visible = False
            End If
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Verificamos las fechas inicial y final para las que existen movimientos
        SqlDataSourceSeleccion.SelectCommand = "SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientosWS ORDER BY Fecha ASC) AS Fecha UNION SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientosWS ORDER BY Fecha DESC) AS Fecha"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        For Each dr As DataRow In dv.Table.Rows
            If i = 0 Then
                If dr("Fecha").ToString <> "" Then
                    txtFechaDesde.Text = CDate(dr("Fecha").ToString).ToShortDateString
                End If
                i = i + 1
            Else
                txtFechaHasta.Text = CDate(dr("Fecha").ToString).ToShortDateString
            End If
        Next
    End Sub

    Protected Sub ImgBBuscarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarAcreditacion.Click
        Dim consulta As String = ""
        labelMessageResultado.Text = ""
        consulta = "Fecha >= '" + CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString + "'"
        consulta = consulta + " AND Fecha <= '" + CDate(txtFechaHasta.Text).Year.ToString + "-" + CDate(txtFechaHasta.Text).Month.ToString + "-" + CDate(txtFechaHasta.Text).Day.ToString + "'"
        If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + hideidCaminanteFiltro.Value + "' "
        End If
        If txtPSR.Text <> "" Then
            consulta = consulta + " AND DetallePSR like '%" + txtPSR.Text.ToString + "%' "
            DropDownListPSRFiltro.SelectedIndex = -1
            hideidPSRFiltro.Value = ""
        Else
            If DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                consulta = consulta + " AND idPSR = '" + hideidPSRFiltro.Value + "' "
            End If
        End If
        If DropDownListConceptosFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + "AND Concepto ='" + hideConceptoFiltro.Value + "' "
        End If
        consulta = consulta + " ORDER BY Fecha DESC, Hora DESC"
        SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosWS WHERE " + consulta
        GridViewDatosAcreditacion.DataBind()
        txtTotalConsultaAcreditacion.Text = GridViewDatosAcreditacion.Rows.Count.ToString
        If GridViewDatosAcreditacion.Rows.Count > 0 Then
            PanelGrillaAcreditacion.Visible = True
        Else
            PanelGrillaAcreditacion.Visible = False
        End If
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub ImgBTodosAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosAcreditacion.Click
        PosicionarFechas()
        DropDownListCaminantesFiltro.SelectedIndex = -1
        DropDownListPSRFiltro.SelectedIndex = -1
        DropDownListConceptosFiltro.SelectedIndex = -1
        txtTotalConsultaAcreditacion.Text = ""
        txtPSR.Text = ""
        PanelGrillaAcreditacion.Visible = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub GridViewDatosAcreditacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosAcreditacion.SelectedIndexChanged
        labelMessageAcreditacion.Text = ""
        hideidSelloutMovimiento.Value = GridViewDatosAcreditacion.SelectedValue
        'Buscamos los valores y colocamos en los campos
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM SelloutMovimientosWS WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFecha.Text = CDate(dr("Fecha").ToString).ToShortDateString.ToString
            txtHora.Text = dr("Hora").ToString
            hideConcepto.Value = dr("Concepto").ToString
            DropDownListConceptos.SelectedIndex = DropDownListConceptos.Items.IndexOf(DropDownListConceptos.Items.FindByValue(hideConcepto.Value))
            txtMonto.Text = dr("Importe").ToString
            hideMontoAnterior.Value = dr("Importe").ToString
            hideidPersonal.Value = dr("idPersonal").ToString
            If hideidPersonal.Value <> "" Then
                SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL AND idCaminante = '" + hideidPersonal.Value + "' ORDER BY DetallePSR"
                DropDownListPSR.Items.Clear()
                DropDownListPSR.Items.Add("Seleccionar")
                DropDownListPSR.DataBind()
                DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(hideidPersonal.Value))
                DropDownListCaminantes.Enabled = True
            Else
                SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"
                DropDownListPSR.Items.Clear()
                DropDownListPSR.Items.Add("Seleccionar")
                DropDownListPSR.DataBind()
                DropDownListCaminantes.SelectedIndex = -1
                DropDownListCaminantes.Enabled = False
            End If
            hideidPSR.Value = dr("idPSR").ToString
            If hideidPSR.Value <> "" Then
                DropDownListPSR.SelectedIndex = DropDownListPSR.Items.IndexOf(DropDownListPSR.Items.FindByValue(hideidPSR.Value))
                DropDownListPSR.Enabled = True
            Else
                DropDownListPSR.SelectedIndex = -1
                DropDownListPSR.Enabled = False
            End If
            txtNIM.Text = dr("NIM").ToString
            txtObservaciones.Text = dr("Observaciones").ToString
        Next
        'Según el Concepto habilito o deshabilito los diferentes campos
        DropDownListCaminantes.Enabled = True
        DropDownListPSR.Enabled = True
        If hideConcepto.Value = "6" Then
            DropDownListCaminantes.Enabled = False
        End If
        If hideConcepto.Value = "3" Or hideConcepto.Value = "5" Then
            DropDownListPSR.Enabled = False
        End If
        PanelABMAcreditacion.Enabled = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = True
        ImgBEliminarAcreditacion.Enabled = True
    End Sub

    Protected Sub ImgBModificarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarAcreditacion.Click
        hidemodificar.Value = True
        If hideConcepto.Value = "3" Or hideConcepto.Value = "5" Then
            DropDownListCaminantes.Enabled = False
        End If
        txtFecha.Enabled = False
        txtHora.Enabled = False
        DropDownListConceptos.Enabled = False
        PanelABMAcreditacion.Enabled = True
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = True
        ImgBModificarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = True
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub ImgBAgregarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarAcreditacion.Click
        hidemodificar.Value = False
        'BorrarAcreditacion()
        txtNIM.Text = ""
        txtObservaciones.Text = ""
        hideidSelloutMovimiento.Value = ""
        'txtFecha.Text = CDate(Now.Date).ToShortDateString
        txtHora.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
        'hideConcepto.Value = "3"
        'DropDownListConceptos.SelectedIndex = DropDownListConceptos.Items.IndexOf(DropDownListConceptos.Items.FindByValue(hideConcepto.Value))
        DropDownListConceptos.Enabled = True
        DropDownListPSR.Enabled = True
        txtFecha.Enabled = True
        txtHora.Enabled = True
        PanelABMAcreditacion.Enabled = True
        ImgBAgregarAcreditacion.Enabled = False
        ImgBCancelarAcreditacion.Enabled = True
        ImgBGuardarAcreditacion.Enabled = True
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = ""
    End Sub

    Private Sub BorrarAcreditacion()
        txtFecha.Text = ""
        txtHora.Text = ""
        txtMonto.Text = "0"
        DropDownListCaminantes.SelectedIndex = -1
        DropDownListCaminantes.Enabled = True
        DropDownListPSR.SelectedIndex = -1
        DropDownListPSR.Enabled = True
        txtNIM.Text = ""
        txtObservaciones.Text = ""
    End Sub

    Protected Sub ImgBCancelarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarAcreditacion.Click
        PanelABMAcreditacion.Enabled = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = ""
    End Sub

    Protected Sub ImgBEliminarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarAcreditacion.Click
        If hideConcepto.Value = "3" Or hideConcepto.Value = "5" Then
            labelMessageAcreditacion.Text = "Estos Conceptos no se pueden eliminar"
            Exit Sub
        Else
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientosWS WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
            SqlDataSourceSeleccion.Delete()
        End If
        ActualizarGrillaDatosSellout()
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = "Los datos han sido eliminados exitosamente"
    End Sub

    Private Sub ActualizarGrillaDatosSellout()
        SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosWS ORDER BY Fecha DESC, Hora DESC"
        GridViewDatosAcreditacion.DataBind()
    End Sub

    Protected Sub ImgBGuardarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarAcreditacion.Click
        labelMessageAcreditacion.Text = ""
        hideConcepto.Value = DropDownListConceptos.SelectedValue
        If txtMonto.Text = "" Or txtMonto.Text = " " Or txtMonto.Text = "0" Then
            labelMessageAcreditacion.Text = "Ingrese el Monto"
            Exit Sub
        End If
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
        If DropDownListCaminantes.Enabled = True And (hideidPersonal.Value = "" Or hideidPersonal.Value = "Seleccionar") Then
            labelMessageAcreditacion.Text = "Seleccione el Caminante"
            Exit Sub
        End If
        hideidPSR.Value = DropDownListPSR.SelectedValue
        If hideConcepto.Value <> "3" Then
            If DropDownListPSR.Enabled = True And (hideidPSR.Value = "" Or hideidPSR.Value = "Seleccionar") Then
                labelMessageAcreditacion.Text = "Seleccione el PSR"
                Exit Sub
            End If
        End If
        If hidemodificar.Value = False Then
            If hideConcepto.Value <> "1" Then
                If hideConcepto.Value <> "3" Then
                    If hideConcepto.Value <> "4" Then
                        If hideConcepto.Value <> "7" Then
                            labelMessageAcreditacion.Text = "Solamente se pueden agregar Conceptos 1, 3, 4 y 7"
                        End If
                    End If
                End If
            End If
        End If
        Dim dv As DataView
        hidefecha.Value = CDate(txtFecha.Text.ToString).Year.ToString + "-" + CDate(txtFecha.Text.ToString).Month.ToString + "-" + CDate(txtFecha.Text.ToString).Day.ToString
        SqlDataSourceSeleccion.SelectCommand = "SELECT Celular FROM Personal WHERE idPersonal = '" + hideidPersonal.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hidecelcaminante.Value = dr("Celular").ToString
        Next
        If DropDownListPSR.Enabled = True Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT NroPOS FROM PSR WHERE idPSR = '" + hideidPSR.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hidenropos.Value = dr("NroPOS").ToString
            Next
        Else
            hideidPSR.Value = ""
        End If
        If hidemodificar.Value = False Then
            Dim indice As String = ""
            hideindice.Value = CDate(txtFecha.Text.ToString).Year.ToString + CDate(txtFecha.Text.ToString).Month.ToString + CDate(txtFecha.Text.ToString).Day.ToString
            If hideConcepto.Value = "7" Then
                indice = hideindice.Value + "7" + hidecelcaminante.Value
            End If
            hideindice.Value = hideindice.Value + CDate(txtHora.Text.ToString).Hour.ToString + CDate(txtHora.Text.ToString).Minute.ToString + CDate(txtHora.Text.ToString).Second.ToString
            If hideConcepto.Value = "1" Or hideConcepto.Value = "4" Then
                hideindice.Value = hideindice.Value + hideConcepto.Value + Right(hidecelcaminante.Value, 4)
            End If
            If indice <> "" Then
                hideindice.Value = indice
                SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientosWS WHERE Indice = '" + hideindice.Value + "' AND Concepto = '7'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientosWS WHERE Indice = '" + hideindice.Value + "'"
            End If
            'Si el índice no existe lo agregamos
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageAcreditacion.Text = "Los datos ingresados ya existen, no se agregarán"
                Exit Sub
            End If
            AgregarAcreditacion()
            labelMessageAcreditacion.Text = "Los datos han sido agregados exitosamente"
        Else
            ActualizarAcreditacion()
        End If
        ImgBAgregarAcreditacion.Enabled = True
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        PanelABMAcreditacion.Enabled = False
        'ActualizarGrillaDatosSellout()
    End Sub

    Private Sub AgregarAcreditacion()
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, NIM, Indice"
        Dim datos As String = "'" + hidefecha.Value + "', '" + txtHora.Text + "', '" + hideConcepto.Value + "', '" + Replace(CDbl(txtMonto.Text.ToString).ToString, ",", ".") + "', '"
        datos = datos + hidecelcaminante.Value + "', '" + hideidPersonal.Value + "', '" + hidenropos.Value + "', '" + hideidPSR.Value + "', '"
        datos = datos + txtObservaciones.Text + "', '" + txtNIM.Text + "', '" + hideindice.Value + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientosWS (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
    End Sub

    Private Sub ActualizarAcreditacion()
        Dim actual As String = "Importe='" + Replace(CDbl(txtMonto.Text.ToString).ToString, ",", ".") + "',CelCaminante='" + hidecelcaminante.Value + "',idPersonal='" + hideidPersonal.Value + "',"
        actual = actual + "NroPosPSR='" + hidenropos.Value + "',idPSR='" + hideidPSR.Value + "',"
        actual = actual + "Observaciones='" + txtObservaciones.Text + "',NIM='" + txtNIM.Text + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientosWS SET " + CStr(actual) + " WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
        SqlDataSourceSeleccion.Update()
        labelMessageAcreditacion.Text = "Los datos han sido modificados exitosamente"
    End Sub

    Protected Sub DropDownListConceptos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListConceptos.SelectedIndexChanged
        hideConcepto.Value = DropDownListConceptos.SelectedValue
        If hideConcepto.Value = "3" Then
            DropDownListPSR.SelectedIndex = -1
            hideidPSR.Value = ""
            DropDownListPSR.Enabled = False
            txtNIM.Text = ""
            txtNIM.Enabled = False
            txtObservaciones.Text = ""
            txtObservaciones.Enabled = False
        Else
            If hideConcepto.Value = "1" Then
                DropDownListPSR.Enabled = False
                txtNIM.Text = ""
                txtNIM.Enabled = False
                txtObservaciones.Text = ""
                txtObservaciones.Enabled = False
            Else
                If hideConcepto.Value = "4" Then
                    DropDownListPSR.Enabled = True
                    txtNIM.Text = ""
                    txtNIM.Enabled = False
                    txtObservaciones.Text = ""
                    txtObservaciones.Enabled = False
                Else
                    If hideConcepto.Value = "7" Then
                        DropDownListPSR.Enabled = True
                        txtNIM.Text = ""
                        txtNIM.Enabled = False
                        txtObservaciones.Text = ""
                        txtObservaciones.Enabled = False
                    Else
                        labelMessageAcreditacion.Text = "Solamente se pueden guardar movimientos de Conceptos 1, 3, 4 y 7"
                        PanelABMAcreditacion.Enabled = False
                        ImgBAgregarAcreditacion.Enabled = True
                        ImgBCancelarAcreditacion.Enabled = False
                        ImgBModificarAcreditacion.Enabled = False
                        ImgBEliminarAcreditacion.Enabled = False
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
        If hideidPersonal.Value = "Seleccionar" Then
            SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL AND idCaminante = '" + hideidPersonal.Value + "' ORDER BY DetallePSR"
        End If
        DropDownListPSR.Items.Clear()
        DropDownListPSR.Items.Add("Seleccionar")
        DropDownListPSR.DataBind()
        DropDownListPSR.SelectedIndex = -1
    End Sub

    Protected Sub DropDownListCaminantesFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesFiltro.SelectedIndexChanged
        hideidCaminanteFiltro.Value = DropDownListCaminantesFiltro.SelectedValue
        If hideidCaminanteFiltro.Value = "Todos" Then
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE NroPOS IS NOT NULL AND idCaminante = '" + hideidCaminanteFiltro.Value + "' ORDER BY DetallePSR"
        End If
        DropDownListPSRFiltro.Items.Clear()
        DropDownListPSRFiltro.Items.Add("Todos")
        DropDownListPSRFiltro.DataBind()
        DropDownListPSRFiltro.SelectedIndex = -1
        hideidPSRFiltro.Value = ""
        txtPSR.Text = ""
    End Sub

    Protected Sub DropDownListPSRFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPSRFiltro.SelectedIndexChanged
        hideidPSRFiltro.Value = DropDownListPSRFiltro.SelectedValue
        If hideidPSRFiltro.Value <> "Todos" Then
            txtPSR.Text = ""
        End If
    End Sub

    Protected Sub DropDownListConceptosFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListConceptosFiltro.SelectedIndexChanged
        hideConceptoFiltro.Value = DropDownListConceptosFiltro.SelectedValue
    End Sub
End Class