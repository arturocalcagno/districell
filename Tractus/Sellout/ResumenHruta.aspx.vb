
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Net.Http
Imports Newtonsoft.Json

Partial Class ResumenHruta
    Inherits System.Web.UI.Page

    ' ========== PROPERTY HISTORIAL ==========
    Private Property HistorialConversacion As List(Of Dictionary(Of String, String))
        Get
            If ViewState("HistorialIA") Is Nothing Then
                ViewState("HistorialIA") = New List(Of Dictionary(Of String, String))()
            End If
            Return CType(ViewState("HistorialIA"), List(Of Dictionary(Of String, String)))
        End Get
        Set(value As List(Of Dictionary(Of String, String)))
            ViewState("HistorialIA") = value
        End Set
    End Property

    ' ========== PAGE LOAD ==========
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If lblDebug IsNot Nothing Then
            lblDebug.Text = "Page Load OK" & vbCrLf
        End If

        ClientScript.RegisterStartupScript(Me.GetType(), "MyScript", "clickbtn();", True)

        If IsPostBack = False Then
            ActualizarFecha()
            MostrarResumen()
            'If litHistorial IsNot Nothing Then
            '    litHistorial.Text = ""
            'End If
        End If
    End Sub

    Private Sub ActualizarFecha()
        hidefecha.Value = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        hidefecha.Value = Today.Year.ToString + "-"
        If Today.Month.ToString.Length = 1 Then
            hidefecha.Value = hidefecha.Value + "0" + Today.Month.ToString + "-"
        Else
            hidefecha.Value = hidefecha.Value + Today.Month.ToString + "-"
        End If
        If Today.Day.ToString.Length = 1 Then
            hidefecha.Value = hidefecha.Value + "0" + Today.Day.ToString
        Else
            hidefecha.Value = hidefecha.Value + Today.Day.ToString
        End If
        txtFecha.Text = CDate(Today).ToShortDateString
    End Sub

    Private Sub MostrarResumen()
        labelMessageResultado.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Hrutas WHERE Fecha = '" + hidefecha.Value + "' AND PorCobrar IS NULL"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageResultado.Text = "Sin rutas"
            PanelGrillaHruta.Visible = False
            Exit Sub
        End If
        PanelGrillaHruta.Visible = True
        SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_HojasdeRutaResumenNew WHERE Fecha = '" + hidefecha.Value + "' ORDER BY Semaforo"
        GridViewDatosResumen.DataBind()
        LimpiarBusqueda()
        ActualizarCaminantes()
        'PanelHruta.Visible = False
    End Sub

    Private Sub ActualizarCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE idPersonal IN (Select idCaminante AS idPersonal FROM Hrutas WHERE Fecha = '" + hidefecha.Value + "') ORDER BY Apellido"
        DropDownListCaminantes.DataBind()
    End Sub

    Protected Sub ToggleCheckState(ByVal checkState As Boolean, Grid As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In Grid.Rows
            cb = row.FindControl("chk")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Private Sub MostrarUltimasPosiciones()
        SqlDataSourceUltimaPosicion.SelectCommand = "SELECT * From Vista_UltimaPosicionCaminante ORDER BY FechaHora DESC"
        GridViewDatosUltimaPosicion.DataBind()
        Dim dv As DataView
        ''Agregamos los PSR al string hideresultado.Value si es la primera vez que se abre la pantalla
        'If hideresultado.Value = "" Then
        '    MostrarPSR()
        'End If
        'Agregamos última posición de Caminantes
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_UltimaPosicionCaminante WHERE (Latitud IS NOT NULL AND Latitud <> '0') AND (LatitudPSR IS NOT NULL)"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            'hideresultado.Value = hideresultado.Value + "#" + dr("Icono").ToString + ";" + dr("Caminante").ToString + " - " + dr("NroPosPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
            hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png;PSR;" + dr("idPSR").ToString + "; ;" + dr("CodigoPSR").ToString + ";" + Replace(dr("LatitudPSR").ToString, ",", ".") + ";" + Replace(dr("LongitudPSR").ToString, ",", ".")
            hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoCaminante.png;Caminante;" + dr("idPersonal").ToString + ";" + dr("Apellido").ToString + ";" + dr("FechaHora").ToString + " - " + dr("CodigoPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
            'hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png; ;" + dr("Apellido").ToString + " - " + dr("CodigoPSR").ToString + ";" + Replace(dr("LatitudPSR").ToString, ",", ".") + ";" + Replace(dr("LongitudPSR").ToString, ",", ".")
        Next
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2()", True)
    End Sub

    Private Sub MostrarPSR()
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, CodigoPSR, Latitud, Longitud FROM PSR WHERE Activo = '1'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png;PSR;" + dr("idPSR").ToString + "; ;" + dr("CodigoPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
        Next
    End Sub

    Protected Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        hidefecha.Value = CDate(txtFecha.Text.ToString).Year.ToString + "-"
        If CDate(txtFecha.Text.ToString).Month.ToString.Length = 1 Then
            hidefecha.Value = hidefecha.Value + "0" + CDate(txtFecha.Text.ToString).Month.ToString + "-"
        Else
            hidefecha.Value = hidefecha.Value + CDate(txtFecha.Text.ToString).Month.ToString + "-"
        End If
        If CDate(txtFecha.Text.ToString).Day.ToString.Length = 1 Then
            hidefecha.Value = hidefecha.Value + "0" + CDate(txtFecha.Text.ToString).Day.ToString
        Else
            hidefecha.Value = hidefecha.Value + CDate(txtFecha.Text.ToString).Day.ToString
        End If
        MostrarResumen()
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidhruta.Value = GridViewDatosResumen.SelectedValue
        'Buscamos el Caminante y lo posicionamos
        Dim idcaminante As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante FROM Hrutas WHERE idHruta = '" + hideidhruta.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idcaminante = dr("idCaminante").ToString
            DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(idcaminante))
        Next
        chkSI.Checked = True
        chkNO.Checked = True
        chkTodosNinguno.Checked = True
        'Buscamos los datos y actualizamos
        SqlDataSourceDatosHruta.SelectCommand = "SELECT *, ROW_NUMBER()OVER(ORDER BY idSelloutMovimiento) AS Orden FROM Vista_HojasdeRuta WHERE idHruta = '" + hideidhruta.Value + "' ORDER BY Fecha, Hora"
        GridViewHruta.DataBind()
        If GridViewHruta.Rows.Count > 0 Then
            PanelGrillaHruta.Visible = True
            MostrarSeleccion()
        Else
            PanelGrillaHruta.Visible = False
        End If

    End Sub

    Protected Sub chkTodosNinguno_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosNinguno.CheckedChanged
        If chkTodosNinguno.Checked = True Then
            ToggleCheckState(True, GridViewHruta)
        Else
            ToggleCheckState(False, GridViewHruta)
        End If
    End Sub

    Protected Sub ImgVerMapaUltimasPosiciones_Click(sender As Object, e As ImageClickEventArgs) Handles ImgVerMapaUltimasPosiciones.Click
        MostrarUltimasPosiciones()
    End Sub

    Protected Sub ImgVerMapa_Click(sender As Object, e As ImageClickEventArgs) Handles ImgVerMapa.Click
        MostrarSeleccion()
    End Sub

    Private Sub MostrarSeleccion()
        'Recorremos la grilla detectando los que están seleccionados
        Dim i As Integer
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim dv As DataView
        hideresultado.Value = ""
        For i = 0 To GridViewHruta.Rows.Count - 1
            row = GridViewHruta.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Armamos la consulta
                    If GridViewHruta.DataKeys(i).Value.ToString <> "" Then
                        hideidseleccion.Value = GridViewHruta.DataKeys(i).Value
                        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_HojasdeRuta WHERE idSelloutMovimiento = '" + hideidseleccion.Value + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            If dr("Latitud").ToString <> "0" And dr("Latitud").ToString <> "NULL" Then
                                hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoPSR.png;PSR;" + dr("idPSR").ToString + ";" + (i + 1).ToString + ";" + dr("DetallePSR").ToString + ";" + Replace(dr("LatitudPSR").ToString, ",", ".") + ";" + Replace(dr("LongitudPSR").ToString, ",", ".")
                                hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoCaminante.png;Caminante;" + dr("idCaminante").ToString + ";" + (i + 1).ToString + ";" + dr("FechaHora").ToString + " - " + dr("DetallePSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
                                'hideresultado.Value = hideresultado.Value + "#Images/Icons/IconoCaminante.png;Caminante;" + dr("idCaminante").ToString + ";" + dr("Apellido").ToString + ";" + dr("FechaHora").ToString + " - " + dr("CodigoPSR").ToString + ";" + Replace(dr("Latitud").ToString, ",", ".") + ";" + Replace(dr("Longitud").ToString, ",", ".")
                            End If
                        Next
                    End If
                End If
            End If
        Next i
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarcasecuencial()", True)
    End Sub

    Protected Sub ImgLimpiar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgLimpiar.Click
        LimpiarBusqueda()
    End Sub

    Private Sub LimpiarBusqueda()
        DropDownListCaminantes.SelectedIndex = -1
        txtPSR.Text = ""
        chkSI.Checked = True
        chkNO.Checked = True
        chkTodosNinguno.Checked = True
        PanelGrillaHruta.Visible = False
    End Sub

    Protected Sub ImgBuscar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBuscar.Click
        'Verificamos la selección realizada, en principio es la fecha de la Hoja de Ruta
        If chkSI.Checked = False And chkNO.Checked = False Then
            labelMessageResultado.Text = "Fuera Cliente sin opción"
            Exit Sub
        End If
        'Luego vemos si se seleccionó un Caminante o se colocó un PSR y los check
        Dim consulta As String = " idHruta IN (SELECT idHruta FROM Hrutas WHERE Fecha = '" + hidefecha.Value + "' "
        If DropDownListCaminantes.SelectedValue.ToString <> "Todos" Then
            consulta = consulta + "AND idCaminante = '" + DropDownListCaminantes.SelectedValue.ToString + "' "
        End If
        consulta = consulta + ") "
        If chkSI.Checked = True And chkNO.Checked = False Then
            consulta = consulta + "AND FueraCliente = 'SI' "
        End If
        If chkSI.Checked = False And chkNO.Checked = True Then
            consulta = consulta + "AND FueraCliente = 'NO' "
        End If
        If txtPSR.Text <> "" And txtPSR.Text <> " " Then
            consulta = consulta + "AND CodigoPSR = '" + txtPSR.Text.ToString + "'"
        End If
        SqlDataSourceDatosHruta.SelectCommand = "SELECT *, ROW_NUMBER()OVER(ORDER BY idSelloutMovimiento) AS Orden FROM Vista_HojasdeRuta WHERE " + consulta + " ORDER BY Fecha, Hora"
        GridViewHruta.DataBind()
        If GridViewHruta.Rows.Count > 0 Then
            PanelGrillaHruta.Visible = True
        Else
            PanelGrillaHruta.Visible = False
        End If
    End Sub

    '    Protected Sub btnEnviar_Click(sender As Object, e As EventArgs) Handles btnEnviar.Click
    '        lblDebug.Text = "★ PROCESANDO ★" & vbCrLf

    '        Dim texto As String = If(txtIA IsNot Nothing, txtIA.Text.Trim(), "")

    '        If String.IsNullOrEmpty(texto) Then
    '            lblEstado.Text = "⚠️ Escribí algo"
    '            lblEstado.ForeColor = Drawing.Color.Orange
    '            Return
    '        End If

    '        Try
    '            ' 1. Agregar pregunta
    '            AgregarMensaje("usuario", texto)
    '            RenderizarHistorial()

    '            lblEstado.Text = "🤔 Generando SQL..."
    '            lblEstado.ForeColor = Drawing.Color.Blue

    '            ' 2. Generar SQL
    '            Dim sqlGenerado As String = GenerarSQLConIA(texto)
    '            lblDebug.Text &= "SQL: " & sqlGenerado & vbCrLf

    '            ' 3. Verificar NO_APLICA
    '            If sqlGenerado.ToUpper().Contains("NO_APLICA") Then
    '                AgregarMensaje("asistente", "❌ No puedo responder esa pregunta.")
    '                lblEstado.Text = "⚠️ No aplicable"
    '                lblEstado.ForeColor = Drawing.Color.Orange
    '                txtIA.Text = ""
    '                RenderizarHistorial()
    '                Return
    '            End If

    '            ' 4. Validar que sea SELECT
    '            If Not sqlGenerado.ToUpper().Trim().StartsWith("SELECT") Then
    '                AgregarMensaje("error", "⚠️ La IA no generó un SELECT válido")
    '                lblEstado.Text = "❌ SQL inválido"
    '                lblEstado.ForeColor = Drawing.Color.Red
    '                txtIA.Text = ""
    '                RenderizarHistorial()
    '                Return
    '            End If

    '            lblEstado.Text = "💾 Ejecutando..."

    '            ' 5. Ejecutar SQL
    '            Dim resultado As DataTable = EjecutarConsultaSegura(sqlGenerado)

    '            ' 6. Convertir a texto
    '            Dim respuesta As String = ConvertirResultadoATexto(resultado)

    '            ' 7. Agregar respuesta
    '            AgregarMensaje("asistente", respuesta)

    '            lblEstado.Text = "✓ Completada"
    '            lblEstado.ForeColor = Drawing.Color.Green
    '            lblDebug.Text &= "✅ TODO OK"

    '        Catch ex As Exception
    '            AgregarMensaje("error", "❌ " & ex.Message)
    '            lblEstado.Text = "❌ Error"
    '            lblEstado.ForeColor = Drawing.Color.Red
    '            lblDebug.Text &= "EXCEPCIÓN: " & ex.Message & vbCrLf
    '            If ex.InnerException IsNot Nothing Then
    '                lblDebug.Text &= "Inner: " & ex.InnerException.Message & vbCrLf
    '            End If
    '        End Try

    '        txtIA.Text = ""
    '        RenderizarHistorial()
    '    End Sub


    '    ' ========== FUNCIONES AUXILIARES ==========
    '    Private Sub AgregarMensaje(tipo As String, mensaje As String)
    '        Dim entry As New Dictionary(Of String, String) From {
    '            {"tipo", tipo},
    '            {"mensaje", mensaje},
    '            {"timestamp", DateTime.Now.ToString("HH:mm:ss")}
    '        }
    '        HistorialConversacion.Add(entry)
    '    End Sub

    '    Private Sub RenderizarHistorial()
    '        Dim html As New StringBuilder()

    '        For Each msg In HistorialConversacion
    '            Dim tipo As String = msg("tipo")
    '            Dim mensaje As String = msg("mensaje")
    '            Dim timestamp As String = msg("timestamp")

    '            Select Case tipo
    '                Case "usuario"
    '                    html.Append("<div style='margin:10px 0; text-align:right;'>")
    '                    html.Append("<div style='display:inline-block; max-width:70%; padding:10px; background:#007bff; color:white; border-radius:15px 15px 0 15px;'>")
    '                    html.Append("<strong>Tú:</strong><br/>")
    '                    html.Append(Server.HtmlEncode(mensaje))
    '                    html.Append("<br/><small style='opacity:0.8;'>")
    '                    html.Append(timestamp)
    '                    html.Append("</small></div></div>")

    '                Case "asistente"
    '                    html.Append("<div style='margin:10px 0; text-align:left;'>")
    '                    html.Append("<div style='display:inline-block; max-width:70%; padding:10px; background:#e9ecef; color:black; border-radius:15px 15px 15px 0;'>")
    '                    html.Append("<strong>Asistente:</strong><br/>")
    '                    html.Append(mensaje.Replace(vbCrLf, "<br/>"))
    '                    html.Append("<br/><small style='opacity:0.6;'>")
    '                    html.Append(timestamp)
    '                    html.Append("</small></div></div>")
    '            End Select
    '        Next

    '        litHistorial.Text = html.ToString()
    '    End Sub

    '    ' ... TUS OTRAS FUNCIONES EXISTENTES (ActualizarFecha, MostrarResumen, etc) ...
    '    ' ========== FUNCIÓN BASE DE DATOS ==========
    '    Private Function EjecutarConsultaSegura(sql As String) As DataTable
    '        lblDebug.Text &= "Ejecutando SQL..." & vbCrLf

    '        Dim dt As New DataTable()

    '        Try
    '            ' CORREGIDO: Usar "SQLConnection" en lugar de "Districell"
    '            Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString)
    '                Using cmd As New SqlCommand(sql, conn)
    '                    cmd.CommandTimeout = 30
    '                    cmd.CommandType = CommandType.Text

    '                    conn.Open()

    '                    Using da As New SqlDataAdapter(cmd)
    '                        da.Fill(dt)
    '                    End Using
    '                End Using
    '            End Using

    '            lblDebug.Text &= "SQL OK. Filas: " & dt.Rows.Count & vbCrLf

    '        Catch ex As Exception
    '            lblDebug.Text &= "ERROR SQL: " & ex.Message & vbCrLf
    '            Throw New Exception("Error SQL: " & ex.Message, ex)
    '        End Try

    '        Return dt
    '    End Function


    '    ' ========== CONVERTIR RESULTADO A TEXTO ==========
    '    Private Function ConvertirResultadoATexto(dt As DataTable) As String
    '        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
    '            Return "❌ Sin resultados."
    '        End If

    '        ' Resultado simple
    '        If dt.Rows.Count = 1 AndAlso dt.Columns.Count = 1 Then
    '            Return "📊 Resultado: **" & dt.Rows(0)(0).ToString() & "**"
    '        End If

    '        ' Múltiples resultados
    '        Dim sb As New StringBuilder()
    '        sb.AppendLine("📊 " & dt.Rows.Count & " registro(s):")
    '        sb.AppendLine()

    '        Dim limite As Integer = Math.Min(5, dt.Rows.Count)
    '        For i As Integer = 0 To limite - 1
    '            sb.Append("• ")
    '            Dim valores As New List(Of String)
    '            For Each col As DataColumn In dt.Columns
    '                valores.Add(col.ColumnName & ": " & dt.Rows(i)(col).ToString())
    '            Next
    '            sb.AppendLine(String.Join(", ", valores))
    '        Next

    '        If dt.Rows.Count > 5 Then
    '            sb.AppendLine()
    '            sb.AppendLine("... y " & (dt.Rows.Count - 5) & " más.")
    '        End If

    '        Return sb.ToString()
    '    End Function

    '    ' ========== GENERAR SQL CON IA ==========
    '    Private Function GenerarSQLConIA(pregunta As String) As String
    '        lblDebug.Text &= "Llamando a Ollama..." & vbCrLf

    '        Dim prompt As String =
    '"Sos un generador de SQL Server.

    'REGLAS:
    '- Respondé SOLO con SQL válido
    '- SOLO SELECT
    '- SIN explicaciones
    '- SIN markdown
    '- SIN comentarios
    '- No inventes tablas ni columnas
    '- Si no podés: SELECT 'NO_APLICA' AS Mensaje

    'ESQUEMA:

    'Vista_Hrutas(idHruta BIGINT, Hruta BIGINT, FechaHruta NVARCHAR(MAX), Estado VARCHAR(50), TotalPSR BIGINT, PorCobrar NUMERIC, idCaminante BIGINT, Caminante VARCHAR(202), Celular NUMERIC, Fecha DATE)

    'Vista_HojasdeRutaResumenNew(idHruta BIGINT, Fecha NVARCHAR(MAX), Estado VARCHAR(50), Hruta BIGINT, Caminante VARCHAR(202), TotalPSR BIGINT, Visitados INT, Cobrado NUMERIC, PorCobrado DECIMAL)

    'Vista_UltimaPosicionCaminante(idSelloutMovimiento BIGINT, FechaHora DATETIME, NombrePSR VARCHAR(250), Usuario VARCHAR(150), Latitud REAL, Longitud REAL)

    'Vista_HojasdeRuta(idHruta BIGINT, Hruta BIGINT, Estado VARCHAR(50), Fecha DATE, Hora TIME, idPSR BIGINT, Domicilio VARCHAR(150))

    'EJEMPLOS:
    '¿Cuántas hojas abiertas? → SELECT COUNT(*) AS Total FROM Vista_Hrutas WHERE Estado = 'Abierta'

    'PREGUNTA: " & pregunta

    '        Try
    '            Using client As New HttpClient()
    '                client.Timeout = TimeSpan.FromSeconds(30)

    '                Dim payload = New With {
    '                    .model = "qwen2.5",
    '                    .prompt = prompt,
    '                    .stream = False,
    '                    .options = New With {.temperature = 0.1}
    '                }

    '                Dim json As String = JsonConvert.SerializeObject(payload)
    '                Dim content As New StringContent(json, Encoding.UTF8, "application/json")

    '                Dim response = client.PostAsync("http://localhost:11434/api/generate", content).Result

    '                If Not response.IsSuccessStatusCode Then
    '                    Throw New Exception("Ollama error: " & response.StatusCode.ToString())
    '                End If

    '                Dim result As String = response.Content.ReadAsStringAsync().Result
    '                Dim obj = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)

    '                Dim sql As String = obj("response").ToString().Trim()
    '                sql = sql.Replace("``````", "").Trim()

    '                lblDebug.Text &= "SQL generado OK" & vbCrLf

    '                Return sql
    '            End Using

    '        Catch ex As Exception
    '            lblDebug.Text &= "ERROR IA: " & ex.Message & vbCrLf
    '            Throw New Exception("Error IA: " & ex.Message, ex)
    '        End Try
    '    End Function


End Class


'Imports System.Data
'Imports System.Data.SqlClient
'Imports System.IO
'Imports System.Net.Http
'Imports System.Reflection
'Imports System.Threading.Tasks
'Imports System.Web.UI.HtmlControls
'Imports System.Web.UI.WebControls
'Imports System.Web.UI.WebControls.WebParts
'Imports System.Xml
'Imports Microsoft.Reporting.WebForms
'Imports Newtonsoft.Json
'Imports System.Text
'Imports System.Security