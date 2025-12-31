Imports Microsoft.Reporting.WebForms

Public Class ConsultaActivaciones
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Calculamos los años para los cuales hay ingresadas activaciones y los agregamos al dropdownlistanio
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT Year(FechaNIM) AS Anio FROM NIM ORDER BY Anio DESC"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            DropDownListAnio.Items.Clear()
            DropDownListAnioEntregadasITEC.Items.Clear()
            DropDownListAnioEntregadasGestion.Items.Clear()
            DropDownListAnioRecargas.Items.Clear()
            For Each dr As DataRow In dv.Table.Rows
                DropDownListAnio.Items.Add(dr("Anio").ToString)
                DropDownListAnioEntregadasITEC.Items.Add(dr("Anio").ToString)
                DropDownListAnioEntregadasGestion.Items.Add(dr("Anio").ToString)
                DropDownListAnioRecargas.Items.Add(dr("Anio").ToString)
                DropDownListAnioSellout.Items.Add(dr("Anio").ToString)
            Next
            'Posicionamos los combos en el año y mes actuales
            DropDownListAnio.SelectedValue = DropDownListAnio.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
            DropDownListMesDesde.SelectedValue = DropDownListMesDesde.Items.FindByValue(Today.Month).Value
            DropDownListAnioEntregadasITEC.SelectedValue = DropDownListAnioEntregadasITEC.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
            DropDownListMesEntregadasITEC.SelectedValue = DropDownListMesEntregadasITEC.Items.FindByValue(Today.Month).Value
            DropDownListAnioEntregadasGestion.SelectedValue = DropDownListAnioEntregadasGestion.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
            DropDownListMesEntregadasGestion.SelectedValue = DropDownListMesEntregadasGestion.Items.FindByValue(Today.Month).Value
            DropDownListAnioRecargas.SelectedValue = DropDownListAnioRecargas.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
            DropDownListMesRecargas.SelectedValue = DropDownListMesRecargas.Items.FindByValue(Today.Month).Value
            DropDownListAnioSellout.SelectedValue = DropDownListAnioSellout.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
            DropDownListMesSellout.SelectedValue = DropDownListMesSellout.Items.FindByValue(Today.Month).Value
            'Colocamos como fecha de consulta la primera fecha de los Pedidos
            'SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 FechaPedido FROM Pedidos ORDER BY FechaPedido"
            'dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            'For Each dr As DataRow In dv.Table.Rows
            '    txtFechaConsulta.Text = CDate(dr("FechaPedido")).ToShortDateString
            'Next
        End If
    End Sub

    Protected Sub DropDownListMesDesde_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListMesDesde.SelectedIndexChanged

    End Sub

    Protected Sub ImgBActivaciones_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBActivaciones.Click
        If rbActivadas.Checked = True Then
            'Hacemos la consulta en base al mes y año seleccionados
            Dim mesdesde As String = DropDownListMesDesde.SelectedValue
            Dim aniodesde As String = DropDownListAnio.SelectedValue
            Dim aniohasta As String = aniodesde
            Dim meshasta As String = ""
            If mesdesde = "12" Then
                meshasta = "01"
                aniohasta = CStr(CInt(aniodesde) + 1)
            Else
                meshasta = CStr(CInt(mesdesde) + 1)
            End If
            Dim fechadesde As String = aniodesde + "-" + mesdesde + "-01"
            Dim fechahasta As String = aniohasta + "-" + meshasta + "-01"
            'Calculamos los totales
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Distinct Caja) AS Cajas, SUM(Cantidad) AS SIMS FROM Vista_ResumenActivaciones WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    If dr("SIMS").ToString = "" Then
                        lblResultadoActivaciones.Text = "Total Cajas = " + dr("Cajas").ToString + " y Total SIMs = 0"
                    Else
                        lblResultadoActivaciones.Text = "Total Cajas = " + dr("Cajas").ToString + " y Total SIMs = " + dr("SIMS").ToString
                    End If
                Next
                SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_ResumenActivaciones WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' GROUP BY DetalleBloque, Caja, PrimerNSE, UltimoNSE, Cantidad, FechaNIM ORDER BY DetalleBloque"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceDatos"
                rds.Name = "DataSetActivaciones"
                ReportViewer1.LocalReport.ReportPath = "Gestion\ReporteActivaciones.rdlc"
                ReportViewer1.LocalReport.EnableExternalImages = True
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportViewer1.LocalReport.Refresh()
            Else
                lblResultadoActivaciones.Text = "No hay Datos para el Rango Seleccionado"
                ReportViewer1.Reset()
            End If
        Else
            'Calculamos los totales
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Distinct Caja) AS Cajas, SUM(Cantidad) AS SIMS FROM Vista_ActivacionesPendientes"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    If dr("SIMS").ToString = "" Then
                        lblResultadoActivaciones.Text = "Total Cajas = " + dr("Cajas").ToString + " y Total SIMs = 0"
                    Else
                        lblResultadoActivaciones.Text = "Total Cajas = " + dr("Cajas").ToString + " y Total SIMs = " + dr("SIMS").ToString
                    End If
                Next
                SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_ActivacionesPendientes ORDER BY Caja"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceDatos"
                rds.Name = "DataSetPendientes"
                ReportViewer1.LocalReport.ReportPath = "Gestion\ReportePendientes.rdlc"
                ReportViewer1.LocalReport.EnableExternalImages = True
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportViewer1.LocalReport.Refresh()
            Else
                lblResultadoActivaciones.Text = "No hay SIMs Pendientes de Activación"
                ReportViewer1.Reset()
            End If
        End If
    End Sub

    Protected Sub rbActivadas_CheckedChanged(sender As Object, e As EventArgs) Handles rbActivadas.CheckedChanged
        If rbActivadas.Checked = True Then
            DropDownListAnio.Enabled = True
            DropDownListMesDesde.Enabled = True
            lblResultadoActivaciones.Text = ""
            ReportViewer1.Reset()
        End If
    End Sub

    Protected Sub rbPendientes_CheckedChanged(sender As Object, e As EventArgs) Handles rbPendientes.CheckedChanged
        If rbPendientes.Checked = True Then
            DropDownListAnio.Enabled = False
            DropDownListMesDesde.Enabled = False
            lblResultadoActivaciones.Text = ""
            ReportViewer1.Reset()
        End If
    End Sub

    Protected Sub ImgBConsulta_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBConsulta.Click
        'Verificamos los campos y datos seleccionados para hacer la consulta correspondiente
        lblResultadoConsulta.Text = ""
        Dim dv As DataView
        Dim seleccion As String = ""
        Dim consulta As String = ""
        Dim campo As String = DropDownListCampos.SelectedValue
        If txtDato.Text = "" Or txtDato.Text = " " Then
            lblResultadoConsulta.Text = "Ingrese el Dato a buscar"
            Exit Sub
        End If
        'Dim fechapedido As String = CDate(txtFechaConsulta.Text).Year.ToString + "-" + CDate(txtFechaConsulta.Text).Month.ToString + "-" + CDate(txtFechaConsulta.Text).Day.ToString
        'If txtDato.Text = "" Or txtDato.Text = " " Then
        '    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE FechaPedido >= '" + fechapedido + "' ORDER BY Pedido"
        '    SqlDataSourceConsulta.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE FechaPedido >= '" + fechapedido + "' ORDER BY Pedido"
        'Else
        '    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE " + campo + " like '%" + txtDato.Text + "%' AND FechaPedido >= '" + fechapedido + "' ORDER BY Pedido"
        '    SqlDataSourceConsulta.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE " + campo + " like '%" + txtDato.Text + "%' AND FechaPedido >= '" + fechapedido + "' ORDER BY Pedido"
        'End If
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE FechaPedido >= '" + fechapedido + "' ORDER BY Pedido"
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE " + campo + " like '%" + txtDato.Text + "%' ORDER BY Pedido"
        SqlDataSourceConsulta.SelectCommand = "SELECT * FROM Vista_Trazabilidad WHERE " + campo + " like '%" + txtDato.Text + "%' ORDER BY Pedido"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            lblResultadoConsulta.Text = "Total Registros = " + dv.Table.Rows.Count.ToString
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceConsulta"
            rds.Name = "DataSetTrazabilidad"
            ReportViewer2.LocalReport.ReportPath = "Gestion\ReportTrazabilidad.rdlc"
            ReportViewer2.LocalReport.EnableExternalImages = True
            ReportViewer2.LocalReport.DataSources.Add(rds)
            ReportViewer2.LocalReport.Refresh()
        Else
            lblResultadoConsulta.Text = "No hay Registros disponibles"
            ReportViewer2.Reset()
        End If
    End Sub

    Protected Sub ImgBBuscarEntregadasITEC_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarEntregadasITEC.Click
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesEntregadasITEC.SelectedValue
        Dim aniodesde As String = DropDownListAnioEntregadasITEC.SelectedValue
        Dim aniohasta As String = aniodesde
        Dim meshasta As String = ""
        If mesdesde = "12" Then
            meshasta = "01"
            aniohasta = CStr(CInt(aniodesde) + 1)
        Else
            meshasta = CStr(CInt(mesdesde) + 1)
        End If
        Dim fechadesde As String = aniodesde + "-" + mesdesde + "-01"
        Dim fechahasta As String = aniohasta + "-" + meshasta + "-01"
        'Calculamos los totales
        'SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(NSE) AS NSE, SUM(PrecioUnitario) AS Total FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' AND FechaEntrega IS NOT NULL"
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(NSE) AS NSE, SUM(PrecioUnitario) AS Total FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                lblEntregadasITEC.Text = "Total " + dr("NSE").ToString + " NSE = $ " + dr("Total").ToString
            Next
            'SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' AND FechaEntrega IS NOT NULL"
            SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' ORDER BY FechaNIM, Caja, NSE"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatos"
            rds.Name = "DataSetEntregadas"
            ReportViewer4.LocalReport.ReportPath = "Gestion\ReportEntregadas.rdlc"
            ReportViewer4.LocalReport.EnableExternalImages = True
            ReportViewer4.LocalReport.DataSources.Add(rds)
            ReportViewer4.LocalReport.Refresh()
        Else
            lblEntregadasITEC.Text = "No hay Datos para el Rango Seleccionado"
            ReportViewer4.Reset()
        End If
    End Sub

    Protected Sub ImgBBuscarEntregadasGestion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarEntregadasGestion.Click
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesEntregadasGestion.SelectedValue
        Dim aniodesde As String = DropDownListAnioEntregadasGestion.SelectedValue
        Dim aniohasta As String = aniodesde
        Dim meshasta As String = ""
        If mesdesde = "12" Then
            meshasta = "01"
            aniohasta = CStr(CInt(aniodesde) + 1)
        Else
            meshasta = CStr(CInt(mesdesde) + 1)
        End If
        'Dim fechadesde As String = aniodesde + "-" + mesdesde + "-01"
        'Dim fechahasta As String = aniohasta + "-" + meshasta + "-01"
        Dim fechadesde As String = CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString
        'Calculamos los totales
        'SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(NSE) AS NSE, SUM(PrecioUnitario) AS Total FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' AND FechaEntrega IS NOT NULL"
        'SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(NSE) AS NSE, SUM(PrecioUnitario) AS Total FROM Vista_SIMSRtoCaminantes WHERE FechaRtoCaminante >= '" + fechadesde + "' AND FechaRtoCaminante < '" + fechahasta + "'"
        SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(NSE) AS NSE, SUM(PrecioUnitario) AS Total FROM Vista_SIMSRtoCaminantes WHERE FechaRtoCaminante = '" + fechadesde + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                lblEntregadasGestion.Text = "Total " + dr("NSE").ToString + " NSE = $ " + dr("Total").ToString
            Next
            'SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_NSE WHERE FechaNIM >= '" + fechadesde + "' AND FechaNIM < '" + fechahasta + "' AND FechaEntrega IS NOT NULL"
            'SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_SIMSRtoCaminantes WHERE FechaRtoCaminante >= '" + fechadesde + "' AND FechaRtoCaminante < '" + fechahasta + "' ORDER BY FechaRtoCaminante, Caja, NSE"
            SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_SIMSRtoCaminantes WHERE FechaRtoCaminante = '" + fechadesde + "' ORDER BY FechaRtoCaminante, Caja, NSE"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatos"
            rds.Name = "DataSetRtoCaminantes"
            ReportViewer3.LocalReport.ReportPath = "Gestion\ReportEntregadasGestion.rdlc"
            ReportViewer3.LocalReport.EnableExternalImages = True
            ReportViewer3.LocalReport.DataSources.Add(rds)
            ReportViewer3.LocalReport.Refresh()
        Else
            lblEntregadasGestion.Text = "No hay Datos para la Fecha Seleccionada"
            ReportViewer3.Reset()
        End If
    End Sub

    Protected Sub ImgBBuscarRecargas_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarRecargas.Click
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesRecargas.SelectedValue
        Dim aniodesde As String = DropDownListAnioRecargas.SelectedValue
        Dim aniohasta As String = aniodesde
        Dim meshasta As String = ""
        If mesdesde = "12" Then
            meshasta = "01"
            aniohasta = CStr(CInt(aniodesde) + 1)
        Else
            meshasta = CStr(CInt(mesdesde) + 1)
        End If
        Dim fechadesde As String = aniodesde + "-" + mesdesde + "-01"
        Dim fechahasta As String = aniohasta + "-" + meshasta + "-01"
        If rbRecargasTodas.Checked = True Then
            'Calculamos los totales
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idRecarga) AS Recargas FROM Recargas WHERE FechaAcreditacion >= '" + fechadesde + "' AND FechaAcreditacion < '" + fechahasta + "' AND PrimerCarga = 'True'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    lblRecargas.Text = "Total Recargas = " + dr("Recargas").ToString
                Next
                SqlDataSourceDatos.SelectCommand = "SELECT FechaAcreditacion, NIM, NSE, RemitoCaminante FROM Vista_RecargasRemitos WHERE FechaAcreditacion >= '" + fechadesde + "' AND FechaAcreditacion < '" + fechahasta + "' ORDER BY FechaAcreditacion"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceDatos"
                'rds.Name = "DataSetRecargasNew"
                rds.Name = "DataSetRecargasRemitos"
                ReportViewer5.LocalReport.ReportPath = "Gestion\ReporteRecargasNew2.rdlc"
                ReportViewer5.LocalReport.EnableExternalImages = True
                ReportViewer5.LocalReport.DataSources.Add(rds)
                ReportViewer5.LocalReport.Refresh()
            Else
                lblRecargas.Text = "No hay Datos para el Rango Seleccionado"
                ReportViewer5.Reset()
            End If
        Else
            'Cambiamos la búsqueda y reporte a los ICB de cada Caminante
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(Caminante) AS Caminantes, SUM(ICB) AS ICB FROM Vista_ICBCaminantes WHERE AÑO = '" + aniodesde + "' AND MES = '" + mesdesde + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    lblRecargas.Text = "Total = " + dr("Caminantes").ToString + " Caminantes y " + dr("ICB").ToString + " ICB."
                Next
                SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_ICBCaminantes WHERE AÑO = '" + aniodesde + "' AND MES = '" + mesdesde + "' ORDER BY Caminante"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceDatos"
                rds.Name = "DataSetDetalleICBCaminantes"
                ReportViewer5.LocalReport.ReportPath = "Gestion\ReporteDetalleICBCaminantes.rdlc"
                ReportViewer5.LocalReport.EnableExternalImages = True
                ReportViewer5.LocalReport.DataSources.Add(rds)
                ReportViewer5.LocalReport.Refresh()
            Else
                lblRecargas.Text = "No hay Datos para el Rango Seleccionado"
                ReportViewer5.Reset()
            End If
        End If
    End Sub

    Protected Sub rbRecargasTodas_CheckedChanged(sender As Object, e As EventArgs) Handles rbRecargasTodas.CheckedChanged
        If rbRecargasTodas.Checked = True Then
            rbRecargasCaminantes.Checked = False
            DropDownListAnioRecargas.Enabled = True
            DropDownListMesRecargas.Enabled = True
            lblRecargas.Text = ""
            ReportViewer5.Reset()
        End If
    End Sub

    Protected Sub rbRecargasCaminantes_CheckedChanged(sender As Object, e As EventArgs) Handles rbRecargasCaminantes.CheckedChanged
        If rbRecargasCaminantes.Checked = True Then
            rbRecargasTodas.Checked = False
            DropDownListAnioRecargas.Enabled = True
            DropDownListMesRecargas.Enabled = True
            lblRecargas.Text = ""
            ReportViewer5.Reset()
        End If
    End Sub

    Protected Sub ImgBBuscarSellout_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarSellout.Click
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesSellout.SelectedValue
        Dim aniodesde As String = DropDownListAnioSellout.SelectedValue
        Dim aniohasta As String = aniodesde
        Dim meshasta As String = ""
        If mesdesde = "12" Then
            meshasta = "01"
            aniohasta = CStr(CInt(aniodesde) + 1)
        Else
            meshasta = CStr(CInt(mesdesde) + 1)
        End If
        Dim fechadesde As String = aniodesde + "-" + mesdesde + "-01"
        Dim fechahasta As String = aniohasta + "-" + meshasta + "-01"
        'Calculamos los totales
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(Monto) AS Total FROM Sellout WHERE Fecha >= '" + fechadesde + "' AND Fecha < '" + fechahasta + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                lblSellout.Text = "Total = $ " + dr("Total").ToString
            Next
            SqlDataSourceDatos.SelectCommand = "SELECT * FROM Sellout WHERE Fecha >= '" + fechadesde + "' AND Fecha < '" + fechahasta + "' ORDER BY Fecha, Hora"
            Dim rds As ReportDataSource = New ReportDataSource
            rds.DataSourceId = "SqlDataSourceDatos"
            rds.Name = "DataSetSellout"
            ReportViewer6.LocalReport.ReportPath = "Gestion\ReportSellout.rdlc"
            ReportViewer6.LocalReport.EnableExternalImages = True
            ReportViewer6.LocalReport.DataSources.Add(rds)
            ReportViewer6.LocalReport.Refresh()
        Else
            lblSellout.Text = "No hay Datos para el Rango Seleccionado"
            ReportViewer6.Reset()
        End If
    End Sub
End Class