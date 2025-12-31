Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Web.Security
Imports System.Web.UI
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports Spire.Doc
Imports Spire.Doc.Documents
Imports Spire.Doc.Fields
Imports Spire.Doc.Table
Imports ClosedXML.Excel

Public Class Liquidaciones
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Calculamos los años para los cuales hay ingresadas activaciones y los agregamos al dropdownlistanio
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT AÑO FROM SelloutVentasPSR WHERE AÑO > 2019 ORDER BY AÑO DESC"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            DropDownListAnio.Items.Clear()
            DropDownListAnioHasta.Items.Clear()
            For Each dr As DataRow In dv.Table.Rows
                DropDownListAnio.Items.Add(dr("AÑO").ToString)
                DropDownListAnioHasta.Items.Add(dr("AÑO").ToString)
            Next
            'Posicionamos los combos en el año actual y anterior
            DropDownListAnio.SelectedValue = DropDownListAnio.Items.IndexOf(DropDownListAnio.Items.FindByValue((Today.Year - 1).ToString()))
            DropDownListAnioHasta.SelectedValue = DropDownListAnioHasta.Items.IndexOf(DropDownListAnioHasta.Items.FindByValue(Today.Year.ToString))
        End If
    End Sub

    Protected Sub btnBuscarLiquidacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscarLiquidacion.Click
        Dim valorIngresado As String = txtLiquidacion.Text.Trim() ' Usa Trim() para evitar espacios en blanco.

        ' 1. Validar que el valor ingresado es un número.
        If Not IsNumeric(valorIngresado) Then
            labelMessageLiquidaciones.Text = "Por favor, ingrese un número de Liquidacion válido."
            txtLiquidacion.Text = ""
            txtLiquidacion.Focus()
            Return
        End If

        ' 2. Uso de parámetros para evitar inyección SQL (MUY IMPORTANTE).
        SqlDataSourceDatosLiquidaciones.SelectCommand = "SELECT * FROM Vista_Liquidaciones WHERE Liquidacion = @LiquidacionParametro"
        SqlDataSourceDatosLiquidaciones.SelectParameters.Clear()
        SqlDataSourceDatosLiquidaciones.SelectParameters.Add("LiquidacionParametro", valorIngresado)

        GridViewDatosLiquidaciones.DataBind()

        Dim estado As String = ""

        If GridViewDatosLiquidaciones.Rows.Count = 0 Then
            ' Caso 1: No se encontraron resultados.
            labelMessageLiquidaciones.Text = "Sin resultados para " + valorIngresado
            btnRegistrarLiquidacion.Enabled = False
            txtLiquidacion.Text = ""
            txtLiquidacion.Focus()
        Else
            ' Caso 2: Se encontró un resultado.
            estado = HttpUtility.HtmlDecode(GridViewDatosLiquidaciones.Rows(0).Cells(2).Text)

            If estado.Trim().ToLower() = "registrado" Then
                ' Caso 2a: El Liquidacion ya está registrado.
                labelMessageLiquidaciones.Text = "Liquidación ya registrada."
                btnRegistrarLiquidacion.Enabled = False
                txtLiquidacion.Text = ""
                txtLiquidacion.Focus()
            Else
                ' Caso 2b: El Liquidacion se encontró y no está registrado.
                labelMessageLiquidaciones.Text = "Liquidación creada."
                btnRegistrarLiquidacion.Enabled = True
                btnRegistrarLiquidacion.Focus()
            End If
        End If
    End Sub

    Protected Sub btnRegistrarLiquidacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRegistrarLiquidacion.Click
        Dim valorIngresado As String = txtLiquidacion.Text
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Liquidaciones SET FechaRegistroLiquidacion='" + DateTime.Now.Date.ToString("yyyy-MM-dd") + "', UsuarioRegistroLiquidacion = '" + Membership.GetUser.ToString + "' WHERE Liquidacion=" + valorIngresado + " And UsuarioRegistroLiquidacion IS NULL"
        SqlDataSourceSeleccion.Update()
        SqlDataSourceDatosLiquidaciones.SelectCommand = "SELECT * FROM Vista_Liquidaciones WHERE Liquidacion = " + valorIngresado + ""
        GridViewDatosLiquidaciones.DataBind()
        btnRegistrarLiquidacion.Enabled = False
        labelMessageLiquidaciones.Text = "Liquidacion registrada"
        txtLiquidacion.Text = ""
        txtLiquidacion.Focus()
    End Sub

    Protected Sub ImgBBuscarLiquidaciones_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarLiquidaciones.Click
        Dim consulta As String = ""
        labelMessageLiquidaciones.Text = ""
        txtCreados.Text = ""
        txtRegistrados.Text = ""
        PanelNuevosLiquidaciones.Enabled = False
        If chkCreado.Checked = False And chkRegistrado.Checked = False Then
            labelMessageLiquidaciones.Text = "Seleccione Creadas/Registradas para la búsqueda"
            Exit Sub
        End If
        'Verificamos las secuencias de las fechas
        Dim anio As String = DropDownListAnio.SelectedValue
        Dim aniohasta As String = DropDownListAnioHasta.SelectedValue
        Dim desde As String = DropDownListMesDesde.SelectedValue
        Dim hasta As String = DropDownListMesHasta.SelectedValue
        If CInt(anio) > CInt(aniohasta) Then
            labelMessageLiquidaciones.Text = "Verifique los años"
            Exit Sub
        End If
        If CInt(anio) = CInt(aniohasta) And CInt(desde) > CInt(hasta) Then
            labelMessageLiquidaciones.Text = "Verifique los meses"
            Exit Sub
        End If
        'If DropDownListCaminantesFiltro.SelectedItem.Text.ToString = "Seleccionar" And DropDownListPSRFiltro.SelectedItem.Text.ToString = "Todos" And txtPSR.Text = "" Then
        '    labelMessageLiquidaciones.Text = "Debe seleccionar un Caminante o PSR"
        '    Exit Sub
        'End If

        Dim mesHastaInt As Integer = CInt(hasta)
        Dim anioHastaInt As Integer = CInt(aniohasta)
        Dim siguienteMes As Integer = mesHastaInt + 1
        Dim siguienteAnio As Integer = anioHastaInt

        If siguienteMes > 12 Then
            siguienteMes = 1
        End If
        'consulta = String.Format("FechaDesde >= '{0}-{1}-01' And FechaHasta < '{2}-{3}-01'", anio, desde.PadLeft(2, "0"c), siguienteAnio, siguienteMes.ToString().PadLeft(2, "0"c))
        If hideCaminante.Value <> "" And hideCaminante.Value <> "Seleccionar" Then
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
                    consulta = " UPPER(NombrePSR) = UPPER('" + hidePSR.Value + ")' "
                Else
                    consulta = consulta + " AND UPPER(NombrePSR) = UPPER('" + hidePSR.Value + "') "
                End If
            End If
        End If
        If chkCreado.Checked = False And chkRegistrado.Checked = False Then
            labelMessageLiquidaciones.Text = "Seleccione Credas y/o Registradas"
            Exit Sub
        End If
        If chkCreado.Checked = True Then
            If consulta = "" Then
                consulta = " (EstadoLiquidacion = 'Creada' "
            Else
                consulta = consulta + " AND (EstadoLiquidacion = 'Creada' "
            End If
            If chkRegistrado.Checked = True Then
                consulta = consulta + " OR EstadoLiquidacion = 'Registrada'"
            End If
        Else
            If chkRegistrado.Checked = True Then
                If consulta = "" Then
                    consulta = " (EstadoLiquidacion = 'Registrada' "
                Else
                    consulta = consulta + " AND (EstadoLiquidacion = 'Registrada' "
                End If
            End If
        End If
        If chkCreado.Checked = True Or chkRegistrado.Checked = True Then
            consulta = consulta + ")"
        End If
        RefrescarConsulta("", consulta)
        PanelNuevosLiquidaciones.Enabled = True
    End Sub

    Private Sub RefrescarConsulta(ByVal currentMessage As String, consulta As String)
        ' Asigna el log de la operación (htmlMessage) al control de mensajes
        labelMessageLiquidaciones.Text = currentMessage

        If consulta <> "" Then
            SqlDataSourceDatosLiquidaciones.SelectCommand = "SELECT * FROM Vista_Liquidaciones WHERE " + consulta + " ORDER BY Liquidacion, Caminante, CodigoPSR"
            SqlDataSourceSeleccion1.SelectCommand = "SELECT SUM(CASE WHEN EstadoLiquidacion = 'Creada' THEN 1 ELSE 0 END) AS CantCreada, 
                SUM(CASE WHEN EstadoLiquidacion = 'Registrada' THEN 1 ELSE 0 END) AS CantRegistrada
                FROM Vista_Liquidaciones WHERE " + consulta + ""
        Else
            SqlDataSourceDatosLiquidaciones.SelectCommand = "SELECT * FROM Vista_Liquidaciones  ORDER BY Liquidacion, Caminante, CodigoPSR"
            SqlDataSourceSeleccion1.SelectCommand = "SELECT SUM(CASE WHEN EstadoLiquidacion = 'Creada' THEN 1 ELSE 0 END) AS CantCreada, 
                SUM(CASE WHEN EstadoLiquidacion = 'Registrada' THEN 1 ELSE 0 END) AS CantRegistrada FROM Vista_Liquidaciones"
        End If
        GridViewDatosLiquidaciones.DataBind()

        If GridViewDatosLiquidaciones.Rows.Count > 0 Then
            ' Contamos los Liquidaciones pendientes, creados y registrados
            Dim dv As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv IsNot Nothing AndAlso dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    txtCreados.Text = dr("CantCreada").ToString
                    txtRegistrados.Text = dr("CantRegistrada").ToString
                Next
                ' *** SE AGREGA UN MENSAJE DE ÉXITO A CONTINUACIÓN DEL LOG ***
                'labelMessageLiquidaciones.Text &= "<p style='margin-top: 15px; font-weight: bold;'>✅ Grilla de liquidaciones actualizada y conteos cargados.</p>"
            Else
                ' Si la grilla tiene filas, pero la consulta de conteo no devuelve nada (se añade al log)
                txtCreados.Text = "0"
                txtRegistrados.Text = "0"
                'labelMessageLiquidaciones.Text &= "<p style='margin-top: 15px; color:red; font-weight:bold;'>⚠️ Advertencia: Se encontraron filas en la grilla, pero la consulta de conteo devolvió cero resultados.</p>"
            End If
        Else
            ' Si la grilla no tiene filas (se añade al log)
            'labelMessageLiquidaciones.Text &= "<p style='margin-top: 15px; color:red; font-weight:bold;'>❌ No se encontraron resultados para la consulta aplicada. </p>"
            txtCreados.Text = "0"
            txtRegistrados.Text = "0"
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

    Protected Sub ToggleCheckState(ByVal checkState As Boolean, Grid As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In Grid.Rows
            cb = CType(row.FindControl("chk"), CheckBox)
            If cb IsNot Nothing AndAlso cb.Enabled Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub GridViewDatosLiquidaciones_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewDatosLiquidaciones.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            ' Obtenemos el valor de la columna Estado
            Dim estado As String = DataBinder.Eval(e.Row.DataItem, "EstadoLiquidacion").ToString()

            'Idem al Liquidacion
            Dim btn As ImageButton = CType(e.Row.FindControl("btnGenerarLiquidacion"), ImageButton)

            '' Solo habilitado si NO es "Pendiente"
            'If btn IsNot Nothing Then
            '    btn.Enabled = (estado <> "Pendiente")
            '    If Not btn.Enabled Then
            '        btn.ImageUrl = "~/Images/Icons/pdf_disabled.png" ' opcional, un ícono apagado
            '    End If
            'End If
        End If
    End Sub

    Protected Sub cmdAgregarLiquidaciones_Click(sender As Object, e As EventArgs) Handles cmdAgregarLiquidaciones.Click

        ' *************************************************************************************************
        ' PASO 1: Obtener filtros y realizar validaciones preliminares
        ' *************************************************************************************************

        Dim anioDesde As Integer = 0, mesDesde As Integer = 0
        Dim anioHasta As Integer = 0, mesHasta As Integer = 0

        ' 1a. Validación de Parseo de Fechas
        If Not Integer.TryParse(DropDownListAnio.SelectedValue, anioDesde) OrElse Not Integer.TryParse(DropDownListMesDesde.SelectedValue, mesDesde) OrElse
       Not Integer.TryParse(DropDownListAnioHasta.SelectedValue, anioHasta) OrElse Not Integer.TryParse(DropDownListMesHasta.SelectedValue, mesHasta) Then

            labelMessageLiquidaciones.Text = "Error: Los valores de Año/Mes seleccionados no son válidos."
            Exit Sub
        End If

        Dim caminanteFiltro As String = hideCaminante.Value.Trim()
        Dim psrFiltro As String = hidePSR.Value.Trim()
        If psrFiltro = "Todos" Then
            psrFiltro = ""
        End If
        labelMessageLiquidaciones.Text = ""

        ' 1b. Validación de Caminante (Obligatorio)
        If String.IsNullOrEmpty(caminanteFiltro) Then
            labelMessageLiquidaciones.Text = "Debe seleccionar un Caminante para generar liquidaciones."
            Exit Sub
        End If

        ' 1c. Validación de Secuencia de Período
        If anioDesde > anioHasta OrElse (anioDesde = anioHasta AndAlso mesDesde > mesHasta) Then
            labelMessageLiquidaciones.Text = "El período 'Desde' no puede ser posterior al período 'Hasta'. Por favor, corrija las fechas."
            Exit Sub
        End If

        ' Preparación de datos de período
        Dim fechaDesde As New DateTime(anioDesde, mesDesde, 1)
        Dim ultimoDiaMesHasta As Integer = DateTime.DaysInMonth(anioHasta, mesHasta)
        Dim fechaHasta As New DateTime(anioHasta, mesHasta, ultimoDiaMesHasta)

        ' Formatos para el código único
        Dim MesDesdeStr As String = mesDesde.ToString().PadLeft(2, "0")
        Dim MesHastaStr As String = mesHasta.ToString().PadLeft(2, "0")
        Dim AnioDesdeStr As String = anioDesde.ToString()
        Dim AnioHastaStr As String = anioHasta.ToString()

        ' Formatos para la plantilla DOCX
        Dim FechaDesdePlantilla As String = fechaDesde.ToString("dd/MM/yyyy")
        Dim FechaHastaPlantilla As String = fechaHasta.ToString("dd/MM/yyyy")

        ' *************************************************************************************************
        ' PASO 2: Verificar Existencia de Liquidaciones (cualquier estado) para el Período/Filtro
        ' *************************************************************************************************

        Dim dtExistingLiquidations As New DataTable()

        Try
            ' Consulta para buscar CUALQUIER liquidación para el CAMINANTE y PERÍODO
            Dim selectExistingCommand As New StringBuilder()
            selectExistingCommand.Append("SELECT L.idLiquidacion, L.Liquidacion, C.NombrePSR, C.Contrato, L.FechaLiquidacion ")
            selectExistingCommand.Append("FROM Liquidaciones L INNER JOIN Contratos C ON L.idContrato = C.idContrato ")
            selectExistingCommand.Append("WHERE C.Caminante = @Caminante ")

            ' *** CORRECCIÓN CRÍTICA AQUÍ ***
            ' Lógica de solapamiento (overlap) para verificar si CUALQUIER liquidación existente
            ' cubre una parte del período solicitado. (La liquidación existente empieza antes de que el
            ' período termine, Y la liquidación existente termina después de que el período empiece).
            selectExistingCommand.Append("AND L.FechaDesde <= @PeriodoHasta AND L.FechaHasta >= @PeriodoDesde ")

            If Not String.IsNullOrEmpty(psrFiltro) Then
                ' Si hay filtro PSR, restringimos la búsqueda de existencia.
                selectExistingCommand.Append(" AND C.CodigoPSR = @PSR")
            End If

            SqlDataSourceSeleccion1.SelectCommand = selectExistingCommand.ToString()
            SqlDataSourceSeleccion1.SelectParameters.Clear()
            SqlDataSourceSeleccion1.SelectParameters.Add("Caminante", caminanteFiltro)
            SqlDataSourceSeleccion1.SelectParameters.Add("PeriodoDesde", fechaDesde.ToString("yyyy-MM-dd"))
            SqlDataSourceSeleccion1.SelectParameters.Add("PeriodoHasta", fechaHasta.ToString("yyyy-MM-dd"))
            If Not String.IsNullOrEmpty(psrFiltro) Then
                SqlDataSourceSeleccion1.SelectParameters.Add("PSR", psrFiltro)
            End If

            Dim dvExisting As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            dtExistingLiquidations = dvExisting.Table

        Catch ex As Exception
            labelMessageLiquidaciones.Text = $"Error al verificar liquidaciones existentes: {ex.Message}"
            Exit Sub
        End Try

        ' -------------------------------------------------------------------------------------------------
        ' CONDICIONAL: ¿Se debe generar o solo mostrar las existentes? (Requisito 2)
        ' -------------------------------------------------------------------------------------------------

        ' LISTA PARA ACUMULAR LOS BYTES DE CADA PDF INDIVIDUAL GENERADO (SOLUCIONA EL ERROR DE DECLARACIÓN)
        Dim generatedPdfBytes As New List(Of Byte())()

        Dim generatedPdfs As New List(Of String)() ' Se usará solo para el nombre del archivo final
        Dim htmlMessage As New System.Text.StringBuilder()

        If dtExistingLiquidations.Rows.Count > 0 Then
            ' Caso 1: ¡Ya existen liquidaciones! Se advierte y se omite la generación.
            htmlMessage.Append("<p style='color:orange;'><strong>ADVERTENCIA:</strong> Ya existen liquidaciones para el período. No se generarán nuevos documentos.</p>")

        Else
            ' Caso 2: No existen liquidaciones. Proceder con la generación.

            Dim dtPSRsToProcess As New DataTable()

            ' 2a. Determinar lista de PSRs a procesar
            If Not String.IsNullOrEmpty(psrFiltro) Then
                dtPSRsToProcess.Columns.Add("CodigoPSR", GetType(String))
                dtPSRsToProcess.Rows.Add(psrFiltro)
            Else
                Try
                    ' Iterar sobre TODOS los PSRs Activos del Caminante
                    SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT T1.CodigoPSR FROM Contratos T1 INNER JOIN PSR T2 ON T1.CodigoPSR = T2.CodigoPSR WHERE T1.Caminante = @Caminante AND T1.CodigoPSR IS NOT NULL AND T2.Activo = 1 ORDER BY T1.CodigoPSR"
                    SqlDataSourceSeleccion.SelectParameters.Clear()
                    SqlDataSourceSeleccion.SelectParameters.Add("Caminante", caminanteFiltro)

                    Dim dvPSRs As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    dtPSRsToProcess = dvPSRs.Table

                    If dtPSRsToProcess.Rows.Count = 0 Then
                        labelMessageLiquidaciones.Text = "El Caminante seleccionado no tiene PSRs con contratos asociados en el sistema."
                        Exit Sub
                    End If

                Catch ex As Exception
                    labelMessageLiquidaciones.Text = "Error al consultar la lista de PSRs del Caminante: " & ex.Message
                    Exit Sub
                End Try
            End If

            ' 2b. Bucle principal por PSR (uno o varios)
            For Each drPSR As DataRow In dtPSRsToProcess.Rows
                Dim psrCode As String = drPSR("CodigoPSR").ToString().Trim()

                ' *************************************************************************************************
                ' 3a. Obtener TODOS los Contratos Relevantes para el PSR (Incluyendo cambios de NombrePSR)
                ' *************************************************************************************************
                Dim dtContratos As New DataTable()
                Try
                    ' Seleccionamos TODOS los contratos del mismo CodigoPSR y Caminante.
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idContrato, Contrato, NombrePSR FROM Contratos WHERE CodigoPSR = @PSR AND Caminante = @Caminante ORDER BY FechaContrato DESC"
                    SqlDataSourceSeleccion.SelectParameters.Clear()
                    SqlDataSourceSeleccion.SelectParameters.Add("PSR", psrCode)
                    SqlDataSourceSeleccion.SelectParameters.Add("Caminante", caminanteFiltro)

                    Dim dvContratos As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    dtContratos = dvContratos.Table

                Catch ex As Exception
                    htmlMessage.AppendFormat("<li><span style='color:red;'>ERROR:</span> Error al consultar contratos para PSR <b>{0}</b>: {1}</li>", psrCode, ex.Message)
                    Continue For
                End Try

                ' 3b. Iterar por CADA Contrato y Generar Liquidación
                For Each drContrato As DataRow In dtContratos.Rows
                    Dim idContrato As Integer = CInt(drContrato("idContrato"))
                    Dim ContratoNro As String = drContrato("Contrato").ToString().Trim()
                    Dim NombrePSR As String = drContrato("NombrePSR").ToString().Trim()
                    Dim NombrePSRCompleto As String = psrCode & " - " & NombrePSR ' Formato para la plantilla

                    ' Generar el código de liquidación: Contrato + mesdesde + añodesde + meshasta + añohasta
                    Dim LiquidacionCode As String = ContratoNro & MesDesdeStr & AnioDesdeStr & MesHastaStr & AnioHastaStr

                    ' 1. Comprobar si existe una Liquidación para este Contrato/Período (LÓGICA DE OVERLAP)
                    SqlDataSourceSeleccion1.SelectCommand = "SELECT Liquidacion FROM Liquidaciones WHERE idContrato = @idContrato AND (FechaDesde <= @PeriodoHasta AND FechaHasta >= @PeriodoDesde)"
                    SqlDataSourceSeleccion1.SelectParameters.Clear()
                    SqlDataSourceSeleccion1.SelectParameters.Add("idContrato", idContrato)
                    SqlDataSourceSeleccion1.SelectParameters.Add("PeriodoDesde", fechaDesde.ToString("yyyy-MM-dd"))
                    SqlDataSourceSeleccion1.SelectParameters.Add("PeriodoHasta", fechaHasta.ToString("yyyy-MM-dd"))

                    If CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView).Table.Rows.Count > 0 Then
                        Continue For
                    End If

                    ' 2. Consultar datos de comisión para el Contrato/Período (usando CodigoPSR y NombrePSR)
                    Dim dtLiquidacion As New DataTable()
                    Try
                        ' *** CONSULTA ACTUALIZADA PARA VISTA_SELLOUTPSRCOMPRAS con ANIO y MES ***
                        Dim selectCommand As String = "SELECT T1.Anio, T1.Mes, MesAnio AS Periodo, SUM(ComprasBrutas) AS BRUTAS, SUM(ComprasNetas) AS NETAS, SUM(Comision) AS COMISION
                                FROM Vista_SelloutPSRCompras T1
                                WHERE 
                                    -- Rango de Fecha de INICIO (T1.Anio y T1.Mes son VARCHAR, se convierten a INT)
                                    (CAST(T1.Anio AS INT) * 100 + CAST(T1.Mes AS INT)) 
                                    >= 
                                    (CAST(@AnioDesde AS INT) * 100 + CAST(@MesDesde AS INT))     
                                    AND    
                                    -- Rango de Fecha de FIN (T1.Anio y T1.Mes son VARCHAR, se convierten a INT)
                                    (CAST(T1.Anio AS INT) * 100 + CAST(T1.Mes AS INT)) 
                                    <= 
                                    (CAST(@AnioHasta AS INT) * 100 + CAST(@MesHasta AS INT))
                                    -- Filtros de Identificación (usando parámetros)
                                    AND T1.CodigoPSR = @CodigoPSR 
                                    AND UPPER(T1.NombrePSR) = UPPER(@NombrePSR) 
                                GROUP BY T1.Anio, T1.Mes, T1.MesAnio 
                                ORDER BY T1.Anio, T1.Mes"

                        SqlDataSourceSeleccion.SelectCommand = selectCommand
                        SqlDataSourceSeleccion.SelectParameters.Clear()
                        SqlDataSourceSeleccion.SelectParameters.Add("AnioDesde", AnioDesdeStr)
                        SqlDataSourceSeleccion.SelectParameters.Add("AnioHasta", AnioHastaStr)
                        SqlDataSourceSeleccion.SelectParameters.Add("Mes Desde", MesDesdeStr)
                        SqlDataSourceSeleccion.SelectParameters.Add("Mes Hasta", MesHastaStr)
                        SqlDataSourceSeleccion.SelectParameters.Add("CodigoPSR", psrCode)
                        SqlDataSourceSeleccion.SelectParameters.Add("NombrePSR", NombrePSR)

                        Dim dvLiquidacionDetalle As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        dtLiquidacion = dvLiquidacionDetalle.Table

                        If dtLiquidacion.Rows.Count = 0 Then
                            htmlMessage.AppendFormat("<h5>Procesando PSR: {0}</h5>", psrCode)
                            htmlMessage.AppendFormat("<li><span style='color:blue;'>INFO:</span> Contrato <b>{0}</b> ({1}): No se encontraron datos de comisiones para el período. Se omite la generación.</li>", ContratoNro, NombrePSR)
                            Continue For
                        End If

                    Catch ex As Exception
                        htmlMessage.AppendFormat("<h5>Procesando PSR: {0}</h5>", psrCode)
                        htmlMessage.AppendFormat("<li><span style='color:red;'>ERROR:</span> Contrato <b>{0}</b>: Error al consultar datos de liquidación: {1}</li>", ContratoNro, ex.Message)
                        Continue For
                    End Try

                    ' -------------------------------------------------------------------------------------------------
                    ' PASO 6: Guardar Registro en Base de Datos (Encabezado) y obtener el ID
                    ' -------------------------------------------------------------------------------------------------
                    Dim idLiquidacion As Integer = 0
                    Try
                        ' 6a. Guardar Encabezado (idLiquidacion es IDENTITY/Autoincremental)
                        ' La tabla Liquidaciones debe tener idLiquidacion como clave IDENTITY.
                        ' NO incluimos idLiquidacion en la lista de columnas.
                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO Liquidaciones (Liquidacion, FechaDesde, FechaHasta, idContrato, FechaLiquidacion, UsuarioLiquidacion) " &
                                                         "VALUES (@Liquidacion, @FechaDesde, @FechaHasta, @idContrato, GETDATE(), @Usuario)"

                        SqlDataSourceSeleccion1.InsertParameters.Clear()
                        SqlDataSourceSeleccion1.InsertParameters.Add("Liquidacion", LiquidacionCode)
                        SqlDataSourceSeleccion1.InsertParameters.Add("FechaDesde", fechaDesde.ToString("yyyy-MM-dd"))
                        SqlDataSourceSeleccion1.InsertParameters.Add("FechaHasta", fechaHasta.ToString("yyyy-MM-dd"))
                        SqlDataSourceSeleccion1.InsertParameters.Add("idContrato", idContrato)
                        SqlDataSourceSeleccion1.InsertParameters.Add("Usuario", Membership.GetUser.ToString())

                        SqlDataSourceSeleccion1.Insert()

                        ' 6b. Obtener el ID generado buscando por el código único (LiquidacionCode)
                        SqlDataSourceSeleccion1.SelectCommand = "SELECT idLiquidacion FROM Liquidaciones WHERE Liquidacion = @LiquidacionCode"
                        SqlDataSourceSeleccion1.SelectParameters.Clear() ' Limpiamos por seguridad
                        SqlDataSourceSeleccion1.SelectParameters.Add("LiquidacionCode", LiquidacionCode) ' Usamos LiquidacionCode como parámetro

                        Dim dvLiquidacionID As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)

                        ' Recuperamos el ID de la primera columna (índice 0)
                        If dvLiquidacionID.Table.Rows.Count > 0 AndAlso dvLiquidacionID.Table.Rows(0)(0) IsNot DBNull.Value Then
                            idLiquidacion = CInt(dvLiquidacionID.Table.Rows(0)(0))
                        Else
                            Throw New Exception("No se pudo recuperar el ID de la liquidación insertada usando LiquidacionCode.")
                        End If

                    Catch ex As Exception
                        htmlMessage.AppendFormat("<li><span style='color:red;'>ERROR DE DB:</span> Contrato <b>{0}</b>: No se pudo registrar el Encabezado para Liquidación N° <b>{1}</b>. {2}</li>", ContratoNro, LiquidacionCode, ex.Message)
                        Continue For ' Continuar al siguiente contrato/PSR
                    End Try

                    ' -------------------------------------------------------------------------------------------------
                    ' PASO 6B: Guardar Líneas de Detalle en LiquidacionesLineas (Nuevo Requisito)
                    ' -------------------------------------------------------------------------------------------------
                    Try
                        For Each drLine As DataRow In dtLiquidacion.Rows
                            ' Extraemos los valores como Integer/Decimal de forma explícita
                            Dim anioInt As Integer = CInt(drLine("Anio")) ' Nuevo
                            Dim mesInt As Integer = CInt(drLine("Mes"))   ' Nuevo
                            Dim comprasBrutasDec As Decimal = CDec(drLine("BRUTAS"))
                            Dim comprasNetasDec As Decimal = CDec(drLine("NETAS"))
                            Dim comisionDec As Decimal = CDec(drLine("COMISION"))

                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO LiquidacionesLineas (idLiquidacion, Periodo, ComprasBrutas, ComprasNetas, Comision, Anio, Mes) " &
                                                             "VALUES (@idLiquidacion, @Periodo, @ComprasBrutas, @ComprasNetas, @Comision, @Anio, @Mes)"

                            SqlDataSourceSeleccion1.InsertParameters.Clear()

                            ' Parámetros de tipo String/Integer no presentan problemas
                            SqlDataSourceSeleccion1.InsertParameters.Add("idLiquidacion", idLiquidacion)
                            SqlDataSourceSeleccion1.InsertParameters.Add("Periodo", drLine("Periodo").ToString())

                            ' Parámetros Decimales
                            SqlDataSourceSeleccion1.InsertParameters.Add("ComprasBrutas", comprasBrutasDec)
                            SqlDataSourceSeleccion1.InsertParameters("ComprasBrutas").Type = TypeCode.Decimal

                            ' ComprasNetas
                            SqlDataSourceSeleccion1.InsertParameters.Add("ComprasNetas", comprasNetasDec)
                            SqlDataSourceSeleccion1.InsertParameters("ComprasNetas").Type = TypeCode.Decimal

                            ' Comision
                            SqlDataSourceSeleccion1.InsertParameters.Add("Comision", comisionDec)
                            SqlDataSourceSeleccion1.InsertParameters("Comision").Type = TypeCode.Decimal

                            ' Nuevos Parámetros Anio y Mes
                            SqlDataSourceSeleccion1.InsertParameters.Add("Anio", anioInt)
                            SqlDataSourceSeleccion1.InsertParameters("Anio").Type = TypeCode.Int32

                            SqlDataSourceSeleccion1.InsertParameters.Add("Mes", mesInt)
                            SqlDataSourceSeleccion1.InsertParameters("Mes").Type = TypeCode.Int32

                            SqlDataSourceSeleccion1.Insert()
                        Next
                    Catch ex As Exception
                        htmlMessage.AppendFormat("<li><span style='color:red;'>ERROR DE DB:</span> Contrato <b>{0}</b>: No se pudieron registrar las líneas de detalle para Liquidación N° <b>{1}</b>. {2}</li>", ContratoNro, LiquidacionCode, ex.Message)
                        ' Nota: En un entorno de producción, aquí se requeriría una lógica de ROLLBACK
                        ' para eliminar el encabezado de Liquidaciones insertado en el paso anterior.
                    End Try


                    ' -------------------------------------------------------------------------------------------------
                    ' PASO 4 & 5: Generación de Documento Word y Conversión a PDF (Simulación)
                    ' -------------------------------------------------------------------------------------------------

                    Try
                        ' LLAMAMOS A LA FUNCIÓN DE AYUDA Y ACUMULAMOS LOS BYTES DEL PDF
                        Dim pdfBytes As Byte() = GenerarDocumentoPDF(idLiquidacion, LiquidacionCode, caminanteFiltro, NombrePSRCompleto, FechaDesdePlantilla, FechaHastaPlantilla)

                        If pdfBytes IsNot Nothing AndAlso pdfBytes.Length > 0 Then
                            generatedPdfBytes.Add(pdfBytes)
                        Else
                            Throw New Exception("La función GenerarDocumentoPDF devolvió un PDF vacío.")
                        End If

                    Catch ex As Exception
                        htmlMessage.AppendFormat("<li><span style='color:red;'>ERROR DE DOCUMENTO:</span> Contrato <b>{0}</b>: Error al generar documento PDF: {1}</li>", ContratoNro, ex.Message)
                        Continue For
                    End Try

                Next ' Fin del bucle por Contrato

            Next ' Fin del bucle por PSR

        End If ' Fin del condicional de generación/existencia

        ' *************************************************************************************************
        ' PASO 7: UNIÓN DE PDFs, GUARDADO Y MUESTRA DE RESULTADOS
        ' *************************************************************************************************

        Dim finalMergedFileName As String = String.Empty

        If generatedPdfBytes.Count > 0 Then
            htmlMessage.AppendFormat("<h5>Iniciando la unión de {0} documentos...</h5>", generatedPdfBytes.Count)

            Dim mergedPdfBytes As Byte() = Nothing
            Try
                Using msMerged As New MemoryStream()
                    Using docMerged As New iTextSharp.text.Document()
                        Using copy As New PdfCopy(docMerged, msMerged)
                            docMerged.Open()
                            For Each pdfBytes As Byte() In generatedPdfBytes
                                Using reader As New PdfReader(pdfBytes)
                                    copy.AddDocument(reader)
                                End Using
                            Next
                            docMerged.Close()
                        End Using
                    End Using
                    mergedPdfBytes = msMerged.ToArray()
                End Using

                ' Guardar el PDF unificado en un archivo temporal
                finalMergedFileName = $"Liquidaciones_{caminanteFiltro}_{AnioDesdeStr}{MesDesdeStr}_{AnioHastaStr}{MesHastaStr}.pdf"
                Dim tempFolder As String = Server.MapPath("~/Temp/")
                If Not Directory.Exists(tempFolder) Then Directory.CreateDirectory(tempFolder)

                Dim tempPdfPath As String = Path.Combine(tempFolder, finalMergedFileName)
                File.WriteAllBytes(tempPdfPath, mergedPdfBytes)

                generatedPdfs.Add(finalMergedFileName) ' Lista ahora solo tiene el archivo único

            Catch ex As Exception
                htmlMessage.AppendFormat("<p style='color:red;'><strong>ERROR FATAL:</strong> Error al unir o guardar los PDFs: {0}</p>", ex.Message)
            End Try

        End If

        ' 7a. Mostrar Resumen
        labelMessageLiquidaciones.Text = htmlMessage.ToString()

        ' 7b. Recargar la grilla con las liquidaciones generadas o existentes usando RefrescarConsulta()
        Dim whereClause As New StringBuilder()

        whereClause.AppendFormat("Caminante = '{0}'", caminanteFiltro.Replace("'", "''"))

        ' Filtro de overlap para la grilla
        whereClause.AppendFormat(" AND FechaDesde <= '{0}'", fechaHasta.ToString("yyyy-MM-dd"))
        whereClause.AppendFormat(" AND FechaHasta >= '{0}'", fechaDesde.ToString("yyyy-MM-dd"))

        If Not String.IsNullOrEmpty(psrFiltro) Then
            whereClause.AppendFormat(" AND CodigoPSR = '{0}'", psrFiltro.Replace("'", "''"))
        End If

        RefrescarConsulta(htmlMessage.ToString(), whereClause.ToString())

        ' 7c. Abrir el PDF unificado en una nueva pestaña del navegador.
        If generatedPdfs.Count = 1 Then
            Dim script As New System.Text.StringBuilder()
            ' Resuelve la URL del PDF.
            Dim pdfUrl As String = ResolveUrl("~/Temp/" & generatedPdfs(0))
            ' Abre el PDF unificado.
            script.AppendFormat("window.open('{0}', '_blank');", pdfUrl)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenMergedPDF", script.ToString(), True)
        End If

    End Sub

    ' =================================================================================================
    ' FUNCIÓN DE AYUDA: Genera el PDF individual y retorna el array de bytes
    ' =================================================================================================
    Private Function GenerarDocumentoPDF(ByVal idLiquidacion As Integer, ByVal LiquidacionCode As String, ByVal Caminante As String, ByVal NombrePSRCompleto As String, ByVal FechaDesdeStr As String, ByVal FechaHastaStr As String) As Byte()

        Dim plantilla As String = Server.MapPath("~/Plantillas/Liquidacion_PSR.docx")

        ' Cargar plantilla Word y reemplazar campos (Spire.Doc)
        Dim doc As New Spire.Doc.Document()
        doc.LoadFromFile(plantilla)

        ' Reemplazo de placeholders de encabezado
        doc.Replace("{{DESDE}}", FechaDesdeStr, False, True)
        doc.Replace("{{HASTA}}", FechaHastaStr, False, True)
        doc.Replace("{{CAMINANTE}}", Caminante, False, True)
        doc.Replace("{{PSR}}", NombrePSRCompleto, False, True)

        ' --- Traer datos de detalle desde BD (LiquidacionesLineas) ---
        Dim dt As New DataTable()

        Try
            Dim selectCommand As String = "SELECT Periodo, ComprasBrutas, ComprasNetas, Comision " &
                                     "FROM LiquidacionesLineas " &
                                     "WHERE idLiquidacion=@id " &
                                     "ORDER BY Anio, Mes"

            SqlDataSourceSeleccion1.SelectCommand = selectCommand ' Reutilizo el SelectDataSourceSeleccion1
            SqlDataSourceSeleccion1.SelectParameters.Clear()
            SqlDataSourceSeleccion1.SelectParameters.Add("id", System.Data.DbType.Int32, idLiquidacion.ToString())

            Dim dv As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            dt = dv.ToTable()
        Catch ex As Exception
            ' En un caso real, aquí podrías loguear el error y devolver Nothing o lanzar una excepción más específica.
            Throw New Exception($"Error al consultar LiquidacionesLineas para ID {idLiquidacion}: {ex.Message}")
        End Try

        ' 4. Buscar la tabla que contiene los placeholders {{PERIODO}}, {{BRUTAS}}, {{NETAS}}, {{COMISION}}
        Dim tabla As Spire.Doc.Table = Nothing
        For Each section As Spire.Doc.Section In doc.Sections
            For Each t As Spire.Doc.Table In section.Tables
                ' CORRECCIÓN CLAVE: Buscar el placeholder en la Fila 1 (índice 1)
                If t.Rows.Count > 1 AndAlso t.Rows(1).Cells.Count > 0 Then
                    ' Verificar que la primera celda de la segunda fila contiene {{PERIODO}}
                    If t.Rows(1).Cells(0).Paragraphs(0).Text.Contains("{{PERIODO}}") Then
                        tabla = t
                        Exit For
                    End If
                End If
            Next
            If Not tabla Is Nothing Then Exit For
        Next

        If tabla Is Nothing Then
            Throw New Exception("No se encontró la tabla con los placeholders en la plantilla.")
        End If

        ' 5. Tomar la fila de placeholders como plantilla
        Dim filaPlantilla As Spire.Doc.TableRow = tabla.Rows(1) ' La fila plantilla es la segunda (índice 1)

        ' 6. Recorrer resultados de la consulta y clonar la fila
        For Each dr As DataRow In dt.Rows
            Dim nuevaFila As Spire.Doc.TableRow = filaPlantilla.Clone()

            For Each cell As TableCell In nuevaFila.Cells
                For Each para As Spire.Doc.Documents.Paragraph In cell.Paragraphs
                    ' Los valores numéricos se formatean con 2 decimales
                    para.Text = para.Text.Replace("{{PERIODO}}", dr("Periodo").ToString())
                    para.Text = para.Text.Replace("{{BRUTAS}}", String.Format("{0:N2}", dr("ComprasBrutas")))
                    para.Text = para.Text.Replace("{{NETAS}}", String.Format("{0:N2}", dr("ComprasNetas")))
                    para.Text = para.Text.Replace("{{COMISION}}", String.Format("{0:N2}", dr("Comision")))
                Next
            Next

            tabla.Rows.Add(nuevaFila)
        Next

        ' 7. Eliminar la fila de placeholders original
        tabla.Rows.Remove(filaPlantilla)

        ' 8. Guardar el documento de Word modificado en un MemoryStream como PDF (PDF BASE)
        Dim msPdfBase As New MemoryStream()
        doc.SaveToStream(msPdfBase, FileFormat.PDF)

        ' 9. Estampado de Código de Barras (iTextSharp)
        Dim msStamped As New MemoryStream()

        Using reader As New PdfReader(msPdfBase.ToArray())
            Using stamper As New PdfStamper(reader, msStamped)
                Dim cb As PdfContentByte = stamper.GetOverContent(1) ' En la primera página

                ' Configuración del código de barras
                Dim barcode As New Barcode128()
                barcode.Code = LiquidacionCode
                barcode.BarHeight = 30
                barcode.X = 1.0F

                Dim imgBar As iTextSharp.text.Image = barcode.CreateImageWithBarcode(cb, Nothing, Nothing)

                ' Medidas y Posición
                Dim pageSize As Rectangle = reader.GetPageSize(1)
                Dim margenSuperior As Single = 14.17F  ' 0,5 cm
                Dim margenDerecho As Single = 70.88F  ' 2,5 cm
                Dim posX As Single = pageSize.Width - imgBar.ScaledWidth - margenDerecho
                Dim posY As Single = pageSize.Height - margenSuperior - imgBar.ScaledHeight

                imgBar.SetAbsolutePosition(posX, posY)
                cb.AddImage(imgBar)
            End Using
        End Using

        Return msStamped.ToArray()

    End Function

    Private Sub ActualizarLiquidacion(idLiquidacion As Integer, numeroLiquidacion As Long)
        ' 1. Establecer el comando UPDATE con parámetros.
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Liquidaciones SET Liquidacion=@numeroLiquidacion, FechaLiquidacion=@fechaActual, Estado='Creado' WHERE idLiquidacion=@idLiquidacion"

        ' 2. Limpiar los parámetros existentes.
        SqlDataSourceSeleccion.UpdateParameters.Clear()

        ' 3. Añadir el parámetro @numeroLiquidacion.
        ' En SQL Server, bigint corresponde a TypeCode.Int64.
        SqlDataSourceSeleccion.UpdateParameters.Add("numeroLiquidacion", TypeCode.Int64, numeroLiquidacion.ToString())

        ' 4. Añadir el parámetro @fechaActual con la fecha actual.
        ' La fecha actual se obtiene con DateTime.Now.Date y se pasa como una cadena.
        SqlDataSourceSeleccion.UpdateParameters.Add("fechaActual", TypeCode.DateTime, DateTime.Now.Date.ToString("yyyy-MM-dd"))

        ' 5. Añadir el parámetro @idLiquidacion.
        ' El tipo de dato para el ID es Integer, que corresponde a TypeCode.Int32.
        SqlDataSourceSeleccion.UpdateParameters.Add("idLiquidacion", TypeCode.Int32, idLiquidacion.ToString())

        ' 6. Ejecutar la operación de actualización.
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub GridViewDatosLiquidaciones_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GridViewDatosLiquidaciones.RowCommand
        If e.CommandName = "GenerarLiquidacion" Then
            Dim idLiquidacion As Integer = Convert.ToInt32(e.CommandArgument)

            ' Buscar los datos de esa fila desde el GridView
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim Liquidacion As String = HttpUtility.HtmlDecode(row.Cells(3).Text)
            Dim fechadesde As String = HttpUtility.HtmlDecode(row.Cells(4).Text)
            Dim fechahasta As String = HttpUtility.HtmlDecode(row.Cells(5).Text)
            Dim caminante As String = HttpUtility.HtmlDecode(row.Cells(15).Text)
            Dim psr As String = HttpUtility.HtmlDecode(row.Cells(2).Text) + " - " + HttpUtility.HtmlDecode(row.Cells(9).Text)

            ' Cargar plantilla Word y reemplazar campos
            Dim plantilla As String = Server.MapPath("~/Plantillas/Liquidacion_PSR.docx")
            Dim tempFolder As String = Server.MapPath("~/Temp/")
            If Not Directory.Exists(tempFolder) Then Directory.CreateDirectory(tempFolder)

            Dim doc As New Spire.Doc.Document()
            doc.LoadFromFile(plantilla)
            doc.Replace("{{DESDE}}", fechadesde, False, True)
            doc.Replace("{{HASTA}}", fechahasta, False, True)
            doc.Replace("{{CAMINANTE}}", caminante, False, True)
            doc.Replace("{{PSR}}", psr, False, True)

            ' --- Traer datos de detalle desde BD ---
            Dim dt As New DataTable()

            ' 1. Preparar consulta en SqlDataSource
            Dim selectCommand As String = "SELECT Periodo, ComprasBrutas, ComprasNetas, Comision 
                                 FROM LiquidacionesLineas 
                                 WHERE idLiquidacion=@id 
                                 ORDER BY Anio, Mes"

            SqlDataSourceSeleccion.SelectCommand = selectCommand
            SqlDataSourceSeleccion.SelectParameters.Clear()
            SqlDataSourceSeleccion.SelectParameters.Add("id", System.Data.DbType.Int32, idLiquidacion.ToString())

            ' 2. Ejecutar consulta y obtener DataView
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            dt = dv.ToTable()

            ' 4. Buscar la tabla que contiene los placeholders {{PERIODO}}, {{BRUTAS}}, {{NETAS}}, {{COMISION}}
            Dim tabla As Spire.Doc.Table = Nothing
            For Each section As Spire.Doc.Section In doc.Sections
                For Each t As Spire.Doc.Table In section.Tables
                    ' CORRECCIÓN CLAVE: Buscar el placeholder en la Fila 1 (índice 1)
                    If t.Rows.Count > 1 AndAlso t.Rows(1).Cells.Count > 0 Then
                        ' Verificar que la primera celda de la segunda fila contiene {{PERIODO}}
                        If t.Rows(1).Cells(0).Paragraphs(0).Text.Contains("{{PERIODO}}") Then
                            tabla = t
                            Exit For
                        End If
                    End If
                Next
                If Not tabla Is Nothing Then Exit For
            Next

            If tabla Is Nothing Then
                Throw New Exception("No se encontró la tabla con los placeholders en la plantilla.")
            End If

            ' 5. Tomar la fila de placeholders como plantilla
            Dim filaPlantilla As Spire.Doc.TableRow = tabla.Rows(1) ' La fila plantilla es la segunda (índice 1)

            ' 6. Recorrer resultados de la consulta y clonar la fila
            For Each dr As DataRow In dt.Rows
                Dim nuevaFila As Spire.Doc.TableRow = filaPlantilla.Clone()

                For Each cell As TableCell In nuevaFila.Cells
                    For Each para As Spire.Doc.Documents.Paragraph In cell.Paragraphs
                        para.Text = para.Text.Replace("{{PERIODO}}", dr("Periodo").ToString())
                        para.Text = para.Text.Replace("{{BRUTAS}}", String.Format("{0:N2}", dr("ComprasBrutas")))
                        para.Text = para.Text.Replace("{{NETAS}}", String.Format("{0:N2}", dr("ComprasNetas")))
                        para.Text = para.Text.Replace("{{COMISION}}", String.Format("{0:N2}", dr("Comision")))
                    Next
                Next

                tabla.Rows.Add(nuevaFila)
            Next

            ' 7. Eliminar la fila de placeholders original
            tabla.Rows.Remove(filaPlantilla)

            Dim msTemp As New MemoryStream()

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
                    barcode.Code = Liquidacion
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
            Dim tempPdfPath As String = Path.Combine(tempFolder, "Liquidacion_" & Liquidacion & ".pdf") ' Nombra el archivo para evitar conflictos
            File.WriteAllBytes(tempPdfPath, msStamped.ToArray())

            ' 5. Abrir el archivo PDF final en una nueva pestaña del navegador
            Dim pdfUrl As String = ResolveUrl("~/Temp/" & Path.GetFileName(tempPdfPath))
            Dim script As String = "window.open('" & pdfUrl & "', '_blank');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenPDFSingle", script, True)
        End If
    End Sub

    Protected Sub ExportToExcelUsingClosedXML(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Try
            If GridViewDatosLiquidaciones.Rows.Count = 0 Then
                labelMessageLiquidaciones.Text = "No hay datos para exportar."
                Return
            End If

            ' Intentar obtener los datos desde el SqlDataSource
            Dim dv As DataView = Nothing
            Try
                dv = CType(SqlDataSourceDatosLiquidaciones.Select(DataSourceSelectArguments.Empty), DataView)
            Catch
                dv = Nothing
            End Try

            Dim dt As DataTable = Nothing

            ' Si dv es Nothing (por ejemplo Select devuelve null), reconstruimos la tabla a partir del GridView
            If dv Is Nothing OrElse dv.Table Is Nothing Then
                dt = New DataTable()

                ' Intentar obtener nombres de columnas desde HeaderRow
                If GridViewDatosLiquidaciones.HeaderRow IsNot Nothing Then
                    For i As Integer = 0 To GridViewDatosLiquidaciones.HeaderRow.Cells.Count - 1
                        Dim rawHeader As String = GridViewDatosLiquidaciones.HeaderRow.Cells(i).Text
                        Dim headerText As String = HttpUtility.HtmlDecode(rawHeader).Trim()
                        headerText = System.Text.RegularExpressions.Regex.Replace(headerText, "\u00A0", "") ' quitar &nbsp;

                        ' Excluir la columna "Doc." (TemplateField) y "idLiquidacion"
                        If String.Equals(headerText, "Doc.", StringComparison.InvariantCultureIgnoreCase) OrElse String.Equals(headerText, "idLiquidacion", StringComparison.InvariantCultureIgnoreCase) Then
                            Continue For
                        End If

                        ' Asegurar nombre de columna válido y sin entidades HTML
                        Dim colName As String = If(String.IsNullOrWhiteSpace(headerText), "Col" & i.ToString(), headerText)

                        ' Evitar duplicados
                        Dim baseName As String = colName
                        Dim suffix As Integer = 1
                        While dt.Columns.Contains(colName)
                            colName = baseName & "_" & suffix.ToString()
                            suffix += 1
                        End While
                        dt.Columns.Add(colName, GetType(String))
                    Next

                    ' Poblar filas desde GridView
                    For Each gvr As GridViewRow In GridViewDatosLiquidaciones.Rows
                        Dim newRow As DataRow = dt.NewRow()
                        Dim targetCol As Integer = 0
                        For i As Integer = 0 To gvr.Cells.Count - 1
                            Dim rawHeader As String = GridViewDatosLiquidaciones.HeaderRow.Cells(i).Text
                            Dim headerText As String = HttpUtility.HtmlDecode(rawHeader).Trim()
                            headerText = System.Text.RegularExpressions.Regex.Replace(headerText, "\u00A0", "")
                            If String.Equals(headerText, "Doc.", StringComparison.InvariantCultureIgnoreCase) OrElse String.Equals(headerText, "idLiquidacion", StringComparison.InvariantCultureIgnoreCase) Then
                                Continue For
                            End If

                            Dim cellValue As String = String.Empty

                            ' Si la celda contiene controles, intentar extraer su texto (Label, Literal, LinkButton...)
                            If gvr.Cells(i).Controls.Count > 0 Then
                                For Each ctrl As Control In gvr.Cells(i).Controls
                                    If TypeOf ctrl Is LiteralControl Then
                                        cellValue &= CType(ctrl, LiteralControl).Text
                                    ElseIf TypeOf ctrl Is Label Then
                                        cellValue &= CType(ctrl, Label).Text
                                    ElseIf TypeOf ctrl Is LinkButton Then
                                        cellValue &= CType(ctrl, LinkButton).Text
                                    ElseIf TypeOf ctrl Is ImageButton Then
                                        ' Ignorar botones (ej. columna Doc.)
                                    Else
                                        cellValue &= ctrl.ToString()
                                    End If
                                Next
                            End If

                            If String.IsNullOrWhiteSpace(cellValue) Then
                                cellValue = HttpUtility.HtmlDecode(gvr.Cells(i).Text).Trim()
                            Else
                                cellValue = HttpUtility.HtmlDecode(cellValue).Trim()
                            End If

                            If targetCol < dt.Columns.Count Then
                                newRow(targetCol) = cellValue
                            End If
                            targetCol += 1
                        Next
                        dt.Rows.Add(newRow)
                    Next

                Else
                    ' Fallback: usar GridView.Columns cuando no existe HeaderRow
                    For Each field As DataControlField In GridViewDatosLiquidaciones.Columns
                        Dim headerText As String = HttpUtility.HtmlDecode(field.HeaderText).Trim()
                        If String.Equals(headerText, "Doc.", StringComparison.InvariantCultureIgnoreCase) OrElse String.Equals(headerText, "idLiquidacion", StringComparison.InvariantCultureIgnoreCase) Then
                            Continue For
                        End If
                        dt.Columns.Add(If(String.IsNullOrWhiteSpace(headerText), "Col" & dt.Columns.Count.ToString(), headerText), GetType(String))
                    Next

                    For Each gvr As GridViewRow In GridViewDatosLiquidaciones.Rows
                        Dim newRow As DataRow = dt.NewRow()
                        For i As Integer = 0 To Math.Min(gvr.Cells.Count, dt.Columns.Count) - 1
                            newRow(i) = HttpUtility.HtmlDecode(gvr.Cells(i).Text).Trim()
                        Next
                        dt.Rows.Add(newRow)
                    Next
                End If
            Else
                ' dv no es Nothing — usar una copia segura de la tabla
                dt = dv.Table.Copy()

                ' Eliminar columna idLiquidacion si existe (no queremos exportarla)
                If dt.Columns.Contains("idLiquidacion") Then
                    dt.Columns.Remove("idLiquidacion")
                End If
            End If

            If dt Is Nothing Then
                labelMessageLiquidaciones.Text = "No se pudieron obtener los datos para exportar."
                Return
            End If

            ' Crear workbook con ClosedXML
            Using wb As New XLWorkbook()
                Dim ws = wb.Worksheets.Add("Liquidaciones")

                ' Encabezados: mostrar "Liquidación" con acento y decodificar cualquier entidad HTML
                Dim colIndex As Integer = 1
                For Each col As DataColumn In dt.Columns
                    Dim displayName As String = HttpUtility.HtmlDecode(col.ColumnName)

                    If String.Equals(col.ColumnName, "Liquidacion", StringComparison.InvariantCultureIgnoreCase) Then
                        displayName = "Liquidación" ' Forzar acento correcto
                    End If

                    ws.Cell(1, colIndex).Value = displayName
                    ws.Cell(1, colIndex).Style.Font.Bold = True
                    colIndex += 1
                Next

                ' Filas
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

                ' Enviar archivo al cliente
                Using ms As New MemoryStream()
                    wb.SaveAs(ms)
                    Dim bytes = ms.ToArray()

                    Response.Clear()
                    Response.ClearHeaders()
                    Response.ClearContent()
                    Response.Buffer = True
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    Dim fileName = $"Liquidaciones_{DateTime.Now:yyyyMMdd}.xlsx"
                    Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}")
                    Response.AddHeader("Content-Length", bytes.Length.ToString())

                    Response.BinaryWrite(bytes)
                    Response.Flush()

                    HttpContext.Current.ApplicationInstance.CompleteRequest()
                End Using
            End Using

        Catch ex As Exception
            System.IO.File.AppendAllText("D:\WEB\logs\app_errors.txt", DateTime.Now.ToString() & " - ExportToExcelUsingClosedXML: " & ex.ToString() & Environment.NewLine)
            labelMessageLiquidaciones.Text = "Error al exportar. Consulte logs."
        End Try
    End Sub
End Class