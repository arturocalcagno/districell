Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Web.Services

Public Class Activacion
    Inherits System.Web.UI.Page
    Dim name As String = ""

    Private Sub Activacion_Init(sender As Object, e As EventArgs) Handles Me.Init
        If IsPostBack = False Then
            'Eliminamos los datos temporales de Activación para el usuario actual
            'SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM LoteActivacion WHERE UserId = '" + Membership.GetUser.ToString + "'"
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM LoteActivacion"
            SqlDataSourceSeleccion.Delete()
            'Borramos los parámetros temporales de las cajas
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Cajas SET EnLote = 'False'"
            SqlDataSourceSeleccion.Update()
            hideActivados.Value = "probando.csv"
            txtFechaActivacion.Text = Today.Date.ToShortDateString
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ToggleCheckStateCaja(ByVal checkState As Boolean, ByRef GridView As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkCaja")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub ToggleCheckStateNSE(ByVal checkState As Boolean, ByRef GridView As GridView)
        Dim cb As System.Web.UI.WebControls.CheckBox
        For Each row As GridViewRow In GridView.Rows
            cb = row.FindControl("chkNSE")
            If cb IsNot DBNull.Value Then
                cb.Checked = checkState
            End If
        Next
    End Sub

    Protected Sub ImgBAgregarCajas_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarCajas.Click
        labelMessageActivacion.Text = ""
        'Validamos el encabezado
        If hideidBloque.Value = "Seleccionar" Or hideidBloque.Value = "" Then
            labelMessageActivacion.Text = "Seleccione el Código de área"
            Exit Sub
        End If
        If txtEntidad.Text = "" Or txtEntidad.Text = " " Then
            labelMessageActivacion.Text = "Ingrese la Entidad"
            Exit Sub
        End If
        If txtPOS.Text = "" Or txtPOS.Text = " " Then
            labelMessageActivacion.Text = "Ingrese el POS"
            Exit Sub
        End If
        'If txtDNI.Text = "" Or txtDNI.Text = " " Then
        '    labelMessageActivacion.Text = "Ingrese el DNI"
        '    Exit Sub
        'End If
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Bloques WHERE idBloque = '" + hideidBloque.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideCodigoArea.Value = dr("CodigoArea").ToString
        Next
        'Dim campos As String = "SIM, SIM_HASTA, COD_AREA, TIPO_DOC, NRO_DOC, SEXO, COMPANIA, ENTIDAD, POS, UserId"
        Dim campos As String = "SIM, SIM_HASTA, COD_AREA, TIPO_DOC, NRO_DOC, SEXO, COMPANIA, ENTIDAD, POS"
        Dim datos As String = ""
        'Dim datos1 As String = txtCodigoArea.Text + "', 'DNI', '" + txtDNI.Text + "', 'M', '2', '" + txtEntidad.Text + "', '" + txtPOS.Text + "', '" + Membership.GetUser.ToString + "'"
        Dim datos1 As String = hideCodigoArea.Value + "', 'DNI', '" + txtDNI.Text + "', 'M', '2', '" + txtEntidad.Text + "', '" + txtPOS.Text + "'"
        'Recorremos la grilla para ver las cajas activas y colocar como número inicial y final los NSE de las mismas
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosCajas.Rows.Count - 1
            row = GridViewDatosCajas.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chkCaja")
                If ch.Checked = True Then
                    'Buscamos los datos para insertarlos en la tabla
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Cajas WHERE Caja = '" + CStr(row.Cells(3).Text.ToString) + "' "
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        datos = " '" + dr("PrimerNSE").ToString + "', '" + dr("UltimoNSE").ToString + "', '" + datos1
                        hideidCaja.Value = dr("idCaja").ToString
                    Next
                    'Agregamos los datos
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO LoteActivacion (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                    SqlDataSourceSeleccion.Insert()
                    'En este punto tenemos que agregar el código de bloque a cada NSE
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idBloque = '" + hideidBloque.Value + "' WHERE idCaja = '" + hideidCaja.Value + "'"
                    SqlDataSourceSeleccion.Update()
                    'Cambiamos el estado de la caja para que no figure más en la grilla ni en el desplegable
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE Cajas SET EnLote = 'True' WHERE idCaja = '" + hideidCaja.Value + "'"
                    SqlDataSourceSeleccion.Update()
                End If
            End If
        Next
        'Finalmente actualizamos la grilla para mostrar los datos listos para exportar
        ActualizarGrillaActivacion()
        ActualizarGrillaDatosCajas()
        ActualizarListaDatosCajas()
        cmdGenerarArchivo.Enabled = True
        cmdEliminarDatos.Enabled = True
    End Sub

    Private Sub ActualizarGrillaActivacion()
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM LoteActivacion WHERE UserId = '" + Membership.GetUser.ToString + "'"
        SqlDataSourceDatosActivacion.SelectCommand = "SELECT * FROM LoteActivacion"
        GridViewActivacion.DataBind()
    End Sub

    Private Sub ActualizarGrillaDatosCajas()        
        SqlDataSourceDatosCajas.SelectCommand = "SELECT * FROM Vista_Cajas WHERE Activada = 'False' AND EnLote = 'False' ORDER BY FechaRecepcion"
        GridViewDatosCajas.DataBind()
    End Sub

    Private Sub ActualizarListaDatosCajas()
        SqlDataSourceDatosListaCajas.SelectCommand = "SELECT * FROM Vista_Cajas WHERE Activada = 'False' AND EnLote = 'False' ORDER BY FechaRecepcion"
        DropDownListCajas.Items.Clear()
        DropDownListCajas.Items.Add("Seleccionar")
        DropDownListCajas.DataBind()
        DropDownListCajas.SelectedIndex = -1
        hideidCajaddl.Value = ""
    End Sub

    Protected Sub CmdEliminarDatos_Click(sender As Object, e As EventArgs) Handles cmdEliminarDatos.Click
        'SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM LoteActivacion WHERE UserId = '" + Membership.GetUser.ToString + "'"
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM LoteActivacion"
        SqlDataSourceSeleccion.Delete()
        'Borramos los parámetros temporales de las cajas
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Cajas SET EnLote = 'False'"
        SqlDataSourceSeleccion.Update()
        txtArchivoActivacion.Text = ""
        hidePortapapeles.Value = ""
        ImgBCopiar.Enabled = False
        ImgBDescargarArchivo.Enabled = False
        cmdGenerarArchivo.Enabled = False
        cmdEliminarDatos.Enabled = False
        ActualizarGrillaActivacion()
        ActualizarGrillaDatosCajas()
        ActualizarListaDatosCajas()
    End Sub

    Protected Sub ImgBAgregarNSE_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarNSE.Click
        labelMessageActivacion.Text = ""
        'Validamos el encabezado
        If hideidBloque.Value = "Seleccionar" Then
            labelMessageActivacion.Text = "Seleccione el Código de área"
            Exit Sub
        End If
        If txtEntidad.Text = "" Or txtEntidad.Text = " " Then
            labelMessageActivacion.Text = "Ingrese la Entidad"
            Exit Sub
        End If
        If txtPOS.Text = "" Or txtPOS.Text = " " Then
            labelMessageActivacion.Text = "Ingrese el POS"
            Exit Sub
        End If
        If txtDNI.Text = "" Or txtDNI.Text = " " Then
            labelMessageActivacion.Text = "Ingrese el DNI"
            Exit Sub
        End If
        Dim dv As DataView
        Dim CodigoArea As String = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Bloques WHERE idBloque = '" + hideidBloque.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            CodigoArea = dr("CodigoArea").ToString
        Next
        'Dim campos As String = "SIM, SIM_HASTA, COD_AREA, TIPO_DOC, NRO_DOC, SEXO, COMPANIA, ENTIDAD, POS, UserId"
        Dim campos As String = "SIM, SIM_HASTA, COD_AREA, TIPO_DOC, NRO_DOC, SEXO, COMPANIA, ENTIDAD, POS"
        Dim datos As String = ""
        'Dim datos1 As String = txtCodigoArea.Text + "', 'DNI', '" + txtDNI.Text + "', 'M', '2', '" + txtEntidad.Text + "', '" + txtPOS.Text + "', '" + Membership.GetUser.ToString + "'"
        Dim datos1 As String = CodigoArea + "', 'DNI', '" + txtDNI.Text + "', 'M', '2', '" + txtEntidad.Text + "', '" + txtPOS.Text + "'"
        'Recorremos la grilla para ver las cajas activas y colocar como número inicial y final los NSE de las mismas
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosNSE.Rows.Count - 1
            row = GridViewDatosNSE.Rows(i)
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chkNSE")
                If ch.Checked = True Then
                    datos = " '" + CStr(row.Cells(2).Text.ToString) + "', '" + CStr(row.Cells(2).Text.ToString) + "', '" + datos1
                    'Agregamos los datos
                    SqlDataSourceSeleccion.InsertCommand = "INSERT INTO LoteActivacion (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                    SqlDataSourceSeleccion.Insert()
                    'En este punto tenemos que agregar el código de bloque a cada NSE
                    SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idBloque = '" + hideidBloque.Value + "' WHERE NSE = '" + CStr(row.Cells(2).Text.ToString) + "'"
                    SqlDataSourceSeleccion.Update()
                End If
            End If
        Next
        'Finalmente actualizamos la grilla para mostrar los datos listos para exportar
        ActualizarGrillaActivacion()
        cmdGenerarArchivo.Enabled = True
        cmdEliminarDatos.Enabled = True
    End Sub

    Protected Sub CmdGenerarArchivo_Click(sender As Object, e As EventArgs) Handles cmdGenerarArchivo.Click
        name = DateTime.Now.ToString("ddMMyyyyHHmmss") & ".csv"
        'Tengo que copiar el nombre del archivo en el portapapeles
        hidePortapapeles.Value = name
        txtArchivoActivacion.Text = name
        ImgBCopiar.Enabled = True
        ImgBDescargarArchivo.Enabled = True

        'Response.Clear()
        'Response.Buffer = True
        ''Dim objIE
        ''Dim strCopy As String
        ''strCopy = "This text has been copied to the clipboard."
        ''objIE = CreateObject("InternetExplorer.Application")
        ''objIE.Navigate("about:blank")
        ''objIE.document.parentwindow.clipboardData.SetData("text", strCopy)
        ''objIE.Quit()

        'Response.AddHeader("content-disposition", "attachment;filename=" & name)
        'Response.Charset = ""
        'Response.ContentType = "application/text"
        'Dim sb As New StringBuilder()
        'For k As Integer = 0 To GridViewActivacion.Columns.Count - 1
        '    'add separator
        '    If k < GridViewActivacion.Columns.Count - 1 Then
        '        sb.Append(GridViewActivacion.Columns(k).HeaderText + ";"c)
        '    Else
        '        sb.Append(GridViewActivacion.Columns(k).HeaderText)
        '    End If
        'Next
        ''append new line
        'sb.Append(vbCr & vbLf)
        'For i As Integer = 0 To GridViewActivacion.Rows.Count - 1
        '    For k As Integer = 0 To GridViewActivacion.Columns.Count - 1
        '        'add separator
        '        If k < GridViewActivacion.Columns.Count - 1 Then
        '            sb.Append(GridViewActivacion.Rows(i).Cells(k).Text + ";"c)
        '        Else
        '            sb.Append(GridViewActivacion.Rows(i).Cells(k).Text)
        '        End If
        '    Next
        '    'append new line
        '    sb.Append(vbCr & vbLf)
        'Next
        'Response.Output.Write(sb.ToString())
        'Response.Flush()
        'Response.End()
    End Sub

    Private Sub DescargarArchivoActivacion()
        Response.Clear()
        Response.Buffer = True
        'Dim objIE
        'Dim strCopy As String
        'strCopy = "This text has been copied to the clipboard."
        'objIE = CreateObject("InternetExplorer.Application")
        'objIE.Navigate("about:blank")
        'objIE.document.parentwindow.clipboardData.SetData("text", strCopy)
        'objIE.Quit()

        Response.AddHeader("content-disposition", "attachment;filename=" & hidePortapapeles.Value)
        Response.Charset = ""
        Response.ContentType = "application/text"
        Dim sb As New StringBuilder()
        For k As Integer = 0 To GridViewActivacion.Columns.Count - 1
            'add separator
            If k < GridViewActivacion.Columns.Count - 1 Then
                sb.Append(GridViewActivacion.Columns(k).HeaderText + ";"c)
            Else
                sb.Append(GridViewActivacion.Columns(k).HeaderText)
            End If
        Next
        'append new line
        sb.Append(vbCr & vbLf)
        For i As Integer = 0 To GridViewActivacion.Rows.Count - 1
            For k As Integer = 0 To GridViewActivacion.Columns.Count - 1
                'add separator
                If k < GridViewActivacion.Columns.Count - 1 Then
                    sb.Append(GridViewActivacion.Rows(i).Cells(k).Text + ";"c)
                Else
                    sb.Append(GridViewActivacion.Rows(i).Cells(k).Text)
                End If
            Next
            'append new line
            sb.Append(vbCr & vbLf)
        Next
        Response.Output.Write(sb.ToString())
        Response.Flush()
        Response.End()
    End Sub

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        Dim fileExtension As String = ""
        Dim Resultado As String = ""
        labelMessageResultado.Text = ""
        If CDate(txtFechaActivacion.Text.ToString) > Today.Date Then
            labelMessageResultado.Text = "Revise la fecha de Activación"
            Exit Sub
        End If
        Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/")
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    fileExtension = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If fileExtension = ".csv" Then
                        'Significa que estoy impotando datos entonces sigo
                        AFUploader.PostedFile.SaveAs(path + AFUploader.FileName)
                        Importar(path + AFUploader.FileName)
                        Resultado = "Total SIMs = " + hideTotalActivacion.Value + ". Activadas = " + hideActivados.Value + ". No Activadas = " + hideNoActivados.Value
                        labelMessageResultado.Text = "Validación finalizada. " + Resultado
                    Else
                        labelMessageResultado.Text = "Error, solamente se aceptan archivos .csv"
                    End If
                End If
            Catch ex As Exception
                labelMessageResultado.Text = ex.ToString
            End Try
        End If
    End Sub

    Private Sub Importar(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String = ""
        Dim dv As DataView
        Dim NSE As String = ""
        Dim Estado As String = ""
        Dim NIM As String = ""
        Dim idBloque As String = ""
        Dim FechaNIM As String = CDate(txtFechaActivacion.Text.ToString).Year.ToString + "-" + CDate(txtFechaActivacion.Text.ToString).Month.ToString + "-" + CDate(txtFechaActivacion.Text.ToString).Day.ToString
        hideTotalActivacion.Value = "0"
        hideActivados.Value = "0"
        hideNoActivados.Value = "0"
        Dim FechaFinComercial As Date = DateAdd(DateInterval.Day, 159, CDate(txtFechaActivacion.Text))
        Try
            'Abro el archivo que se importó
            FileOpen(1, archivo, OpenMode.Input)
            'La primer linea (1) contiene los encabezados de los campos y las siguientes los datos
            LineInput(1).Remove(0)
            Seek(1)
            Dim i As Integer = 0
            While Not EOF(1)
                'Leemos 1 a 1 los datos de la línea separados por comas y los agregamos a la base de datos
                datoslinea = LineInput(1).Split(";")
                If datoslinea.Length > 1 Then
                    'Agregamos los datos en la tabla Importacion
                    NSE = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    Estado = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    NIM = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM NSE WHERE NSE = '" + NSE + "' AND idBloque IS NOT NULL"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        hideTotalActivacion.Value = CStr(CInt(hideTotalActivacion.Value) + 1)
                        For Each dr As DataRow In dv.Table.Rows
                            hideidNSE.Value = dr("idNSE").ToString
                            hideidCaja.Value = dr("idCaja").ToString
                            idBloque = dr("idBloque").ToString
                        Next
                        'Actualizamos datos
                        If Estado <> "NIM ACTIVO" Then
                            hideNoActivados.Value = CStr(CInt(hideNoActivados.Value) + 1)
                        Else
                            datos = "'" + NIM + "', '" + FechaNIM + "', '" + hideidNSE.Value + "'"
                            'Verificamos si existe el mismo NIM para el NSE
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idNIM FROM NIM WHERE idNSE = '" + hideidNSE.Value + "'"
                            Dim dv1 As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv1.Table.Rows.Count > 0 Then
                                'Actualizamos
                                SqlDataSourceSeleccion.UpdateCommand = "UPDATE NIM SET NIM='" + NIM + "', FechaNIM='" + FechaNIM + "' WHERE idNSE = '" + hideidNSE.Value + "'"
                                SqlDataSourceSeleccion.Update()
                            Else
                                'Agregamos el NIM
                                SqlDataSourceSeleccion.InsertCommand = "INSERT INTO NIM (NIM, FechaNIM, idNSE) VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion.Insert()
                            End If                        
                            'Asimismo validamos la Caja
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Cajas SET Activada='True' WHERE idCaja = '" + hideidCaja.Value + "'"
                            SqlDataSourceSeleccion.Update()
                            hideActivados.Value = CStr(CInt(hideActivados.Value) + 1)
                            'Actualizamos la fecha de FinComercial
                            SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET FechaFinComercial='" + FechaFinComercial.Year.ToString + "-" + FechaFinComercial.Month.ToString + "-" + FechaFinComercial.Day.ToString + "' WHERE idNSE = '" + CStr(hideidNSE.Value) + "'"
                            SqlDataSourceSeleccion.Update()
                        End If
                        'Actualizamos el Estado en la tabla de las NSE
                        SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET Estado='" + Estado + "' WHERE idNSE = '" + CStr(hideidNSE.Value) + "'"
                        SqlDataSourceSeleccion.Update()
                        'SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET " + CStr(actual) + " WHERE idNSE = '" + CStr(hideidNSE.Value) + "'"
                        'SqlDataSourceSeleccion.Update()                  
                    End If
                End If
                Seek(1)
            End While
            'Cerramos el archivo
            FileClose(1)
        Catch ex As Exception
            FileClose(1)
            labelMessageResultado.Text = "Error: " + ex.ToString
        End Try
    End Sub

    Protected Sub ImgBDescargarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBDescargarArchivo.Click
        DescargarArchivoActivacion()
    End Sub

    Protected Sub DropDownListBloques_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListBloques.SelectedIndexChanged
        hideidBloque.Value = DropDownListBloques.SelectedValue
    End Sub

    Protected Sub ImgBNinguna_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBNinguna.Click
        ToggleCheckStateCaja(False, GridViewDatosCajas)
    End Sub

    Protected Sub ImgBTodas_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodas.Click
        ToggleCheckStateCaja(True, GridViewDatosCajas)
    End Sub

    Protected Sub DropDownListCajas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCajas.SelectedIndexChanged
        hideidCajaddl.Value = DropDownListCajas.SelectedValue
    End Sub

    Protected Sub ImgBAgregarListaCajas_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarListaCajas.Click
        If hideidCajaddl.Value <> "" Then
            labelMessageActivacion.Text = ""
            'Validamos el encabezado
            If hideidBloque.Value = "Seleccionar" Or hideidBloque.Value = "" Then
                labelMessageActivacion.Text = "Seleccione el Código de área"
                Exit Sub
            End If
            If txtEntidad.Text = "" Or txtEntidad.Text = " " Then
                labelMessageActivacion.Text = "Ingrese la Entidad"
                Exit Sub
            End If
            If txtPOS.Text = "" Or txtPOS.Text = " " Then
                labelMessageActivacion.Text = "Ingrese el POS"
                Exit Sub
            End If
            If txtDNI.Text = "" Or txtDNI.Text = " " Then
                labelMessageActivacion.Text = "Ingrese el DNI"
                Exit Sub
            End If
            Dim dv As DataView
            Dim campos As String = "SIM, SIM_HASTA, COD_AREA, TIPO_DOC, NRO_DOC, SEXO, COMPANIA, ENTIDAD, POS"
            Dim datos As String = ""
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Bloques WHERE idBloque = '" + hideidBloque.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideCodigoArea.Value = dr("CodigoArea").ToString
            Next
            Dim datos1 As String = hideCodigoArea.Value + "', 'DNI', '" + txtDNI.Text + "', 'M', '2', '" + txtEntidad.Text + "', '" + txtPOS.Text + "'"
            'Buscamos los datos para insertarlos en la tabla
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Cajas WHERE idCaja = '" + hideidCajaddl.Value + "' "
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                datos = " '" + dr("PrimerNSE").ToString + "', '" + dr("UltimoNSE").ToString + "', '" + datos1
                hideidCaja.Value = dr("idCaja").ToString
            Next
            'Agregamos los datos
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO LoteActivacion (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
            SqlDataSourceSeleccion.Insert()
            'En este punto tenemos que agregar el código de bloque a cada NSE
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idBloque = '" + hideidBloque.Value + "' WHERE idCaja = '" + hideidCaja.Value + "'"
            SqlDataSourceSeleccion.Update()
            'Cambiamos el estado de la caja para que no figure más en la grilla ni en el desplegable
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Cajas SET EnLote = 'True' WHERE idCaja = '" + hideidCaja.Value + "'"
            SqlDataSourceSeleccion.Update()
            'Finalmente actualizamos la grilla para mostrar los datos listos para exportar
            ActualizarGrillaActivacion()
            ActualizarGrillaDatosCajas()
            ActualizarListaDatosCajas()
            cmdGenerarArchivo.Enabled = True
            cmdEliminarDatos.Enabled = True
        End If
    End Sub

    Protected Sub CmdGenerarArchivo_Click1(sender As Object, e As EventArgs)

    End Sub

    Protected Sub CmdGenerarArchivo_Click2(sender As Object, e As EventArgs) Handles CmdGenerarArchivo.Click

    End Sub
End Class