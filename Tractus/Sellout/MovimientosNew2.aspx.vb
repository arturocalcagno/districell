Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection
Imports Microsoft.Reporting.WebForms

Public Class MovimientosNew2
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
        txtSumaConceptos4.Text = ""
        txtSumaConceptos6.Text = ""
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
        'If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" And chkDetallado.Checked = False Then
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
        If chk1.Checked = False And chk4.Checked = False And chk9.Checked = False And rb6.Checked = False Then
            If txtPSR.Text <> "" Or DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                'En este caso utilizamos como filtro los conceptos 1 y 4 exclusivamente
                consulta = consulta + "AND (Concepto ='1' OR Concepto = '4' OR Concepto = '2')"
                psr = True
            Else
                labelMessageMovimientos.Text = "Seleccione al menos un concepto"
                Exit Sub
            End If
        Else
            If rb6.Checked = False Then
                consulta = consulta + "AND ("
                If chk1.Checked = True Then
                    consulta = consulta + " Concepto = '1' "
                End If
                If chk4.Checked = True Then
                    If chk1.Checked = True Then
                        consulta = consulta + " OR Concepto = '4' "
                    Else
                        consulta = consulta + " Concepto = '4' "
                    End If
                End If
                If chk9.Checked = True Then
                    If (chk1.Checked = True Or chk4.Checked = True) Then
                        consulta = consulta + " OR Concepto = '9' "
                    Else
                        consulta = consulta + " Concepto = '9' "
                    End If
                End If
                consulta = consulta + ")"
            End If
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
                    If rb6.Checked = True Then
                        consulta = consulta + "And Concepto = '6' "
                    End If
                    SqlDataSourceDatosMovimientos.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + consulta
                Else
                    If rb6.Checked = True Then
                        SqlDataSourceDatosMovimientos6.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos6 WHERE " + consulta
                    Else
                        SqlDataSourceDatosMovimientos.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + consulta
                    End If
                End If
                GridViewDatosMovimientos.Visible = False
                GridViewDatosMov6.Visible = False
                If rb6.Checked = True Then
                    GridViewDatosMov6.DataBind()
                    If GridViewDatosMov6.Rows.Count > 0 Then
                        GridViewDatosMov6.Visible = True
                    End If
                    txtTotalConsultaMovimientos.Text = GridViewDatosMov6.Rows.Count.ToString
                Else
                    GridViewDatosMovimientos.DataBind()
                    If GridViewDatosMovimientos.Rows.Count > 0 Then
                        GridViewDatosMovimientos.Visible = True
                    End If
                    txtTotalConsultaMovimientos.Text = GridViewDatosMovimientos.Rows.Count.ToString
                End If
                If (GridViewDatosMovimientos.Visible = True) Or (GridViewDatosMov6.Visible = True) Then
                    PanelGrillaMovimientos.Visible = True
                    cmdInformeSelloutMovimientos.Enabled = True
                    If CInt(anio) < 2020 Then
                        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientosOld WHERE " + consulta
                    Else
                        If rb6.Checked = True Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos6 WHERE " + consulta
                        Else
                            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta
                        End If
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

                Dim rds As New ReportDataSource
                If CInt(anio) < 2020 Then
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + hideConsulta.Value + " ORDER BY Fecha, Hora"
                    ReportViewer2.LocalReport.ReportPath = "Sellout\ReportSelloutConsolidado.rdlc"
                    rds.Name = "DataSetSelloutMovimientos"
                Else
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos2PSR WHERE " + hideConsulta.Value + " ORDER BY Fecha, Hora"
                    ReportViewer2.LocalReport.ReportPath = "Sellout\ReportSelloutConsolidado2.rdlc"
                    rds.Name = "DataSetSelloutMovimientos2PSR"
                End If
                rds.DataSourceId = "SqlDataSourceSeleccion1"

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
            If rb6.Checked = True Then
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
        End If
    End Sub

    Protected Sub CmdInformeSelloutMovimientos_Click(sender As Object, e As EventArgs) Handles cmdInformeSelloutMovimientos.Click
        'SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value

        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion1"

        If CInt(hideanio.Value) < 2020 Then
            SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE " + hideConsulta.Value
            rds.Name = "DataSetSelloutMovimientos"
            ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutMovimientos.rdlc"
        Else
            If rb6.Checked = False Then
                SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value
                rds.Name = "DataSetSelloutMovimientos"
                ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutMovimientos.rdlc"
            Else
                SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos6 WHERE " + hideConsulta.Value
                rds.Name = "DataSetSelloutMovimientos6"
                ReportViewer1.LocalReport.ReportPath = "Sellout\ReportSelloutMovimientos6.rdlc"
            End If
        End If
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

    Protected Sub chkDetallado_CheckedChanged(sender As Object, e As EventArgs) Handles chkDetallado.CheckedChanged
        txtNIM.Text = ""
        If chkDetallado.Checked = True Then
            txtNIM.Enabled = True
        Else
            txtNIM.Enabled = False
        End If
    End Sub

    Protected Sub rb6_CheckedChanged(sender As Object, e As EventArgs) Handles rb6.CheckedChanged
        If rb6.Checked = True Then
            chk1.Checked = False
            chk4.Checked = False
            chk9.Checked = False
        End If
    End Sub

    Protected Sub chk1_CheckedChanged(sender As Object, e As EventArgs) Handles chk1.CheckedChanged
        If chk1.Checked = True Then
            rb6.Checked = False
        End If
    End Sub

    Protected Sub chk4_CheckedChanged(sender As Object, e As EventArgs) Handles chk4.CheckedChanged
        If chk4.Checked = True Then
            rb6.Checked = False
        End If
    End Sub

    Protected Sub chk9_CheckedChanged(sender As Object, e As EventArgs) Handles chk9.CheckedChanged
        If chk9.Checked = True Then
            rb6.Checked = False
        End If
    End Sub

    Protected Function GetButtonAttributes(fotoValue As String) As String
        If fotoValue.Equals("NO") Then
            Return "disabled"
        Else
            Return "enabled"
        End If
    End Function

End Class