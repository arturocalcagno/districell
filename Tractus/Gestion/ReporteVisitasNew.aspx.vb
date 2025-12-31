Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports Microsoft.Reporting.WebForms
Imports System.Text.RegularExpressions

Public Class ReporteVisitasNew
    Inherits System.Web.UI.Page

    'Public Overrides Sub VerifyRenderingInServerForm(control As Control)
    '    ' Requerido para exportación de GridView
    'End Sub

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

    Protected Sub ImgBConsulta_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBConsulta.Click
        labelMessageResultado.Text = ""
        PanelGrillaPSR.Visible = False
        PanelGrillaHruta.Visible = False

        Dim idCaminante As String = DropDownListCaminantes.SelectedValue
        Dim mes As String = DropDownListMes.SelectedValue
        Dim anio As String = DropDownListAnio.SelectedValue

        SqlDataSourceDatosResumen.SelectCommand = "ObtenerResumenHojasdeRuta"
        SqlDataSourceDatosResumen.SelectCommandType = SqlDataSourceCommandType.StoredProcedure

        SqlDataSourceDatosResumen.SelectParameters.Clear()
        SqlDataSourceDatosResumen.SelectParameters.Add("anio", anio)
        SqlDataSourceDatosResumen.SelectParameters.Add("mes", mes)

        ' Solo pasamos el parámetro idCaminante si se eligió un valor distinto de "Todos"
        If idCaminante <> "Todos" Then
            SqlDataSourceDatosResumen.SelectParameters.Add("idCaminante", idCaminante)
        End If

        GridViewDatosResumen.DataBind()

        If GridViewDatosResumen.Rows.Count > 0 Then
            PanelGrillaResumen.Visible = True
        Else
            labelMessageResultado.Text = "No hay datos para la selección realizada"
            PanelGrillaResumen.Visible = False
        End If
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        'Reporte Grilla Ventas Caminantes
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        Dim idCaminanteSeleccionado As Integer = Convert.ToInt32(GridViewDatosResumen.SelectedDataKey("idCaminante"))

        ' Mostrar detalle PSR
        PanelGrillaPSR.Visible = True
        PanelGrillaHruta.Visible = False
        ' Parámetros al SqlDataSource del detalle
        SqlDataSourceDatosPSR.SelectParameters.Clear()
        SqlDataSourceDatosPSR.SelectParameters.Add("idCaminante", idCaminanteSeleccionado)
        SqlDataSourceDatosPSR.SelectParameters.Add("anio", DropDownListAnio.SelectedValue)
        SqlDataSourceDatosPSR.SelectParameters.Add("mes", DropDownListMes.SelectedValue)
        GridViewPSR.DataBind()

        UpdatePanel2.Update() ' ← Este es el que faltaba
    End Sub


    'Protected Sub btnExportarExcelPSR_Click(sender As Object, e As EventArgs)
    '    ' Obtener datos auxiliares
    '    'Dim anio As String = DropDownListAnio.SelectedValue
    '    'Dim mes As String = DropDownListMes.SelectedItem.Text
    '    'Dim caminante As String = GridViewDatosResumen.SelectedRow.Cells(4).Text ' Ajustá el índice si Caminante está en otra posición

    '    ' Desactivar paginación si está activa
    '    GridViewPSR.AllowPaging = False
    '    GridViewPSR.DataBind()

    '    Response.Clear()
    '    Response.Buffer = True
    '    Response.AddHeader("content-disposition", "attachment;filename=DetallePSR.xls")
    '    Response.Charset = ""
    '    Response.ContentType = "application/vnd.ms-excel"
    '    Response.ContentEncoding = System.Text.Encoding.UTF8

    '    ' Si usás paginación, desactívala antes
    '    GridViewPSR.AllowPaging = False
    '    GridViewPSR.DataBind()

    '    Dim sw As New StringWriter()
    '    Dim hw As New HtmlTextWriter(sw)
    '    GridViewPSR.RenderControl(hw)

    '    Response.Write("<style> .textmode { mso-number-format:\@; } </style>")
    '    Response.Output.Write(sw.ToString())
    '    Response.Flush()
    '    Response.End()
    'End Sub

    'Protected Sub btnExportarExcelPSR_Click(sender As Object, e As EventArgs)
    '    ' Nombre del archivo que se va a descargar
    '    Dim nombreArchivo As String = "ReportePSR.xls"

    '    Response.Clear()
    '    Response.Buffer = True
    '    ' Cabecera que fuerza la descarga del archivo con el nombre especificado
    '    Response.AddHeader("content-disposition", $"attachment;filename={nombreArchivo}")
    '    ' Tipo de contenido para archivos de Excel (formato HTML que Excel abre sin problemas)
    '    Response.ContentType = "application/vnd.ms-excel"
    '    Response.Charset = ""

    '    ' Para evitar la excepción "Control 'GridViewPSR' de tipo 'GridView' debe estar en una
    '    ' etiqueta de formulario con runat=server." al llamar a RenderControl.
    '    ' Este método se define más abajo.
    '    Me.EnableEventValidation = False

    '    ' Usamos un StringWriter para capturar el HTML renderizado de la grilla
    '    Using sw As New StringWriter()
    '        Using hw As New HtmlTextWriter(sw)
    '            ' Ocultamos las columnas que no queremos exportar
    '            GridViewPSR.Columns(0).Visible = False ' Columna del botón de selección
    '            GridViewPSR.Columns(1).Visible = False ' Columna oculta idPSR

    '            ' Asegurarse de que la grilla tenga los datos correctos antes de exportar
    '            ' Esto es crucial, ya que un postback completo ocurre.
    '            ' Re-obtenemos los datos tal como lo hace GridViewDatosResumen_SelectedIndexChanged
    '            If GridViewDatosResumen.SelectedIndex >= 0 Then
    '                Dim idCaminanteSeleccionado As Integer = Convert.ToInt32(GridViewDatosResumen.SelectedDataKey("idCaminante"))
    '                SqlDataSourceDatosPSR.SelectParameters.Clear()
    '                SqlDataSourceDatosPSR.SelectParameters.Add("idCaminante", idCaminanteSeleccionado)
    '                SqlDataSourceDatosPSR.SelectParameters.Add("anio", DropDownListAnio.SelectedValue)
    '                SqlDataSourceDatosPSR.SelectParameters.Add("mes", DropDownListMes.SelectedValue)
    '                GridViewPSR.DataBind() ' Volvemos a enlazar los datos
    '            End If

    '            ' Deshabilitamos la paginación para exportar todos los registros
    '            GridViewPSR.AllowPaging = False
    '            GridViewPSR.DataBind()

    '            ' Renderizamos la grilla en el HtmlTextWriter
    '            GridViewPSR.RenderControl(hw)

    '            ' Restauramos la visibilidad de las columnas y la paginación para la vista normal
    '            GridViewPSR.Columns(0).Visible = True
    '            GridViewPSR.Columns(1).Visible = True
    '            GridViewPSR.AllowPaging = True

    '            ' Escribimos el contenido del StringWriter en la respuesta
    '            Response.Output.Write(sw.ToString())
    '            Response.Flush()
    '            Response.End()
    '        End Using
    '    End Using
    'End Sub

    Protected Sub btnExportarExcelPSR_Click(sender As Object, e As EventArgs)
        ' 1. Asegurarse de que la grilla tenga los datos actualizados
        Dim nombreCaminante As String = ""
        Dim apellidoCaminante As String = ""
        If GridViewDatosResumen.SelectedIndex >= 0 Then
            Dim idCaminanteSeleccionado As Integer = Convert.ToInt32(GridViewDatosResumen.SelectedDataKey("idCaminante"))
            nombreCaminante = GridViewDatosResumen.SelectedDataKey("Caminante").ToString()
            SqlDataSourceDatosPSR.SelectParameters.Clear()
            SqlDataSourceDatosPSR.SelectParameters.Add("idCaminante", idCaminanteSeleccionado)
            SqlDataSourceDatosPSR.SelectParameters.Add("anio", DropDownListAnio.SelectedValue)
            SqlDataSourceDatosPSR.SelectParameters.Add("mes", DropDownListMes.SelectedValue)
        End If

        ' *** MODIFICACIÓN AQUÍ: Extraer el apellido ***
        Dim comaIndex As Integer = nombreCaminante.IndexOf(",")
        If comaIndex > 0 Then ' Si se encuentra una coma y no está al inicio
            apellidoCaminante = nombreCaminante.Substring(0, comaIndex).Trim() ' Obtener la parte antes de la coma y quitar espacios
        Else
            apellidoCaminante = nombreCaminante.Trim() ' Si no hay coma, usa el nombre completo (o decide otro comportamiento)
        End If

        Dim nombreArchivo As String = "Reporte_" & DropDownListAnio.SelectedValue & DropDownListMes.SelectedValue & "_" & apellidoCaminante & ".xls"

        ' 2. Deshabilitar la paginación para obtener TODOS los registros
        GridViewPSR.AllowPaging = False
        GridViewPSR.DataBind()

        ' 3. Preparar la respuesta del servidor para la descarga del archivo
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=" & nombreArchivo)
        'Response.AddHeader("content-disposition", "attachment;filename=ReportePSR.xls")
        Response.ContentType = "application/vnd.ms-excel"
        ' --- INICIO DE LA CORRECCIÓN DE ACENTOS ---
        Response.ContentEncoding = System.Text.Encoding.UTF8
        Response.Charset = "UTF-8"
        ' --- FIN DE LA CORRECCIÓN DE ACENTOS ---

        ' 4. Construir el HTML del Excel manualmente con un StringBuilder
        Dim sb As New StringBuilder()

        ' --- INICIO DE LA CORRECCIÓN DE ACENTOS (Paso 2) ---
        ' Agregar una meta-etiqueta es clave para que Excel interprete bien el UTF-8
        sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'>")
        ' --- FIN DE LA CORRECCIÓN DE ACENTOS (Paso 2) ---

        sb.Append("<table>")
        ' Añadir la fila de encabezados
        sb.Append("<tr>")
        sb.Append($"<th>Año</th>")
        sb.Append($"<th>Mes</th>")
        sb.Append($"<th>Caminante</th>")
        For i As Integer = 2 To GridViewPSR.Columns.Count - 1
            sb.Append($"<th>{GridViewPSR.Columns(i).HeaderText}</th>")
        Next
        sb.Append("</tr>")

        ' Añadir las filas de datos
        For Each row As GridViewRow In GridViewPSR.Rows
            sb.Append("<tr>")
            'Colocamos el año
            sb.Append($"<td>{DropDownListAnio.SelectedValue}</td>")
            'Colocamos el mes
            sb.Append($"<td>{DropDownListMes.SelectedValue}</td>")
            'Colocamos el caminante
            sb.Append($"<td>{nombreCaminante}</td>")
            For i As Integer = 2 To GridViewPSR.Columns.Count - 1
                Dim cellText As String = row.Cells(i).Text.Replace("&nbsp;", "")

                ' --- INICIO DE LA CORRECCIÓN DE FORMATO EXPONENCIAL ---
                ' Verificamos si la columna actual es 'Código PSR' para aplicarle el estilo
                If GridViewPSR.Columns(i).HeaderText = "Código PSR" Then
                    ' El estilo 'mso-number-format:\@;' le dice a Excel: "Esto es TEXTO"
                    sb.Append($"<td style='mso-number-format:\@;'>{cellText}</td>")
                Else
                    ' Para las otras columnas, se mantiene el formato normal
                    sb.Append($"<td>{cellText}</td>")
                End If
                ' --- FIN DE LA CORRECCIÓN DE FORMATO EXPONENCIAL ---
            Next
            sb.Append("</tr>")
        Next

        sb.Append("</table>")

        ' 5. Escribir el HTML generado en la respuesta
        ' Escribir los bytes del BOM (Byte Order Mark) de UTF-8 es una buena práctica
        Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble())
        Response.Output.Write(sb.ToString())
        Response.Flush()
        Response.End()
    End Sub

    Protected Sub GridViewPSR_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewPSR.SelectedIndexChanged
        hideidPSR.Value = GridViewPSR.SelectedValue
        Dim mes As String = DropDownListMes.SelectedValue
        Dim anio As String = DropDownListAnio.SelectedValue
        Dim desde As String = anio + "-" + mes + "-01"
        Dim hasta As String = ""
        If mes = "12" Then
            hasta = (CInt(anio) + 1).ToString + "-01-01"
        Else
            hasta = anio + "-" + (CInt(mes) + 1).ToString + "-01"
        End If
        PanelGrillaHruta.Visible = True
        SqlDataSourceDatosHruta.SelectCommand = "SELECT * FROM Vista_HojasdeRuta WHERE idPSR = '" + hideidPSR.Value + "' AND Fecha >= '" + desde + "' AND Fecha <= '" + hasta + "' ORDER BY Fecha, Hora"
        GridViewHruta.DataBind()
    End Sub

End Class