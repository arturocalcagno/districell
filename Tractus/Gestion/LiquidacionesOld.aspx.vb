Imports System.IO

Public Class LiquidacionesOld
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Calculamos los años para los cuales hay ingresadas liquidaciones y los agregamos al dropdownlistanio
            SqlDataSourceSeleccion.SelectCommand = "SELECT Year(MAX(FechaHasta)) AS Anio FROM Liquidaciones " _
                                                & "UNION SELECT Year(MIN(FechaDesde)) AS Anio FROM Liquidaciones ORDER BY Anio DESC"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            DropDownListAnioLiquidaciones.Items.Clear()
            For Each dr As DataRow In dv.Table.Rows
                If dr("Anio").ToString = "" Then
                    ImgBBuscarLiquidaciones.Enabled = False
                    ImgBExportExcel.Enabled = False
                Else
                    DropDownListAnioLiquidaciones.Items.Add(dr("Anio").ToString)
                    ImgBBuscarLiquidaciones.Enabled = True
                    ImgBExportExcel.Enabled = True
                End If
            Next
            'Posicionamos los combos en el año y mes actuales
            DropDownListAnioLiquidaciones.SelectedValue = DropDownListAnioLiquidaciones.Items.IndexOf(DropDownListAnioLiquidaciones.Items.FindByValue(Today.Year.ToString))
            DropDownListMesLiquidaciones.SelectedValue = DropDownListMesLiquidaciones.Items.FindByValue(Today.Month).Value
        End If
    End Sub

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        If SubirArchivo() = False Then
            labelMessageResultado.Text = "Error, el encabezado no corresponde al tipo de Archivo seleccionado"
        End If
    End Sub

    Private Function SubirArchivo()
        Dim fileExtension As String = ""
        Dim Resultado As Boolean = False
        Dim archivo As String = ""
        Dim datoslinea() As String
        labelMessageResultado.Text = ""
        ImgBProcesar.Enabled = False
        Dim path As String = Server.MapPath("~/Gestion/ArchivosCSV/")
        Dim sr As StreamReader
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    fileExtension = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If fileExtension = ".csv" Then
                        'Significa que estoy importando datos entonces sigo
                        archivo = path + AFUploader.FileName
                        hidepath.Value = archivo
                        'Eliminamos los archivos en esa carpeta
                        For Each filepath As String In Directory.GetFiles(path)
                            File.Delete(filepath)
                        Next
                        AFUploader.PostedFile.SaveAs(archivo)
                        'Abro el archivo que se importó
                        sr = File.OpenText(archivo)
                        Dim line As String = ""
                        Dim x As Integer = 0
                        While sr.Peek() <> -1
                            datoslinea = sr.ReadLine.Split(";")
                            If datoslinea.Length > 1 Then
                                If (HttpUtility.HtmlDecode(datoslinea(0)).ToString <> "id_preliquidacion") Then
                                    'tenemos que cerrar y eliminar el archivo
                                    sr.Close()
                                    'Eliminamos los archivos en esa carpeta
                                    For Each filepath As String In Directory.GetFiles(path)
                                        File.Delete(filepath)
                                    Next
                                    Resultado = False
                                    Return Resultado
                                Else
                                    Exit While
                                End If
                            Else
                                sr.Close()
                            End If
                        End While
                        sr.Close()
                        AFUploader.ClearFileFromPersistedStore()
                        'Habilitamos entonces el procesamiento
                        ImgBProcesar.Enabled = True
                        labelMessageResultado.Text = "Archivo listo para Procesar manualmente o automáticamente a las 03:00"
                    Else
                        labelMessageResultado.Text = "Error, solamente se aceptan archivos .csv"
                    End If
                    Resultado = True
                    Return Resultado
                End If
            Catch ex As Exception
                labelMessageResultado.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function

    Private Function ImportarLiquidacion(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim Liquidacion As String = ""
        Dim fechaliquidacion As String = ""
        Dim desde As String = ""
        Dim hasta As String = ""
        Dim idLiquidacion As String = ""
        Dim id_sds As String = ""
        Dim NIM As String = ""
        Dim sds_parte1 As String = ""
        Dim sds_parte2 As String = ""
        Dim nro_cuenta As String = ""
        Dim preId_fec_activacion As String = ""
        Dim preId_item As String = ""
        Dim id_concepto As String = ""
        Dim con_descrip As String = ""
        Dim fechaventa As String = ""
        Dim sds_fec_venta As String = ""
        Dim id_cliente As String = ""
        Dim cli_ape As String = ""
        Dim cli_nom As String = ""
        Dim id_promocion_liquidacion As String = ""
        Dim id_abono_liquidacion As String = ""
        Dim id_promocion_sds As String = ""
        Dim id_abono_sds As String = ""
        Dim id_promocion_interna_sds As String = ""
        Dim id_vendedor As String = ""
        Dim vend_ape As String = ""
        Dim vend_nom As String = ""
        Dim cod_vendedor As String = ""
        Dim id_estado_activacion As String = ""
        Dim estado_activacion As String = ""
        Dim preId_penalizacion As String = ""
        Dim preId_importe_neto As String = ""
        Dim cantidad As String = ""
        Dim cod_sucursal As String = ""
        Dim cod_punto_venta As String = ""
        Dim cod_estado_legajo As String = ""
        Dim preliquidacion_proveedor_codigo As String = ""
        Dim preliquidacion_proveedor_descrip As String = ""
        Dim ns_equipo As String = ""
        Dim ns_simm As String = ""
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "Liquidacion, FechaDesde, FechaHasta"
        Dim campos1 As String = "idLiquidacion, id_sds, NIM, sds_parte1, sds_parte2, nro_cuenta, preId_fec_activacion, preId_item, id_concepto, con_descrip, sds_fec_venta"
        campos1 = campos1 + ", id_cliente, cli_ape, Rubro, cli_nom, id_promocion_liquidacion, id_promocion_sds, id_abono_sds, id_promocion_interna_sds"
        campos1 = campos1 + ", id_vendedor, vend_ape, vend_nom, cod_vendedor, id_estado_activacion, estado_activacion, preId_penalizacion, preId_importe_neto"
        campos1 = campos1 + ", cantidad, cod_sucursal, cod_punto_venta, cod_estado_legajo, preliquidacion_proveedor_codigo, preliquidacion_proveedor_descrip, ns_equipo, ns_simm"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            Dim y As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x = 0 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    If x = 1 Then
                        'Obtenemos los datos de la Liquidacion, los guardamos en la tabla Liquidaciones y buscamos el idLiquidacion
                        Liquidacion = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idLiquidacion FROM Liquidaciones WHERE Liquidacion = '" + Liquidacion + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            labelMessageResultado.Text = "La liquidación " + Liquidacion + " ya ha sido ingresada."
                            Return False
                        End If
                        fechaliquidacion = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                        desde = Mid(fechaliquidacion, 7, 4) + "-" + Mid(fechaliquidacion, 4, 2) + "-" + Mid(fechaliquidacion, 1, 2)
                        fechaliquidacion = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                        hasta = Mid(fechaliquidacion, 7, 4) + "-" + Mid(fechaliquidacion, 4, 2) + "-" + Mid(fechaliquidacion, 1, 2)
                        datos = " '" + Liquidacion + "', '" + desde + "', '" + hasta + "'"
                        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Liquidaciones (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        SqlDataSourceSeleccion.Insert()
                        'Obtenemos ahora el idLiquidacion
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idLiquidacion FROM Liquidaciones WHERE Liquidacion = '" + Liquidacion + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            idLiquidacion = dr("idLiquidacion").ToString
                        Next
                    End If
                    id_sds = HttpUtility.HtmlDecode(datoslinea(3)).ToString
                    NIM = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    sds_parte1 = HttpUtility.HtmlDecode(datoslinea(5)).ToString
                    sds_parte2 = HttpUtility.HtmlDecode(datoslinea(6)).ToString
                    nro_cuenta = HttpUtility.HtmlDecode(datoslinea(7)).ToString
                    preId_fec_activacion = HttpUtility.HtmlDecode(datoslinea(8)).ToString
                    preId_item = HttpUtility.HtmlDecode(datoslinea(9)).ToString
                    id_concepto = HttpUtility.HtmlDecode(datoslinea(10)).ToString
                    con_descrip = HttpUtility.HtmlDecode(datoslinea(11)).ToString
                    fechaventa = HttpUtility.HtmlDecode(datoslinea(12)).ToString
                    sds_fec_venta = Mid(fechaventa, 7, 4) + "-" + Mid(fechaventa, 4, 2) + "-" + Mid(fechaventa, 1, 2)
                    id_cliente = HttpUtility.HtmlDecode(datoslinea(13)).ToString
                    cli_ape = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                    cli_nom = HttpUtility.HtmlDecode(datoslinea(15)).ToString
                    id_promocion_liquidacion = HttpUtility.HtmlDecode(datoslinea(16)).ToString
                    id_promocion_sds = HttpUtility.HtmlDecode(datoslinea(17)).ToString
                    id_abono_sds = HttpUtility.HtmlDecode(datoslinea(18)).ToString
                    id_promocion_interna_sds = HttpUtility.HtmlDecode(datoslinea(19)).ToString
                    id_vendedor = HttpUtility.HtmlDecode(datoslinea(20)).ToString
                    vend_ape = HttpUtility.HtmlDecode(datoslinea(21)).ToString
                    vend_nom = HttpUtility.HtmlDecode(datoslinea(22)).ToString
                    cod_vendedor = HttpUtility.HtmlDecode(datoslinea(23)).ToString
                    id_estado_activacion = HttpUtility.HtmlDecode(datoslinea(24)).ToString
                    estado_activacion = HttpUtility.HtmlDecode(datoslinea(25)).ToString
                    preId_penalizacion = HttpUtility.HtmlDecode(datoslinea(26)).ToString
                    preId_importe_neto = HttpUtility.HtmlDecode(datoslinea(27)).ToString
                    cantidad = HttpUtility.HtmlDecode(datoslinea(28)).ToString
                    cod_sucursal = HttpUtility.HtmlDecode(datoslinea(29)).ToString
                    cod_punto_venta = HttpUtility.HtmlDecode(datoslinea(30)).ToString
                    cod_estado_legajo = HttpUtility.HtmlDecode(datoslinea(31)).ToString
                    preliquidacion_proveedor_codigo = HttpUtility.HtmlDecode(datoslinea(32)).ToString
                    preliquidacion_proveedor_descrip = HttpUtility.HtmlDecode(datoslinea(33)).ToString
                    ns_equipo = HttpUtility.HtmlDecode(datoslinea(34)).ToString
                    ns_simm = HttpUtility.HtmlDecode(datoslinea(35)).ToString
                    'Agregamos un nuevo Registro
                    datos = "'" + idLiquidacion + "', '" + id_sds + "', '" + NIM + "', '" + sds_parte1 + "', '" + sds_parte2 + "', '" + nro_cuenta + "', '" + preId_fec_activacion + "', '"
                    datos = datos + preId_item + "', '" + id_concepto + "', '" + con_descrip + "', '" + sds_fec_venta + "', '" + id_cliente + "', '" + cli_ape + "', '" + cli_nom + "', '"
                    datos = datos + id_promocion_liquidacion + "', '" + id_abono_liquidacion + "', '" + id_promocion_sds + "', '" + id_promocion_interna_sds + "', '" + id_vendedor + "', '"
                    datos = datos + vend_ape + "', '" + vend_nom + "', '" + cod_vendedor + "', '" + id_estado_activacion + "', '" + preId_penalizacion + "', '" + preId_importe_neto + "', '"
                    datos = datos + cantidad + "', '" + cod_sucursal + "', '" + cod_punto_venta + "', '" + cod_estado_legajo + "', '" + preliquidacion_proveedor_codigo + "', '"
                    datos = datos + preliquidacion_proveedor_descrip + "', '" + ns_equipo + "', '" + ns_simm + "'"
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO LiquidacionesDetalle (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                    SqlDataSourceSeleccion.Insert()
                    x = x + 1
                End If
            End While
            sr.Close()
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Protected Sub ImgBProcesar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBProcesar.Click
        'Procesamos la selección realizada
        labelMessageResultado.Text = ""
        If ImportarLiquidacion(hidepath.Value) Then
            labelMessageResultado.Text = "Archivo procesado"
        End If
    End Sub

    Protected Sub ImgBExportExcel_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBExportExcel.Click
        ExportToExcelNew()
    End Sub

    Private Sub ExportToExcelNew()
        lblLiquidaciones.Text = ""
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesLiquidaciones.SelectedValue
        Dim aniodesde As String = DropDownListAnioLiquidaciones.SelectedValue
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
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_LiquidacionesDetalle WHERE FechaDesde >= '" + fechadesde + "' AND FechaHasta < '" + fechahasta + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count = 0 Then
            lblLiquidaciones.Text = "No hay datos para el Año y Mes Seleccionados"
            Exit Sub
        End If
        Dim GridView1 As New GridView()
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=PSR.xls")
        Response.Charset = ""
        Response.ContentType = "application/vnd.ms-excel"
        Dim sw As New StringWriter()
        Dim hw As New HtmlTextWriter(sw)
        GridView1.DataSource = SqlDataSourceSeleccion
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_LiquidacionesDetalle WHERE FechaDesde >= '" + fechadesde + "' AND FechaHasta < '" + fechahasta + "'"
        GridView1.AllowPaging = False
        GridView1.DataBind()
        'Change the Header Row back to white color 
        GridView1.HeaderRow.Style.Add("background-color", "#FFFFFF")
        GridView1.RenderControl(hw)
        'style to format numbers to string 
        'Dim style As String = "<style> .textmode { mso-number-format:\@; } </style>"
        'Response.Write(style)
        Response.Output.Write(sw.ToString())
        Response.Flush()
        Response.End()
    End Sub

    Protected Sub ImgBBuscarLiquidaciones_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarLiquidaciones.Click
        lblLiquidaciones.Text = ""
        'Hacemos la consulta en base al mes y año seleccionados
        Dim mesdesde As String = DropDownListMesLiquidaciones.SelectedValue
        Dim aniodesde As String = DropDownListAnioLiquidaciones.SelectedValue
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
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(preId_importe_neto) AS Total FROM Vista_LiquidacionesDetalle WHERE FechaDesde >= '" + fechadesde + "' AND FechaHasta < '" + fechahasta + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                lblLiquidaciones.Text = "Total = $ " + dr("Total").ToString
            Next
            SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_LiquidacionesDetalle WHERE FechaDesde >= '" + fechadesde + "' AND FechaHasta < '" + fechahasta + "'"
            GridViewDatosLiquidaciones.DataBind()
            PanelGrillaLiquidaciones.Visible = True
        Else
            lblLiquidaciones.Text = "No hay Datos para el Rango Seleccionado"
            PanelGrillaLiquidaciones.Visible = False
        End If
    End Sub
End Class