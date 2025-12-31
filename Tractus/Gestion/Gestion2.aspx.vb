Imports Microsoft.Reporting.WebForms

Public Class Gestion2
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
        SqlDataSourceSeleccion.SelectCommand = "SELECT MIN(FechaPedido) AS FechaInicial, MAX(FechaPedido) AS FechaFinal, COUNT (idPedido) AS Pedidos, SUM(Cantidad) AS SIMS, SUM(PrecioUnitario * Cantidad) AS Total FROM Pedidos"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblTotalPedidos.Text = dr("Pedidos").ToString
            'txtMontoTotalPedidos.Text = dr("Total").ToString
            lblTotalPedidosDesde.Text = CDate(dr("FechaInicial").ToString).ToShortDateString
            lblTotalPedidosHasta.Text = CDate(dr("FechaFinal").ToString).ToShortDateString
            lblTotalSIMsPedidos.Text = dr("SIMS").ToString
            lblMontoTotal.Text = dr("Total").ToString
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT (idPedido) AS PedidosPendientes, SUM(Cantidad) AS SIMSPendientes FROM Vista_PedidosPendientes"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblPedidosPendientes.Text = dr("PedidosPendientes").ToString
            If dr("SIMSPendientes").ToString = "" Then
                lblSIMSPedidosPendientes.Text = "0"
            Else
                lblSIMSPedidosPendientes.Text = dr("SIMSPendientes").ToString
            End If
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT MIN(FechaRemito) AS FechaInicial, MAX(FechaRemito) AS FechaFinal, COUNT (idRemitoIngreso) AS RemitosIngreso, SUM(Cajas) AS Cajas, SUM(CajasPendientes) AS Pendientes, SUM(Cantidad) AS SIMS, AVG(DiasRecepcion) AS Promedio FROM Vista_RemitosIngreso"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            lblTotalRemitosIngreso.Text = dr("RemitosIngreso").ToString
            lblTotalRemitosDesde.Text = CDate(dr("FechaInicial").ToString).ToShortDateString
            lblTotalRemitosHasta.Text = CDate(dr("FechaFinal").ToString).ToShortDateString
            lblTotalCajasIngreso.Text = dr("Cajas").ToString + " Total y " + dr("Pendientes").ToString + " Pendientes."
            lblSIMsRemitosIngreso.Text = dr("SIMS").ToString
            lblDiasPromedioIngreso.Text = dr("Promedio").ToString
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
        SqlDataSourceDatosBloque.SelectCommand = "SELECT * FROM Vista_BloquesMesActual ORDER BY Bloque"
        Dim rds2 As New ReportDataSource
        rds2.DataSourceId = "SqlDataSourceDatosBloque"
        rds2.Name = "DataSetBloquesMesActual"
        ReportViewer2.LocalReport.ReportPath = "Gestion\ReportBloquesMesActual.rdlc"
        ReportViewer2.LocalReport.EnableExternalImages = True
        ReportViewer2.LocalReport.DataSources.Add(rds2)
        ReportViewer2.LocalReport.Refresh()
        'Cargamos los datos de ICB
        SqlDataSourceDatosICB.SelectCommand = "SELECT TOP 6 * FROM ICBTotal ORDER BY Orden"
        Dim rds3 As New ReportDataSource
        rds3.DataSourceId = "SqlDataSourceDatosICB"
        rds3.Name = "DataSetICB"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBProyectado.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds3)
        ReportViewerICB.LocalReport.Refresh()
        'Cargamos los datos de ICB para los Supervisores
        SqlDataSourceDatosICBSupervisores.SelectCommand = "SELECT * FROM ICBCaminantes ORDER BY Supervisor, AÑO, MES"
        Dim rds4 As New ReportDataSource
        rds4.DataSourceId = "SqlDataSourceDatosICBSupervisores"
        rds4.Name = "DataSetICBCaminantes"
        ReportViewerICBSupervisores.LocalReport.ReportPath = "Gestion\ReportICBSupervisores.rdlc"
        ReportViewerICBSupervisores.LocalReport.EnableExternalImages = True
        ReportViewerICBSupervisores.LocalReport.DataSources.Add(rds4)
        ReportViewerICBSupervisores.LocalReport.Refresh()
        'Cargamos los datos de ICB para los Caminantes Totales
        'SqlDataSourceDatosICBCaminantesTotal.SelectCommand = "SELECT * FROM Vista_ICBCaminantes WHERE AÑO = YEAR(GETDATE()) AND (MES = MONTH(GETDATE()) OR MES = MONTH(DATEADD(MONTH, -1, GETDATE())) OR MES = MONTH(DATEADD(MONTH, -2, GETDATE())) ) ORDER BY AÑO, MES"
        SqlDataSourceDatosICBCaminantesTotal.SelectCommand = "SELECT * FROM ICBCaminantes ORDER BY Caminante, AÑO, MES"
        Dim rds5 As New ReportDataSource
        rds5.DataSourceId = "SqlDataSourceDatosICBCaminantesTotal"
        rds5.Name = "DataSetICBCaminantes"
        ReportViewerICBCaminantesTotal.LocalReport.ReportPath = "Gestion\ReportICBCaminantesTotal.rdlc"
        ReportViewerICBCaminantesTotal.LocalReport.EnableExternalImages = True
        ReportViewerICBCaminantesTotal.LocalReport.DataSources.Add(rds5)
        ReportViewerICBCaminantesTotal.LocalReport.Refresh()
    End Sub

    Protected Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ActualizarDatos()
    End Sub

End Class