Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection
Imports Microsoft.Reporting.WebForms

Public Class Movimientos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Verificamos las fechas inicial y final para las que existen movimientos
        SqlDataSourceSeleccion.SelectCommand = "SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientos ORDER BY Fecha ASC) AS Fecha UNION SELECT (SELECT TOP 1 Fecha FROM SelloutMovimientos ORDER BY Fecha DESC) AS Fecha"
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

    Protected Sub ImgBBuscarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMovimientos.Click
        Dim consulta As String = ""
        Dim consulta1 As String = ""
        labelMessageMovimientos.Text = ""
        'Validamos los datos para hacer la búsqueda
        If CDate(txtFechaDesde.Text.ToString) > CDate(txtFechaHasta.Text.ToString) Then
            labelMessageMovimientos.Text = "Revise la secuencia de las Fechas"
            Exit Sub
        End If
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
        consulta1 = consulta + " ORDER BY Fecha, Hora"
        hideConsulta.Value = consulta
        SqlDataSourceDatosMovimientos.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + consulta1
        GridViewDatosMovimientos.DataBind()
        txtTotalConsultaMovimientos.Text = GridViewDatosMovimientos.Rows.Count.ToString
        If GridViewDatosMovimientos.Rows.Count > 0 Then
            PanelGrillaMovimientos.Visible = True
            cmdInformeSelloutMovimientos.Enabled = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Importe) AS Total FROM Vista_SelloutMovimientos WHERE " + consulta
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtSumatoriaImportes.Text = dr("Total").ToString
            Next
        Else
            PanelGrillaMovimientos.Visible = False
            cmdInformeSelloutMovimientos.Enabled = False
            txtSumatoriaImportes.Text = "0"
        End If
    End Sub

    Protected Sub ImgBTodosMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosMovimientos.Click
        PosicionarFechas()
        DropDownListCaminantesFiltro.SelectedIndex = -1
        DropDownListPSRFiltro.SelectedIndex = -1
        DropDownListConceptosFiltro.SelectedIndex = -1
        txtTotalConsultaMovimientos.Text = ""
        txtPSR.Text = ""
        PanelGrillaMovimientos.Visible = False
        cmdInformeSelloutMovimientos.Enabled = False
        'Eliminamos los datos del reporte
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.Refresh()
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

    Protected Sub DropDownListConceptosFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListConceptosFiltro.SelectedIndexChanged
        hideConceptoFiltro.Value = DropDownListConceptosFiltro.SelectedValue
    End Sub
End Class