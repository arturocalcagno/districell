Imports Microsoft.Reporting.WebForms

Public Class Gestion3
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
        'Cargamos los datos de ICB
        rbICBTotal.Checked = True
        rbICBCaminantes.Checked = False
        rbICBTerritorios.Checked = False
        ActualizarReporteICBTotal()
    End Sub

    Protected Sub RbICBCaminantes_CheckedChanged(sender As Object, e As EventArgs) Handles rbICBCaminantes.CheckedChanged
        If rbICBCaminantes.Checked = True Then
            ActualizarReporteICBCaminantes()
        End If
    End Sub

    Private Sub ActualizarReporteICBTotal()
        'Cargamos los datos de ICB Totales
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM ICBTotal"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetICB"
        'ReportViewerICB.ProcessingMode = ProcessingMode.Local
        'ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBTotal.rdlc"
        'ReportViewerICB.LocalReport.EnableExternalImages = True
        'ReportViewerICB.LocalReport.DataSources.Add(rds)
        'ReportViewerICB.LocalReport.Refresh()
        Try
            ReportViewerICB.ProcessingMode = ProcessingMode.Local
            ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBTotal.rdlc"
            ReportViewerICB.LocalReport.EnableExternalImages = True
            ReportViewerICB.LocalReport.DataSources.Clear()
            ReportViewerICB.LocalReport.DataSources.Add(rds)
            ReportViewerICB.LocalReport.Refresh()
        Catch ex As Exception
            lblICBMes.Text = "Error: " & ex.Message
        End Try
    End Sub

    Private Sub ActualizarReporteICBCaminantes()
        'Cargamos los datos de ICB para los Caminantes Totales
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM ICBCaminantes ORDER BY Caminante, Orden"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetICBCaminantes"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBCaminantesNew.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds)
        ReportViewerICB.LocalReport.Refresh()
    End Sub

    Private Sub ActualizarReporteICBCaminantesNew()
        'Cargamos los datos de ICB para los Caminantes Totales
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM Vista_ICBCaminantes ORDER BY Caminante"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetVista_ICBCaminantes"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBCaminantesTotalVista.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds)
        ReportViewerICB.LocalReport.Refresh()
    End Sub

    'Protected Sub RbICBSupervisores_CheckedChanged(sender As Object, e As EventArgs) Handles rbICBSupervisores.CheckedChanged
    '    If rbICBSupervisores.Checked = True Then
    '        ActualizarReporteICBSupervisoresNew()
    '    End If
    'End Sub

    Private Sub ActualizarReporteICBSupervisores()
        'Cargamos los datos de ICB para los Supervisores
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM ICBCaminantes ORDER BY Supervisor, Orden"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetICBCaminantes"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBSupervisores.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds)
        ReportViewerICB.LocalReport.Refresh()
    End Sub

    Private Sub ActualizarReporteICBSupervisoresNew()
        'Cargamos los datos de ICB para los Supervisores
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM Vista_ICBCaminantes ORDER BY Supervisor, Orden"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetVista_ICBCaminantes"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBSupervisores.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds)
        ReportViewerICB.LocalReport.Refresh()
    End Sub

    Protected Sub RbICBTotal_CheckedChanged(sender As Object, e As EventArgs) Handles rbICBTotal.CheckedChanged
        If rbICBTotal.Checked = True Then
            ActualizarReporteICBTotal()
        End If
    End Sub

    Protected Sub rbICBTerritorios_CheckedChanged(sender As Object, e As EventArgs) Handles rbICBTerritorios.CheckedChanged
        If rbICBTerritorios.Checked = True Then
            ActualizarReporteICBTerritorios()
        End If
    End Sub

    Private Sub ActualizarReporteICBTerritorios()
        'Cargamos los datos de ICB para los Supervisores
        SqlDataSourceDatosICB.SelectCommand = "SELECT * FROM ICBTerritorios ORDER BY Territorio, Orden"
        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosICB"
        rds.Name = "DataSetICBTerritorios"
        ReportViewerICB.LocalReport.ReportPath = "Gestion\ReportICBTerritorios.rdlc"
        ReportViewerICB.LocalReport.EnableExternalImages = True
        ReportViewerICB.LocalReport.DataSources.Add(rds)
        ReportViewerICB.LocalReport.Refresh()
    End Sub

    Private Sub rbICBTerritorios_DataBinding(sender As Object, e As EventArgs) Handles rbICBTerritorios.DataBinding

    End Sub
End Class