Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ImportacionesSellout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            PosicionarFechas()
        End If
    End Sub

    Private Sub PosicionarFechas()
        'Colocamos la fecha actual para la búsqueda
        txtFechaDesde.Text = Today.ToShortDateString()
        txtFechaHasta.Text = Today.ToShortDateString()
    End Sub

    Protected Sub IBProcesarArchivo_Click(sender As Object, e As ImageClickEventArgs) Handles IBProcesarArchivo.Click
        labelMessageResultado.Text = ""
        If SubirArchivo() = False Then
            labelMessageResultado.Text = "Error, no se pudo subir o el encabezado no corresponde al tipo de Archivo seleccionado"
        Else
            If (rbPretups.Checked = True Or rbPretupsPSR.Checked = True) And chkPretups.Checked = True Then
                labelMessageResultado.Text = "El servidor procesará automáticamente el archivo"
                Exit Sub
            Else
                ProcesarArchivo()
            End If
        End If
        PosicionarFechas()
    End Sub

    Private Sub ProcesarArchivo()
        'Procesamos la selección realizada
        labelMessageResultado.Text = ""
        If rbPretups.Checked = True Then
            labelMessageResultado.Text = "Archivo " + hidearchivo.Value + " procesado. Resultado: " + ImportarPretups2025(hidepath.Value)
        Else
            If rbPretupsITEC.Checked = True Then
                'labelMessageResultado.Text = "Archivo " + hidearchivo.Value + " procesado. Resultado: " + ImportarItecVtaCaminante(hidepath.Value)
            Else
                labelMessageResultado.Text = "Archivo " + hidearchivo.Value + " procesado. Resultado: " + ImportarPretupsPSRNew(hidepath.Value)
            End If
        End If
    End Sub

    Private Function SubirArchivo()
        Dim Resultado As Boolean = False
        Dim datoslinea() As String
        labelMessageResultado.Text = ""
        Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/")
        Dim sr As StreamReader
        If IsPostBack = True Then
            Try
                If AFUploader.HasFile = True Then
                    hidearchivo.Value = AFUploader.FileName.ToString
                    Dim fileExtension As String = System.IO.Path.GetExtension(AFUploader.FileName).ToLower()
                    If rbPretups.Checked Then
                        path += "Pretups/"
                    Else
                        If rbPretupsITEC.Checked = True Then
                            path += "ItecVtaCaminante/"
                        Else
                            path += "PretupsPSR/"
                        End If
                    End If
                    Dim archivo As String = path + AFUploader.FileName
                    hidepath.Value = archivo
                    'Eliminamos los archivos en esa carpeta
                    'Siempre que no esté la opción diferido marcada
                    If (rbPretups.Checked = True Or rbPretupsITEC.Checked = True Or rbPretupsPSR.Checked = True) And chkPretups.Checked = True Then
                        AFUploader.PostedFile.SaveAs(archivo)
                    Else
                        For Each filepath As String In Directory.GetFiles(path)
                            File.Delete(filepath)
                        Next
                        AFUploader.PostedFile.SaveAs(archivo)
                    End If
                    'Abro el archivo que se importó
                    sr = File.OpenText(archivo)
                    Dim line As String = ""
                    Dim x As Integer = 0
                    'El reporte de Sellout no tiene encabezado, solamente podemos verificar la cantidad de campos
                    If rbPretups.Checked = True Then
                        'Verificamos los datos del archivo de Pretups
                        While sr.Peek() <> -1
                            datoslinea = sr.ReadLine.Split(";")
                            'If datoslinea.Length > 1 Then
                            If datoslinea.Length = 1 Then
                                'If (Replace(HttpUtility.HtmlDecode(datoslinea(1)).ToString, Chr(34), "") <> "Venta de canal a suscriptor") Then
                                If datoslinea(0).ToString <> "Detalles de transferencia del canal C2C" Then
                                    'tenemos que cerrar y eliminar el archivo
                                    sr.Close()
                                    'Eliminamos el archivo procesado de la carpeta
                                    For Each filepath As String In Directory.GetFiles(path)
                                        If filepath = archivo Then
                                            File.Delete(filepath)
                                        End If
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
                    Else
                        If rbPretupsITEC.Checked = True Then
                            'Verificamos los datos del archivo de ItecVtaCaminante
                            While sr.Peek() <> -1
                                datoslinea = sr.ReadLine.Split(";")
                                'If datoslinea.Length > 1 Then
                                If datoslinea.Length = 1 Then
                                    If datoslinea(0).ToString <> "Fecha Entrega" Then
                                        'tenemos que cerrar y eliminar el archivo
                                        sr.Close()
                                        'Eliminamos el archivo procesado de la carpeta
                                        For Each filepath As String In Directory.GetFiles(path)
                                            If filepath = archivo Then
                                                File.Delete(filepath)
                                            End If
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
                        Else
                            'Verificamos los datos del archivo de PretupsPSR
                            While sr.Peek() <> -1
                                datoslinea = sr.ReadLine.Split(";")
                                'If datoslinea.Length > 1 Then
                                If datoslinea.Length = 1 Then
                                    'If (Replace(HttpUtility.HtmlDecode(datoslinea(1)).ToString, Chr(34), "") <> "Venta de canal a suscriptor") Then
                                    If datoslinea(0).ToString <> "Transferencia C2S" Then
                                        'tenemos que cerrar y eliminar el archivo
                                        sr.Close()
                                        'Eliminamos el archivo procesado de la carpeta
                                        For Each filepath As String In Directory.GetFiles(path)
                                            If filepath = archivo Then
                                                File.Delete(filepath)
                                            End If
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
                        End If
                    End If
                    sr.Close()
                    AFUploader.ClearFileFromPersistedStore()
                    'Habilitamos entonces el procesamiento
                    Resultado = True
                Else
                    Resultado = False
                End If
                Return Resultado
            Catch ex As Exception
                labelMessageResultado.Text = ex.ToString
            End Try
        End If
        Return Resultado
    End Function

    Private Function ImportarSellout(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String
        Dim dv As DataView
        Dim dv1 As DataView
        Dim fechacarga As String
        Dim fecha As String
        Dim hora As String
        Dim concepto As String
        Dim importe As String
        Dim datocaminante() As String
        Dim Caminante As String
        Dim celcaminante As String = ""
        Dim idPersonal As String
        Dim pospsr As String
        Dim idPSR As String
        Dim obs As String
        Dim indice As String
        Dim nim As String
        Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Usuario, Registro"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                datocaminante = Split(HttpUtility.HtmlDecode(datoslinea(0)).ToString, " ")
                If datocaminante.Length > 2 Then
                    Caminante = datocaminante(0).ToString + ", " + datocaminante(1).ToString + " " + datocaminante(2).ToString
                Else
                    If datocaminante.Length > 1 Then
                        Caminante = datocaminante(0).ToString + ", " + datocaminante(1).ToString
                    Else
                        Caminante = ""
                    End If
                End If
                If Caminante <> "" Then
                    fechacarga = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    fecha = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                    hora = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                    concepto = "6"
                    importe = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                    pospsr = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    obs = HttpUtility.HtmlDecode(datoslinea(6)).ToString
                    nim = HttpUtility.HtmlDecode(datoslinea(3)).ToString
                    'Verificamos el Caminante
                    idPersonal = ""
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal, Celular FROM Vista_Caminantes WHERE Caminante = '" + Caminante + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count > 0 Then
                        For Each dr As DataRow In dv.Table.Rows
                            idPersonal = dr("idPersonal").ToString
                            celcaminante = dr("Celular").ToString
                        Next
                        indice = CDate(fechacarga).Year.ToString
                        If CDate(fechacarga).Month.ToString.Length = 1 Then
                            indice = indice + "0" + CDate(fechacarga).Month.ToString
                        Else
                            indice += CDate(fechacarga).Month.ToString
                        End If
                        If CDate(fechacarga).Day.ToString.Length = 1 Then
                            indice += "0" + CDate(fechacarga).Day.ToString
                        Else
                            indice += CDate(fechacarga).Day.ToString
                        End If
                        If CDate(fechacarga).Hour.ToString.Length = 1 Then
                            indice += "0" + CDate(fechacarga).Hour.ToString
                        Else
                            indice += CDate(fechacarga).Hour.ToString
                        End If
                        If CDate(fechacarga).Minute.ToString.Length = 1 Then
                            indice += "0" + CDate(fechacarga).Minute.ToString
                        Else
                            indice += CDate(fechacarga).Minute.ToString
                        End If
                        If CDate(fechacarga).Second.ToString.Length = 1 Then
                            indice += "0" + CDate(fechacarga).Second.ToString
                        Else
                            indice += CDate(fechacarga).Second.ToString
                        End If
                        indice += concepto + Right(celcaminante, 4)
                        'Verificamos el PSR
                        idPSR = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                            Next
                        End If
                        If idPersonal <> "" And idPSR <> "" Then
                            'Verificamos que no exista la misma acreditacion 
                            SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutMovimientos WHERE Indice = '" + indice + "'"
                            dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv1.Table.Rows.Count = 0 Then
                                'A continuación guardamos los datos
                                datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + obs + "', '" + indice + "', '" + nim + "', 'ITEC', '" + Now + "'"
                                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion1.Insert()
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/Sellout/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarTablaDinamica(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String
        Dim dv As DataView
        Dim dv1 As DataView
        Dim fechacarga As String
        Dim fecha As String
        Dim hora As String
        Dim concepto As String
        Dim importe As String
        Dim celcaminante As String
        Dim idPersonal As String
        Dim codigopsr As String
        Dim pospsr As String = ""
        Dim idPSR As String
        Dim indice As String
        'Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice"
        Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, Registro"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(",")
                If x = 0 And datoslinea.Length > 1 Then
                    x += 1
                Else
                    concepto = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    'If concepto = "4" Or concepto = "5" Then
                    If concepto = "4" Then
                        fechacarga = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                        'fecha = Mid(fechacarga, 7, 4) + "-" + Mid(fechacarga, 4, 2) + "-" + Mid(fechacarga, 1, 2)
                        fecha = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                        hidefecha.Value = fecha
                        hora = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                        'hora = Mid(fechacarga, 12, 8)
                        importe = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                        celcaminante = HttpUtility.HtmlDecode(datoslinea(3)).ToString
                        codigopsr = Replace(HttpUtility.HtmlDecode(datoslinea(4)).ToString, Chr(34), "")
                        codigopsr = Replace(Replace(codigopsr, Chr(10), ""), Chr(13), "")
                        'obs = HttpUtility.HtmlDecode(datoslinea(5)).ToString
                        'Si el Celular del Caminante no está lo busco a partir del código del PSR
                        If celcaminante = "" Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT Celular FROM [Vista_PSR] WHERE Activo = 'SI' AND CodigoPSR = '" + codigopsr + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            For Each dr As DataRow In dv.Table.Rows
                                celcaminante = dr("Celular").ToString
                            Next
                        End If
                        'indice = Mid(fechacarga, 7, 4) + Mid(fechacarga, 4, 2) + Mid(fechacarga, 1, 2) + Mid(fechacarga, 12, 2) + Mid(fechacarga, 15, 2) + Mid(fechacarga, 18, 2) + concepto + Right(celcaminante, 4)    
                        indice = CDate(fechacarga).Year.ToString + CDate(fechacarga).Month.ToString + CDate(fechacarga).Day.ToString + CDate(fechacarga).Hour.ToString + CDate(fechacarga).Minute.ToString + CDate(fechacarga).Second.ToString + concepto + Right(celcaminante, 4)
                        'Verificamos el Caminante
                        idPersonal = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPersonal = dr("idPersonal").ToString
                                hideidPersonal.Value = dr("idPersonal").ToString
                            Next
                            'Verificamos el PSR
                            idPSR = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, NroPOS FROM PSR WHERE CodigoPSR = '" + codigopsr + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                    pospsr = dr("NroPOS").ToString
                                Next
                            End If
                            If idPersonal <> "" And idPSR <> "" Then
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutMovimientos WHERE Indice = '" + indice + "' AND Concepto = '" + concepto + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    'A continuación guardamos los datos
                                    datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', '" + Membership.GetUser.ToString + "', '" + Now + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                End If
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/Sellout2/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarPremios(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String
        Dim dv As DataView
        Dim fechacarga As String
        Dim fecha As String
        Dim codigo As String
        Dim concepto As String = "7"
        Dim importe As String
        Dim celcaminante As String
        Dim idPersonal As String
        Dim pospsr As String
        Dim idPSR As String
        Dim indice As String
        Dim hora As String
        Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, Usuario, Registro"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            fecha = CDate(Now.Date).ToShortDateString
            hora = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x = 0 And datoslinea.Length > 1 Then
                    x += 1
                Else
                    fechacarga = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    fecha = Mid(fechacarga, 7, 4) + "-" + Mid(fechacarga, 4, 2) + "-" + Mid(fechacarga, 1, 2)
                    importe = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    codigo = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    indice = Mid(fechacarga, 7, 4) + Mid(fechacarga, 4, 2) + Mid(fechacarga, 1, 2) + concepto + codigo
                    'Verificamos que no exista la misma acreditacion 
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM SelloutMovimientos WHERE Indice = '" + indice + "' AND Concepto = '7'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    If dv.Table.Rows.Count = 0 Then
                        idPersonal = ""
                        celcaminante = ""
                        idPSR = ""
                        pospsr = ""
                        'Verificamos primero si el código es un caminante
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + codigo + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPersonal = dr("idPersonal").ToString
                                celcaminante = codigo
                            Next
                        Else
                            'Como no es un caminante vemos si corresponde a un psr
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante, Celular FROM [Vista_PSR] WHERE Activo = 'SI' AND NroPOS = '" + codigo + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                    pospsr = codigo
                                    idPersonal = dr("idCaminante").ToString
                                    celcaminante = dr("Celular").ToString
                                Next
                            End If
                        End If
                        'A continuación guardamos los datos si están completos
                        If idPersonal <> "" Then
                            datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '', '" + indice + "', '" + Membership.GetUser.ToString + "', '" + Now + "'"
                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                            SqlDataSourceSeleccion1.Insert()
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/SelloutPremios/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function EliminarSellout(ByVal archivo As String)
        Dim indice As String
        Dim def As Encoding = Encoding.Default
        Dim dv As DataView
        Dim concepto As String
        Dim resultado As String = "No eliminados: "
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            While sr.Peek() <> -1
                indice = sr.ReadLine
                If x = 0 And indice.Length > 1 Then
                    x += 1
                Else
                    'Verifico primero si el indiceselloutmovimiento está vinculado a un depósito en selloutdepositos
                    SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento, Concepto FROM SelloutMovimientos WHERE Indice = '" + indice + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        concepto = dr("Concepto").ToString
                        Dim eliminar As Boolean
                        If concepto = 4 Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutDepositos WHERE idSelloutMovimiento IN (SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + indice + "')"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count = 0 Then
                                eliminar = True
                            Else
                                eliminar = False
                            End If
                        Else
                            If concepto = 8 Then
                                eliminar = False
                            Else
                                eliminar = True
                            End If
                        End If
                        If eliminar = True Then
                            'Eliminamos el registro de Sellout 
                            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE Indice = '" + indice + "'"
                            SqlDataSourceSeleccion.Delete()
                        Else
                            resultado = resultado + indice + " "
                        End If
                    Next
                End If
                'Hacemos lo mismo con los DepositosTickets
                SqlDataSourceSeleccion2.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento IS NOT NULL AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutMovimientos)"
                SqlDataSourceSeleccion2.Delete()
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/EliminarSellout/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            labelMessageResultado.Text = resultado
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function AgregarSellout(ByVal archivo As String)
        Dim datoslinea() As String
        Dim datos As String
        Dim dv As DataView
        Dim fechacarga As String
        Dim fecha As String
        Dim hora As String
        Dim concepto As String
        Dim importe As String
        Dim observaciones As String
        Dim celcaminante As String
        Dim idPersonal As String
        Dim pospsr As String
        Dim idPSR As String
        Dim indice As String
        Dim agregados As Integer = 0
        Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, Usuario, Registro"
        Dim def As Encoding = Encoding.Default
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim line As String = ""
            Dim x As Integer = 0
            fecha = CDate(Now.Date).ToShortDateString
            hora = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
            While sr.Peek() <> -1
                datoslinea = sr.ReadLine.Split(";")
                If x = 0 And datoslinea.Length > 1 Then
                    x += 1
                Else
                    fechacarga = HttpUtility.HtmlDecode(datoslinea(0)).ToString
                    fecha = Mid(fechacarga, 7, 4) + "-" + Mid(fechacarga, 4, 2) + "-" + Mid(fechacarga, 1, 2)
                    Dim horacarga As String = HttpUtility.HtmlDecode(datoslinea(1)).ToString
                    hora = CDate(horacarga).Hour.ToString + ":" + CDate(horacarga).Minute.ToString + ":" + CDate(horacarga).Second.ToString
                    celcaminante = HttpUtility.HtmlDecode(datoslinea(2)).ToString
                    concepto = HttpUtility.HtmlDecode(datoslinea(3)).ToString
                    pospsr = HttpUtility.HtmlDecode(datoslinea(5)).ToString
                    observaciones = HttpUtility.HtmlDecode(datoslinea(6)).ToString
                    importe = HttpUtility.HtmlDecode(datoslinea(7)).ToString
                    importe = Replace(CDbl(importe).ToString, ",", ".")
                    If concepto <> "8" Then
                        'Verificamos el Caminante
                        idPersonal = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPersonal = dr("idPersonal").ToString
                                'celcaminante = dr("Celular").ToString
                            Next
                        End If
                        'Hacemos lo propio con el idPSR
                        If Len(pospsr) < 15 Then
                            For i = 1 To (15 - Len(pospsr))
                                pospsr = "0" + pospsr
                            Next
                        End If
                        idPSR = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, NroPOS FROM PSR WHERE CodigoPSR = '" + pospsr + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                                pospsr = dr("NroPOS").ToString
                            Next
                        End If
                        If idPersonal <> "" And idPSR <> "" Then
                            indice = CDate(fechacarga).Year.ToString
                            If CDate(fechacarga).Month.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Month.ToString
                            Else
                                indice += CDate(fechacarga).Month.ToString
                            End If
                            If CDate(fechacarga).Day.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Day.ToString
                            Else
                                indice += CDate(fechacarga).Day.ToString
                            End If
                            If CDate(horacarga).Hour.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(horacarga).Hour.ToString
                            Else
                                indice += CDate(horacarga).Hour.ToString
                            End If
                            If CDate(horacarga).Minute.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(horacarga).Minute.ToString
                            Else
                                indice += CDate(horacarga).Minute.ToString
                            End If
                            If CDate(horacarga).Second.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(horacarga).Second.ToString
                            Else
                                indice += CDate(horacarga).Second.ToString
                            End If
                            indice = indice + concepto + Right(celcaminante, 4)
                            'Verificamos si el índice existe para guardar los datos
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + indice + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count = 0 Then
                                'A continuación guardamos los datos
                                '"Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice"
                                datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + observaciones + "', '" + indice + "', '" + Membership.GetUser.ToString + "', '" + Now + "'"
                                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion1.Insert()
                                agregados += 1
                            End If
                        End If
                    End If
                End If
            End While
            sr.Close()
            Dim path As String = Server.MapPath("~/Administracion/ArchivosCSV/AgregarSellout/")
            'Eliminamos los archivos en esa carpeta
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            Return True
        Catch ex As Exception
            labelMessageResultado.Text = "Agregados = " + agregados.ToString + " - Error: " + ex.ToString
            Return False
        End Try
    End Function

    Private Function ImportarPretups(ByVal archivo As String)
        Dim datos As String
        Dim dv As DataView
        Dim dv1 As DataView
        Dim fechacarga As String
        Dim fecha As String
        Dim hora As String
        Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, IndicePretups, Registro"
        Dim def As Encoding = Encoding.Default
        Dim resultado As String = ""
        Dim totalregistros As Integer = 0
        Dim totalprocesados As Integer = 0
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 0 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    Dim datoslinea As String() = lineas(i).Split(";")
                    'Si la categoría no es VENDEDOR no importamos
                    Dim categoria As String = Replace(HttpUtility.HtmlDecode(datoslinea(57)).ToString, Chr(34), "")
                    If categoria = "VENDEDOR" Then
                        totalregistros += 1
                        Dim agregar As Boolean = False
                        Dim indicepretups As String = HttpUtility.HtmlDecode(datoslinea(51)).ToString
                        indicepretups = Replace(indicepretups, Chr(34), "").ToString
                        Dim datocaminante As String() = Split(Replace(HttpUtility.HtmlDecode(datoslinea(49)).ToString, Chr(34), ""), "(")
                        Dim celcaminante As String = Replace(datocaminante(1).ToString, ")", "")
                        fechacarga = Replace(HttpUtility.HtmlDecode(datoslinea(55)).ToString, Chr(34), "")
                        fecha = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                        hora = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                        Dim concepto As String = "1"
                        Dim importe As String = Replace(HttpUtility.HtmlDecode(datoslinea(60)).ToString, Chr(34), "")
                        importe = Replace(importe, ",", "")
                        Dim datopsr As String() = Split(Replace(HttpUtility.HtmlDecode(datoslinea(50)).ToString, Chr(34), ""), "(")
                        Dim pospsr As String = Replace(datopsr(1).ToString, ")", "")
                        'Verificamos el Caminante
                        Dim idPersonal As String = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "' AND idPersonalCategoria = '1' AND Egreso = ''"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPersonal = dr("idPersonal").ToString
                            Next
                            Dim indice As String = CDate(fechacarga).Year.ToString
                            If CDate(fechacarga).Month.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Month.ToString
                            Else
                                indice += CDate(fechacarga).Month.ToString
                            End If
                            If CDate(fechacarga).Day.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Day.ToString
                            Else
                                indice += CDate(fechacarga).Day.ToString
                            End If
                            If CDate(fechacarga).Hour.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Hour.ToString
                            Else
                                indice += CDate(fechacarga).Hour.ToString
                            End If
                            If CDate(fechacarga).Minute.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Minute.ToString
                            Else
                                indice += CDate(fechacarga).Minute.ToString
                            End If
                            If CDate(fechacarga).Second.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Second.ToString
                            Else
                                indice += CDate(fechacarga).Second.ToString
                            End If
                            indice = indice + concepto + Right(celcaminante, 4)
                            'Verificamos el PSR
                            Dim idPSR As String = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                Next
                            Else
                                If resultado = "" Then
                                    resultado = "NroPOS: " + pospsr
                                Else
                                    resultado = resultado + ", NroPOS: " + pospsr
                                End If
                            End If
                            If idPersonal <> "" And idPSR <> "" Then
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Concepto = '1' AND Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    agregar = True
                                Else
                                    agregar = False
                                End If
                                If agregar = True Then
                                    'A continuación guardamos los datos
                                    datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', 'pretups', '" + indicepretups + "', '" + Now + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                    totalprocesados += 1
                                End If
                            End If
                        Else
                            If resultado = "" Then
                                resultado = "CelCaminante: " + celcaminante
                            Else
                                resultado = resultado + ", CelCaminante: " + celcaminante
                            End If
                        End If
                    End If
                End If
            Next
            If resultado <> "" Then
                resultado += ". "
            End If
            resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados)
            Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                File.Delete(filepath)
            Next
            'Al haberse actualizado las ventas y tener los pagos en este momento se actualiza la deuda total, entonces generamos la hoja de ruta
            GenerarHojasdeRuta()
            Return resultado
        Catch ex As Exception
            resultado = "Error: " + resultado + ". " + ex.ToString
            Return resultado
        End Try
    End Function

    Private Function ImportarPretupsNew(ByVal archivo As String)
        Dim dv As DataView
        Dim dv1 As DataView
        Dim def As Encoding = Encoding.Default
        Dim resultado As String = ""
        Dim totalregistros As Integer = 0
        Dim totalprocesados As Integer = 0
        Dim sinPSR As Integer = 0
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 0 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    Dim datoslinea As String() = lineas(i).Split(";")
                    'Si la categoría no es VENDEDOR no importamos
                    Dim categoria As String = Replace(HttpUtility.HtmlDecode(datoslinea(57)).ToString, Chr(34), "")
                    Dim tipo As String = Replace(HttpUtility.HtmlDecode(datoslinea(58)).ToString, Chr(34), "")
                    If categoria = "VENDEDOR" Or (categoria = "MINORISTA" And tipo <> "BACKOFFICE") Then
                        totalregistros += 1
                        Dim agregar As Boolean = False
                        Dim indicepretups As String = HttpUtility.HtmlDecode(datoslinea(51)).ToString
                        indicepretups = Replace(indicepretups, Chr(34), "").ToString
                        Dim datocaminante As String() = Split(Replace(HttpUtility.HtmlDecode(datoslinea(49)).ToString, Chr(34), ""), "(")
                        Dim celcaminante As String = Replace(datocaminante(1).ToString, ")", "")
                        Dim fechacarga As String = Replace(HttpUtility.HtmlDecode(datoslinea(55)).ToString, Chr(34), "")
                        Dim fecha As String = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                        Dim hora As String = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                        Dim concepto As String
                        If categoria = "VENDEDOR" Then
                            concepto = "1"
                        Else
                            concepto = "2"
                        End If
                        Dim importe As String = Replace(HttpUtility.HtmlDecode(datoslinea(60)).ToString, Chr(34), "")
                        importe = Replace(importe, ",", "")
                        Dim datopsr As String() = Split(Replace(HttpUtility.HtmlDecode(datoslinea(50)).ToString, Chr(34), ""), "(")
                        Dim pospsr As String = Replace(datopsr(1).ToString, ")", "")
                        'Verificamos el PSR
                        Dim idPSR As String = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                            Next
                        Else
                            If resultado = "" Then
                                resultado = "NroPOS: " + pospsr
                            Else
                                resultado = resultado + ", NroPOS: " + pospsr
                            End If
                            sinPSR += 1
                        End If
                        If idPSR <> "" Then
                            'Verificamos el Caminante si el Concepto = 1
                            Dim idPersonal As String = ""
                            If concepto = "1" Then
                                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "' AND idPersonalCategoria = '1' AND Egreso = ''"
                                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv.Table.Rows.Count > 0 Then
                                    For Each dr As DataRow In dv.Table.Rows
                                        idPersonal = dr("idPersonal").ToString
                                    Next
                                    Dim indice As String = CDate(fechacarga).Year.ToString
                                    If CDate(fechacarga).Month.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Month.ToString
                                    Else
                                        indice += CDate(fechacarga).Month.ToString
                                    End If
                                    If CDate(fechacarga).Day.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Day.ToString
                                    Else
                                        indice += CDate(fechacarga).Day.ToString
                                    End If
                                    If CDate(fechacarga).Hour.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Hour.ToString
                                    Else
                                        indice += CDate(fechacarga).Hour.ToString
                                    End If
                                    If CDate(fechacarga).Minute.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Minute.ToString
                                    Else
                                        indice += CDate(fechacarga).Minute.ToString
                                    End If
                                    If CDate(fechacarga).Second.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Second.ToString
                                    Else
                                        indice += CDate(fechacarga).Second.ToString
                                    End If
                                    indice = indice + concepto + Right(celcaminante, 4)
                                    If idPersonal <> "" And idPSR <> "" Then
                                        'Verificamos que no exista la misma acreditacion 
                                        SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Concepto = '1' AND Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
                                        dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                        If dv1.Table.Rows.Count = 0 Then
                                            agregar = True
                                        Else
                                            agregar = False
                                        End If
                                        If agregar = True Then
                                            'A continuación guardamos los datos
                                            Dim datos As String = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', 'pretups', '" + indicepretups + "', '" + Now + "'"
                                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr("Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, IndicePretups, Registro") + ") VALUES (" + CStr(datos) + ")"
                                            SqlDataSourceSeleccion1.Insert()
                                            totalprocesados += 1
                                        End If
                                    End If
                                Else
                                    If resultado = "" Then
                                        resultado = "CelCaminante: " + celcaminante
                                    Else
                                        resultado = resultado + ", CelCaminante: " + celcaminante
                                    End If
                                End If
                            Else
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento2 FROM SelloutMovimientos2 WHERE Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    agregar = True
                                Else
                                    agregar = False
                                End If
                                If agregar = True Then
                                    'A continuación guardamos los datos
                                    '"Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups"
                                    Dim datos2 As String = "'" + fecha + "', '" + hora + "', '" + importe + "', '" + pospsr + "', '" + idPSR + "', '" + indicepretups + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos2 (" + CStr("Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups") + ") VALUES (" + CStr(datos2) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                    totalprocesados += 1
                                End If
                            End If
                        Else
                            totalprocesados += 1
                        End If
                    End If
                End If
            Next
            If resultado <> "" Then
                resultado += ". "
            End If
            resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados) + ". Sin PSR: " + CStr(sinPSR)
            Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                File.Delete(filepath)
            Next
            'Al haberse actualizado las ventas y tener los pagos en este momento se actualiza la deuda total, entonces generamos la hoja de ruta
            GenerarHojasdeRuta()
            Return resultado
        Catch ex As Exception
            resultado = "Error: " + resultado + ". " + ex.ToString
            Return resultado
        End Try
    End Function

    Private Function ImportarPretups2025(ByVal archivo As String)
        Dim dv As DataView
        Dim dv1 As DataView
        Dim def As Encoding = Encoding.Default
        Dim resultado As String = ""
        Dim totalautocompra As Integer = 0
        Dim totalvtacaminante As Integer = 0
        Dim sinPSR As Integer = 0
        Dim concepto As String = ""
        Dim agregar As Boolean = False
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 16 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    Dim datoslinea As String() = lineas(i).Split(",")
                    'Si la categoría no es VENDEDOR no importamos
                    Dim usuarioorigen As String = datoslinea(2).ToString
                    Dim usuariodestino As String = datoslinea(3).ToString
                    If usuarioorigen.Contains("DERBY") Then
                        concepto = "2" 'Autocompra
                    Else
                        concepto = "1" 'Venta Caminante
                    End If
                    Dim indicepretups As String = HttpUtility.HtmlDecode(datoslinea(4)).ToString
                        indicepretups = Replace(indicepretups, Chr(34), "").ToString
                        Dim fechacarga As String = Replace(HttpUtility.HtmlDecode(datoslinea(7)).ToString, Chr(34), "")
                        Dim fecha As String = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                        Dim hora As String = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                        Dim importe As String = Replace(HttpUtility.HtmlDecode(datoslinea(9)).ToString, Chr(34), "")
                        'Verificamos el PSR
                        Dim datopsr As String() = Split(usuariodestino, "(")
                        Dim pospsr As String = Replace(datopsr(1).ToString, ")", "")
                        Dim idPSR As String = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR FROM PSR WHERE NroPOS = '" + pospsr + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                            Next
                        End If
                        If idPSR <> "" Then
                            'Verificamos el Caminante si el Concepto = 1
                            Dim idPersonal As String = ""
                            If concepto = "1" Then
                                Dim datocaminante As String() = Split(usuarioorigen, "(")
                                Dim celcaminante As String = Replace(datocaminante(1).ToString, ")", "")
                                SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "' AND idPersonalCategoria = '1' AND Egreso = ''"
                                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv.Table.Rows.Count > 0 Then
                                    For Each dr As DataRow In dv.Table.Rows
                                        idPersonal = dr("idPersonal").ToString
                                    Next
                                    Dim indice As String = CDate(fechacarga).Year.ToString
                                    If CDate(fechacarga).Month.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Month.ToString
                                    Else
                                        indice += CDate(fechacarga).Month.ToString
                                    End If
                                    If CDate(fechacarga).Day.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Day.ToString
                                    Else
                                        indice += CDate(fechacarga).Day.ToString
                                    End If
                                    If CDate(fechacarga).Hour.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Hour.ToString
                                    Else
                                        indice += CDate(fechacarga).Hour.ToString
                                    End If
                                    If CDate(fechacarga).Minute.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Minute.ToString
                                    Else
                                        indice += CDate(fechacarga).Minute.ToString
                                    End If
                                    If CDate(fechacarga).Second.ToString.Length = 1 Then
                                        indice = indice + "0" + CDate(fechacarga).Second.ToString
                                    Else
                                        indice += CDate(fechacarga).Second.ToString
                                    End If
                                    indice = indice + concepto + Right(celcaminante, 4)
                                    If idPersonal <> "" And idPSR <> "" Then
                                        'Verificamos que no exista la misma acreditacion 
                                        SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Concepto = '1' AND Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
                                        dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                        If dv1.Table.Rows.Count = 0 Then
                                            agregar = True
                                        Else
                                            agregar = False
                                        End If
                                        If agregar = True Then
                                            'A continuación guardamos los datos
                                            Dim datos As String = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', 'pretups', '" + indicepretups + "', '" + Now + "'"
                                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr("Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, IndicePretups, Registro") + ") VALUES (" + CStr(datos) + ")"
                                            SqlDataSourceSeleccion1.Insert()
                                            totalvtacaminante += 1
                                        End If
                                    End If
                                End If
                            Else
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento2 FROM SelloutMovimientos2 WHERE Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    agregar = True
                                Else
                                    agregar = False
                                End If
                                If agregar = True Then
                                    'A continuación guardamos los datos
                                    '"Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups"
                                    Dim datos2 As String = "'" + fecha + "', '" + hora + "', '" + importe + "', '" + pospsr + "', '" + idPSR + "', '" + indicepretups + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos2 (" + CStr("Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups") + ") VALUES (" + CStr(datos2) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                    totalautocompra += 1
                                End If
                            End If
                        End If
                    End If
            Next
            If resultado <> "" Then
                resultado += ". "
            End If
            resultado = resultado + "Total Autocompras: " + CStr(totalautocompra) + ". Total Vta.Caminante: " + CStr(totalvtacaminante) + "."
            Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                File.Delete(filepath)
            Next
            'Al haberse actualizado las ventas y tener los pagos en este momento se actualiza la deuda total, entonces generamos la hoja de ruta
            GenerarHojasdeRuta()
            Return resultado
        Catch ex As Exception
            resultado = "Error: " + resultado + ". " + ex.ToString
            Return resultado
        End Try
    End Function

    'Private Function ImportarItecVtaCaminante(ByVal archivo As String)
    '    Dim dv As DataView
    '    Dim dv1 As DataView
    '    Dim def As Encoding = Encoding.Default
    '    Dim resultado As String = ""
    '    Dim totalregistros As Integer = 0
    '    Dim totalprocesados As Integer = 0
    '    Dim sinPSR As Integer = 0
    '    Dim concepto As String
    '    Dim fecha As String
    '    Try
    '        'Abro el archivo que se importó
    '        Dim sr As New StreamReader(archivo, System.Text.Encoding.UTF8)
    '        Dim contenido As String = sr.ReadToEnd()
    '        sr.Close()
    '        Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
    '        For i = 0 To lineas.Count - 1
    '            If lineas(i).ToString <> "" Then
    '                Dim datoslinea As String() = lineas(i).Split(";")
    '                Dim origen As String = Replace(HttpUtility.HtmlDecode(datoslinea(24)).ToString, Chr(34), "")
    '                If origen = "APPITEC" Then
    '                    concepto = "1"
    '                Else
    '                    concepto = "2"
    '                End If
    '                totalregistros += 1
    '                Dim agregar As Boolean = False
    '                Dim codigoPSR As String = Replace(HttpUtility.HtmlDecode(datoslinea(1)).ToString, Chr(39), "")
    '                Dim fechahora As String = datoslinea(0).ToString
    '                Dim fechasola As String = Left(fechahora, fechahora.Length - 5)
    '                Dim fechacarga As String() = Split(fechasola, "/")
    '                fecha = fechacarga(2) + "-"
    '                If fechacarga(1).Length = 1 Then
    '                    fecha = fecha + "0" + fechacarga(1) + "-"
    '                Else
    '                    fecha = fecha + fechacarga(1) + "-"
    '                End If
    '                If fechacarga(0).Length = 1 Then
    '                    fecha = fecha + "0" + fechacarga(0)
    '                Else
    '                    fecha = fecha + fechacarga(0)
    '                End If
    '                Dim hora As String = Right(fechahora, 5) + ":00"
    '                Dim importe As String = datoslinea(15).ToString
    '                'Verificamos el PSR
    '                Dim idPSR As String = ""
    '                SqlDataSourceSeleccion.SelectCommand = "SELECT P.idPSR, C.idPersonal, C.Celular FROM PSR AS P INNER JOIN Personal AS C ON C.idPersonal = P.idCaminante WHERE P.CodigoPSR = '" + codigoPSR + "'"
    '                dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
    '                If dv.Table.Rows.Count > 0 Then
    '                    For Each dr As DataRow In dv.Table.Rows
    '                        idPSR = dr("idPSR").ToString
    '                    Next
    '                Else
    '                    If resultado = "" Then
    '                        resultado = "Cód.PSR: " + codigoPSR
    '                    Else
    '                        resultado = resultado + ", Cód.PSR: " + codigoPSR
    '                    End If
    '                    sinPSR += 1
    '                End If
    '                If idPSR <> "" Then
    '                    'Verificamos el Caminante si el Concepto = 1
    '                    Dim idPersonal As String = ""
    '                    If concepto = "1" Then
    '                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "' AND idPersonalCategoria = '1' AND Egreso = ''"
    '                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
    '                        If dv.Table.Rows.Count > 0 Then
    '                            For Each dr As DataRow In dv.Table.Rows
    '                                idPersonal = dr("idPersonal").ToString
    '                            Next
    '                            Dim indice As String = CDate(fechacarga).Year.ToString
    '                            If CDate(fechacarga).Month.ToString.Length = 1 Then
    '                                indice = indice + "0" + CDate(fechacarga).Month.ToString
    '                            Else
    '                                indice += CDate(fechacarga).Month.ToString
    '                            End If
    '                            If CDate(fechacarga).Day.ToString.Length = 1 Then
    '                                indice = indice + "0" + CDate(fechacarga).Day.ToString
    '                            Else
    '                                indice += CDate(fechacarga).Day.ToString
    '                            End If
    '                            If CDate(fechacarga).Hour.ToString.Length = 1 Then
    '                                indice = indice + "0" + CDate(fechacarga).Hour.ToString
    '                            Else
    '                                indice += CDate(fechacarga).Hour.ToString
    '                            End If
    '                            If CDate(fechacarga).Minute.ToString.Length = 1 Then
    '                                indice = indice + "0" + CDate(fechacarga).Minute.ToString
    '                            Else
    '                                indice += CDate(fechacarga).Minute.ToString
    '                            End If
    '                            If CDate(fechacarga).Second.ToString.Length = 1 Then
    '                                indice = indice + "0" + CDate(fechacarga).Second.ToString
    '                            Else
    '                                indice += CDate(fechacarga).Second.ToString
    '                            End If
    '                            indice = indice + concepto + Right(celcaminante, 4)
    '                            If idPersonal <> "" And idPSR <> "" Then
    '                                'Verificamos que no exista la misma acreditacion 
    '                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Concepto = '1' AND Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
    '                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
    '                                If dv1.Table.Rows.Count = 0 Then
    '                                    agregar = True
    '                                Else
    '                                    agregar = False
    '                                End If
    '                                If agregar = True Then
    '                                    'A continuación guardamos los datos
    '                                    Dim datos As String = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', 'pretups', '" + indicepretups + "', '" + Now + "'"
    '                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr("Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, IndicePretups, Registro") + ") VALUES (" + CStr(datos) + ")"
    '                                    SqlDataSourceSeleccion1.Insert()
    '                                    totalprocesados += 1
    '                                End If
    '                            End If
    '                        Else
    '                            If resultado = "" Then
    '                                resultado = "CelCaminante: " + celcaminante
    '                            Else
    '                                resultado = resultado + ", CelCaminante: " + celcaminante
    '                            End If
    '                        End If
    '                    Else
    '                        'Verificamos que no exista la misma acreditacion 
    '                        SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento2 FROM SelloutMovimientos2 WHERE Fecha = '" + fecha + "' AND IndicePretups = '" + indicepretups + "'"
    '                        dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
    '                        If dv1.Table.Rows.Count = 0 Then
    '                            agregar = True
    '                        Else
    '                            agregar = False
    '                        End If
    '                        If agregar = True Then
    '                            'A continuación guardamos los datos
    '                            '"Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups"
    '                            Dim datos2 As String = "'" + fecha + "', '" + hora + "', '" + importe + "', '" + pospsr + "', '" + idPSR + "', '" + indicepretups + "'"
    '                            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos2 (" + CStr("Fecha, Hora, Importe, NroPosPSR, idPSR, IndicePretups") + ") VALUES (" + CStr(datos2) + ")"
    '                            SqlDataSourceSeleccion1.Insert()
    '                            totalprocesados += 1
    '                        End If
    '                    End If
    '                Else
    '                    totalprocesados += 1
    '                End If
    '            End If
    '        Next
    '        If resultado <> "" Then
    '            resultado += ". "
    '        End If
    '        resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados) + ". Sin PSR: " + CStr(sinPSR)
    '        Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
    '        'Al final eliminamos el archivo     
    '        For Each filepath As String In Directory.GetFiles(myFilePath)
    '            File.Delete(filepath)
    '        Next
    '        'Al haberse actualizado las ventas y tener los pagos en este momento se actualiza la deuda total, entonces generamos la hoja de ruta
    '        GenerarHojasdeRuta()
    '        Return resultado
    '    Catch ex As Exception
    '        resultado = "Error: " + resultado + ". " + ex.ToString
    '        Return resultado
    '    End Try
    'End Function

    Private Sub GenerarHojasdeRuta()
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'GenerarHojasdeRuta', 'Inicio')"
        SqlDataSourceSeleccion.Insert()
        'Generamos para el día actual las hojas de ruta de los caminantes activos siempre que no sea domingo
        'Tenemos que tomar de aca el día de la semana actual
        Dim diasemana As Integer = Weekday(CDate(Today).ToShortDateString, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
        If diasemana < 6 Then
            'El código de la hoja de ruta está conformado por año+mes(2 dígitos)+día(2 dígitos)+4 últimos celular
            Dim hruta As String
            hruta = Today.Year.ToString
            If Today.Month.ToString.Length = 1 Then
                hruta = hruta + "0" + Today.Month.ToString
            Else
                hruta += Today.Month.ToString
            End If
            If Today.Day.ToString.Length = 1 Then
                hruta = hruta + "0" + Today.Day.ToString
            Else
                hruta += Today.Day.ToString
            End If
            Dim hrutapersonal As String
            Dim idpersonal As String
            Dim idhruta As String = ""
            Dim dv As DataView
            Dim dv1 As DataView
            Dim dv2 As DataView
            Dim consulta As String = ""
            Dim porvisitar As String = ""
            Dim porcobrar As String = ""
            If diasemana = 1 Then
                consulta = "P.Lunes = '1'"
            Else
                If diasemana = 2 Then
                    consulta = "P.Martes = '1'"
                Else
                    If diasemana = 3 Then
                        consulta = "P.Miercoles = '1'"
                    Else
                        If diasemana = 4 Then
                            consulta = "P.Jueves = '1'"
                        Else
                            If diasemana = 5 Then
                                consulta = "(P.Viernes = '1' OR P.Sabado = '1')"
                            End If
                        End If
                    End If
                End If
            End If
            'Recorremos los caminantes activos
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal AS idCaminante, Celular FROM Vista_Caminantes WHERE idCaminante IN (SELECT idCaminante FROM Vista_PSRActivos) ORDER BY idCaminante"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hrutapersonal = hruta + Right(dr("Celular").ToString, 4)
                idpersonal = dr("idCaminante").ToString
                'Si la Hoja de ruta no existe la generamos
                SqlDataSourceSeleccion1.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                If dv1.Table.Rows.Count = 0 Then
                    SqlDataSourceSeleccion2.InsertCommand = "INSERT INTO Hrutas (Hruta, Estado, Fecha, idCaminante) VALUES ('" + hrutapersonal + "', 'Abierta', GETDATE(), '" + idpersonal + "')"
                    SqlDataSourceSeleccion2.Insert()
                    'Buscamos el idHruta
                    SqlDataSourceSeleccion2.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                    dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr2 As DataRow In dv2.Table.Rows
                        idhruta = dr2("idHruta").ToString
                    Next
                    'Calculamos el resumen para insertar (TotalPSR a visitar hoy, PorCobrar)
                    SqlDataSourceSeleccion2.SelectCommand = "SELECT COUNT(P.idPSR) AS PorVisitar, SUM(S.DeudaTotal) AS PorCobrar FROM PSR AS P JOIN Vista_SelloutPSRDeudaTotalNew AS S ON S.idPSR = P.idPSR WHERE P.Activo = '1' AND P.idCaminante = '" + idpersonal + "' AND " + consulta + ""
                    dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr2 As DataRow In dv2.Table.Rows
                        porvisitar = dr2("PorVisitar").ToString
                        porcobrar = Replace(dr2("PorCobrar").ToString, ",", ".")
                        If porcobrar = "" Then
                            porcobrar = "0"
                        End If
                    Next
                    'Actualizamos los datos en la tabla Hrutas
                    SqlDataSourceSeleccion2.UpdateCommand = "UPDATE Hrutas SET TotalPSR = '" + porvisitar + "', PorCobrar = '" + porcobrar + "' WHERE idHruta = '" + idhruta + "'"
                    SqlDataSourceSeleccion2.Update()
                Else
                    'Buscamos el idHruta
                    SqlDataSourceSeleccion2.SelectCommand = "SELECT idHruta FROM Hrutas WHERE Hruta = '" + hrutapersonal + "'"
                    dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr2 As DataRow In dv2.Table.Rows
                        idhruta = dr2("idHruta").ToString
                    Next
                    'Calculamos el resumen para insertar (TotalPSR a visitar hoy, PorCobrar)
                    SqlDataSourceSeleccion2.SelectCommand = "SELECT COUNT(P.idPSR) AS PorVisitar, SUM(S.DeudaTotal) AS PorCobrar FROM PSR AS P JOIN Vista_SelloutPSRDeudaTotalNew AS S ON S.idPSR = P.idPSR WHERE P.Activo = '1' AND P.idCaminante = '" + idpersonal + "' AND " + consulta + ""
                    dv2 = CType(SqlDataSourceSeleccion2.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr2 As DataRow In dv2.Table.Rows
                        porvisitar = dr2("PorVisitar").ToString
                        porcobrar = Replace(dr2("PorCobrar").ToString, ",", ".")
                    Next
                    If porcobrar = "" Then
                        porcobrar = "0"
                    End If
                    'Actualizamos los datos en la tabla Hrutas
                    SqlDataSourceSeleccion2.UpdateCommand = "UPDATE Hrutas SET TotalPSR = '" + porvisitar + "', PorCobrar = '" + porcobrar + "' WHERE idHruta = '" + idhruta + "'"
                    SqlDataSourceSeleccion2.Update()
                End If
            Next
        End If
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Actualizaciones (Fecha, Actividad, Resultado) VALUES (GETDATE(), 'GenerarHojasdeRuta', 'Fin')"
        SqlDataSourceSeleccion.Insert()
    End Sub

    Private Function ImportarPretupsPSR(ByVal archivo As String)
        'Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario"
        Dim campos As String = "IndicePretups, Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, NIM, Registro"
        Dim def As Encoding = Encoding.Default
        Dim resultado As String = ""
        Dim totalregistros As Integer = 0
        Dim totalprocesados As Integer = 0
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 0 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    Dim datoslinea As String() = lineas(i).Split(";")
                    'Si la categoría no es VENDEDOR no importamos
                    Dim categoria As String = Replace(HttpUtility.HtmlDecode(datoslinea(44)).ToString, Chr(34), "")
                    If categoria = "Recarga Cliente Final" Then
                        totalregistros += 1
                        Dim indicepretups As String = Replace(HttpUtility.HtmlDecode(datoslinea(36)).ToString, Chr(34), "")
                        Dim pospsr As String = Replace(HttpUtility.HtmlDecode(datoslinea(40)).ToString, Chr(34), "")
                        Dim importe As String = Replace(HttpUtility.HtmlDecode(datoslinea(47)).ToString, Chr(34), "")
                        importe = Replace(importe, ",", "")
                        Dim nim As String = Replace(HttpUtility.HtmlDecode(datoslinea(42)).ToString, Chr(34), "")
                        Dim fechacarga As String = Replace(HttpUtility.HtmlDecode(datoslinea(36)).ToString, Chr(34), "")
                        Dim fecha As String = "20" + Mid(fechacarga, 5, 2) + "-" + Mid(fechacarga, 3, 2) + "-" + Mid(fechacarga, 1, 2)
                        Dim hora As String = Mid(fechacarga, 7, 2)
                        Dim datoshora As String() = datoslinea(37).ToString.Split(":")
                        Dim minutos As String = datoshora(1).ToString
                        Dim segundos As String = Left(datoshora(2).ToString, 2)
                        Dim horanew As String = hora + ":" + minutos + ":" + segundos
                        'Obtenemos idPSR y Caminante
                        Dim idPersonal As String = ""
                        Dim idPSR As String = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante, Celular FROM PSR INNER JOIN Personal ON Personal.idPersonal = PSR.idCaminante WHERE NroPOS = '" + pospsr + "'"
                        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            Dim celcaminante As String = ""
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                                idPersonal = dr("idCaminante").ToString
                                celcaminante = dr("Celular").ToString
                            Next
                            If idPersonal <> "" And idPSR <> "" Then
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento6 FROM SelloutMovimientos6 WHERE Fecha = '" + fecha + "' AND idPersonal = '" + idPersonal + "' AND IndicePretups = '" + indicepretups + "'"
                                Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    'A continuación guardamos los datos
                                    'IndicePretups, Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, NIM, Registro
                                    Dim datos As String = "'" + indicepretups + "', '" + fecha + "', '" + horanew + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + nim + "', '" + Now + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos6 (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                    totalprocesados += 1
                                End If
                            End If
                        Else
                            If resultado = "" Then
                                resultado = "NroPOS: " + pospsr
                            Else
                                resultado = resultado + ", NroPOS: " + pospsr
                            End If
                        End If
                    End If
                End If
            Next
            If resultado <> "" Then
                resultado += ". "
            End If
            resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados)
            Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                File.Delete(filepath)
            Next
            Return resultado
        Catch ex As Exception
            resultado = "Error: " + resultado + ". " + ex.ToString
            Return resultado
        End Try
    End Function

    Private Function ImportarPretupsPSRNew(ByVal archivo As String)
        'Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario"
        Dim campos As String = "IndicePretups, Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, NIM, Registro"
        Dim def As Encoding = Encoding.Default
        Dim resultado As String = ""
        Dim totalregistros As Integer = 0
        Dim totalprocesados As Integer = 0
        Dim totalactualizados As Integer = 0
        Try
            'Abro el archivo que se importó
            Dim sr As New StreamReader(archivo, Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim lineas As String() = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 15 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    Dim datoslinea As String() = lineas(i).Split(",")
                    'Si la categoría no es VENDEDOR no importamos
                    Dim categoria As String = Replace(HttpUtility.HtmlDecode(datoslinea(8)).ToString, Chr(34), "")
                    If categoria = "Recarga Cliente Final" Then
                        Dim exitoso As String = datoslinea(7).ToString
                        If exitoso = "Exitoso" Then
                            totalregistros += 1
                            Dim indicepretups As String = datoslinea(1).ToString
                            Dim nim As String = datoslinea(9).ToString
                            Dim pospsr As String = datoslinea(10).ToString
                            Dim importe As String = datoslinea(6).ToString
                            'importe = Replace(importe, ",", "")                       
                            Dim fecha As String = "20" + Mid(indicepretups, 5, 2) + "-" + Mid(indicepretups, 3, 2) + "-" + Mid(indicepretups, 1, 2)
                            Dim horanew As String = datoslinea(3).ToString
                            'Obtenemos idPSR y Caminante
                            Dim idPersonal As String = ""
                            Dim idPSR As String = ""
                            SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante, Celular FROM PSR INNER JOIN Personal ON Personal.idPersonal = PSR.idCaminante WHERE NroPOS = '" + pospsr + "'"
                            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                            If dv.Table.Rows.Count > 0 Then
                                Dim celcaminante As String = ""
                                For Each dr As DataRow In dv.Table.Rows
                                    idPSR = dr("idPSR").ToString
                                    idPersonal = dr("idCaminante").ToString
                                    celcaminante = dr("Celular").ToString
                                Next
                                If idPersonal <> "" And idPSR <> "" Then
                                    'Verificamos que no exista la misma acreditacion 
                                    SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento6 FROM SelloutMovimientos6 WHERE Fecha = '" + fecha + "' AND idPersonal = '" + idPersonal + "' AND IndicePretups = '" + indicepretups + "'"
                                    Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                    If dv1.Table.Rows.Count = 0 Then
                                        'A continuación guardamos los datos
                                        'IndicePretups, Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, NIM, Registro
                                        Dim datos As String = "'" + indicepretups + "', '" + fecha + "', '" + horanew + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + nim + "', '" + Now + "'"
                                        SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos6 (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                        SqlDataSourceSeleccion1.Insert()
                                        totalprocesados += 1
                                    Else
                                        'Actualizamos NIM
                                        SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutMovimientos6 SET NIM = '" + nim + "' WHERE Fecha = '" + fecha + "' AND idPersonal = '" + idPersonal + "' AND IndicePretups = '" + indicepretups + "'"
                                        SqlDataSourceSeleccion1.Update()
                                        totalactualizados += 1
                                    End If
                                End If
                            Else
                                If resultado = "" Then
                                    resultado = "NroPOS: " + pospsr
                                Else
                                    resultado = resultado + ", NroPOS: " + pospsr
                                End If
                            End If
                        End If
                    End If
                End If
            Next
            If resultado <> "" Then
                resultado += ". "
            End If
            resultado = resultado + "Registros: " + CStr(totalregistros) + ". Procesados: " + CStr(totalprocesados) + ". Actualizados: " + CStr(totalactualizados)
            Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                File.Delete(filepath)
            Next
            Return resultado
        Catch ex As Exception
            resultado = "Error: " + resultado + ". " + ex.ToString
            Return resultado
        End Try
    End Function

    Protected Sub ImgBBuscarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarAcreditacion.Click
        labelMessageResultado.Text = ""
        hideConceptoFiltro.Value = ""
        'Validamos los datos para hacer la búsqueda
        If CDate(txtFechaDesde.Text.ToString) > CDate(txtFechaHasta.Text.ToString) Then
            labelMessageResultado.Text = "Revise la secuencia de las Fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            labelMessageResultado.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        Dim consulta As String = "Fecha >= '" + CDate(txtFechaDesde.Text).Year.ToString + "-" + CDate(txtFechaDesde.Text).Month.ToString + "-" + CDate(txtFechaDesde.Text).Day.ToString + "'"
        consulta = consulta + " AND Fecha <= '" + CDate(txtFechaHasta.Text).Year.ToString + "-" + CDate(txtFechaHasta.Text).Month.ToString + "-" + CDate(txtFechaHasta.Text).Day.ToString + "'"
        If DropDownListCaminantesFiltro.SelectedItem.Text.ToString <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + hideidCaminanteFiltro.Value + "' "
        End If
        hideidCaminanteConsulta.Value = hideidCaminanteFiltro.Value
        If txtPSR.Text <> "" Then
            consulta = consulta + " AND DetallePSR like '%" + txtPSR.Text.ToString + "%' "
            DropDownListPSRFiltro.SelectedIndex = -1
            hideidPSRFiltro.Value = ""
        Else
            If DropDownListPSRFiltro.SelectedItem.Text.ToString <> "Todos" Then
                consulta = consulta + " AND idPSR = '" + hideidPSRFiltro.Value + "' "
            End If
        End If
        If DropDownListConceptosFiltro.SelectedItem.Text.ToString <> "Todos (1-4-9)" Then
            hideConceptoFiltro.Value = DropDownListConceptosFiltro.SelectedValue
            If hideConceptoFiltro.Value <> "6" Then
                consulta = consulta + "AND Concepto ='" + hideConceptoFiltro.Value + "' "
            End If
        End If
        consulta += " ORDER BY Fecha DESC, Hora DESC"
        hideconsulta.Value = consulta
        If hideConceptoFiltro.Value <> "6" Then
            SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + consulta
            GridViewDatosAcreditacion.Visible = True
            GridViewDatos6.Visible = False
            GridViewDatosAcreditacion.DataBind()
            txtTotalConsultaAcreditacion.Text = GridViewDatosAcreditacion.Rows.Count.ToString
            If GridViewDatosAcreditacion.Rows.Count > 0 Then
                labelMessageResultado.Text = "Selección"
                cmdEliminarSeleccion.Enabled = True
            Else
                cmdEliminarSeleccion.Enabled = False
            End If
        Else
            SqlDataSourceDatos6.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos6 WHERE " + consulta
            GridViewDatosAcreditacion.Visible = False
            GridViewDatos6.Visible = True
            GridViewDatos6.DataBind()
            txtTotalConsultaAcreditacion.Text = GridViewDatos6.Rows.Count.ToString
            If GridViewDatos6.Rows.Count > 0 Then
                cmdEliminarSeleccion.Enabled = False
            Else
                cmdEliminarSeleccion.Enabled = False
            End If
        End If
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub ImgBTodosAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosAcreditacion.Click
        PosicionarFechas()
        DropDownListCaminantesFiltro.SelectedIndex = -1
        DropDownListPSRFiltro.SelectedIndex = -1
        DropDownListConceptosFiltro.SelectedIndex = -1
        txtTotalConsultaAcreditacion.Text = ""
        txtPSR.Text = ""
        PanelGrillaAcreditacion.Visible = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub GridViewDatosAcreditacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosAcreditacion.SelectedIndexChanged
        labelMessageAcreditacion.Text = ""
        hideidSelloutMovimiento.Value = GridViewDatosAcreditacion.SelectedValue
        labelMessageAcreditacion.Text = hideidSelloutMovimiento.Value.ToString
        'Buscamos los valores y colocamos en los campos
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFecha.Text = CDate(dr("Fecha").ToString).ToShortDateString.ToString
            txtHora.Text = dr("Hora").ToString
            hideConcepto.Value = dr("Concepto").ToString
            DropDownListConceptos.SelectedIndex = DropDownListConceptos.Items.IndexOf(DropDownListConceptos.Items.FindByValue(hideConcepto.Value))
            txtMonto.Text = dr("Importe").ToString
            hideMontoAnterior.Value = dr("Importe").ToString
            hideidPersonal.Value = dr("idPersonal").ToString
            If hideidPersonal.Value <> "" Then
                SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' AND idCaminante = '" + hideidPersonal.Value + "' ORDER BY DetallePSR"
                DropDownListPSR.Items.Clear()
                DropDownListPSR.Items.Add("Seleccionar")
                DropDownListPSR.DataBind()
                DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(hideidPersonal.Value))
                DropDownListCaminantes.Enabled = True
            Else
                SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"
                DropDownListPSR.Items.Clear()
                DropDownListPSR.Items.Add("Seleccionar")
                DropDownListPSR.DataBind()
                DropDownListCaminantes.SelectedIndex = -1
                DropDownListCaminantes.Enabled = False
            End If
            hideidPSR.Value = dr("idPSR").ToString
            If hideidPSR.Value <> "" Then
                DropDownListPSR.SelectedIndex = DropDownListPSR.Items.IndexOf(DropDownListPSR.Items.FindByValue(hideidPSR.Value))
                DropDownListPSR.Enabled = True
            Else
                DropDownListPSR.SelectedIndex = -1
                DropDownListPSR.Enabled = False
            End If
            txtNIM.Text = dr("NIM").ToString
            txtObservaciones.Visible = True
            txtObservaciones.Text = dr("Observaciones").ToString
            rbextraccionsaldo.Visible = False
            rbincobrabilidad.Visible = False
        Next
        'Según el Concepto habilito o deshabilito los diferentes campos
        DropDownListCaminantes.Enabled = True
        DropDownListPSR.Enabled = True
        If hideConcepto.Value = "6" Then
            DropDownListCaminantes.Enabled = False
        End If
        If hideConcepto.Value = "3" Or hideConcepto.Value = "5" Then
            DropDownListPSR.Enabled = False
        End If
        'Si el concepto es 4 tengo que verificar si tiene depósito asociado confirmado (tabla SelloutDepositos) y en ese caso
        'no dejo que se modifique ni se elimine
        Dim eliminar As Boolean = True
        If hideConcepto.Value = "4" Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM SelloutDepositos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                eliminar = False
            End If
        End If
        'No se pueden modificar ni eliminar los depósitos ya confirmados (concepto 8)
        If hideConcepto.Value = "8" Then
            eliminar = False
        End If
        PanelABMAcreditacion.Enabled = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        If eliminar = True Then
            ImgBModificarAcreditacion.Enabled = True
            ImgBEliminarAcreditacion.Enabled = True
        Else
            ImgBModificarAcreditacion.Enabled = False
            ImgBEliminarAcreditacion.Enabled = False
        End If

    End Sub

    Protected Sub ImgBModificarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarAcreditacion.Click
        hidemodificar.Value = True
        If hideConcepto.Value = "3" Or hideConcepto.Value = "5" Then
            DropDownListCaminantes.Enabled = False
        End If
        txtFecha.Enabled = False
        txtHora.Enabled = False
        DropDownListConceptos.Enabled = False
        PanelABMAcreditacion.Enabled = True
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = True
        ImgBModificarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = True
        ImgBGuardarMovimientos.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Protected Sub ImgBAgregarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarAcreditacion.Click
        hidemodificar.Value = False
        txtNIM.Text = ""
        txtObservaciones.Text = ""
        hideidSelloutMovimiento.Value = ""
        txtFecha.Text = CDate(Now.Date).ToShortDateString
        txtHora.Text = DateAdd(DateInterval.Hour, -3, Now.ToLocalTime.ToUniversalTime).ToLongTimeString
        DropDownListConceptos.Enabled = True
        DropDownListPSR.Enabled = True
        txtFecha.Enabled = True
        txtHora.Enabled = True
        PanelABMAcreditacion.Enabled = True
        PanelMovimientos.Visible = False
        ImgBAgregarAcreditacion.Enabled = False
        ImgBCancelarAcreditacion.Enabled = True
        ImgBGuardarAcreditacion.Enabled = True
        ImgBGuardarMovimientos.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = ""
    End Sub

    Private Sub BorrarAcreditacion()
        txtFecha.Text = ""
        txtHora.Text = ""
        txtMonto.Text = "0"
        DropDownListCaminantes.SelectedIndex = -1
        DropDownListCaminantes.Enabled = True
        DropDownListPSR.SelectedIndex = -1
        DropDownListPSR.Enabled = True
        txtNIM.Text = ""
        txtObservaciones.Text = ""
    End Sub

    Protected Sub ImgBCancelarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarAcreditacion.Click
        PanelABMAcreditacion.Enabled = False
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBGuardarMovimientos.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = ""
    End Sub

    Protected Sub ImgBEliminarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarAcreditacion.Click
        Dim dv As DataView
        Dim campossellout As String = "(Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Concepto, Usuario, IndicePretups, Latitud, Longitud, idHruta, idMotivoSelloutNoCobranza, Fueraruta, Registro, UsuarioElimina, FechaElimina)"
        If hideConcepto.Value = "1" Then
            'Registramos el movimiento de sellout que se va a eliminar
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientosEliminados " + campossellout + " " _
                                & "SELECT Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Concepto, Usuario, IndicePretups, Latitud, Longitud, idHruta, idMotivoSelloutNoCobranza, Fueraruta, Registro, '" + Membership.GetUser.ToString + "', GETDATE() " _
                                & "FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
            SqlDataSourceSeleccion.Insert()
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
            SqlDataSourceSeleccion.Delete()
        End If
        'Si el concepto que estoy eliminando es 4 hay que ver si tiene un depósito asociado y no hay ningún otro comprobante directamente eliminarlo
        If hideConcepto.Value = "4" Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Depositos WHERE idHruta IN (SELECT idHruta FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "') AND Confirmado = '1'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageAcreditacion.Text = "El pago tiene depósitos confirmados, no se puede eliminar !!!"
                Exit Sub
            End If
            'Registramos el movimiento de sellout que se va a eliminar
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientosEliminados " + campossellout + " " _
                                & "SELECT Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Concepto, Usuario, IndicePretups, Latitud, Longitud, idHruta, idMotivoSelloutNoCobranza, Fueraruta, Registro, '" + Membership.GetUser.ToString + "', GETDATE() " _
                                & "FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
            SqlDataSourceSeleccion.Insert()
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
            SqlDataSourceSeleccion.Delete()
            SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
            SqlDataSourceSeleccion.Delete()
        End If
        GridViewDatosAcreditacion.Visible = False
        'ActualizarGrillaDatosSellout()
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBGuardarMovimientos.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        labelMessageAcreditacion.Text = "Los datos han sido eliminados exitosamente"
    End Sub

    Private Sub ActualizarGrillaDatosSellout()
        SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos ORDER BY Fecha DESC, Hora DESC"
        GridViewDatosAcreditacion.DataBind()
    End Sub

    Protected Sub ImgBGuardarAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarAcreditacion.Click
        labelMessageAcreditacion.Text = ""
        hideConcepto.Value = DropDownListConceptos.SelectedValue
        If hideConcepto.Value = "Seleccionar" Then
            labelMessageAcreditacion.Text = "Seleccione el Concepto"
            Exit Sub
        End If
        If txtMonto.Text = "" Or txtMonto.Text = " " Or txtMonto.Text = "0" Then
            labelMessageAcreditacion.Text = "Ingrese el Monto"
            Exit Sub
        End If
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
        If DropDownListCaminantes.Enabled = True And (hideidPersonal.Value = "" Or hideidPersonal.Value = "Seleccionar") Then
            labelMessageAcreditacion.Text = "Seleccione el Caminante"
            Exit Sub
        End If
        hideidPSR.Value = DropDownListPSR.SelectedValue
        If DropDownListPSR.Enabled = True And (hideidPSR.Value = "" Or hideidPSR.Value = "Seleccionar") Then
            labelMessageAcreditacion.Text = "Seleccione el PSR"
            Exit Sub
        End If
        If hidemodificar.Value = False Then
            If hideConcepto.Value <> "4" Then
                labelMessageAcreditacion.Text = "Solamente se pueden agregar Conceptos 4"
            End If
        End If
        Dim dv As DataView
        hidefecha.Value = CDate(txtFecha.Text.ToString).Year.ToString + "-" + CDate(txtFecha.Text.ToString).Month.ToString + "-" + CDate(txtFecha.Text.ToString).Day.ToString
        SqlDataSourceSeleccion.SelectCommand = "SELECT Celular FROM Personal WHERE idPersonal = '" + hideidPersonal.Value + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hidecelcaminante.Value = dr("Celular").ToString
        Next
        If DropDownListPSR.Enabled = True Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT NroPOS FROM PSR WHERE idPSR = '" + hideidPSR.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hidenropos.Value = dr("NroPOS").ToString
            Next
        Else
            hideidPSR.Value = ""
        End If
        If hidemodificar.Value = False Then
            Dim indice As String = ""
            hideindice.Value = CDate(txtFecha.Text.ToString).Year.ToString
            If CDate(txtFecha.Text.ToString).Month.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtFecha.Text.ToString).Month.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtFecha.Text.ToString).Month.ToString
            End If
            If CDate(txtFecha.Text.ToString).Day.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(txtFecha.Text.ToString).Day.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(txtFecha.Text.ToString).Day.ToString
            End If
            If hideConcepto.Value = "7" Then
                indice = hideindice.Value + "7" + hidecelcaminante.Value
            Else
                If CDate(txtHora.Text.ToString).Hour.ToString.Length = 1 Then
                    hideindice.Value = hideindice.Value + "0" + CDate(txtHora.Text.ToString).Hour.ToString
                Else
                    hideindice.Value = hideindice.Value + CDate(txtHora.Text.ToString).Hour.ToString
                End If
                If CDate(txtHora.Text.ToString).Minute.ToString.Length = 1 Then
                    hideindice.Value = hideindice.Value + "0" + CDate(txtHora.Text.ToString).Minute.ToString
                Else
                    hideindice.Value = hideindice.Value + CDate(txtHora.Text.ToString).Minute.ToString
                End If
                If CDate(txtHora.Text.ToString).Second.ToString.Length = 1 Then
                    hideindice.Value = hideindice.Value + "0" + CDate(txtHora.Text.ToString).Second.ToString
                Else
                    hideindice.Value = hideindice.Value + CDate(txtHora.Text.ToString).Second.ToString
                End If
                If hideConcepto.Value = "1" Or hideConcepto.Value = "4" Then
                    hideindice.Value = hideindice.Value + hideConcepto.Value + Right(hidecelcaminante.Value, 4)
                End If
            End If
            If indice <> "" Then
                hideindice.Value = indice
                SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "' AND Concepto = '4'"
            Else
                SqlDataSourceSeleccion.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "'"
            End If
            'Si el índice no existe lo agregamos
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                labelMessageAcreditacion.Text = "Los datos ingresados ya existen, no se agregarán"
                Exit Sub
            End If
            AgregarAcreditacion()
            labelMessageAcreditacion.Text = "Los datos han sido agregados exitosamente"
        Else
            ActualizarAcreditacion()
        End If
        ImgBAgregarAcreditacion.Enabled = True
        ImgBGuardarAcreditacion.Enabled = False
        ImgBGuardarMovimientos.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
        PanelABMAcreditacion.Enabled = False
        'ActualizarGrillaDatosSellout()
    End Sub

    Private Sub AgregarAcreditacion()
        Dim observaciones As String

        If txtObservaciones.Visible = True Then
            observaciones = txtObservaciones.Text.ToString
        Else
            If rbincobrabilidad.Checked = True Then
                observaciones = "Incobrabilidad"
            Else
                observaciones = "Extracción de saldo"
            End If
        End If
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, NIM, Indice, Usuario, Registro"
        Dim datos As String = "'" + hidefecha.Value + "', '" + txtHora.Text + "', '" + hideConcepto.Value + "', '" + Replace(CDbl(txtMonto.Text.ToString).ToString, ",", ".") + "', '"
        datos = datos + hidecelcaminante.Value + "', '" + hideidPersonal.Value + "', '" + hidenropos.Value + "', '" + hideidPSR.Value + "', '"
        datos = datos + observaciones + "', '" + txtNIM.Text + "', '" + hideindice.Value + "', '" + Membership.GetUser.ToString + "', '" + Now + "'"
        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
        SqlDataSourceSeleccion.Insert()
    End Sub

    Private Sub ActualizarAcreditacion()
        Dim actual As String = "Importe='" + Replace(CDbl(txtMonto.Text.ToString).ToString, ",", ".") + "',CelCaminante='" + hidecelcaminante.Value + "',idPersonal='" + hideidPersonal.Value + "',"
        actual = actual + "NroPosPSR='" + hidenropos.Value + "',idPSR='" + hideidPSR.Value + "',"
        actual = actual + "Observaciones='" + txtObservaciones.Text + "',NIM='" + txtNIM.Text + "',Usuario='" + Membership.GetUser.ToString + "'"
        'Actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutMovimientos SET " + CStr(actual) + " WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
        SqlDataSourceSeleccion.Update()
        labelMessageAcreditacion.Text = "Los datos han sido modificados exitosamente"
    End Sub

    Protected Sub DropDownListConceptos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListConceptos.SelectedIndexChanged
        labelMessageAcreditacion.Text = ""
        hideConcepto.Value = DropDownListConceptos.SelectedValue
        DropDownListPSR.SelectedIndex = -1
        hideidPSR.Value = ""
        PanelMovimientos.Visible = False
        If hideConcepto.Value <> "4" Then
            labelMessageAcreditacion.Text = "Solamente se pueden agregar movimientos de ajuste de Concepto 4"
            ImgBGuardarAcreditacion.Enabled = False
            Exit Sub
        End If
        ImgBGuardarAcreditacion.Enabled = True
        DropDownListPSR.Enabled = True
        txtNIM.Text = ""
        txtNIM.Enabled = False
        txtObservaciones.Visible = False
        rbincobrabilidad.Visible = True
        rbextraccionsaldo.Visible = True
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
        PanelMovimientos.Visible = False
        ImgBGuardarMovimientos.Enabled = False
        ImgBGuardarAcreditacion.Enabled = True
        If hideidPersonal.Value = "Seleccionar" Then
            SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSR.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' AND idCaminante = '" + hideidPersonal.Value + "' ORDER BY DetallePSR"
        End If
        DropDownListPSR.Items.Clear()
        DropDownListPSR.Items.Add("Seleccionar")
        DropDownListPSR.DataBind()
        DropDownListPSR.SelectedIndex = -1
    End Sub

    Protected Sub DropDownListCaminantesFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesFiltro.SelectedIndexChanged
        hideidCaminanteFiltro.Value = DropDownListCaminantesFiltro.SelectedValue
        If hideidCaminanteFiltro.Value = "Todos" Then
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' ORDER BY DetallePSR"
        Else
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSR] WHERE Activo = 'SI' AND idCaminante = '" + hideidCaminanteFiltro.Value + "' ORDER BY DetallePSR"
        End If
        DropDownListPSRFiltro.Items.Clear()
        DropDownListPSRFiltro.Items.Add("Todos")
        DropDownListPSRFiltro.DataBind()
        DropDownListPSRFiltro.SelectedIndex = -1
        hideidPSRFiltro.Value = ""
        txtPSR.Text = ""
    End Sub

    Protected Sub DropDownListPSRFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPSRFiltro.SelectedIndexChanged
        hideidPSRFiltro.Value = DropDownListPSRFiltro.SelectedValue
        If hideidPSRFiltro.Value <> "Todos" Then
            txtPSR.Text = ""
        End If
    End Sub

    Protected Sub CmdEliminarSeleccion_Click(sender As Object, e As EventArgs) Handles cmdEliminarSeleccion.Click
        Dim row As GridViewRow
        Dim dv As DataView
        Dim campos As String = "(Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Concepto, Usuario, IndicePretups, Latitud, Longitud, idHruta, idMotivoSelloutNoCobranza, Fueraruta, Registro, UsuarioElimina, FechaElimina)"
        Dim ch As System.Web.UI.WebControls.CheckBox
        For i = 0 To GridViewDatosAcreditacion.Rows.Count - 1
            row = GridViewDatosAcreditacion.Rows(i)
            hideidSelloutMovimiento.Value = GridViewDatosAcreditacion.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chkMovimiento")
                If ch.Checked = True Then
                    'Si el concepto es 4 y tiene un depósito asociado no se puede eliminar
                    Dim concepto As String = row.Cells(5).Text.ToString
                    Dim observaciones As String = row.Cells(15).Text.ToString
                    Dim eliminar As Boolean = True
                    If concepto = "4" Then
                        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Depositos WHERE idHruta IN (SELECT idHruta FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "') AND Confirmado = '1'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            eliminar = False
                        End If
                    End If
                    'Si el concepto = 6 no se puede eliminar:
                    If concepto = "6" Then
                        eliminar = False
                    End If
                    'No podemos eliminar los depósitos confirmados (concepto 8)
                    If eliminar = True And concepto <> "8" Then
                        'Registramos la operación que se va a eliminar
                        SqlDataSourceSeleccion.InsertCommand = "INSERT INTO SelloutMovimientosEliminados " + campos + " " _
                            & "SELECT Fecha, Hora, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, NIM, Concepto, Usuario, IndicePretups, Latitud, Longitud, idHruta, idMotivoSelloutNoCobranza, Fueraruta, Registro, '" + Membership.GetUser.ToString + "', GETDATE() " _
                            & "FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "'"
                        SqlDataSourceSeleccion.Insert()
                        'Eliminamos la operación
                        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM SelloutMovimientos WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
                        SqlDataSourceSeleccion.Delete()
                        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM DepositosTickets WHERE idSelloutMovimiento = '" + hideidSelloutMovimiento.Value + "' "
                        SqlDataSourceSeleccion.Delete()
                        labelMessageAcreditacion.Text = "eliminado"
                        'End If
                    End If
                End If
            End If
        Next
        'Finalmente actualizamos las grilla
        If hideConcepto.Value <> 6 Then
            SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos WHERE " + hideconsulta.Value
            cmdEliminarSeleccion.Enabled = True
        Else
            SqlDataSourceDatosAcreditacion.SelectCommand = "SELECT * FROM Vista_SelloutMovimientos6 WHERE " + hideconsulta.Value
            cmdEliminarSeleccion.Enabled = False
        End If
        GridViewDatosAcreditacion.DataBind()
        txtTotalConsultaAcreditacion.Text = GridViewDatosAcreditacion.Rows.Count.ToString
        If GridViewDatosAcreditacion.Rows.Count = 0 Then
            PanelGrillaAcreditacion.Visible = False
            cmdEliminarSeleccion.Enabled = False
        End If
        ImgBAgregarAcreditacion.Enabled = True
        ImgBCancelarAcreditacion.Enabled = False
        ImgBGuardarAcreditacion.Enabled = False
        ImgBModificarAcreditacion.Enabled = False
        ImgBEliminarAcreditacion.Enabled = False
    End Sub

    Private Sub AgregarDepositos()
        Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Observaciones, Indice, Usuario, Registro"
        Dim dv As DataView
        Dim dv1 As DataView
        'Recorremos los datos de los movimientos para agregar la operación de depósito
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND Observaciones like 'Ajuste' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos) ORDER BY Caminante, Fecha, Hora"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidSelloutMovimiento.Value = dr("idSelloutMovimiento").ToString
            hidecelcaminante.Value = dr("CelCaminante").ToString
            hidefecha.Value = CDate(dr("Fecha").ToString).Year.ToString + "-" + CDate(dr("Fecha").ToString).Month.ToString + "-" + CDate(dr("Fecha").ToString).Day.ToString
            hideindice.Value = CDate(dr("Fecha").ToString).Year.ToString
            hideidCaminante.Value = dr("idPersonal").ToString
            If CDate(dr("Fecha").ToString).Month.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(dr("Fecha").ToString).Month.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(dr("Fecha").ToString).Month.ToString
            End If
            If CDate(dr("Fecha").ToString).Day.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(dr("Fecha").ToString).Day.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(dr("Fecha").ToString).Day.ToString
            End If
            If CDate(dr("Hora").ToString).Hour.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(dr("Hora").ToString).Hour.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(dr("Hora").ToString).Hour.ToString
            End If
            If CDate(dr("Hora").ToString).Minute.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(dr("Hora").ToString).Minute.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(dr("Hora").ToString).Minute.ToString
            End If
            If CDate(dr("Hora").ToString).Second.ToString.Length = 1 Then
                hideindice.Value = hideindice.Value + "0" + CDate(dr("Hora").ToString).Second.ToString
            Else
                hideindice.Value = hideindice.Value + CDate(dr("Hora").ToString).Second.ToString
            End If
            hideindice.Value = hideindice.Value + "8" + Right(hidecelcaminante.Value, 4)
            'totaldeposito = Math.Round(Val(Replace(txtDeuda.Text.ToString, ",", ".")), 2)
            Dim totaldeposito As String = Replace(dr("Importe").ToString, ",", ".")
            Dim datos As String = "'" + hidefecha.Value + "', '" + dr("Hora").ToString + "', '8', '" + totaldeposito.ToString + "', '"
            datos = datos + hidecelcaminante.Value + "', '" + hideidCaminante.Value + "', '" + dr("NroPosPSR").ToString + "', '" + dr("idPSR").ToString + "', '"
            datos = datos + "Transacción de AJUSTE', '" + hideindice.Value + "', '" + Membership.GetUser.ToString + "', '" + Now + "'"
            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
            SqlDataSourceSeleccion1.Insert()
            'Obtenemos el id para insertar en la tabla SelloutDepositos
            SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE Indice = '" + hideindice.Value + "' AND idPersonal = '" + hideidCaminante.Value + "' AND Concepto = '8' AND Fecha = '" + hidefecha.Value + "' AND Importe = '" + totaldeposito.ToString + "' AND idSelloutMovimiento NOT IN (SELECT idSelloutMovimiento FROM SelloutDepositos)"
            dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr1 As DataRow In dv1.Table.Rows
                hideidSelloutMovimiento8.Value = dr1("idSelloutMovimiento").ToString
            Next
            'Ahora guardamos los datos
            SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutDepositos (idSelloutMovimiento, idSelloutMovimiento8) VALUES ('" + hideidSelloutMovimiento.Value + "', '" + hideidSelloutMovimiento8.Value + "')"
            SqlDataSourceSeleccion1.Insert()
        Next
    End Sub

    Protected Sub CmdAgregarDepositos_Click(sender As Object, e As EventArgs) Handles cmdAgregarDepositos.Click
        AgregarDepositos()
    End Sub

    Protected Sub CmdGenerarHRutas_Click(sender As Object, e As EventArgs) Handles cmdGenerarHRutas.Click
        labelMessageResultado.Text = ""
        GenerarHojasdeRuta()
        labelMessageResultado.Text = "Las H.Ruta se generaron exitosamente"
    End Sub

End Class