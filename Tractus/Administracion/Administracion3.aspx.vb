Imports Microsoft.Reporting.WebForms

Public Class Administracion3
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarDatos()
        End If
    End Sub

    Private Sub ActualizarDatos()
        Dim dv As DataView
        'Buscamos las proyecciones
        SqlDataSourceSeleccion.SelectCommand = "SELECT P.ICBMes, P.VentasCaminantes, P.VentasPSRTotal, P.VentasPSRPropios, P.VentasPSRSubAgentes, S.ICBProyectadoSemana FROM Proyecciones P CROSS JOIN Vista_ICBProyectadoSemana S"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblICBMes.Text = FormatNumber(CInt(dr("ICBMes")), 0)
            lblICBSemana.Text = FormatNumber(CInt(dr("ICBProyectadoSemana")), 0)
            lblRecargas.Text = FormatNumber(CInt(dr("VentasCaminantes")), 0)
            lblRecaudacionTotal.Text = FormatNumber(CInt(dr("VentasPSRTotal")), 0)
            lblRecaudacionPSR.Text = FormatNumber(CInt(dr("VentasPSRPropios")), 0)
            lblRecaudacionSubAgentes.Text = FormatNumber(CInt(dr("VentasPSRSubAgentes")), 0)
        Next
        'Calculamos los totales
        'PSR Agencia
        SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT TOP 1 'PSR Agencia' AS Informe, Actualizacion, COUNT(idPSR) as Total FROM PSR GROUP BY Actualizacion ORDER BY Actualizacion DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblActualizacionPSRAgencia.Text = CDate(dr("Actualizacion").ToString).ToShortDateString
            lblTotalPSRAgencia.Text = dr("Total").ToString
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT TOP 1 'Frecuencia PSR' AS Informe, ProximaVisita AS Actualizacion, COUNT(idPSR) as Total FROM PSR GROUP BY ProximaVisita ORDER BY ProximaVisita DESC"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblActualizacionPSRFrecuencia.Text = CDate(dr("Actualizacion").ToString).ToShortDateString
            lblTotalPSRFrecuencia.Text = dr("Total").ToString
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Stock"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        Dim j As Integer = 0
        For Each dr As DataRow In dv.Table.Rows
            If i = 0 Then
                lblSIMSPendientes.Text = dr("STOCK").ToString
                j = CInt(lblSIMSPendientes.Text)
                i = i + 1
            Else
                lblSIMSActivadas.Text = dr("STOCK").ToString
                j = j + CInt(lblSIMSActivadas.Text)
            End If
        Next
        lblTotalSIMSStock.Text = j.ToString
        'Reporte Stock
        'Hacemos la consulta
        SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_Stock"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatos"
        rds.Name = "DataSetStock"
        ReportViewer1.LocalReport.ReportPath = "Gestion\ReportStock.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
        'Verificamos el mes actual para refrescar los datos de Activaciones
        Dim mes As String = Today.Month.ToString
        Dim anio As String = Today.Year.ToString
        lblActivaciones.Text = "Activaciones Mes " + mes + " - " + anio
        SqlDataSourceDatosBloque.SelectCommand = "SELECT * FROM Vista_BloquesMesActualNew ORDER BY Bloque"
        Dim rds2 As New ReportDataSource
        rds2.DataSourceId = "SqlDataSourceDatosBloque"
        rds2.Name = "DataSetBloquesMesActual"
        ReportViewer2.LocalReport.ReportPath = "Gestion\ReportBloquesMesActual.rdlc"
        ReportViewer2.LocalReport.EnableExternalImages = True
        ReportViewer2.LocalReport.DataSources.Add(rds2)
        ReportViewer2.LocalReport.Refresh()
        SqlDataSourceDatosRecargas.SelectCommand = "SELECT DISTINCT 'Recargas' AS Informe, FechaAcreditacion AS Acreditacion, COUNT(idRecarga) as Total FROM Recargas GROUP BY FechaAcreditacion ORDER BY FechaAcreditacion DESC"
        GridViewDatosRecargas.DataBind()
    End Sub

End Class