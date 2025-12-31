Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WebForms

Public Class ResumenCategorias
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Actualizamos las fechas por defecto desde hoy 120 días hacia atrás
            txtFechaDesde.Text = Today.AddDays(-120).ToShortDateString
            'txtFechaDesde.Text = Today.ToShortDateString
            txtFechaHasta.Text = Today.ToShortDateString
            lblResultadoConsulta.Text = ""
            'ActualizarResumenCategoria()
        End If
    End Sub

    Private Sub ActualizarResumenCategoria()
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_CaminantesCategorias"
        'Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        'If dv.Table.Rows.Count > 0 Then
        '    For Each dr As DataRow In dv.Table.Rows
        '        txtSinDistribuir.Text = dr("SinDistribuir").ToString
        '        txtNoDepositado.Text = dr("NoDepositado").ToString
        '        txtCtasCtes.Text = dr("CuentaCorriente").ToString
        '        txtDisponibleCompra.Text = dr("DisponibleCompra").ToString
        '    Next
        '    txtKTrabajoTotal.Text = CStr(CDbl(txtSinDistribuir.Text) + CDbl(txtNoDepositado.Text) + CDbl(txtCtasCtes.Text) + CDbl(txtDisponibleCompra.Text))
        'End If
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosResumen.SelectedValue
        'Buscamos los PSR y actualizamos la grilla
        SqlDataSourceDatosPSRCategorias.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas WHERE idCaminante = '" + hideidPersonal.Value + "' " _
            & "AND idPSR NOT IN (SELECT idPSR FROM Vista_PSRCategoriaTodas WHERE Activo = 'NO' AND Actividad = 'SIN ACTIV.' AND idCaminante = '" + hideidPersonal.Value + "') ORDER BY Semaforo"
        GridViewPSRCategorias.DataBind()
        If GridViewPSRCategorias.Rows.Count > 0 Then
            PanelPSRCategorias.Visible = True
            cmdInformeCategoriasPSR.Enabled = True
        Else
            PanelPSRCategorias.Visible = False
            cmdInformeCategoriasPSR.Enabled = False
        End If
        'Eliminamos los datos del reporte
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub ImgBConsulta_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBConsulta.Click
        'Verificamos las secuencias de las fechas
        lblResultadoConsulta.Text = ""
        If CDate(txtFechaDesde.Text) > CDate(txtFechaHasta.Text) Then
            lblResultadoConsulta.Text = "Verifique las fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            lblResultadoConsulta.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        hideold.Value = "False"
        Dim anio As String = CDate(txtFechaDesde.Text).Year.ToString
        If CInt(anio) < 2020 Then
            hideold.Value = "True"
        End If
        'Ocultamos el panel de los PSR
        PanelPSRCategorias.Visible = False
        'Guardamos las fechas en la tabla Categorias
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Categorias SET Desde = '" + txtFechaDesde.Text + "', Hasta = '" + txtFechaHasta.Text + "'"
        SqlDataSourceSeleccion.Update()
        'A continuación hacemos la consulta
        If hideold.Value = "True" Then
            SqlDataSourceDatosCaminantesCategorias.SelectCommand = "SELECT * FROM [Vista_CaminantesCategoriasOld] ORDER BY Caminante"
        Else
            SqlDataSourceDatosCaminantesCategorias.SelectCommand = "SELECT * FROM [Vista_CaminantesCategorias] ORDER BY Caminante"
        End If
        GridViewDatosResumen.DataBind()
        If GridViewDatosResumen.Rows.Count > 0 Then
            PanelGrillaResumen.Visible = True
        Else
            PanelGrillaResumen.Visible = False
        End If
    End Sub

    Protected Sub cmdInformeCategoriasPSR_Click(sender As Object, e As EventArgs) Handles cmdInformeCategoriasPSR.Click
        If hideold.Value = "True" Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodasOld WHERE idCaminante = '" + hideidPersonal.Value + "' " _
            & "AND idPSR NOT IN (SELECT idPSR FROM Vista_PSRCategoriaTodasOld WHERE Activo = 'NO' AND Actividad = 'SIN ACTIV.' AND idCaminante = '" + hideidPersonal.Value + "') ORDER BY Semaforo"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas WHERE idCaminante = '" + hideidPersonal.Value + "' " _
            & "AND idPSR NOT IN (SELECT idPSR FROM Vista_PSRCategoriaTodas WHERE Activo = 'NO' AND Actividad = 'SIN ACTIV.' AND idCaminante = '" + hideidPersonal.Value + "') ORDER BY Semaforo"
        End If

        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion"
        rds.Name = "DataSetCategoriasPSR"

        ReportViewer1.LocalReport.ReportPath = "Gestion\ReportCategoriasPSR.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Protected Sub cmdTodosPSR_Click(sender As Object, e As EventArgs) Handles cmdTodosPSR.Click
        'Verificamos las secuencias de las fechas
        lblResultadoConsulta.Text = ""
        If CDate(txtFechaDesde.Text) > CDate(txtFechaHasta.Text) Then
            lblResultadoConsulta.Text = "Verifique las fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            lblResultadoConsulta.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        hideold.Value = "False"
        Dim anio As String = CDate(txtFechaDesde.Text).Year.ToString
        If CInt(anio) < 2020 Then
            hideold.Value = "True"
        End If
        'Ocultamos el panel de los PSR
        PanelPSRCategorias.Visible = False
        'Guardamos las fechas en la tabla Categorias
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Categorias SET Desde = '" + txtFechaDesde.Text + "', Hasta = '" + txtFechaHasta.Text + "'"
        SqlDataSourceSeleccion.Update()
        'A continuación hacemos la consulta
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas ORDER BY Caminante, Semaforo"
        If hideold.Value = "True" Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodasOld WHERE " _
            & "idPSR NOT IN (SELECT idPSR FROM Vista_PSRCategoriaTodasOld WHERE Activo = 'NO' AND Actividad = 'SIN ACTIV.') ORDER BY Caminante, Semaforo"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas WHERE " _
            & "idPSR NOT IN (SELECT idPSR FROM Vista_PSRCategoriaTodas WHERE Activo = 'NO' AND Actividad = 'SIN ACTIV.') ORDER BY Caminante, Semaforo"
        End If

        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion"
        rds.Name = "DataSetCategoriasPSR"

        ReportViewer1.LocalReport.ReportPath = "Gestion\ReportCategoriasPSR.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.KeepSessionAlive = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
    End Sub
End Class