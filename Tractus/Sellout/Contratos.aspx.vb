Imports System.Diagnostics.Eventing
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports Spire.Doc

Public Class Contratos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then

        End If
    End Sub

    Protected Sub btnBuscarContrato_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscarContrato.Click
        Dim valorIngresado As String = txtContrato.Text.Trim() ' Usa Trim() para evitar espacios en blanco.

        ' 1. Validar que el valor ingresado es un número.
        If Not IsNumeric(valorIngresado) Then
            labelMessageContratos.Text = "Por favor, ingrese un número de contrato válido."
            txtContrato.Text = ""
            txtContrato.Focus()
            Return
        End If

        ' 2. Uso de parámetros para evitar inyección SQL (MUY IMPORTANTE).
        SqlDataSourceDatosContratos.SelectCommand = "SELECT * FROM Vista_Contratos WHERE Contrato = @ContratoParametro"
        SqlDataSourceDatosContratos.SelectParameters.Clear()
        SqlDataSourceDatosContratos.SelectParameters.Add("ContratoParametro", valorIngresado)

        GridViewDatosContratos.DataBind()

        Dim estado As String = ""

        If GridViewDatosContratos.Rows.Count = 0 Then
            ' Caso 1: No se encontraron resultados.
            labelMessageContratos.Text = "Sin resultados para " + valorIngresado
            btnRegistrarContrato.Enabled = False
            txtContrato.Text = ""
            txtContrato.Focus()
        Else
            ' Caso 2: Se encontró un resultado.
            estado = HttpUtility.HtmlDecode(GridViewDatosContratos.Rows(0).Cells(2).Text)

            If estado.Trim().ToLower() = "registrado" Then
                ' Caso 2a: El contrato ya está registrado.
                labelMessageContratos.Text = "Contrato ya registrado."
                btnRegistrarContrato.Enabled = False
                txtContrato.Text = ""
                txtContrato.Focus()
            Else
                ' Caso 2b: El contrato se encontró y no está registrado.
                labelMessageContratos.Text = "Contrato creado."
                btnRegistrarContrato.Enabled = True
                btnRegistrarContrato.Focus()
            End If
        End If
    End Sub

    Protected Sub btnRegistrarContrato_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRegistrarContrato.Click
        Dim valorIngresado As String = txtContrato.Text
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Contratos SET Estado='Registrado' WHERE Contrato=" + valorIngresado + " AND Estado='Creado'"
        SqlDataSourceSeleccion.Update()
        SqlDataSourceDatosContratos.SelectCommand = "SELECT * FROM Vista_Contratos WHERE Contrato = " + valorIngresado + ""
        GridViewDatosContratos.DataBind()
        btnRegistrarContrato.Enabled = False
        labelMessageContratos.Text = "Contrato registrado."
        txtContrato.Text = ""
        txtContrato.Focus()
    End Sub

    Protected Sub ImgBBuscarContratos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarContratos.Click
        Dim consulta As String = ""
        labelMessageContratos.Text = ""
        txtPendientes.Text = ""
        txtCreados.Text = ""
        txtRegistrados.Text = ""
        PanelNuevosContratos.Enabled = False
        If chkPendiente.Checked = False And chkCreado.Checked = False And chkRegistrado.Checked = False Then
            labelMessageContratos.Text = "Seleccione estado/s para la búsqueda."
            Exit Sub
        End If
        'Validamos los datos para hacer la búsqueda
        If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = " Caminante = '" + hideCaminante.Value + "' "
        End If
        If txtPSR.Text <> "" And txtPSR.Text <> " " Then
            If consulta = "" Then
                consulta = " UPPER(DetallePSR) like UPPER('%" + txtPSR.Text.ToString + "%') "
            Else
                consulta = consulta + " AND UPPER(DetallePSR) like UPPER('%" + txtPSR.Text.ToString + "%') "
            End If
            DropDownListPSRFiltro.SelectedIndex = -1
            hidePSR.Value = ""
        Else
            If DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                If consulta = "" Then
                    consulta = " UPPER(NombrePSR) = UPPER('" + hidePSR.Value + "') "
                Else
                    consulta = consulta + " AND UPPER(NombrePSR) = UPPER('" + hidePSR.Value + "') "
                End If
            End If
        End If
        If chkPendiente.Checked = True Then
            If consulta = "" Then
                consulta = " (Estado = 'Pendiente' "
            Else
                consulta = consulta + " AND (Estado = 'Pendiente' "
            End If
        End If
        If chkCreado.Checked = True Then
            If chkPendiente.Checked = True Then
                consulta = consulta + " OR Estado = 'Creado' "
            Else
                If consulta = "" Then
                    consulta = " (Estado = 'Creado' "
                Else
                    consulta = consulta + " AND (Estado = 'Creado' "
                End If
            End If
        End If
        If chkRegistrado.Checked = True Then
            If (chkPendiente.Checked = True Or chkCreado.Checked = True) Then
                consulta = consulta + " OR Estado = 'Registrado' "
            Else
                If consulta = "" Then
                    consulta = " (Estado = 'Registrado' "
                Else
                    consulta = consulta + " AND (Estado = 'Registrado' "
                End If
            End If
        End If
        If chkPendiente.Checked = True Or chkCreado.Checked = True Or chkRegistrado.Checked = True Then
            consulta = consulta + ")"
        End If
        'hideConsulta.Value = consulta
        RefrescarConsulta(consulta)
    End Sub

    Private Sub RefrescarConsulta(ByVal consulta As String)
        If consulta <> "" Then
            SqlDataSourceDatosContratos.SelectCommand = "SELECT * FROM Vista_Contratos WHERE " + consulta + " ORDER BY Contrato, Caminante, CodigoPSR"
            SqlDataSourceSeleccion1.SelectCommand = "SELECT SUM(CASE WHEN Estado = 'Pendiente' THEN 1 ELSE 0 END) AS CantPendiente, 
                SUM(CASE WHEN Estado = 'Creado' THEN 1 ELSE 0 END) AS CantCreado,
                SUM(CASE WHEN Estado = 'Registrado' THEN 1 ELSE 0 END) AS CantRegistrado
                FROM Vista_Contratos WHERE " + consulta + ""
        Else
            SqlDataSourceDatosContratos.SelectCommand = "SELECT * FROM Vista_Contratos  ORDER BY Contrato, Caminante, CodigoPSR"
            SqlDataSourceSeleccion1.SelectCommand = "SELECT SUM(CASE WHEN Estado = 'Pendiente' THEN 1 ELSE 0 END) AS CantPendiente, 
                SUM(CASE WHEN Estado = 'Creado' THEN 1 ELSE 0 END) AS CantCreado,
                SUM(CASE WHEN Estado = 'Registrado' THEN 1 ELSE 0 END) AS CantRegistrado
                FROM Vista_Contratos"
        End If
        GridViewDatosContratos.DataBind()
        If GridViewDatosContratos.Rows.Count > 0 Then
            'PanelGrillaContratos.Visible = True
            'Contamos los contratos pendientes, creados y registrados
            Dim dv As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtPendientes.Text = dr("CantPendiente").ToString
                txtCreados.Text = dr("CantCreado").ToString
                txtRegistrados.Text = dr("CantRegistrado").ToString
            Next
        Else
            labelMessageContratos.Text = "No se encontraron resultados."
            txtPendientes.Text = "0"
            txtCreados.Text = "0"
            txtRegistrados.Text = "0"
        End If
        If txtPendientes.Text <> "0" Then
            PanelNuevosContratos.Enabled = True
        End If
    End Sub

    Protected Sub DropDownListCaminantesFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesFiltro.SelectedIndexChanged
        hideCaminante.Value = DropDownListCaminantesFiltro.SelectedValue
        If hideCaminante.Value = "Todos" Then
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT NombrePSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT NombrePSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' AND Caminante = '" + hideCaminante.Value + "' ORDER BY DetallePSR"
        End If
        DropDownListPSRFiltro.Items.Clear()
        DropDownListPSRFiltro.Items.Add("Todos")
        DropDownListPSRFiltro.DataBind()
        DropDownListPSRFiltro.SelectedIndex = -1
        hidePSR.Value = ""
        txtPSR.Text = ""
    End Sub

    Protected Sub DropDownListPSRFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPSRFiltro.SelectedIndexChanged
        hidePSR.Value = DropDownListPSRFiltro.SelectedValue
        If hidePSR.Value <> "Todos" Then
            txtPSR.Text = ""
        End If
    End Sub

    Protected Function GetButtonAttributes(fotoValue As String) As String
        If fotoValue.Equals("NO") Then
            Return "disabled"
        Else
            Return "enabled"
        End If
    End Function

    Protected Sub chkTodosNinguno_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosNinguno.CheckedChanged
        If chkTodosNinguno.Checked = True Then
            ToggleCheckState(True, GridViewDatosContratos)
        Else
            ToggleCheckState(False, GridViewDatosContratos)
        End If
    End Sub

    Protected Sub ToggleCheckState(ByVal checkState As Boolean, Grid As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In Grid.Rows
            cb = CType(row.FindControl("chk"), CheckBox)
            If cb IsNot Nothing AndAlso cb.Enabled Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub GridViewDatosContratos_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewDatosContratos.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            ' Obtenemos el valor de la columna Estado
            Dim estado As String = DataBinder.Eval(e.Row.DataItem, "Estado").ToString()

            ' Obtenemos la referencia al CheckBox
            Dim chk As CheckBox = CType(e.Row.FindControl("chk"), CheckBox)

            'Idem al contrato
            Dim btn As ImageButton = CType(e.Row.FindControl("btnGenerarContrato"), ImageButton)

            ' Habilitamos solo si Estado = "Pendiente"
            If chk IsNot Nothing Then
                chk.Enabled = (estado = "Pendiente")
            End If

            ' Solo habilitado si NO es "Pendiente"
            If btn IsNot Nothing Then
                btn.Enabled = (estado <> "Pendiente")
                If Not btn.Enabled Then
                    btn.ImageUrl = "~/Images/Icons/pdf_disabled.png" ' opcional, un ícono apagado
                End If
            End If
        End If
    End Sub

    Protected Sub cmdAgregarContratos_Click(sender As Object, e As EventArgs) Handles cmdAgregarContratos.Click
        Dim plantilla As String = Server.MapPath("~/Plantillas/CONTRATO_PSR.docx")
        Dim tempFolder As String = Server.MapPath("~/Temp/")

        ' Asegurarse de que la carpeta Temp existe
        If Not Directory.Exists(tempFolder) Then
            Directory.CreateDirectory(tempFolder)
        Else
            Try
                ' Obtener todos los archivos en el directorio
                Dim archivos() As String = System.IO.Directory.GetFiles(tempFolder)

                ' Iterar sobre cada archivo y eliminarlo
                For Each archivo As String In archivos
                    System.IO.File.Delete(archivo)
                Next

                ' Opcional: Para una depuración, puedes agregar un mensaje
                ' Dim conteo As Integer = archivos.Length
                ' labelMessage.Text = "Se eliminaron " & conteo.ToString() & " archivos temporales."

            Catch ex As Exception
                ' Manejar cualquier error que pueda ocurrir durante la eliminación
                ' Por ejemplo, si el archivo está en uso
                ' labelMessage.Text = "Error al intentar eliminar archivos temporales: " & ex.Message
            End Try
        End If

        ' 1. Obtener último número de contrato
        Dim ultimoContrato As Long = ObtenerUltimoContrato()
        Dim seleccionados As Integer = 0

        ' 2. Recorrer la grilla y generar cada PDF individualmente en la carpeta Temp
        For Each row As GridViewRow In GridViewDatosContratos.Rows
            Dim chk As CheckBox = CType(row.FindControl("chk"), CheckBox)
            If chk IsNot Nothing AndAlso chk.Checked AndAlso chk.Enabled Then
                seleccionados += 1
                ultimoContrato += 1
                Dim idContrato As Integer = CInt(GridViewDatosContratos.DataKeys(row.RowIndex).Value)
                Dim psrCompleto As String = HttpUtility.HtmlDecode(row.Cells(3).Text)
                Dim partes() As String = psrCompleto.Split("-"c)
                Dim psr As String = If(partes.Length > 1, partes(1).Trim(), psrCompleto.Trim())
                Dim domicilio As String = HttpUtility.HtmlDecode(row.Cells(8).Text)
                Dim localidad As String = HttpUtility.HtmlDecode(row.Cells(9).Text)
                Dim provincia As String = HttpUtility.HtmlDecode(row.Cells(10).Text)
                Dim fechaTexto As String = "Mendoza, " & DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy")

                ' 3. Crear documento Word desde la plantilla en memoria
                Dim doc As New Spire.Doc.Document()
                doc.LoadFromFile(plantilla)
                doc.Replace("{{PSR}}", psr, False, True)
                doc.Replace("{{FECHA}}", fechaTexto, False, True)
                doc.Replace("{{DOMICILIO}}", domicilio, False, True)
                doc.Replace("{{LOCALIDAD}}", localidad, False, True)
                doc.Replace("{{PROVINCIA}}", provincia, False, True)

                Dim msTemp As New MemoryStream()
                doc.SaveToStream(msTemp, FileFormat.PDF)

                ' 4. Estampar el código de barras en el documento PDF en memoria
                Dim reader As New PdfReader(msTemp.ToArray())
                Dim msStamped As New MemoryStream()
                Dim stamper As New PdfStamper(reader, msStamped)
                Dim cb As PdfContentByte = stamper.GetOverContent(1)

                ' Configuración del código de barras
                ' Configuración del código de barras
                Dim barcode As New Barcode128()
                barcode.Code = ultimoContrato.ToString()
                barcode.BarHeight = 30
                barcode.X = 1.0F

                Dim imgBar As iTextSharp.text.Image = barcode.CreateImageWithBarcode(cb, Nothing, Nothing)

                ' Medidas de la página
                Dim pageSize As Rectangle = reader.GetPageSize(1)

                ' Márgenes en puntos
                Dim margenSuperior As Single = 14.17F  ' 0,5 cm
                Dim margenDerecho As Single = 70.88F   ' 2,5 cm

                ' Posición: esquina superior derecha con márgenes
                Dim posX As Single = pageSize.Width - imgBar.ScaledWidth - margenDerecho
                Dim posY As Single = pageSize.Height - margenSuperior - imgBar.ScaledHeight

                imgBar.SetAbsolutePosition(posX, posY)
                cb.AddImage(imgBar)

                ' Cerrar el stamper para que escriba al MemoryStream
                stamper.Close()
                reader.Close()

                ' 5. Guardar el PDF estampado en la carpeta Temp
                Dim tempPdfPath As String = Path.Combine(tempFolder, "Contrato_" & ultimoContrato & ".pdf")
                File.WriteAllBytes(tempPdfPath, msStamped.ToArray())

                msStamped.Close() ' Limpiar el MemoryStream

                ' 6. Actualizar registro en la BD (línea comentada)
                ActualizarContrato(idContrato, ultimoContrato)
            End If
        Next

        If seleccionados > 0 Then
            ' 7. Unir todos los PDFs generados en la carpeta Temp en un solo archivo final
            Dim finalPdfPath As String = Path.Combine(tempFolder, "Contratos_Final.pdf")
            Using msFinal As New MemoryStream()
                Using docFinal As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 50, 50, 50, 50)
                    Using writerFinal As New PdfCopy(docFinal, msFinal)
                        docFinal.Open()

                        ' Buscar todos los archivos de contrato generados en la carpeta Temp
                        Dim files() As String = Directory.GetFiles(tempFolder, "Contrato_*.pdf")

                        For Each filePath As String In files
                            Using reader As New PdfReader(filePath)
                                For i As Integer = 1 To reader.NumberOfPages
                                    writerFinal.AddPage(writerFinal.GetImportedPage(reader, i))
                                Next
                            End Using
                            ' Opcional: eliminar el archivo individual después de unirlo
                            File.Delete(filePath)
                        Next
                    End Using
                End Using

                ' Guardar el archivo combinado en la carpeta Temp
                File.WriteAllBytes(finalPdfPath, msFinal.ToArray())
            End Using

            RefrescarConsulta("")

            ' 8. Abrir el PDF final en una nueva pestaña del navegador
            If File.Exists(finalPdfPath) Then
                Dim pdfUrl As String = ResolveUrl("~/Temp/" & Path.GetFileName(finalPdfPath))

                ' Usar ScriptManager para registrar un script de cliente que se ejecutará al final del postback
                Dim script As String = "window.open('" & pdfUrl & "', '_blank');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenPDFScript", script, True)
            Else
                ' Manejo de error si el archivo final no se generó
                ' Puedes mostrar un mensaje de error al usuario
            End If
        End If

    End Sub

    Private Function ObtenerUltimoContrato() As Long
        Dim result As Long = 0

        ' Consulta para obtener el último número de contrato
        SqlDataSourceSeleccion.SelectCommand = "SELECT ISNULL(MAX(Contrato),0) FROM Contratos"

        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)

        If dv IsNot Nothing AndAlso dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                ' Como la consulta devuelve una sola columna, accedemos con índice 0
                If Not IsDBNull(dr(0)) Then
                    result = CLng(dr(0))
                End If
            Next
        End If

        Return result
    End Function

    Private Sub ActualizarContrato(idContrato As Integer, numeroContrato As Long)
        ' 1. Establecer el comando UPDATE con parámetros.
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Contratos SET Contrato=@numeroContrato, FechaContrato=@fechaActual, Estado='Creado' WHERE idContrato=@idContrato"

        ' 2. Limpiar los parámetros existentes.
        SqlDataSourceSeleccion.UpdateParameters.Clear()

        ' 3. Añadir el parámetro @numeroContrato.
        ' En SQL Server, bigint corresponde a TypeCode.Int64.
        SqlDataSourceSeleccion.UpdateParameters.Add("numeroContrato", TypeCode.Int64, numeroContrato.ToString())

        ' 4. Añadir el parámetro @fechaActual con la fecha actual.
        ' La fecha actual se obtiene con DateTime.Now.Date y se pasa como una cadena.
        SqlDataSourceSeleccion.UpdateParameters.Add("fechaActual", TypeCode.DateTime, DateTime.Now.Date.ToString("yyyy-MM-dd"))

        ' 5. Añadir el parámetro @idContrato.
        ' El tipo de dato para el ID es Integer, que corresponde a TypeCode.Int32.
        SqlDataSourceSeleccion.UpdateParameters.Add("idContrato", TypeCode.Int32, idContrato.ToString())

        ' 6. Ejecutar la operación de actualización.
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub GridViewDatosContratos_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GridViewDatosContratos.RowCommand
        If e.CommandName = "GenerarContrato" Then
            Dim idContrato As Integer = Convert.ToInt32(e.CommandArgument)

            ' Buscar los datos de esa fila desde el GridView
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim contrato As String = HttpUtility.HtmlDecode(row.Cells(4).Text)
            Dim psrCompleto As String = HttpUtility.HtmlDecode(row.Cells(3).Text)
            Dim partes() As String = psrCompleto.Split("-"c)
            Dim psr As String = If(partes.Length > 1, partes(1).Trim(), psrCompleto.Trim())
            Dim domicilio As String = HttpUtility.HtmlDecode(row.Cells(8).Text)
            Dim localidad As String = HttpUtility.HtmlDecode(row.Cells(9).Text)
            Dim provincia As String = HttpUtility.HtmlDecode(row.Cells(10).Text)

            ' Manejo de la fecha
            Dim fechaContratoStr As String = HttpUtility.HtmlDecode(row.Cells(5).Text)
            Dim fechaTexto As String = ""
            Dim fechaContrato As DateTime
            If DateTime.TryParseExact(fechaContratoStr, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fechaContrato) Then
                fechaTexto = "Mendoza, " & fechaContrato.ToString("dd 'de' MMMM 'de' yyyy", New Globalization.CultureInfo("es-ES"))
            Else
                ' Si no se puede convertir, usar fecha actual como fallback
                fechaTexto = "Mendoza, " & DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy", New Globalization.CultureInfo("es-ES"))
            End If

            ' Cargar plantilla Word y reemplazar campos
            Dim plantilla As String = Server.MapPath("~/Plantillas/CONTRATO_PSR.docx")
            Dim tempFolder As String = Server.MapPath("~/Temp/")
            If Not Directory.Exists(tempFolder) Then Directory.CreateDirectory(tempFolder)

            Dim doc As New Spire.Doc.Document()
            doc.LoadFromFile(plantilla)
            doc.Replace("{{PSR}}", psr, False, True)
            doc.Replace("{{FECHA}}", fechaTexto, False, True)
            doc.Replace("{{DOMICILIO}}", domicilio, False, True)
            doc.Replace("{{LOCALIDAD}}", localidad, False, True)
            doc.Replace("{{PROVINCIA}}", provincia, False, True)

            ' 1. Guardar el documento de Word modificado en un MemoryStream como PDF
            Dim msPdfBase As New MemoryStream()
            doc.SaveToStream(msPdfBase, FileFormat.PDF)

            ' 2. Crear un nuevo MemoryStream para el documento final con código de barras
            Dim msStamped As New MemoryStream()

            ' 3. Leer el PDF base y estampar el código de barras
            Using reader As New PdfReader(msPdfBase.ToArray())
                Using stamper As New PdfStamper(reader, msStamped)
                    Dim cb As PdfContentByte = stamper.GetOverContent(1)

                    ' Configuración del código de barras
                    Dim barcode As New Barcode128()
                    barcode.Code = contrato
                    barcode.BarHeight = 30
                    barcode.X = 1.0F

                    Dim imgBar As iTextSharp.text.Image = barcode.CreateImageWithBarcode(cb, Nothing, Nothing)

                    ' Medidas de la página
                    Dim pageSize As Rectangle = reader.GetPageSize(1)

                    ' Márgenes en puntos
                    Dim margenSuperior As Single = 14.17F  ' 0,5 cm
                    Dim margenDerecho As Single = 70.88F   ' 2,5 cm

                    ' Posición: esquina superior derecha con márgenes
                    Dim posX As Single = pageSize.Width - imgBar.ScaledWidth - margenDerecho
                    Dim posY As Single = pageSize.Height - margenSuperior - imgBar.ScaledHeight

                    imgBar.SetAbsolutePosition(posX, posY)
                    cb.AddImage(imgBar)
                End Using
            End Using

            ' 4. Guardar el MemoryStream final en un archivo temporal
            Dim tempPdfPath As String = Path.Combine(tempFolder, "Contrato_" & contrato & ".pdf") ' Nombra el archivo para evitar conflictos
            File.WriteAllBytes(tempPdfPath, msStamped.ToArray())

            ' 5. Abrir el archivo PDF final en una nueva pestaña del navegador
            Dim pdfUrl As String = ResolveUrl("~/Temp/" & Path.GetFileName(tempPdfPath))
            Dim script As String = "window.open('" & pdfUrl & "', '_blank');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenPDFSingle", script, True)
        End If
    End Sub
End Class