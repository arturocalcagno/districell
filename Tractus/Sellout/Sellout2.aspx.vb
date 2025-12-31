Imports Microsoft.Reporting.WebForms

Public Class Sellout2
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
        ActualizarGrillaDeudaCaminantes()
        ActualizarTortaDeudaCaminantes()
        hideidPersonalVentas.Value = "Todos"
        hideidPSRVtaCaminante.Value = "Todos"
        hideidPSRCaminante.Value = "Todos"
        hideidPSR.Value = "Todos"
        ActualizarVentasCaminantes()
        ActualizarVentasPSR()

    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        ActualizarTortaDeudaCaminantes()
    End Sub

    Private Sub ActualizarGrillaDeudaCaminantes()
        'Reporte Grilla Deuda Caminante
        'Hacemos la consulta
        SqlDataSourceDatosGrillaDeudaCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutCaminantesResumen2020 WHERE idPersonal IN (SELECT idPersonal FROM Vista_Caminantes WHERE Situacion = 'Activo') ORDER BY PorAtTotal DESC"
        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosGrillaDeudaCaminantes"
        rds.Name = "DataSetGrillaDeudaCaminantes"
        ReportViewerGrillaDeudaCaminantes.LocalReport.ReportPath = "Sellout\ReportGrillaDeudaCaminantes.rdlc"
        ReportViewerGrillaDeudaCaminantes.LocalReport.EnableExternalImages = True
        ReportViewerGrillaDeudaCaminantes.LocalReport.DataSources.Add(rds)
        ReportViewerGrillaDeudaCaminantes.LocalReport.Refresh()
    End Sub

    Private Sub ActualizarTortaDeudaCaminantes()
        'Reporte Torta Deuda Caminante
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
        'Hacemos la consulta
        If hideidPersonal.Value = "Todos" Then
            SqlDataSourceDatosTortaDeudaCaminantes.SelectCommand = "SELECT SUM(DeudaVencida) AS DeudaVencida, SUM(DeudaNoVencida) AS DeudaNoVencida FROM CtaCteCaminantes"
        Else
            SqlDataSourceDatosTortaDeudaCaminantes.SelectCommand = "SELECT DeudaVencida, DeudaNoVencida FROM CtaCteCaminantes WHERE idPersonal = '" + hideidPersonal.Value + "'"
        End If
        Dim rdsT As ReportDataSource = New ReportDataSource
        rdsT.DataSourceId = "SqlDataSourceDatosTortaDeudaCaminantes"
        rdsT.Name = "DataSetSelloutCaminantesResumen"
        ReportViewerTortaDeudaCaminantes.LocalReport.ReportPath = "Sellout\ReportTortaDeudaCaminantes.rdlc"
        ReportViewerTortaDeudaCaminantes.LocalReport.EnableExternalImages = True
        ReportViewerTortaDeudaCaminantes.LocalReport.DataSources.Add(rdsT)
        ReportViewerTortaDeudaCaminantes.LocalReport.Refresh()
    End Sub

    Private Sub ActualizarVentasCaminantes()
        'Hacemos la consulta
        If hideidPersonalVentas.Value = "Todos" Then
            SqlDataSourceDatosVentasCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutVentasCaminantesDias365 ORDER BY Orden"
        Else
            If hideidPSRVtaCaminante.Value = "Todos" Then
                SqlDataSourceDatosVentasCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutVentasCaminantesDias365 WHERE idPersonal = '" + hideidPersonalVentas.Value + "' ORDER BY Orden"
            Else
                SqlDataSourceDatosVentasCaminantesPSR.SelectCommand = "SELECT * FROM Vista_SelloutVentasCaminantesPSRDias365 WHERE idPSR = '" + hideidPSRVtaCaminante.Value + "' ORDER BY Orden"
            End If
        End If
        Dim rds As ReportDataSource = New ReportDataSource
        If hideidPSRVtaCaminante.Value = "Todos" Then
            PanelVentasCaminantes.Visible = True
            PanelVentasCaminantesPSR.Visible = False
            rds.DataSourceId = "SqlDataSourceDatosVentasCaminantes"
            rds.Name = "DataSetVentasCaminantesDias365"
            ReportViewerVentasCaminantes.LocalReport.ReportPath = "Sellout\ReportVentasCaminantesPSRNew.rdlc"
            ReportViewerVentasCaminantes.LocalReport.EnableExternalImages = True
            ReportViewerVentasCaminantes.LocalReport.DataSources.Add(rds)
            ReportViewerVentasCaminantes.LocalReport.Refresh()
        Else
            PanelVentasCaminantes.Visible = False
            PanelVentasCaminantesPSR.Visible = True
            rds.DataSourceId = "SqlDataSourceDatosVentasCaminantesPSR"
            rds.Name = "DataSetVentasCaminantesPSRDias365"
            ReportViewerVentasCaminantesPSR.LocalReport.ReportPath = "Sellout\ReportVentasPSR.rdlc"
            ReportViewerVentasCaminantesPSR.LocalReport.EnableExternalImages = True
            ReportViewerVentasCaminantesPSR.LocalReport.DataSources.Add(rds)
            ReportViewerVentasCaminantesPSR.LocalReport.Refresh()
        End If
        If chkVtasCaminantes.Checked = True Then
            If hideidPSRCaminante.Value <> hideidPersonalVentas.Value Then
                hideidPSRCaminante.Value = hideidPersonalVentas.Value
                DropDownListCaminantesPSRVentas.SelectedIndex = DropDownListCaminantesPSRVentas.Items.IndexOf(DropDownListCaminantesPSRVentas.Items.FindByValue(hideidPSRCaminante.Value))
                'Actualizamos los PSR en función del Caminante Seleccionado
                DropDownListPSRVentas.Items.Clear()
                SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE idCaminante = '" + hideidPSRCaminante.Value + "'"
                DropDownListPSRVtasCaminantes.DataBind()
                DropDownListPSRVentas.Items.Add("Todos")
                DropDownListPSRVentas.SelectedIndex = -1
            End If
            hideidPSR.Value = hideidPSRVtaCaminante.Value
            DropDownListPSRVentas.SelectedIndex = DropDownListPSRVentas.Items.IndexOf(DropDownListPSRVentas.Items.FindByValue(hideidPSR.Value))
            If hideidPSRCaminante.Value <> "Todos" Then
                DropDownListPSRVentas.Enabled = True
            Else
                DropDownListPSRVentas.Enabled = False
            End If
            ActualizarVentasPSR()
        End If
    End Sub

    Protected Sub DropDownListCaminantesVentas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesVentas.SelectedIndexChanged
        'Reporte Grilla Ventas Caminantes
        hideidPersonalVentas.Value = DropDownListCaminantesVentas.SelectedValue
        DropDownListPSRVtasCaminantes.Items.Clear()
        DropDownListPSRVtasCaminantes.Items.Add("Todos")
        If hideidPersonalVentas.Value <> "Todos" Then
            SqlDataSourceDatosCaminantesPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE idCaminante = '" + hideidPersonalVentas.Value + "'"
            DropDownListPSRVtasCaminantes.DataBind()
            DropDownListPSRVtasCaminantes.SelectedIndex = -1
            DropDownListPSRVtasCaminantes.Enabled = True
        Else
            DropDownListPSRVtasCaminantes.SelectedIndex = -1
            DropDownListPSRVtasCaminantes.Enabled = False
        End If
        hideidPSRVtaCaminante.Value = "Todos"
        ActualizarVentasCaminantes()
    End Sub

    Private Sub ActualizarVentasPSR()
        'Hacemos la consulta
        If hideidPSRCaminante.Value = "Todos" Then
            SqlDataSourceDatosVentasPSR.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRPropiosMeses12 ORDER BY Orden"
        Else
            If hideidPSR.Value = "Todos" Then
                SqlDataSourceDatosVentasPSR.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRPropiosMeses12 WHERE idPersonal = '" + hideidPSRCaminante.Value + "' ORDER BY Orden"
            Else
                SqlDataSourceDatosVentasPSR.SelectCommand = "SELECT * FROM Vista_SelloutVentasPSRPropiosMeses12 WHERE idPSR = '" + hideidPSR.Value + "' ORDER BY Orden"
            End If
        End If
        Dim rds1 As ReportDataSource = New ReportDataSource
        rds1.DataSourceId = "SqlDataSourceDatosVentasPSR"
        rds1.Name = "DataSetSelloutVentasPSRPropios"
        ReportViewerVentasPSR.LocalReport.ReportPath = "Sellout\ReportSelloutVentasPSRPropiosNew.rdlc"
        ReportViewerVentasPSR.LocalReport.EnableExternalImages = True
        ReportViewerVentasPSR.LocalReport.DataSources.Add(rds1)
        ReportViewerVentasPSR.LocalReport.Refresh()
    End Sub

    Protected Sub DropDownListPSRVentas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPSRVentas.SelectedIndexChanged
        hideidPSR.Value = DropDownListPSRVentas.SelectedValue
        ActualizarVentasPSR()
    End Sub

    Protected Sub DropDownListPSRVtasCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPSRVtasCaminantes.SelectedIndexChanged
        hideidPSRVtaCaminante.Value = DropDownListPSRVtasCaminantes.SelectedValue
        ActualizarVentasCaminantes()
    End Sub

    Protected Sub DropDownListCaminantesPSRVentas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesPSRVentas.SelectedIndexChanged
        hideidPSRCaminante.Value = DropDownListCaminantesPSRVentas.SelectedValue
        'Actualizamos los PSR en función del Caminante Seleccionado
        DropDownListPSRVentas.Items.Clear()
        DropDownListPSRVentas.Items.Add("Todos")
        If hideidPSRCaminante.Value <> "Todos" Then
            SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE idCaminante = '" + hideidPSRCaminante.Value + "'"
            DropDownListPSRVentas.DataBind()
            DropDownListPSRVentas.SelectedIndex = -1
            DropDownListPSRVentas.Enabled = True
        Else
            DropDownListPSRVentas.SelectedIndex = -1
            DropDownListPSRVentas.Enabled = False
        End If
        hideidPSR.Value = "Todos"
        ActualizarVentasPSR()
    End Sub
End Class