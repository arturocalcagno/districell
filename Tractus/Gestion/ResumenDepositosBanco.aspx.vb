Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI
Imports OfficeOpenXml
Imports OfficeOpenXml.Style
Imports ClosedXML.Excel

Public Class ResumenDepositosBanco
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            txtFechaDesde.Text = Today.ToShortDateString
            txtFechaHasta.Text = Today.ToShortDateString
            lblResultado.Text = ""
        End If
    End Sub

    Protected Sub GridViewDatosDepositosConfirmados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosConfirmados.SelectedIndexChanged
        lblResultado.Text = ""
        hideidDeposito.Value = GridViewDatosDepositosConfirmados.SelectedValue
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT idHruta FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' GROUP BY idHruta"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidHruta.Value = dr("idHruta").ToString
        Next
        ActualizarGrillaDatosDepositos()
    End Sub

    Private Sub ActualizarGrillaDatosDepositos()
        'SqlDataSourceDatosDepositos.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' ORDER BY Caminante, Fecha, Hora"
        SqlDataSourceDatosDepositos.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientosTickets] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        PanelDatosDeposito.Visible = True
    End Sub

    Protected Sub ImgBBuscarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMovimientos.Click
        'Validamos los datos para realizar la búsqueda
        'Verificamos las secuencias de las fechas
        lblResultado.Text = ""
        PanelDatosDeposito.Visible = False
        If CDate(txtFechaDesde.Text) > CDate(txtFechaHasta.Text) Then
            lblResultado.Text = "Verifique las fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            lblResultado.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        'Conformamos la consulta
        Dim consulta As String = ""
        hideidBanco.Value = DdlBancos.SelectedValue
        If hideidBanco.Value <> "Todos" Then
            consulta = " AND idBanco = '" + hideidBanco.Value + "'"
        End If
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        If hideidCaminante.Value <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + hideidCaminante.Value + "'"
        End If
        SqlDataSourceDatosDepositosConfirmados.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE FechaHojadeRuta >= '" + CDate(txtFechaDesde.Text) + "' AND FechaHojadeRuta <= '" + CDate(txtFechaHasta.Text) + "'" + consulta + " ORDER BY FechaHojadeRuta, Hruta"
        GridViewDatosDepositosConfirmados.DataBind()
        If GridViewDatosDepositosConfirmados.Rows.Count > 0 Then
            PanelGrillaDepositosConfirmados.Visible = True
            'Mostrar suma total
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS Total FROM Vista_DepositosTicketsConfirmacion WHERE FechaHojadeRuta >= '" + CDate(txtFechaDesde.Text) + "' AND FechaHojadeRuta <= '" + CDate(txtFechaHasta.Text) + "'" + consulta + ""
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtTotal.Text = dr("Total").ToString
            Next
        Else
            PanelGrillaDepositosConfirmados.Visible = False
            PanelDatosDeposito.Visible = False
            txtTotal.Text = "0"
        End If
    End Sub

    'Protected Sub ImgBExportExcel_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs)
    '    ' Llamar al método de exportación pasando los parámetros esperados
    '    ExportToExcelUsingClosedXML(sender, EventArgs.Empty)
    'End Sub

    Protected Sub ExportToExcelUsingClosedXML(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        lblResultado.Text = ""
        Dim logFile As String = "D:\WEB\logs\app_errors.txt"
        Try
            ' Validaciones de fecha
            If CDate(txtFechaDesde.Text) > CDate(txtFechaHasta.Text) Then
                lblResultado.Text = "Verifique las fechas"
                Exit Sub
            End If
            If CDate(txtFechaDesde.Text).Year <> CDate(txtFechaHasta.Text).Year Then
                lblResultado.Text = "Las Fechas deben ser del mismo año"
                Exit Sub
            End If

            ' Construcción de la consulta
            Dim consulta As String = ""
            hideidBanco.Value = DdlBancos.SelectedValue
            If hideidBanco.Value <> "Todos" Then
                consulta &= " AND idBanco = '" & hideidBanco.Value & "'"
            End If
            hideidCaminante.Value = DropDownListCaminantes.SelectedValue
            If hideidCaminante.Value <> "Todos" Then
                consulta &= " AND idPersonal = '" & hideidCaminante.Value & "'"
            End If

            ' Obtener datos
            SqlDataSourceSeleccion.SelectCommand = "SELECT FechaHruta, Hruta, Caminante, FechaDeposito, Banco, Transaccion, MontoDeposito, ObsTicketsConfirmacion, FechaConfirmacion, UsuarioConfirmacion, Fecha AS Modif, Usuario FROM Vista_DepositosTicketsConfirmacion WHERE FechaHojadeRuta >= '" & CDate(txtFechaDesde.Text) & "' AND FechaHojadeRuta <= '" & CDate(txtFechaHasta.Text) & "'" & consulta & " ORDER BY FechaHruta, Hruta"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)

            If dv Is Nothing OrElse dv.Table.Rows.Count = 0 Then
                lblResultado.Text = "No hay datos"
                Exit Sub
            End If

            ' Intentar exportar con ClosedXML
            Using workbook As New ClosedXML.Excel.XLWorkbook()
                Dim worksheet = workbook.Worksheets.Add("Datos")

                Dim headers As String() = {"FechaHruta", "Hruta", "Caminante", "FechaDeposito", "Banco", "Transaccion", "MontoDeposito",
                                    "ObsTicketsConfirmacion", "FechaConfirmacion", "UsuarioConfirmacion", "Modif", "Usuario"}

                ' Encabezados
                For i As Integer = 0 To headers.Length - 1
                    worksheet.Cell(1, i + 1).Value = headers(i)
                Next

                ' Formato encabezado
                Dim headerRange = worksheet.Range(1, 1, 1, headers.Length)
                headerRange.Style.Font.Bold = True
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center

                ' Filas de datos
                Dim rowIndex As Integer = 2
                For Each rowView As DataRowView In dv
                    For colIndex As Integer = 0 To headers.Length - 1
                        Dim obj = rowView(headers(colIndex))
                        If obj Is Nothing OrElse obj Is DBNull.Value Then
                            worksheet.Cell(rowIndex, colIndex + 1).Value = ""
                        Else
                            If TypeOf obj Is DateTime Then
                                worksheet.Cell(rowIndex, colIndex + 1).Value = CType(obj, DateTime)
                                worksheet.Cell(rowIndex, colIndex + 1).Style.DateFormat.Format = "dd/MM/yyyy"
                            Else
                                Dim s = obj.ToString()
                                Dim dec As Decimal
                                Dim dt As DateTime
                                If Decimal.TryParse(s, dec) Then
                                    worksheet.Cell(rowIndex, colIndex + 1).Value = dec
                                ElseIf DateTime.TryParse(s, dt) Then
                                    worksheet.Cell(rowIndex, colIndex + 1).Value = dt
                                    worksheet.Cell(rowIndex, colIndex + 1).Style.DateFormat.Format = "dd/MM/yyyy"
                                Else
                                    worksheet.Cell(rowIndex, colIndex + 1).Value = s
                                End If
                            End If
                        End If
                    Next
                    rowIndex += 1
                Next

                worksheet.Columns().AdjustToContents()

                ' Guardar a memoria y enviar como attachment
                Using ms As New MemoryStream()
                    Try
                        workbook.SaveAs(ms)
                    Catch exSave As Exception
                        ' Loguear error específico de ClosedXML/SaveAs y mostrar mensaje claro
                        If Not Directory.Exists(Path.GetDirectoryName(logFile)) Then Directory.CreateDirectory(Path.GetDirectoryName(logFile))
                        File.AppendAllText(logFile, DateTime.Now.ToString("s") & " - Error SaveAs: " & exSave.ToString() & Environment.NewLine)
                        lblResultado.Text = "Error al generar el archivo Excel. Revise los logs en el servidor."
                        Return
                    End Try

                    Dim bytes = ms.ToArray()
                    Response.Clear()
                    Response.ClearHeaders()
                    Response.ClearContent()
                    Response.Buffer = True
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    Dim fileName = $"Depositos_{DateTime.Now:yyyyMMdd}.xlsx"
                    Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}")
                    Response.AddHeader("Content-Length", bytes.Length.ToString())

                    Response.BinaryWrite(bytes)
                    Response.Flush()
                    HttpContext.Current.ApplicationInstance.CompleteRequest()
                End Using
            End Using

        Catch ex As Exception
            ' Asegurarse de que la carpeta de logs existe y escribir la excepción completa
            Try
                If Not Directory.Exists(Path.GetDirectoryName(logFile)) Then Directory.CreateDirectory(Path.GetDirectoryName(logFile))
                File.AppendAllText(logFile, DateTime.Now.ToString("s") & " - ExportToExcel ERROR: " & ex.ToString() & Environment.NewLine)
            Catch
                ' si falló el log, intentar escribir en lblResultado (mínimo)
                lblResultado.Text = "Error al escribir el log: " & ex.Message
                Return
            End Try

            ' Mensaje genérico en UI (no exponer stack en producción)
            lblResultado.Text = "Ocurrió un error al exportar los datos. Consulte los logs para más detalles."
        End Try
    End Sub

    Protected Sub ImgBTodosAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosAcreditacion.Click
        lblResultado.Text = ""
        DdlBancos.SelectedIndex = -1
        DropDownListCaminantes.SelectedIndex = -1
        txtTotal.Text = "0"
        PanelGrillaDepositosConfirmados.Visible = False
        PanelDatosDeposito.Visible = False
    End Sub

    Protected Function GetButtonAttributes(fotoValue As String) As String
        If fotoValue.Equals("SI") Then
            Return "enabled"
        Else
            Return "disabled"
        End If
    End Function

End Class