Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WebForms

Public Class ComisionesPSRNew
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Calculamos los años para los cuales hay ingresadas activaciones y los agregamos al dropdownlistanio
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT Year(Fecha) AS Anio FROM SelloutMovimientos WHERE Concepto = '1' ORDER BY Anio DESC"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            DropDownListAnio.Items.Clear()
            For Each dr As DataRow In dv.Table.Rows
                DropDownListAnio.Items.Add(dr("Anio").ToString)
            Next
            'Posicionamos los combos en el año y mes actuales
            DropDownListAnio.SelectedValue = DropDownListAnio.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
        End If
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPSR.Value = GridViewDatosResumen.SelectedValue
        Dim PSR As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT DetallePSR FROM Vista_PSR WHERE idPSR = '" + hideidPSR.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            PSR = "PSR: " + dr("DetallePSR").ToString
        Next
        'Informe
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutPSRCompras WHERE Anio = '" + hideanio.Value + "' AND Mes >= '" + hidedesde.Value + "' AND Mes <= '" + hidehasta.Value + "' AND idPSR = '" + hideidPSR.Value + "' ORDER BY Anio, Mes"
        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion"
        rds.Name = "DataSetSelloutPSRCompras"
        cmdInformeComisiones.Enabled = True
        ReportViewer1.LocalReport.ReportPath = "Sellout\ReportComisiones1PSR.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        'Pasamos al reporte el parámetro del PSR, fecha inicial y final
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPPSR", PSR))
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaInicial", hidedesdeinforme.Value))
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaFinal", hidehastainforme.Value))
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()

        'AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf Me.SubreportProcessingEventHandler
    End Sub

    Private Function GenerarAleatorio() As String
        Dim numero As String = ""
        Dim rdm As New Random()
        Dim allowChrs() As Char = "012345".ToCharArray()
        For i As Integer = 0 To 1
            numero += allowChrs(rdm.Next(0, allowChrs.Length))
        Next
        Return numero
    End Function

    Protected Sub ImgBConsulta_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBConsulta.Click
        labelMessageResultado.Text = ""
        Dim consulta As String = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        'Verificamos las secuencias de las fechas
        Dim desde As String = DropDownListMesDesde.SelectedValue
        Dim anio As String = DropDownListAnio.SelectedValue
        Dim hasta As String = DropDownListMesHasta.SelectedValue
        If CInt(desde) > CInt(hasta) Then
            labelMessageResultado.Text = "Verifique los meses"
            Exit Sub
        End If
        'A continuación hacemos la consulta
        If DropDownListDia.SelectedItem.Text.ToString <> "Todos" Then
            consulta = " AND Visita = '" + DropDownListDia.SelectedItem.Text.ToString + "' "
        End If
        If DropDownListCaminantes.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + DropDownListCaminantes.SelectedValue + "' "
        End If
        SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_SelloutPSRCompras WHERE Anio = '" + anio + "' AND Mes >= '" + desde + "' AND Mes <= '" + hasta + "' " + consulta + " ORDER BY Caminante, CodigoPSR, Anio, Mes"
        GridViewDatosResumen.DataBind()
        If GridViewDatosResumen.Rows.Count > 0 Then
            PanelGrillaResumen.Visible = True
            'Preparamos el reporte
            Dim diasmes As Integer
            Dim desdeinforme As String = "01/" + desde + "/" + anio
            Dim hastainforme As String = ""
            If hasta = "1" Then
                hastainforme = "31/01/" + anio
            End If
            If hasta = "2" Then
                diasmes = DateTime.DaysInMonth(anio, 2)
                If CStr(diasmes).ToString.Length = 1 Then
                    hastainforme = hastainforme + "0" + CStr(diasmes)
                Else
                    hastainforme = hastainforme + CStr(diasmes)
                End If
                hastainforme = hastainforme + "/02/" + anio
            End If
            If hasta = "3" Then
                hastainforme = "31/03/" + anio
            End If
            If hasta = "4" Then
                hastainforme = "30/04/" + anio
            End If
            If hasta = "5" Then
                hastainforme = "31/05/" + anio
            End If
            If hasta = "6" Then
                hastainforme = "30/06/" + anio
            End If
            If hasta = "7" Then
                hastainforme = "31/07/" + anio
            End If
            If hasta = "8" Then
                hastainforme = "31/08/" + anio
            End If
            If hasta = "9" Then
                hastainforme = "30/09/" + anio
            End If
            If hasta = "10" Then
                hastainforme = "31/10/" + anio
            End If
            If hasta = "11" Then
                hastainforme = "30/11/" + anio
            End If
            If hasta = "12" Then
                hastainforme = "31/12/" + anio
            End If
            hideanio.Value = anio
            hidedesde.Value = desde
            hidehasta.Value = hasta
            hidedesdeinforme.Value = desdeinforme
            hidehastainforme.Value = hastainforme
            'hideconsulta.Value = consulta
            ''Informe
            'SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT CodigoPSR, NombrePSR FROM Vista_SelloutPSRCompras WHERE Anio = '" + anio + "' AND Mes >= '" + desde + "' AND Mes <= '" + hasta + "' " + consulta + " GROUP BY CodigoPSR, NombrePSR ORDER BY CodigoPSR"
            'Dim rds As ReportDataSource = New ReportDataSource
            'rds.DataSourceId = "SqlDataSourceSeleccion"
            'rds.Name = "DataSetSelloutPSRCompras"
            ' ''SubInforme
            ''SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutPSRCompras WHERE Anio = '" + anio + "' AND Mes >= '" + desde + "' AND Mes <= '" + hasta + "' " + consulta + " ORDER BY CodigoPSR, Anio, Mes"
            ''Dim rds1 As ReportDataSource = New ReportDataSource
            ''rds1.DataSourceId = "SqlDataSourceSeleccion1"
            ''rds1.Name = "DataSetSelloutPSRCompras"
            'cmdInformeComisiones.Enabled = True
            ''ReportViewer1.LocalReport.ReportPath = "Sellout\ReportComisionesPSR.rdlc"
            'ReportViewer1.LocalReport.ReportPath = "Sellout\ReportComisiones.rdlc"
            'ReportViewer1.LocalReport.EnableExternalImages = True
            ''Pasamos al reporte el parámetro de la fecha inicial y final
            'ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaInicial", desdeinforme))
            'ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaFinal", hastainforme))
            'ReportViewer1.LocalReport.DataSources.Add(rds)

            ''AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SetSubDataSource
            ''AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandler

            'ReportViewer1.LocalReport.Refresh()

            ''AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf Me.SubreportProcessingEventHandler

        Else
            labelMessageResultado.Text = "No hay datos para la selección realizada"
            PanelGrillaResumen.Visible = False
        End If
    End Sub

    Public Sub SetSubDataSource(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutPSRCompras WHERE Anio = '" + hideanio.Value + "' AND Mes >= '" + hidedesde.Value + "' AND Mes <= '" + hidehasta.Value + "' " + hideconsulta.Value + " AND CodigoPSR = '" + (CType(e.Parameters(0), ReportParameterInfo)).Values(0) + "' ORDER BY Anio, Mes"
        Dim rds1 As ReportDataSource = New ReportDataSource
        rds1.DataSourceId = "SqlDataSourceSeleccion1"
        rds1.Name = "DataSetSelloutPSRComprasSubInforme"
        e.DataSources.Add(rds1)
    End Sub

    Public Sub SubreportProcessingEventHandler(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)

        SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM Vista_SelloutPSRCompras WHERE Anio = '" + hideanio.Value + "' AND Mes >= '" + hidedesde.Value + "' AND Mes <= '" + hidehasta.Value + "' " + hideconsulta.Value + " AND CodigoPSR = '" + (CType(e.Parameters(0), ReportParameterInfo)).Values(0) + "' ORDER BY Anio, Mes"
        Dim rds1 As ReportDataSource = New ReportDataSource
        rds1.DataSourceId = "SqlDataSourceSeleccion1"
        rds1.Name = "DataSetSelloutPSRComprasSubInforme"
        e.DataSources.Add(rds1)

    End Sub

    Protected Sub cmdInformeComisiones_Click(sender As Object, e As EventArgs) Handles cmdInformeComisiones.Click
        Dim warnings As Warning() = Nothing
        Dim streamids As String() = Nothing
        Dim mimeType As String = Nothing
        Dim encoding As String = Nothing
        Dim extension As String = Nothing
        Dim bytes As Byte()
        labelMessageResultado.Text = ""
        bytes = ReportViewer1.LocalReport.Render("PDF", _
        Nothing, mimeType, _
        encoding, extension, streamids, warnings)
        Dim rutaOrigen As String = Server.MapPath("/Administracion/comisiones.pdf")
        Try
            Dim fs As New FileStream(rutaOrigen, FileMode.Create)
            fs.Write(bytes, 0, bytes.Length)
            fs.Close()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "/Administracion/comisiones.pdf", "javascript:fnLoadNewWindow();", True)
        Catch ex As Exception
            ReportViewer1.Visible = False
            labelMessageResultado.Text = ex.ToString
            Exit Sub
        End Try
    End Sub
End Class