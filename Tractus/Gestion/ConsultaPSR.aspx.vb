Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection
Imports Microsoft.Reporting.WebForms

Public Class ConsultaPSR
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Verificamos las fechas inicial y final desde la actual a 3 meses antes
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Fecha FROM Vista_SelloutMovimientos ORDER BY Fecha DESC"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        For Each dr As DataRow In dv.Table.Rows
            Dim desde As Date = CDate(dr("Fecha").ToString).ToShortDateString
            txtFechaDesde.Text = desde.AddMonths(-3).ToShortDateString
            txtFechaHasta.Text = desde.ToShortDateString
        Next
    End Sub

    Protected Sub ImgBBuscarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMovimientos.Click
        Dim consulta As String = ""
        Dim consulta1 As String = ""
        'Validamos los datos para hacer la búsqueda
        'Dim meses As Integer = CInt(txtMeses.Text)
        'Dim desde As Date = Date.Now.AddMonths(-meses)
        Dim desde As String = CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString
        Dim hasta As String = CDate(txtFechaHasta.Text).Year.ToString + "-" + CDate(txtFechaHasta.Text).Month.ToString + "-" + CDate(txtFechaHasta.Text).Day.ToString
        'Dim fecha As String = desde.Year.ToString + "-" + desde.Month.ToString + "-" + desde.Day.ToString
        'consulta1 = "Fecha >= '" + desde.Year.ToString + "-" + desde.Month.ToString + "-" + desde.Day.ToString + "'"
        consulta1 = "Fecha >= '" + desde + "' AND Fecha <= '" + hasta + "'"
        If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + " AND idCaminante = '" + hideidCaminanteFiltro.Value + "' "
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
        hideConsulta.Value = consulta
        'Hacemos una consulta si es para no actividad
        If rbSinActividad.Checked = True Then
            'SqlDataSourceDatosMovimientos.SelectCommand = "SELECT idPSR, DetallePSR, Domicilio, Caminante, '0' AS Ventas FROM Vista_PSRActivos WHERE idPSR NOT IN (SELECT idPSR FROM Vista_SelloutMovimientos WHERE Concepto = '6' AND Fecha > '" + fecha + "') " + consulta + " ORDER BY DetallePSR"
            'SqlDataSourceDatosMovimientos.SelectCommand = "SELECT idPSR, DetallePSR, Domicilio, Caminante, '0' AS Ventas FROM Vista_PSRActivos WHERE idPSR NOT IN (SELECT idPSR FROM Vista_SelloutMovimientos WHERE Concepto = '6' AND " + consulta1 + ") " + consulta + " ORDER BY DetallePSR"
            SqlDataSourceDatosMovimientos.SelectCommand = "SELECT idPSR, DetallePSR, Domicilio, Caminante, '0' AS Ventas FROM Vista_PSR WHERE idPSR NOT IN (SELECT idPSR FROM Vista_SelloutMovimientos WHERE Concepto = '6' AND " + consulta1 + ") " + consulta + " ORDER BY DetallePSR"
        Else
            'En este caso hay actividad entonces busco directamente la sumatoria
            'SqlDataSourceDatosMovimientos.SelectCommand = "SELECT DISTINCT idPSR, DetallePSR, Domicilio, Caminante, SUM(Importe) AS Ventas FROM Vista_SelloutMovimientos WHERE Concepto = '6' AND Fecha > '" + fecha + "' " + consulta + " GROUP BY idPSR, DetallePSR, Domicilio, Caminante, Concepto ORDER BY DetallePSR"
            SqlDataSourceDatosMovimientos.SelectCommand = "SELECT DISTINCT idPSR, DetallePSR, Domicilio, Caminante, SUM(Importe) AS Ventas FROM Vista_SelloutMovimientos WHERE Concepto = '6' AND " + consulta1 + " " + consulta + " GROUP BY idPSR, DetallePSR, Domicilio, Caminante, Concepto ORDER BY DetallePSR"
        End If
        GridViewDatosMovimientos.DataBind()
        txtTotalConsultaMovimientos.Text = GridViewDatosMovimientos.Rows.Count.ToString
        If GridViewDatosMovimientos.Rows.Count > 0 Then
            PanelGrillaMovimientos.Visible = True
            cmdInformeSelloutMovimientos.Enabled = True
        Else
            PanelGrillaMovimientos.Visible = False
            cmdInformeSelloutMovimientos.Enabled = False
        End If
    End Sub

    Protected Sub cmdInformeSelloutMovimientos_Click(sender As Object, e As EventArgs) Handles cmdInformeSelloutMovimientos.Click
        SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideConsulta.Value

        Dim rds As ReportDataSource = New ReportDataSource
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

    Protected Sub ImgBBorrarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarMovimientos.Click
        DropDownListCaminantesFiltro.SelectedIndex = -1
        DropDownListPSRFiltro.SelectedIndex = -1
        'txtMeses.Text = "6"
        PosicionarFechas()
        rbSinActividad.Checked = True
        rbConActividad.Checked = False
        txtTotalConsultaMovimientos.Text = ""
        txtPSR.Text = ""
        PanelGrillaMovimientos.Visible = False
        cmdInformeSelloutMovimientos.Enabled = False
        'Eliminamos los datos del reporte
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.Refresh()
    End Sub
End Class