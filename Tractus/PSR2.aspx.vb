Imports System.IO
Imports Microsoft.Reporting.WebForms
Imports ExcelDataReader

Public Class PSR2
    Inherits System.Web.UI.Page
    Dim tables As DataTableCollection

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If IsPostBack = False Then
        '    SqlDataSourceDatosPSR.SelectCommand = "SELECT * FROM Vista_PSR ORDER BY CodigoPSR"
        '    GridViewDatosPSR.DataBind()
        '    lblTotalConsulta.Text = "0"
        'End If
    End Sub

    Protected Sub ImgBConsulta_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBConsulta.Click
        Dim campo As String = DropDownListCampos.SelectedValue
        Dim buscar As String = campo
        Dim agregar As String = ""
        If chkSI.Checked = True Or chkNO.Checked = True Then
            If chkSI.Checked = True And chkNO.Checked = False Then
                agregar = "Activo = 'SI'"
            End If
            If chkSI.Checked = False And chkNO.Checked = True Then
                agregar = "Activo = 'NO'"
            End If
        End If
        If campo = "Todos" Then
            txtDato.Text = ""
            If agregar = "" Then
                hidebuscar.Value = "SELECT * FROM Vista_PSR ORDER BY CodigoPSR"
            Else
                hidebuscar.Value = "SELECT * FROM Vista_PSR WHERE " + agregar + " ORDER BY CodigoPSR"
            End If
            SqlDataSourceDatosPSR.SelectCommand = hidebuscar.Value
            GridViewDatosPSR.DataBind()
            lblTotalConsulta.Text = GridViewDatosPSR.Rows.Count.ToString
        Else
            If txtDato.Text = "" Or txtDato.Text = " " Then
                labelMessageResultado.Text = "Ingrese el Dato a buscar"
                Exit Sub
            End If
            If campo = "Código PSR" Then
                buscar = "CodigoPSR"
            End If
            If campo = "Nombre PSR" Then
                buscar = "NombrePSR"
            End If
            If campo = "Cód. Postal" Then
                buscar = "CodigoPostal"
            End If
            If agregar = "" Then
                hidebuscar.Value = "SELECT * FROM Vista_PSR WHERE " + buscar + " like '%" + txtDato.Text + "%' ORDER BY CodigoPSR"
            Else
                hidebuscar.Value = "SELECT * FROM Vista_PSR WHERE " + buscar + " like '%" + txtDato.Text + "%' AND " + agregar + " ORDER BY CodigoPSR"
            End If
            SqlDataSourceDatosPSR.SelectCommand = hidebuscar.Value
            Dim dv As DataView = CType(SqlDataSourceDatosPSR.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                GridViewDatosPSR.DataBind()
                lblTotalConsulta.Text = dv.Table.Rows.Count.ToString
            Else
                labelMessageResultado.Text = "No hay Registros disponibles"
                lblTotalConsulta.Text = "0"
            End If
        End If
        If GridViewDatosPSR.Rows.Count > 0 Then
            cmdInforme.Enabled = True
        Else
            cmdInforme.Enabled = False
        End If
    End Sub

    Protected Sub TxtCodigoPSR_TextChanged(sender As Object, e As EventArgs) Handles txtCodigoPSR.TextChanged
        'Verificamos antes que nada que se hayan ingresado la cantidad de caracteres que debe tener el código, es decir 15
        If Len(txtCodigoPSR.Text) <> 15 Then
            labelMessagePSR.Text = "Revise que el código tenga 15 dígitos"
            Exit Sub
        End If
    End Sub

    Protected Sub GridViewDatosPSR_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosPSR.SelectedIndexChanged
        hideidPSR.Value = GridViewDatosPSR.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_PSR WHERE idPSR = '" + hideidPSR.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtCodigoPSR.Text = dr("CodigoPSR").ToString
            txtnombrePSR.Text = dr("NombrePSR").ToString
            txtActualizacion.Text = CDate(dr("Actualizacion").ToString).ToShortDateString
            txtCalle.Text = dr("Calle").ToString
            txtAltura.Text = dr("Altura").ToString
            txtLocalidad.Text = dr("Localidad").ToString
            txtProvincia.Text = dr("Provincia").ToString
            txtCodPostal.Text = dr("CodigoPostal").ToString
            txtLatitud.Text = dr("Latitud").ToString
            txtLongitud.Text = dr("Longitud").ToString
            txtDetalle.Text = dr("Detalle").ToString
            If dr("MaterialPop").ToString = "Si" Then
                rbPOPSI.Checked = True
                rbPOPNO.Checked = False
            Else
                rbPOPSI.Checked = False
                rbPOPNO.Checked = True
            End If
            DropDownListFrecuencia.SelectedIndex = DropDownListFrecuencia.Items.IndexOf(DropDownListFrecuencia.Items.FindByValue(dr("Frecuencia").ToString))
            txtRubro.Text = dr("Rubro").ToString
            txtTerritorio.Text = dr("Territorio").ToString
            hideidCaminante.Value = dr("idCaminante").ToString
            DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(hideidCaminante.Value))
            txtCreacion.Text = CDate(dr("FechaCreacion").ToString).ToShortDateString
            If dr("UltimaVisita").ToString <> "NULL" And dr("UltimaVisita").ToString <> "" Then
                txtUltimaVisita.Text = CDate(dr("UltimaVisita").ToString).ToShortDateString
            Else
                txtUltimaVisita.Text = ""
            End If
            txtHoraUltimaVisita.Text = dr("HoraUltimaVisita").ToString
            If dr("Dias").ToString <> "NULL" Then
                txtVisita.Text = dr("Dias").ToString
            Else
                txtVisita.Text = ""
            End If
            If dr("Activo").ToString = "SI" Then
                rbActivoSI.Checked = True
                rbActivoNO.Checked = False
            Else
                rbActivoSI.Checked = False
                rbActivoNO.Checked = True
            End If
            If dr("UltimaCompra").ToString <> "NULL" And dr("UltimaCompra").ToString <> "" Then
                txtUltimaCompra.Text = CDate(dr("UltimaCompra").ToString).ToShortDateString
            Else
                txtUltimaCompra.Text = ""
            End If
            txtMotivoNoCompra.Text = dr("MotivoNoCompra").ToString
            txtTipoPSR.Text = dr("TipoPSR").ToString
            txtNroPOS.Text = dr("NroPOS").ToString
            txtZona.Text = dr("Zona").ToString
            txtContacto.Text = dr("Contacto").ToString
            txtCelContacto.Text = dr("CelContacto").ToString
        Next
        PanelABMPSR.Enabled = False
        PanelControles.Enabled = True
        ImgBAgregarPSR.Enabled = True
        ImgBCancelarPSR.Enabled = False
        ImgBGuardarPSR.Enabled = False
        ImgBModificarPSR.Enabled = True
        ImgBBorrarPSR.Enabled = False
    End Sub

    Protected Sub ImgBAgregarPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarPSR.Click
        'Dim dv As DataView
        hidemodificarPSR.Value = False
        PanelABMPSR.Enabled = True
        ImgBAgregarPSR.Enabled = False
        ImgBCancelarPSR.Enabled = True
        ImgBGuardarPSR.Enabled = True
        ImgBModificarPSR.Enabled = False
        ImgBBorrarPSR.Enabled = True
        ImgBEliminarPSR.Enabled = False
        BorrarPSR()
        hideidCaminante.Value = ""
        'Colocamos la fecha de Actualización y creación actuales
        Dim fechaactual As String = Today.Day.ToString + "/" + Today.Month.ToString + "/" + Today.Year.ToString
        txtActualizacion.Text = fechaactual
        txtCreacion.Text = fechaactual
    End Sub

    Protected Sub ImgBModificarPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarPSR.Click
        hidemodificarPSR.Value = True
        PanelABMPSR.Enabled = True
        ImgBAgregarPSR.Enabled = False
        ImgBCancelarPSR.Enabled = True
        ImgBGuardarPSR.Enabled = True
        ImgBModificarPSR.Enabled = False
        ImgBBorrarPSR.Enabled = False
        ImgBEliminarPSR.Enabled = False
    End Sub

    Protected Sub ImgBBorrarPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBorrarPSR.Click
        BorrarPSR()
    End Sub

    Private Sub BorrarPSR()
        txtCodigoPSR.Text = ""
        txtnombrePSR.Text = ""
        txtActualizacion.Text = ""
        txtCalle.Text = ""
        txtAltura.Text = ""
        txtLocalidad.Text = ""
        txtProvincia.Text = "Mendoza"
        txtCodPostal.Text = ""
        txtLatitud.Text = ""
        txtLongitud.Text = ""
        txtDetalle.Text = ""
        rbPOPSI.Checked = True
        rbPOPNO.Checked = False
        DropDownListFrecuencia.SelectedIndex = -1
        txtRubro.Text = ""
        txtTerritorio.Text = ""
        DropDownListCaminantes.SelectedIndex = -1
        txtCreacion.Text = ""
        txtUltimaVisita.Text = ""
        txtHoraUltimaVisita.Text = ""
        rbActivoSI.Checked = True
        rbActivoNO.Checked = False
        txtUltimaCompra.Text = ""
        txtMotivoNoCompra.Text = ""
        txtTipoPSR.Text = "PDV+PDA"
        txtNroPOS.Text = ""
        txtZona.Text = ""
        txtContacto.Text = ""
        txtCelContacto.Text = ""
    End Sub

    Protected Sub ImgBCancelarPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarPSR.Click
        PanelABMPSR.Enabled = False
        ImgBAgregarPSR.Enabled = True
        ImgBCancelarPSR.Enabled = False
        ImgBGuardarPSR.Enabled = False
        ImgBModificarPSR.Enabled = False
        ImgBBorrarPSR.Enabled = False
        ImgBEliminarPSR.Enabled = False
    End Sub

    Protected Sub ImgBTodosPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosPSR.Click
        SqlDataSourceDatosPSR.SelectCommand = "SELECT * FROM Vista_PSR ORDER BY CodigoPSR DESC"
        GridViewDatosPSR.DataBind()
        DropDownListCampos.SelectedIndex = -1
        txtDato.Text = ""
        lblTotalConsulta.Text = "0"
    End Sub

    Protected Sub ImgBExportExcel_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBExportExcel.Click
        ExportToExcelNew()
    End Sub

    Private Sub ExportToExcelNew()
        Dim GridView1 As New GridView()
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=PSR.xls")
        Response.Charset = ""
        Response.ContentType = "application/vnd.ms-excel"
        Dim sw As New StringWriter()
        Dim hw As New HtmlTextWriter(sw)
        GridView1.DataSource = SqlDataSourceDatosPSR
        SqlDataSourceDatosPSR.SelectCommand = "SELECT * FROM [Vista_PSR] ORDER BY CodigoPSR DESC"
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

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        If SubirArchivo() = False Then
            labelMessageResultado.Text = "Error, el encabezado no corresponde al tipo de Archivo seleccionado"
            cmdProcesar.Enabled = False
        Else
            cmdProcesar.Enabled = True
        End If
    End Sub

    Private Function SubirArchivo()
        Dim fileExtension As String = ""
        Dim Resultado As Boolean = False
        Dim archivo As String = ""
        Dim datoslinea() As String
        labelMessageResultado.Text = ""
        cmdProcesar.Enabled = False
        Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/")
        Dim sr As StreamReader
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    fileExtension = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If (fileExtension = ".csv" And (rbPuntosSIM.Checked = True Or rbFrecuenciasPSR.Checked = True)) Or (fileExtension = ".xlsx" And rbWara.Checked = True) Then
                        'Significa que estoy importando datos entonces sigo
                        If rbPuntosSIM.Checked = True Then
                            path = path + "PSR1ITEC2/"
                        Else
                            If rbFrecuenciasPSR.Checked = True Then
                                path = path + "PSR2ITEC2/"
                            Else
                                path = path + "WARA/"
                            End If
                        End If
                        archivo = path + AFUploader.FileName
                        hidepath.Value = archivo
                        'Eliminamos los archivos en esa carpeta
                        For Each filepath As String In Directory.GetFiles(path)
                            File.Delete(filepath)
                        Next
                        AFUploader.PostedFile.SaveAs(archivo)
                        If rbWara.Checked = False Then
                            'Abro el archivo que se importó
                            sr = File.OpenText(archivo)
                            Dim line As String = ""
                            Dim x As Integer = 0
                            While sr.Peek() <> -1
                                datoslinea = sr.ReadLine.Split(";")
                                If x = 0 And datoslinea.Length > 1 Then
                                    x = x + 1
                                Else
                                    If datoslinea.Length > 1 Then
                                        If (rbPuntosSIM.Checked = True And HttpUtility.HtmlDecode(datoslinea(2)).ToString <> "Nombre PSR") Or
                                      (rbFrecuenciasPSR.Checked = True And HttpUtility.HtmlDecode(datoslinea(5)).ToString <> "Territorio") Then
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
                                End If
                            End While
                            sr.Close()
                            AFUploader.ClearFileFromPersistedStore()
                        End If
                        'Habilitamos entonces el procesamiento
                        cmdProcesar.Enabled = True
                        labelMessageResultado.Text = "Archivo listo para Procesar manualmente o automáticamente a las 03:00"
                    Else
                        labelMessageResultado.Text = "Error, verifique al extensión .csv / .xlsx"
                    End If
                    Resultado = True
                    Return Resultado
                End If
            Catch ex As Exception
                labelMessageResultado.Text = ex.ToString
                Resultado = False
                Return Resultado
            End Try
        End If
        Return Resultado
    End Function

    Private Function ImportarPuntosSIMITEC2(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim TipoPSR As String = ""
        Dim PSR As String = ""
        Dim Nombre As String = ""
        Dim Calle As String = ""
        Dim Altura As String = ""
        Dim Localidad As String = ""
        Dim Provincia As String = ""
        Dim Zona As String = ""
        Dim Frecuencia As String = ""
        Dim Caminante As String = ""
        Dim idCaminante As String = ""
        Dim MaterialPop As String = ""
        Dim Rubro As String = ""
        Dim NroPOS As String = ""
        Dim sellout As String = ""
        Dim fechasellout As String = ""
        Dim CodigoPostal As String = ""
        Dim Territorio As String = ""
        Dim Latitud As String = ""
        Dim Longitud As String = ""
        Dim fechaCreacion As String = ""
        Dim creacion As String = ""
        Dim fechaUltimaCompra As String = ""
        Dim ultimacompra As String = ""
        Dim ultimavisita As String = ""
        Dim fechaUltimaVisita As String = ""
        Dim horaUltimaVisita As String = ""
        Dim Consulta As String = "CodigoPSR <> '"
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "TipoPSR, CodigoPSR, NombrePSR, Calle, Altura, Localidad, Provincia, Zona, Frecuencia, idCaminante, MaterialPop, Rubro"
        campos = campos + ", NroPOS, CodigoPostal, Territorio, Latitud, Longitud, FechaCreacion, Actualizacion, Activo, Contacto, CelContacto, UltimaVisita, HoraUltimaVisita"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.Default)
            'Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            Dim y As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x < 2 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    If Len(PSR) < 15 Then
                        For i = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    If y = 0 Then
                        Consulta = Consulta + PSR + "'"
                    Else
                        Consulta = Consulta + " AND CodigoPSR <> '" + PSR + "'"
                    End If
                    y = y + 1
                    TipoPSR = Replace(HttpUtility.HtmlDecode(datoslinea(0)).ToString, "'", " ")
                    Nombre = Replace(HttpUtility.HtmlDecode(datoslinea(2)).ToString, "'", " ")
                    Calle = Replace(HttpUtility.HtmlDecode(datoslinea(3)).ToString, "'", " ")
                    Altura = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    If IsNumeric(Altura) = False Then
                        Altura = "0"
                    End If
                    Localidad = Replace(HttpUtility.HtmlDecode(datoslinea(5)).ToString, "'", " ")
                    Provincia = Replace(HttpUtility.HtmlDecode(datoslinea(6)).ToString, "'", " ")
                    Zona = Replace(HttpUtility.HtmlDecode(datoslinea(7)).ToString, "'", " ")
                    Frecuencia = Replace(HttpUtility.HtmlDecode(datoslinea(8)).ToString, "'", " ")
                    Caminante = Replace(HttpUtility.HtmlDecode(datoslinea(9)).ToString, "'", " ")
                    MaterialPop = Replace(HttpUtility.HtmlDecode(datoslinea(10)).ToString, "'", " ")
                    fechaUltimaCompra = HttpUtility.HtmlDecode(datoslinea(11)).ToString
                    If fechaUltimaCompra <> "" Then
                        ultimacompra = Mid(fechaUltimaCompra, 7, 4) + "-" + Mid(fechaUltimaCompra, 4, 2) + "-" + Mid(fechaUltimaCompra, 1, 2)
                    Else
                        ultimacompra = ""
                    End If
                    fechaUltimaVisita = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                    If fechaUltimaVisita <> "" Then
                        ultimavisita = Mid(fechaUltimaVisita, 7, 4) + "-" + Mid(fechaUltimaVisita, 4, 2) + "-" + Mid(fechaUltimaVisita, 1, 2)
                        horaUltimaVisita = CDate(fechaUltimaVisita).Hour.ToString + ":" + CDate(fechaUltimaVisita).Minute.ToString + ":" + CDate(fechaUltimaVisita).Second.ToString
                    Else
                        ultimavisita = ""
                        horaUltimaVisita = ""
                    End If
                    Rubro = Replace(HttpUtility.HtmlDecode(datoslinea(13)).ToString, "'", " ")
                    NroPOS = Replace(HttpUtility.HtmlDecode(datoslinea(14)).ToString, "'", " ")
                    CodigoPostal = Replace(HttpUtility.HtmlDecode(datoslinea(15)).ToString, "'", " ")
                    Territorio = Replace(HttpUtility.HtmlDecode(datoslinea(16)).ToString, "'", " ")
                    Latitud = Replace(HttpUtility.HtmlDecode(datoslinea(19)).ToString, "'", " ")
                    Latitud = Replace(Latitud, Chr(34), "")
                    Latitud = Replace(Latitud, "=", "")
                    Longitud = Replace(HttpUtility.HtmlDecode(datoslinea(20)).ToString, "'", " ")
                    Longitud = Replace(Longitud, Chr(34), "")
                    Longitud = Replace(Longitud, "=", "")
                    fechaCreacion = HttpUtility.HtmlDecode(datoslinea(21)).ToString
                    creacion = Mid(fechaCreacion, 7, 4) + "-" + Mid(fechaCreacion, 4, 2) + "-" + Mid(fechaCreacion, 1, 2)
                    'Buscamos el caminante
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Caminante FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            idCaminante = dr("idPersonal").ToString
                        Next
                    End If
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            sellout = dr("NroPOS").ToString
                        Next
                        'Actualizamos datos
                        actual = "TipoPSR='" + TipoPSR + "', NombrePSR='" + Nombre + "', Calle='" + Calle + "', Altura = '" + Altura + "', Localidad='" + Localidad + "', "
                        actual = actual + "Provincia='" + Provincia + "', Zona='" + Zona + "', Frecuencia='" + Frecuencia + "', idCaminante='" + idCaminante + "', MaterialPop='" + MaterialPop + "', "
                        actual = actual + "Rubro='" + Rubro + "', NroPOS='" + NroPOS + "', CodigoPostal='" + CodigoPostal + "', Territorio='" + Territorio + "', Latitud='" + Latitud + "', Longitud='" + Longitud + "', FechaCreacion='" + creacion + "', "
                        actual = actual + "Actualizacion='" + FechaActualizacion + "', Activo='True'"
                        If ultimacompra <> "" Then
                            actual = actual + ",UltimaCompra='" + ultimacompra + "'"
                        End If
                        If sellout = "" And NroPOS <> "" Then
                            fechasellout = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
                            actual = actual + ",FechaSellout='" + fechasellout + "'"
                        End If
                        actual = actual + ",UltimaVisita='" + ultimavisita + "',HoraUltimaVisita='" + horaUltimaVisita + "'"
                        'Actualizamos el PSR
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                        SqlDataSourceSeleccion.Update()
                    Else
                        'Agregamos un nuevo PSR
                        datos = "'" + TipoPSR + "', '" + PSR + "', '" + Nombre + "', '" + Calle + "', '" + Altura + "', '" + Localidad + "', '" + Provincia + "', '" + Zona + "', '" + Frecuencia + "', '"
                        datos = datos + idCaminante + "', '" + MaterialPop + "', '" + Rubro + "', '" + NroPOS + "', '" + CodigoPostal + "', '" + Territorio + "', '" + Latitud + "', '" + Longitud + "', '"
                        datos = datos + creacion + "', '" + FechaActualizacion + "', 'True', ' ', ' ', '" + ultimavisita + "', '" + horaUltimaVisita + "'"
                        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO PSR (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                        SqlDataSourceSeleccion.Insert()
                    End If
                End If
            End While
            sr.Close()
            'Buscamos ahora los Codigos de PSR no incluidos en el archivo, que serán aquellos no activos
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, CodigoPSR FROM PSR WHERE " + Consulta
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                For Each dr As DataRow In dv.Table.Rows
                    SqlDataSourceSeleccion1.UpdateCommand = "UPDATE PSR SET Activo = 'False' WHERE idPSR = '" + dr("idPSR").ToString + "'"
                    SqlDataSourceSeleccion1.Update()
                Next
            End If
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarWara(ByVal archivo As String)
        Try
            Dim reader As IExcelDataReader
            Dim stream = File.Open(archivo, FileMode.Open, FileAccess.Read)
            reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream)
            Dim conf = New ExcelDataSetConfiguration With {
                                .ConfigureDataTable = Function(__) New ExcelDataTableConfiguration With {
                                .UseHeaderRow = True
                                }
            }
            Dim dataSet = reader.AsDataSet(conf)
            Dim dataTable = dataSet.Tables(0)
            Dim psr As String
            Dim latitud As String
            Dim longitud As String
            For Each row As DataRow In dataTable.Rows
                psr = row(2).ToString
                If psr <> "" And psr <> "Abreviatura" Then
                    latitud = row(3).ToString
                    longitud = row(4).ToString
                    'Actualizamos para el PSR la latitud y longitud actuales
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET Latitud = '" + latitud + "', Longitud = '" + longitud + "' WHERE CodigoPSR = '0" + psr + "'"
                    SqlDataSourceSeleccion.Update()
                End If
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try

    End Function

    Private Function ImportarFrecuenciasPSRITEC2(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String = ""
        Dim actual As String = ""
        Dim dv As DataView
        Dim PSR As String = ""
        Dim Caminante As String = ""
        Dim idCaminante As String = ""
        Dim Frecuencia As String = ""
        Dim LUN As String = ""
        Dim MAR As String = ""
        Dim MIE As String = ""
        Dim JUE As String = ""
        Dim VIE As String = ""
        Dim SAB As String = ""
        Dim Visita As String = ""
        Dim fechaUltimaVisita As String = ""
        Dim ultimaVisita As String = ""
        Dim FechaActualizacion As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.Default)
            'Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x < 2 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    If Len(PSR) < 15 Then
                        For i = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    Caminante = HttpUtility.HtmlDecode(datoslinea(10)).ToString
                    Frecuencia = HttpUtility.HtmlDecode(datoslinea(11)).ToString
                    LUN = HttpUtility.HtmlDecode(datoslinea(12)).ToString
                    MAR = HttpUtility.HtmlDecode(datoslinea(13)).ToString
                    MIE = HttpUtility.HtmlDecode(datoslinea(14)).ToString
                    JUE = HttpUtility.HtmlDecode(datoslinea(15)).ToString
                    VIE = HttpUtility.HtmlDecode(datoslinea(16)).ToString
                    SAB = HttpUtility.HtmlDecode(datoslinea(17)).ToString
                    If LUN = "Si" Then
                        Visita = "LUN"
                    Else
                        If MAR = "Si" Then
                            Visita = "MAR"
                        Else
                            If MIE = "Si" Then
                                Visita = "MIE"
                            Else
                                If JUE = "Si" Then
                                    Visita = "JUE"
                                Else
                                    If VIE = "Si" Then
                                        Visita = "VIE"
                                    Else
                                        If SAB = "Si" Then
                                            Visita = "SAB"
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                    fechaUltimaVisita = HttpUtility.HtmlDecode(datoslinea(18)).ToString
                    If fechaUltimaVisita <> "" Then
                        ultimaVisita = Mid(fechaUltimaVisita, 7, 4) + "-" + Mid(fechaUltimaVisita, 4, 2) + "-" + Mid(fechaUltimaVisita, 1, 2)
                    End If
                    'Buscamos el caminante
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Caminante FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            idCaminante = dr("idPersonal").ToString
                        Next
                    End If
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        'Actualizamos datos
                        actual = "Frecuencia='" + Frecuencia + "', Visita='" + Visita + "', "
                        actual = actual + "Actualizacion='" + FechaActualizacion + "'"
                        If fechaUltimaVisita <> "" Then
                            actual = actual + ", UltimaVisita='" + ultimaVisita + "'"
                        End If
                        'Actualizamos el PSR
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                        SqlDataSourceSeleccion.Update()
                    End If
                End If
            End While
            sr.Close()
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarFrecuenciasPSRITEC2New(ByVal archivo As String)
        Dim datos As String = ""
        Dim lineas() As String = Nothing
        Dim datoslinea() As String = Nothing
        Dim actual As String = ""
        Dim dv As DataView
        Dim PSR As String = ""
        Dim idPSR As String = ""
        Dim Lunes As Boolean = False
        Dim Martes As Boolean = False
        Dim Miercoles As Boolean = False
        Dim Jueves As Boolean = False
        Dim Viernes As Boolean = False
        Dim Sabado As Boolean = False
        Dim Dias As String = ""
        Try
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.Default)
            'Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x < 2 And datoslinea.Length > 1 Then
                    x = x + 1
                Else
                    Lunes = False
                    Martes = False
                    Miercoles = False
                    Jueves = False
                    Viernes = False
                    Sabado = False
                    Dias = ""
                    'Tomamos los datos del PSR
                    PSR = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    If Len(PSR) < 15 Then
                        For i = 1 To (15 - Len(PSR))
                            PSR = "0" + PSR
                        Next
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(14)).ToString.Contains("Si") Then
                        Lunes = True
                        Dias = "LUN "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(15)).ToString.Contains("Si") Then
                        Martes = True
                        Dias = Dias + "MAR "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(16)).ToString.Contains("Si") Then
                        Miercoles = True
                        Dias = Dias + "MIE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(17)).ToString.Contains("Si") Then
                        Jueves = True
                        Dias = Dias + "JUE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(18)).ToString.Contains("Si") Then
                        Viernes = True
                        Dias = Dias + "VIE "
                    End If
                    If HttpUtility.HtmlDecode(datoslinea(19)).ToString.Contains("Si") Then
                        Sabado = True
                        Dias = Dias + "SAB"
                    End If
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + PSR + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        'Actualizamos datos
                        actual = "Lunes='" + Lunes.ToString + "',Martes='" + Martes.ToString + "',Miercoles='" + Miercoles.ToString + "',Jueves='" + Jueves.ToString + "',Viernes='" + Viernes.ToString + "',Sabado='" + Sabado.ToString + "',Dias='" + Dias + "'"
                        'Actualizamos el PSR
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE CodigoPSR = '" + PSR + "'"
                        SqlDataSourceSeleccion.Update()
                    End If
                End If
            End While
            sr.Close()
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Protected Sub ImgBGuardarPSR_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarPSR.Click
        Dim existe As Boolean = False
        labelMessagePSR.Text = ""
        'Dim dv As DataView
        If Page.IsValid Then
            If txtCodigoPSR.Text.ToString = "" Then
                labelMessagePSR.Text = "Ingrese el Código"
                Exit Sub
            End If
            If txtnombrePSR.Text.ToString = "" Or txtnombrePSR.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese el Nombre"
                Exit Sub
            End If
            If txtCalle.Text.ToString = "" Or txtCalle.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Calle"
                Exit Sub
            End If
            If txtAltura.Text.ToString = "" Or txtAltura.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Altura"
                Exit Sub
            End If
            If txtLocalidad.Text.ToString = "" Or txtLocalidad.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Localidad"
                Exit Sub
            End If
            If txtProvincia.Text.ToString = "" Or txtProvincia.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Provincia"
                Exit Sub
            End If
            If txtLatitud.Text.ToString = "" Or txtLatitud.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Latitud"
                Exit Sub
            End If
            If txtLongitud.Text.ToString = "" Or txtLongitud.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Longitud"
                Exit Sub
            End If
            If hideidCaminante.Value = "" Then
                labelMessagePSR.Text = "Seleccione el Caminante"
                Exit Sub
            End If
            If txtCreacion.Text.ToString = "" Or txtCreacion.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese la Fecha de Creación"
                Exit Sub
            End If
            If txtTipoPSR.Text.ToString = "" Or txtTipoPSR.Text.ToString = " " Then
                labelMessagePSR.Text = "Ingrese el Tipo PSR"
                Exit Sub
            End If
            'Finalmente guardamos
            If hidemodificarPSR.Value = True Then
                ActualizarPSR()
            Else
                AgregarPSR()
            End If
        End If
        'Reconfiguramos los controles
        PanelABMPSR.Enabled = False
        AFUploader.Enabled = False
        ImgBAgregarPSR.Enabled = True
        ImgBCancelarPSR.Enabled = False
        ImgBGuardarPSR.Enabled = False
        If hidemodificarPSR.Value = True Then
            ImgBModificarPSR.Enabled = True
        Else
            ImgBModificarPSR.Enabled = False
        End If
        ImgBBorrarPSR.Enabled = False
        ImgBEliminarPSR.Enabled = False
        'Actualizamos las grillas SI SE GUARDÓ
        If hidemodificarPSR.Value = False Then
            SqlDataSourceDatosPSR.SelectCommand = "SELECT * FROM Vista_PSR ORDER BY CodigoPSR"
            GridViewDatosPSR.DataBind()
            lblTotalConsulta.Text = "0"
        End If
    End Sub

    Private Sub ActualizarPSR()
        Dim actual As String = ""
        Dim fechaActualizacion As String = ""
        Dim fechaCreacion As String = ""
        Dim fechaUltimaVisita As String = ""
        Dim Visita As String = ""
        Dim fechaUltimaCompra As String = ""
        Dim dv As DataView
        fechaActualizacion = CDate(txtActualizacion.Text.ToString).Year.ToString + "-" + CDate(txtActualizacion.Text.ToString).Month.ToString + "-" + CDate(txtActualizacion.Text.ToString).Day.ToString
        If txtUltimaVisita.Text <> "" And txtUltimaVisita.Text <> " " Then
            fechaUltimaVisita = CDate(txtUltimaVisita.Text.ToString).Year.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Month.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Day.ToString
        End If
        fechaCreacion = CDate(txtCreacion.Text.ToString).Year.ToString + "-" + CDate(txtCreacion.Text.ToString).Month.ToString + "-" + CDate(txtCreacion.Text.ToString).Day.ToString
        If txtUltimaVisita.Text <> "" And txtUltimaVisita.Text <> " " Then
            fechaUltimaVisita = CDate(txtUltimaVisita.Text.ToString).Year.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Month.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Day.ToString
        End If
        If txtUltimaCompra.Text <> "" And txtUltimaCompra.Text <> " " Then
            fechaUltimaCompra = CDate(txtUltimaCompra.Text.ToString).Year.ToString + "-" + CDate(txtUltimaCompra.Text.ToString).Month.ToString + "-" + CDate(txtUltimaCompra.Text.ToString).Day.ToString
        End If
        'Primero verificamos que el CodigoPSR no exista (si se modificó el valor que no haya otro igual)
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + txtCodigoPSR.Text + "' AND idPSR <> '" + hideidPSR.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePSR.Text = "El Código ingresado pertenece a otro PSR, no se modificará"
            Exit Sub
        End If
        actual = "CodigoPSR='" + txtCodigoPSR.Text + "',"
        actual = actual + "NombrePSR='" + txtnombrePSR.Text + "',"
        actual = actual + "Actualizacion='" + fechaActualizacion + "',"
        actual = actual + "Calle='" + txtCalle.Text + "',"
        actual = actual + "Altura='" + txtAltura.Text + "',"
        actual = actual + "Localidad='" + txtLocalidad.Text + "',"
        actual = actual + "Provincia='" + txtProvincia.Text + "',"
        actual = actual + "CodigoPostal='" + txtCodPostal.Text + "',"
        actual = actual + "Latitud='" + txtLatitud.Text + "',"
        actual = actual + "Longitud='" + txtLongitud.Text + "',"
        actual = actual + "Detalle='" + txtDetalle.Text + "',"
        If rbPOPSI.Checked = True Then
            actual = actual + "MaterialPop='Si',"
        Else
            actual = actual + "MaterialPop='No',"
        End If
        actual = actual + "Frecuencia='" + DropDownListFrecuencia.SelectedValue.ToString + "',"
        actual = actual + "Rubro='" + txtRubro.Text + "',"
        actual = actual + "Territorio='" + txtTerritorio.Text + "',"
        actual = actual + "idCaminante='" + hideidCaminante.Value + "',"
        actual = actual + "Dias='" + txtVisita.Text.ToString + "',"
        actual = actual + "FechaCreacion='" + fechaCreacion + "',"
        actual = actual + "UltimaVisita='" + fechaUltimaVisita + "',"
        actual = actual + "HoraUltimaVisita='" + txtHoraUltimaVisita.Text + "',"
        If rbActivoSI.Checked = True Then
            actual = actual + "Activo='True',"
        Else
            actual = actual + "Activo='False',"
        End If
        actual = actual + "UltimaCompra='" + fechaUltimaCompra + "',"
        actual = actual + "MotivoNoCompra='" + txtMotivoNoCompra.Text + "',"
        actual = actual + "TipoPSR='" + txtTipoPSR.Text + "',"
        actual = actual + "NroPOS='" + txtNroPOS.Text + "',"
        actual = actual + "Zona='" + txtZona.Text + "',"
        If txtContacto.Text = "" Then
            actual = actual + "Contacto=' ',"
        Else
            actual = actual + "Contacto='" + txtContacto.Text + "',"
        End If
        If txtCelContacto.Text = "" Then
            actual = actual + "CelContacto=' '"
        Else
            actual = actual + "CelContacto='" + txtCelContacto.Text + "'"
        End If
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE PSR SET " + CStr(actual) + " WHERE idPSR = '" + CStr(hideidPSR.Value) + "'"
        SqlDataSourceSeleccion.Update()
    End Sub

    Private Sub AgregarPSR()
        Dim campos As String
        Dim datos As String
        Dim fechaActualizacion As String = ""
        Dim fechaCreacion As String = ""
        Dim fechaUltimaVisita As String = ""
        Dim fechaUltimaCompra As String = ""
        Dim dv As DataView
        fechaActualizacion = CDate(txtActualizacion.Text.ToString).Year.ToString + "-" + CDate(txtActualizacion.Text.ToString).Month.ToString + "-" + CDate(txtActualizacion.Text.ToString).Day.ToString
        If txtUltimaVisita.Text <> "" And txtUltimaVisita.Text <> " " Then
            fechaUltimaVisita = CDate(txtUltimaVisita.Text.ToString).Year.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Month.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Day.ToString
        End If
        fechaCreacion = CDate(txtCreacion.Text.ToString).Year.ToString + "-" + CDate(txtCreacion.Text.ToString).Month.ToString + "-" + CDate(txtCreacion.Text.ToString).Day.ToString
        If txtUltimaVisita.Text <> "" And txtUltimaVisita.Text <> " " Then
            fechaUltimaVisita = CDate(txtUltimaVisita.Text.ToString).Year.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Month.ToString + "-" + CDate(txtUltimaVisita.Text.ToString).Day.ToString
        End If
        If txtUltimaCompra.Text <> "" And txtUltimaCompra.Text <> " " Then
            fechaUltimaCompra = CDate(txtUltimaCompra.Text.ToString).Year.ToString + "-" + CDate(txtUltimaCompra.Text.ToString).Month.ToString + "-" + CDate(txtUltimaCompra.Text.ToString).Day.ToString
        End If
        'Primero verificamos que el PSR no exista
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + txtCodigoPSR.Text + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessagePSR.Text = "El Código ingresado ya existe, no se modificará"
            Exit Sub
        End If
        campos = "CodigoPSR, NombrePSR, Actualizacion, "
        campos = campos + "Calle, Altura, Localidad, Provincia, CodigoPostal, Latitud, Longitud, Detalle, "
        campos = campos + "MaterialPop, Frecuencia, Rubro, Territorio, idCaminante, Dias, "
        campos = campos + "FechaCreacion, UltimaVisita, HoraUltimaVisita, Activo, "
        campos = campos + "UltimaCompra, MotivoNoCompra, TipoPSR, NroPOS, Zona, Contacto, CelContacto"
        datos = " '" + txtCodigoPSR.Text + "', '" + txtnombrePSR.Text + "', '" + fechaActualizacion + "', '"
        datos = datos + txtCalle.Text + "', '" + txtAltura.Text + "', '" + txtLocalidad.Text + "', '" + txtProvincia.Text + "', '"
        datos = datos + txtCodPostal.Text + "', '" + txtLatitud.Text + "', '" + txtLongitud.Text + "', '" + txtDetalle.Text + "', '"
        If rbPOPSI.Checked = True Then
            datos = datos + "Si', '"
        Else
            datos = datos + "No', '"
        End If
        datos = datos + DropDownListFrecuencia.SelectedValue.ToString + "', '" + txtRubro.Text + "', '"
        datos = datos + txtTerritorio.Text + "', '" + hideidCaminante.Value + "', '" + txtVisita.Text.ToString + "', '"
        datos = datos + fechaCreacion + "', '" + fechaUltimaVisita + "', '" + txtHoraUltimaVisita.Text + "', '"
        If rbActivoSI.Checked = True Then
            datos = datos + "True', '"
        Else
            datos = datos + "False', '"
        End If
        datos = datos + fechaUltimaCompra + "', '" + txtMotivoNoCompra.Text + "', '" + txtTipoPSR.Text + "', '" + txtNroPOS.Text + "', '"
        datos = datos + txtZona.Text + "'"
        If txtContacto.Text = "" Then
            datos = datos + ", ' '"
        Else
            datos = datos + ", '" + txtContacto.Text + "'"
        End If
        If txtCelContacto.Text = "" Then
            datos = datos = ", ' '"
        Else
            datos = datos + ", '" + txtCelContacto.Text + "'"
        End If
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO PSR (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
        'Finalmente obtenemos el id
        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE CodigoPSR = '" + txtCodigoPSR.Text + "' "
        Dim dv1 As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr1 As DataRow In dv1.Table.Rows
            hideidPSR.Value = dr1("idPSR").ToString
        Next
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
    End Sub

    Protected Sub CmdProcesar_Click(sender As Object, e As EventArgs) Handles cmdProcesar.Click
        System.Threading.Thread.Sleep(3000)
        'Procesamos la selección realizada
        labelMessageResultado.Text = ""
        If rbPuntosSIM.Checked = True Then
            If ImportarPuntosSIMITEC2(hidepath.Value) Then
                labelMessageResultado.Text = "Archivo procesado"
            End If
        Else
            If rbWara.Checked = True Then
                If ImportarWara(hidepath.Value) Then
                    labelMessageResultado.Text = "Archivo procesado"
                End If
            Else
                If ImportarFrecuenciasPSRITEC2New(hidepath.Value) Then
                    labelMessageResultado.Text = "Archivo procesado"
                End If
            End If
        End If
        cmdProcesar.Enabled = False
        'Refrescamos la Grilla de PSR
        'SqlDataSourceDatosPSR.SelectCommand = "SELECT * FROM Vista_PSR ORDER BY CodigoPSR"
        'GridViewDatosPSR.DataBind()
        'labelMessageResultado.Text = "Procesamiento completo"
    End Sub


    Protected Sub CmdInforme_Click(sender As Object, e As EventArgs) Handles cmdInforme.Click
        SqlDataSourceSeleccion.SelectCommand = hidebuscar.Value

        Dim rds As New ReportDataSource
        rds.DataSourceId = "SqlDataSourceSeleccion"
        rds.Name = "DataSetVistaPSR"

        ReportViewer1.LocalReport.ReportPath = "Gestion\ReportVistaPSR.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
    End Sub
End Class