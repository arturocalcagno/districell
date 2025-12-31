Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection
Imports Microsoft.Reporting.WebForms

Public Class MovimientosNew
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Colocamos la fecha actual para la búsqueda
        txtFechaDesde.Text = Today.ToShortDateString()
        txtFechaHasta.Text = Today.ToShortDateString()
        ''Verificamos las fechas inicial y final para las que existen movimientos
        'SqlDataSourceSeleccion.SelectCommand = "SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientos ORDER BY Fecha ASC) AS Fecha UNION SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientos ORDER BY Fecha DESC) AS Fecha"
        'Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        'Dim i As Integer = 0
        'For Each dr As DataRow In dv.Table.Rows
        '    If i = 0 Then
        '        txtFechaDesde.Text = CDate(dr("Fecha").ToString).ToShortDateString
        '        i = i + 1
        '    Else
        '        txtFechaHasta.Text = CDate(dr("Fecha").ToString).ToShortDateString
        '    End If
        'Next
    End Sub

    Protected Sub ImgBBuscarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMovimientos.Click
        Dim consulta As String = ""
        Dim consulta1 As String = ""
        Dim psr As Boolean = False
        Dim detallePSR As String = ""
        Dim caminante As String = ""
        Dim deudatotal As String = ""
        Dim concepto6 As Boolean = False
        Dim anio As String = ""
        labelMessageMovimientos.Text = ""
        PanelGrillaMovimientos.Visible = False
        PanelGrillaMovimientos6.Visible = False
        PanelInforme.Visible = False
        PanelConsolidado.Visible = False
        txtSumaConceptos1.Text = ""
        'Validamos los datos para hacer la búsqueda
        If CDate(txtFechaDesde.Text.ToString) > CDate(txtFechaHasta.Text.ToString) Then
            labelMessageMovimientos.Text = "Revise la secuencia de las Fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            labelMessageMovimientos.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        consulta = "Fecha >= '" + CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString + "'"
        consulta = consulta + " AND Fecha <= '" + CDate(txtFechaHasta.Text).Year.ToString + "-" + CDate(txtFechaHasta.Text).Month.ToString + "-" + CDate(txtFechaHasta.Text).Day.ToString + "'"
        If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + hideidCaminanteFiltro.Value + "' "
        End If
        If txtPSR.Text <> "" And txtPSR.Text <> " " Then
            consulta = consulta + " AND DetallePSR like '%" + txtPSR.Text.ToString + "%' "
            DropDownListPSRFiltro.SelectedIndex = -1
            hideidPSRFiltro.Value = ""
        Else
            If DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                consulta = consulta + " AND idPSR = '" + hideidPSRFiltro.Value + "' "
            End If
        End If
        If txtNIM.Text <> "" And txtNIM.Text <> " " Then
            consulta = consulta + " AND NIM = '" + txtNIM.Text.ToString + "' "
        End If
        anio = CDate(txtFechaDesde.Text).Year.ToString
        hideanio.Value = anio
        'If CInt(anio) < CInt(Today.Year) Then
        If CInt(anio) < 2020 Then
            hideold.Value = "True"
        End If
        Dim dv As DataView
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim j As Integer = 0
        For i = 0 To GridViewDatosConceptos.Rows.Count - 1
            row = GridViewDatosConceptos.Rows(i)
            hideConceptoFiltro.Value = GridViewDatosConceptos.DataKeys(i).Value
            ch = row.FindControl("chkConcepto")
            If ch.Checked = True Then
                If hideConceptoFiltro.Value = "6" Then concepto6 = True
                If j = 0 Then
                    consulta = consulta + " AND (Concepto = '" + hideConceptoFiltro.Value + "' "
                    j = 1
                Else
                    consulta = consulta + " OR Concepto = '" + hideConceptoFiltro.Value + "' "
                    j = j + 1
                End If
            End If
        Next
        If j = 0 Then
            If txtPSR.Text <> "" Or DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                'En este caso utilizamos como filtro los conceptos 1 y 4 exclusivamente
                consulta = consulta + "AND (Concepto ='1' OR Concepto = '4') "
                psr = True
                'consulta = consulta + " ORDER BY Fecha, Hora"
            Else
                labelMessageMovimientos.Text = "Seleccione al menos un concepto"
                Exit Sub
            End If
        Else
            consulta = consulta + ") "
        End If
        hideConsulta.Value = consulta
        'Si el informe va detallado lo mostramos
        If chkDetallado.Checked = True Then
            If psr = False Then
                'Refrescamos la grilla y mostramos el panel resultado y el panel informe
                PanelGrillaMovimientos.Visible = True
                PanelGrillaMovimientos6.Visible = False
                PanelInforme.Visible = True
                PanelConsolidado.Visible = False
                If CInt(anio) < 2020 Then
                    SqlDataSourceDatosMovimientos.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + consulta
                Else
                    SqlDataSourceDatosMovimientos.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + consulta
                End If
                GridViewDatosMovimientos.DataBind()
                txtTotalConsultaMovimientos.Text = GridViewDatosMovimientos.Rows.Count.ToString
                If GridViewDatosMovimientos.Rows.Count > 0 Then
                    PanelGrillaMovimientos.Visible = True
                    cmdInformeSelloutMovimientos.Enabled = True
                    If CInt(anio) < 2020 Then
                        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta
                    Else
                        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta
                    End If
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        txtSumaConceptos6.Text = dr("Total").ToString
                    Next
                Else
                    PanelGrillaMovimientos.Visible = False
                    cmdInformeSelloutMovimientos.Enabled = False
                    txtSumaConceptos1.Text = "0"
                End If
            Else
                PanelGrillaMovimientos.Visible = False
                PanelGrillaMovimientos6.Visible = False
                PanelInforme.Visible = False
                PanelConsolidado.Visible = True

                If CInt(anio) < 2020 Then
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + hideConsulta.Value + " ORDER BY Fecha, Hora"
                Else
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value + " ORDER BY Fecha, Hora"
                End If
                'Dim rds As ReportDataSource = New ReportDataSource
                'rds.DataSourceId = "SqlDataSourceSeleccion1"
                'rds.Name = "DataSetSelloutMovimientos"
                'ReportViewer2.LocalReport.ReportPath = "Sellout\ReportSelloutConsolidado.rdlc"
                'ReportViewer2.LocalReport.EnableExternalImages = True
                'ReportViewer2.LocalReport.DataSources.Add(rds)
                'ReportViewer2.LocalReport.Refresh()


                Dim rds As New ReportDataSource
                rds.DataSourceId = "SqlDataSourceSeleccion1"
                rds.Name = "DataSetSelloutMovimientos"

                ReportViewer2.LocalReport.ReportPath = "Sellout\ReportSelloutConsolidado.rdlc"
                ReportViewer2.LocalReport.EnableExternalImages = True
                ReportViewer2.LocalReport.SetParameters(New ReportParameter("RPDesde", txtFechaDesde.Text.ToString))
                ReportViewer2.LocalReport.SetParameters(New ReportParameter("RPHasta", txtFechaHasta.Text.ToString))
                If txtPSR.Text <> "" And txtPSR.Text <> " " Then
                    SqlDataSourceSeleccion.SelectCommand = "SELECT DetallePSR, Caminante, DeudaTotal FROM Vista_SelloutPSRResumenNew WHERE DetallePSR like '%" + txtPSR.Text.ToString + "%'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        detallePSR = dr("DetallePSR").ToString
                        caminante = dr("Caminante").ToString
                        deudatotal = dr("DeudaTotal").ToString
                    Next
                Else
                    detallePSR = DropDownListPSRFiltro.SelectedValue.ToString
                    caminante = DropDownListCaminantesFiltro.SelectedValue.ToString
                    If caminante = "Todos" Then
                        'Buscamos el Caminante asociado al PSR
                        SqlDataSourceSeleccion.SelectCommand = "SELECT Caminante FROM Vista_PSR WHERE DetallePSR like '%" + detallePSR + "%'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            caminante = dr("Caminante").ToString
                        Next
                    End If
                End If
                ReportViewer2.LocalReport.SetParameters(New ReportParameter("RPCaminante", caminante))
                ReportViewer2.LocalReport.SetParameters(New ReportParameter("RPPSR", detallePSR))
                ReportViewer2.LocalReport.SetParameters(New ReportParameter("RPDeudaTotal", deudatotal))
                ReportViewer2.LocalReport.DataSources.Add(rds)
                ReportViewer2.LocalReport.Refresh()
            End If
        Else
            'Si no va detallado mostramos grilla únicamente cuando están seleccionados todos los caminantes y el concepto es el 6
            PanelInforme.Visible = False
            PanelConsolidado.Visible = False
            If j = 1 And concepto6 = True Then
                'Guardamos las fechas
                'Guardamos las fechas en la tabla Categorias
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientosConsulta SET ConsultaDesde = '" + txtFechaDesde.Text + "', ConsultaHasta = '" + txtFechaHasta.Text + "'"
                SqlDataSourceSeleccion.Update()
                ''La consulta tiene que estar agrupada
                'consulta1 = hideConsulta.Value + " GROUP BY Caminante, CelCaminante, Descripcion"
                PanelGrillaMovimientos.Visible = False
                PanelGrillaMovimientos6.Visible = True
                'SqlDataSourceDatosMovimientos6.SelectCommand = "SELECT DISTINCT Caminante, CelCaminante, Descripcion, SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta1
                If CInt(anio) < 2020 Then
                    SqlDataSourceDatosMovimientos6.SelectCommand = "SELECT * FROM Vista_SelloutVentasTotalOld ORDER BY Caminante"
                Else
                    SqlDataSourceDatosMovimientos6.SelectCommand = "SELECT * FROM Vista_SelloutVentasTotal ORDER BY Caminante"
                End If
                GridViewDatosMovimientos6.DataBind()
                txtTotalConsultaMovimientos.Text = GridViewDatosMovimientos6.Rows.Count.ToString
                If GridViewDatosMovimientos6.Rows.Count > 0 Then
                    PanelGrillaMovimientos6.Visible = True
                    'cmdInformeSelloutMovimientos.Enabled = False
                    If CInt(anio) < 2020 Then
                        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(VentaPSR) AS Total FROM Vista_SelloutVentasTotalOld"
                    Else
                        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(VentaPSR) AS Total FROM Vista_SelloutVentasTotal"
                    End If
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        txtSumaConceptos6.Text = dr("Total").ToString
                    Next
                Else
                    PanelGrillaMovimientos.Visible = False
                    PanelGrillaMovimientos6.Visible = False
                    'cmdInformeSelloutMovimientos.Enabled = False
                    txtSumaConceptos6.Text = "0"
                End If
            End If
        End If
        'Finalmente mostramos los totales
        If CInt(anio) < 2020 Then
            If txtSumaConceptos1.Text = "" Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta + " AND Concepto = '1'"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr As DataRow In dv.Table.Rows
                    txtSumaConceptos1.Text = dr("Total").ToString
                Next
            End If
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta + " AND Concepto = '4'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtSumaConceptos4.Text = dr("Total").ToString
            Next
            'SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(VentaPSR) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta + " AND Concepto = '6'"
            'dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            'For Each dr As DataRow In dv.Table.Rows
            '    txtSumaConceptos6.Text = dr("Total").ToString
            'Next
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta + " AND Concepto = '8'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtSumaConceptos8.Text = dr("Total").ToString
            Next
        Else
            If txtSumaConceptos1.Text = "" Then
                SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta + " AND Concepto = '1'"
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                For Each dr As DataRow In dv.Table.Rows
                    txtSumaConceptos1.Text = dr("Total").ToString
                Next
            End If
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta + " AND Concepto = '4'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtSumaConceptos4.Text = dr("Total").ToString
            Next
            'SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta + " AND Concepto = '6' AND Activo = 'SI'"
            'dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            'For Each dr As DataRow In dv.Table.Rows
            '    txtSumaConceptos6.Text = dr("Total").ToString
            'Next
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta + " AND Concepto = '8'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtSumaConceptos8.Text = dr("Total").ToString
            Next
        End If
    End Sub

    Protected Sub ImgBTodosMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosMovimientos.Click
        PosicionarFechas()
        DropDownListCaminantesFiltro.SelectedIndex = -1
        DropDownListPSRFiltro.SelectedIndex = -1
        ToggleCheckStateConcepto(False, GridViewDatosConceptos)
        txtTotalConsultaMovimientos.Text = ""
        txtPSR.Text = ""
        txtNIM.Text = ""
        PanelGrillaMovimientos.Visible = False
        cmdInformeSelloutMovimientos.Enabled = False
        'Eliminamos los datos del reporte
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub CmdInformeSelloutMovimientos_Click(sender As Object, e As EventArgs) Handles cmdInformeSelloutMovimientos.Click
        'SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value

        If CInt(hideanio.Value) < 2020 Then
            SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + hideConsulta.Value
        Else
            SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value
        End If


        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion1"
        rds.Name = "DataSetSelloutMovimientos"

        ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutMovimientos.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub DropDownListCaminantesFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesFiltro.SelectedIndexChanged
        hideidCaminanteFiltro.Value = DropDownListCaminantesFiltro.SelectedValue
        If hideidCaminanteFiltro.Value = "Todos" Then
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' AND idCaminante = '" + hideidCaminanteFiltro.Value + "' ORDER BY DetallePSR"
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

    Protected Sub ToggleCheckStateConcepto(ByVal checkState As Boolean, ByRef GridView As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkConcepto")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub chkDetallado_CheckedChanged(sender As Object, e As EventArgs) Handles chkDetallado.CheckedChanged
        txtNIM.Text = ""
        If chkDetallado.Checked = True Then
            txtNIM.Enabled = True
        Else
            txtNIM.Enabled = False
        End If
    End Sub
End Class