Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports ClosedXML.Excel

Public Class Resumen
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarResumenEmpresa()
        End If
    End Sub

    Private Sub ActualizarCtaCteCaminantes()
        'Vamos a analizar 1 a 1 los resultados y guardarlos en la tabla CtaCteCaminante
        'Eliminamos los Caminantes que no están activos actualmente
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM CtaCteCaminantes WHERE idPersonal NOT IN (SELECT idPersonal FROM Personal WHERE idPersonalCategoria = '1' AND Egreso = '')"
        SqlDataSourceSeleccion.Delete()
        Dim Actualizacion As Date = Date.Now
        SqlDataSourceSeleccion.SelectCommand = "SELECT dbo.Personal.idPersonal, dbo.Personal.Apellido + ', ' + dbo.Personal.Nombre AS Caminante, (SELECT COUNT(idPSR) AS Expr1 FROM dbo.PSR WHERE (idCaminante = dbo.Personal.idPersonal) AND (Activo = '1')) AS TotalPSR, " _
                        & "dbo.Vista_SelloutADepositar.ADepositar, CASE WHEN dbo.Vista_SelloutDepositosAConfirmar.Confirmar IS NULL THEN 0 ELSE dbo.Vista_SelloutDepositosAConfirmar.Confirmar END AS AConfirmar, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaTotal Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaTotal END AS DeudaTotal, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaVencida END AS DeudaVencida, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida END AS DeudaNoVencida " _
                        & "FROM dbo.Personal LEFT OUTER JOIN dbo.Vista_SelloutDepositosAConfirmar ON dbo.Vista_SelloutDepositosAConfirmar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN " _
                        & "dbo.Vista_SelloutADepositar ON dbo.Vista_SelloutADepositar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN dbo.Vista_SelloutCaminantesDeudas ON dbo.Vista_SelloutCaminantesDeudas.idCaminante = dbo.Personal.idPersonal WHERE (dbo.Personal.idPersonalCategoria = '1') AND (dbo.Personal.Egreso = '')"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            'Calculamos el total de PSR
            Dim idPersonal As String = dr("idPersonal").ToString
            Dim Caminante As String = dr("Caminante").ToString
            Dim TotalPSR As String = dr("TotalPSR").ToString
            Dim ADepositar As String = dr("ADepositar").ToString
            Dim AConfirmar As String = dr("AConfirmar").ToString
            Dim DeudaTotal As String = dr("DeudaTotal").ToString
            Dim DeudaVencida As String = dr("DeudaVencida").ToString
            Dim DeudaNoVencida As String = dr("DeudaNoVencida").ToString
            'Si ya tenemos datos de personal actualizamos de lo contrario agregamos
            SqlDataSourceSeleccion1.SelectCommand = "SELECT idPersonal FROM CtaCteCaminantes WHERE idPersonal = '" + idPersonal + "'"
            Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv1.Table.Rows.Count > 0 Then
                'Actualizamos
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE CtaCteCaminantes SET Caminante = '" + Caminante + "', TotalPSR = '" + TotalPSR + "', ADepositar = '" + CDbl(ADepositar).ToString + "', AConfirmar = '" + CDbl(AConfirmar).ToString + "', DeudaTotal = '" + CDbl(DeudaTotal).ToString + "', DeudaVencida = '" + CDbl(DeudaVencida).ToString + "', DeudaNoVencida = '" + CDbl(DeudaNoVencida).ToString + "', Actualizacion = '" + Actualizacion + "' WHERE idPersonal = '" + idPersonal + "'"
                SqlDataSourceSeleccion1.Update()
            Else
                'Agregamos
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO CtaCteCaminantes (idPersonal, Caminante, TotalPSR, ADepositar, AConfirmar, DeudaTotal, DeudaVencida, DeudaNoVencida, Actualizacion) VALUES ('" + idPersonal + "', '" + Caminante + "', '" + TotalPSR + "', '" + CDbl(ADepositar).ToString + "', '" + CDbl(AConfirmar).ToString + "', '" + CDbl(DeudaTotal).ToString + "', '" + CDbl(DeudaVencida).ToString + "', '" + CDbl(DeudaNoVencida).ToString + "', '" + Actualizacion + "')"
                SqlDataSourceSeleccion1.Insert()
            End If
        Next
    End Sub
    Private Sub ActualizarResumenEmpresa()
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutResumenEmpresa"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtCtasCtes.Text = dr("CuentaCorriente").ToString
            Next
        End If
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(TotalPSR) AS TotalPSR, SUM(ADepositar) AS ADepositar, SUM(AConfirmar) AS AConfirmar, SUM(DeudaTotal) AS DeudaTotal, SUM(DeudaVencida) AS DeudaVencida, SUM(DeudaNoVencida) AS DeudaNoVencida FROM Vista_SelloutCaminantesResumen2020"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTotalPSR.Text = dr("TotalPSR").ToString
            txtTotalADepositar.Text = dr("ADepositar").ToString
            txtNoDepositado.Text = dr("ADepositar").ToString
            txtTotalDepaConfirmar.Text = dr("Aconfirmar").ToString
            txtTotalDeudaTotal.Text = dr("DeudaTotal").ToString
            txtTotalNoVencido.Text = dr("DeudaTotal").ToString
            txtTotalVencido.Text = dr("DeudaVencida").ToString
            txtTotalAtrasada.Text = Math.Round(CDbl(dr("DeudaVencida").ToString) / CDbl(dr("DeudaTotal").ToString) * 100).ToString
        Next
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Actualizacion FROM CtaCteCaminantes"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtUltimaActualizacion.Text = dr("Actualizacion").ToString
        Next
        SqlDataSourceDatosSelloutCaminantes.SelectCommand = "SELECT * FROM [Vista_SelloutCaminantesResumen2020] WHERE TotalPSR > 0 ORDER BY Caminante"
        GridViewDatosResumen.DataBind()
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosResumen.SelectedValue
        'Buscamos los PSR y actualizamos la grilla
        SqlDataSourceDatosSelloutPSR.SelectCommand = "SELECT * FROM Vista_SelloutPSRResumenNew WHERE idCaminante = '" + hideidPersonal.Value + "' ORDER BY Semaforo, DeudaTotal DESC, DetallePSR"
        GridViewSelloutDepositos.DataBind()
        If GridViewSelloutDepositos.Rows.Count > 0 Then
            PanelGrillaSelloutPSR.Visible = True
        Else
            PanelGrillaSelloutPSR.Visible = False
        End If
    End Sub

    Protected Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        ActualizarCtaCteCaminantes()
        ActualizarResumenEmpresa()
    End Sub

    Protected Sub ExportToExcelUsingClosedXML(sender As Object, e As EventArgs)
        Try
            ' Intentar obtener datos desde la consulta original
            SqlDataSourceSeleccion.SelectCommand = "SELECT Caminante, DetallePSR, Visita, DeudaTotal, DeudaNoVencida, DeudaVencida FROM Vista_SelloutPSRResumenNew ORDER BY Caminante, DetallePSR"
            Dim dv As DataView = Nothing
            Try
                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            Catch
                dv = Nothing
            End Try

            Dim dt As DataTable = Nothing

            If dv Is Nothing OrElse dv.Table Is Nothing Then
                ' Reconstruir la tabla desde la grilla GridViewDatosResumen
                dt = New DataTable()

                If GridViewDatosResumen.HeaderRow IsNot Nothing Then
                    For i As Integer = 0 To GridViewDatosResumen.HeaderRow.Cells.Count - 1
                        Dim rawHeader As String = GridViewDatosResumen.HeaderRow.Cells(i).Text
                        Dim headerText As String = System.Web.HttpUtility.HtmlDecode(rawHeader).Trim()
                        headerText = System.Text.RegularExpressions.Regex.Replace(headerText, "\u00A0", "")

                        Dim colName As String = If(String.IsNullOrWhiteSpace(headerText), "Col" & i.ToString(), headerText)
                        Dim baseName As String = colName
                        Dim suffix As Integer = 1
                        While dt.Columns.Contains(colName)
                            colName = baseName & "_" & suffix.ToString()
                            suffix += 1
                        End While
                        dt.Columns.Add(colName, GetType(String))
                    Next

                    For Each gvr As GridViewRow In GridViewDatosResumen.Rows
                        Dim newRow As DataRow = dt.NewRow()
                        Dim targetCol As Integer = 0
                        For i As Integer = 0 To gvr.Cells.Count - 1
                            Dim cellValue As String = String.Empty
                            If gvr.Cells(i).Controls.Count > 0 Then
                                For Each ctrl As Control In gvr.Cells(i).Controls
                                    If TypeOf ctrl Is System.Web.UI.LiteralControl Then
                                        cellValue &= CType(ctrl, System.Web.UI.LiteralControl).Text
                                    ElseIf TypeOf ctrl Is System.Web.UI.WebControls.Label Then
                                        cellValue &= CType(ctrl, System.Web.UI.WebControls.Label).Text
                                    ElseIf TypeOf ctrl Is System.Web.UI.WebControls.LinkButton Then
                                        cellValue &= CType(ctrl, System.Web.UI.WebControls.LinkButton).Text
                                    Else
                                        cellValue &= ctrl.ToString()
                                    End If
                                Next
                            End If

                            If String.IsNullOrWhiteSpace(cellValue) Then
                                cellValue = System.Web.HttpUtility.HtmlDecode(gvr.Cells(i).Text).Trim()
                            Else
                                cellValue = System.Web.HttpUtility.HtmlDecode(cellValue).Trim()
                            End If

                            If targetCol < dt.Columns.Count Then
                                newRow(targetCol) = cellValue
                            End If
                            targetCol += 1
                        Next
                        dt.Rows.Add(newRow)
                    Next

                Else
                    ' Fallback: usar columnas definidas
                    For Each field As DataControlField In GridViewDatosResumen.Columns
                        Dim headerText As String = System.Web.HttpUtility.HtmlDecode(field.HeaderText).Trim()
                        dt.Columns.Add(If(String.IsNullOrWhiteSpace(headerText), "Col" & dt.Columns.Count.ToString(), headerText), GetType(String))
                    Next

                    For Each gvr As GridViewRow In GridViewDatosResumen.Rows
                        Dim newRow As DataRow = dt.NewRow()
                        For i As Integer = 0 To Math.Min(gvr.Cells.Count, dt.Columns.Count) - 1
                            newRow(i) = System.Web.HttpUtility.HtmlDecode(gvr.Cells(i).Text).Trim()
                        Next
                        dt.Rows.Add(newRow)
                    Next
                End If
            Else
                dt = dv.Table.Copy()
            End If

            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                ' No hay datos para exportar
                Return
            End If

            Using wb As New XLWorkbook()
                Dim ws = wb.Worksheets.Add("Resumen")

                Dim colIndex As Integer = 1
                For Each col As DataColumn In dt.Columns
                    Dim displayName As String = System.Web.HttpUtility.HtmlDecode(col.ColumnName)
                    ws.Cell(1, colIndex).Value = displayName
                    ws.Cell(1, colIndex).Style.Font.Bold = True
                    colIndex += 1
                Next

                Dim rowIndex As Integer = 2
                For Each dr As DataRow In dt.Rows
                    colIndex = 1
                    For Each col As DataColumn In dt.Columns
                        Dim obj = dr(col)
                        If obj Is DBNull.Value OrElse obj Is Nothing Then
                            ws.Cell(rowIndex, colIndex).Value = ""
                        Else
                            Dim s = obj.ToString()
                            Dim dtv As DateTime
                            Dim decv As Decimal
                            If DateTime.TryParse(s, dtv) Then
                                ws.Cell(rowIndex, colIndex).Value = dtv
                                ws.Cell(rowIndex, colIndex).Style.DateFormat.Format = "dd/MM/yyyy"
                            ElseIf Decimal.TryParse(s, decv) Then
                                ws.Cell(rowIndex, colIndex).Value = decv
                            Else
                                ws.Cell(rowIndex, colIndex).Value = s
                            End If
                        End If
                        colIndex += 1
                    Next
                    rowIndex += 1
                Next

                ws.Columns().AdjustToContents()

                Using ms As New MemoryStream()
                    wb.SaveAs(ms)
                    Dim bytes = ms.ToArray()

                    Response.Clear()
                    Response.ClearHeaders()
                    Response.ClearContent()
                    Response.Buffer = True
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    Dim fileName = $"Resumen_{DateTime.Now:yyyyMMdd}.xlsx"
                    Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}")
                    Response.AddHeader("Content-Length", bytes.Length.ToString())

                    Response.BinaryWrite(bytes)
                    Response.Flush()

                    HttpContext.Current.ApplicationInstance.CompleteRequest()
                End Using
            End Using

        Catch ex As Exception
            System.IO.File.AppendAllText("D:\\WEB\\logs\\app_errors.txt", DateTime.Now.ToString() & " - ExportToExcelUsingEPPlus (converted): " & ex.ToString() & Environment.NewLine)
        End Try
    End Sub

End Class