Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WebForms

Public Class ReportesVentas
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Calculamos los años para los cuales hay ingresadas activaciones y los agregamos al dropdownlistanio
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT AÑO FROM SelloutVentasPSR ORDER BY AÑO DESC"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            DropDownListAnio.Items.Clear()
            For Each dr As DataRow In dv.Table.Rows
                DropDownListAnio.Items.Add(dr("AÑO").ToString)
            Next
            'Posicionamos los combos en el año y mes actuales
            DropDownListAnio.SelectedValue = DropDownListAnio.Items.IndexOf(DropDownListAnio.Items.FindByValue(Today.Year.ToString))
        End If
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosResumen.SelectedValue
        Dim anio As String = GridViewDatosResumen.SelectedRow.Cells(3).Text
        Dim mes As String = GridViewDatosResumen.SelectedRow.Cells(4).Text
        Dim desde As String = ""
        Dim hasta As String = ""
        Dim desdeinforme As String = ""
        Dim hastainforme As String = ""
        Dim diasmes As Integer
        'Buscamos el total
        Dim total As String = ""
        If CInt(anio) < 2020 Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT Valor FROM Vista_SelloutMovimientosAnioMesOld WHERE idPersonal = '" + hideidPersonal.Value + "' AND Anio = '" + anio + "' AND MesNombre = '" + mes + "'"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT Valor FROM Vista_SelloutMovimientosAnioMes WHERE idPersonal = '" + hideidPersonal.Value + "' AND Anio = '" + anio + "' AND MesNombre = '" + mes + "'"
        End If
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            total = dr("Valor").ToString
        Next
        If mes = "Enero" Then
            desde = anio + "-01-01"
            hasta = anio + "-01-31"
        End If
        If mes = "Febrero" Then
            desde = anio + "-02-01"
            hasta = anio + "-02-"
            diasmes = DateTime.DaysInMonth(anio, 2)
            If CStr(diasmes).ToString.Length = 1 Then
                hasta = hasta + "0" + CStr(diasmes)
            Else
                hasta = hasta + CStr(diasmes)
            End If
        End If
        If mes = "Marzo" Then
            desde = anio + "-03-01"
            hasta = anio + "-03-31"
        End If
        If mes = "Abril" Then
            desde = anio + "-04-01"
            hasta = anio + "-04-30"
        End If
        If mes = "Mayo" Then
            desde = anio + "-05-01"
            hasta = anio + "-05-31"
        End If
        If mes = "Junio" Then
            desde = anio + "-06-01"
            hasta = anio + "-06-30"
        End If
        If mes = "Julio" Then
            desde = anio + "-07-01"
            hasta = anio + "-07-31"
        End If
        If mes = "Agosto" Then
            desde = anio + "-08-01"
            hasta = anio + "-08-31"
        End If
        If mes = "Setiembre" Then
            desde = anio + "-09-01"
            hasta = anio + "-09-30"
        End If
        If mes = "Octubre" Then
            desde = anio + "-10-01"
            hasta = anio + "-10-31"
        End If
        If mes = "Noviembre" Then
            desde = anio + "-11-01"
            hasta = anio + "-11-30"
        End If
        If mes = "Diciembre" Then
            desde = anio + "-12-01"
            hasta = anio + "-12-31"
            'hasta = CStr(CInt(anio) + 1) + "-01-01"
        End If
        desdeinforme = Right(desde, 2).ToString + "/" + Mid(desde, 6, 2) + "/" + Left(desde, 4).ToString()
        hastainforme = Right(hasta, 2).ToString + "/" + Mid(hasta, 6, 2) + "/" + Left(hasta, 4).ToString()
        If CInt(anio) < 2020 Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosOld WHERE idPersonal = '" + hideidPersonal.Value + "' AND Fecha >= '" + desde + "' AND Fecha <= '" + hasta + "' AND Concepto = '1' AND (Usuario = 'ORGA' OR Usuario = 'pretups') ORDER BY Fecha, Hora"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE idPersonal = '" + hideidPersonal.Value + "' AND Fecha >= '" + desde + "' AND Fecha <= '" + hasta + "' AND Concepto = '1' AND (Usuario = 'ORGA' OR Usuario = 'pretups') ORDER BY Fecha, Hora"
        End If
        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion"
        rds.Name = "DataSetSelloutMovimientos"
        cmdInformeRecargaVirtual.Enabled = True
        ReportViewer1.LocalReport.ReportPath = "Sellout\ReportVentas.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        'Pasamos al reporte el parámetro de la fecha inicial y final
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaInicial", desdeinforme))
        'Pasamos al reporte los parámetros del usuario que entrega
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaFinal", hastainforme))
        'Pasamos al reporte los parámetros del total
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPTotal", total))
        'Tenemos que pasar la fecha del Informe, para lo cual vamos a considerar el primer lunes hábil del mes, hora 9 y minutos aleatorios
        Dim dia As String = ""
        Dim diasemana As Integer = Weekday(CDate(desde))
        If diasemana = 2 Then
            dia = "01"
        Else
            If diasemana = 1 Then
                'significa que cae en domingo entonces el lunes va a ser 2
                dia = "02"
            Else
                dia = "0" + CStr(10 - diasemana)
            End If
        End If
        Dim minutos As String = GenerarAleatorio()
        Dim segundos As String = GenerarAleatorio()
        dia = dia + "/" + Mid(desde, 6, 2) + "/" + Left(desde, 4).ToString() + " 9:" + minutos + ":" + segundos
        ReportViewer1.LocalReport.SetParameters(New ReportParameter("RPFechaInforme", dia))
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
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
        Dim mesdesde As String = DropDownListMesDesde.SelectedValue
        Dim anio As String = DropDownListAnio.SelectedValue
        Dim meshasta As String = DropDownListMesHasta.SelectedValue
        If CInt(mesdesde) > CInt(meshasta) Then
            labelMessageResultado.Text = "Verifique los meses"
            Exit Sub
        End If
        Dim fechadesde As String = anio + "-" + mesdesde + "-01"
        Dim fechahasta As String = anio + "-" + meshasta + "-01"
        'A continuación hacemos la consulta
        If CInt(anio) < 2020 Then
            If DropDownListCaminantes.SelectedItem.Text.ToString <> "Todos" Then
                SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosAnioMesOld WHERE Anio = '" + anio + "' AND Mes >= '" + mesdesde + "' AND Mes <= '" + meshasta + "' AND idPersonal = '" + hideidCaminante.Value + "' ORDER BY Anio, Mes"
            Else
                SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosAnioMesOld WHERE Anio = '" + anio + "' AND Mes >= '" + mesdesde + "' AND Mes <= '" + meshasta + "' ORDER BY Caminante, Anio, Mes"
            End If
        Else
            If DropDownListCaminantes.SelectedItem.Text.ToString <> "Todos" Then
                SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosAnioMes WHERE Anio = '" + anio + "' AND Mes >= '" + mesdesde + "' AND Mes <= '" + meshasta + "' AND idPersonal = '" + hideidCaminante.Value + "' ORDER BY Anio, Mes"
            Else
                SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_SelloutMovimientosAnioMes WHERE Anio = '" + anio + "' AND Mes >= '" + mesdesde + "' AND Mes <= '" + meshasta + "' ORDER BY Caminante, Anio, Mes"
            End If
        End If
        GridViewDatosResumen.DataBind()
        If GridViewDatosResumen.Rows.Count > 0 Then
            PanelGrillaResumen.Visible = True
        Else
            labelMessageResultado.Text = "No hay datos para la selección realizada"
            PanelGrillaResumen.Visible = False
        End If
    End Sub

    Protected Sub cmdInformeRecargaVirtual_Click(sender As Object, e As EventArgs) Handles cmdInformeRecargaVirtual.Click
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
        Dim rutaOrigen As String = Server.MapPath("/ventas.pdf")
        Try
            Dim fs As New FileStream(rutaOrigen, FileMode.Create)
            fs.Write(bytes, 0, bytes.Length)
            fs.Close()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "/ventas.pdf", "javascript:fnLoadNewWindow();", True)
        Catch ex As Exception
            ReportViewer1.Visible = False
            labelMessageResultado.Text = ex.ToString
            Exit Sub
        End Try
    End Sub
End Class