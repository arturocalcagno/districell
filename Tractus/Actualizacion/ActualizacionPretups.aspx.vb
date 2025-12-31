Imports System.IO
Imports System.Net   'HttpWeb functions
Public Class ActualizacionPretups
    Inherits System.Web.UI.Page
    Public Usuario As String = ""
    Public Password As String = ""
    Public postData As String = ""

    Private Sub Actualizacion_Init(sender As Object, e As EventArgs) Handles Me.Init
        lblResultado.Text = ""
        'Comenzamos con las actualizaciones automática
        ActualizarPretups()
        ActualizarPretupsPSR()
        lblResultado.Text = "Fin Actualización"
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub ActualizarPretups()
        'Primero tenemos que ver si existe un archivo en la carpeta Pretups
        Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/Pretups/")
        For Each archivo As String In Directory.GetFiles(myFilePath)
            Dim lineas() As String = Nothing
            Dim datoslinea() As String = Nothing
            Dim datos As String = ""
            Dim actual As String = ""
            Dim dv As DataView
            Dim dv1 As DataView
            Dim fechacarga As String = ""
            Dim fecha As String = ""
            Dim hora As String = ""
            Dim concepto As String = ""
            Dim importe As String = ""
            Dim datocaminante() As String = Nothing
            Dim Caminante As String = ""
            Dim celcaminante As String = ""
            Dim idPersonal As String = ""
            Dim datopsr() As String = Nothing
            Dim pospsr As String = ""
            Dim categoria As String = ""
            Dim idPSR As String = ""
            Dim obs As String = ""
            Dim indice As String = ""
            Dim idselloutmovimiento As String = ""
            Dim nim As String = ""
            Dim indicepretups As String = ""
            Dim indicepretupsactual As String = ""
            Dim campos = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, Usuario, IndicePretups"
            Dim def As Encoding = Encoding.Default
            Dim resultado As String = ""
            Dim totalregistros As Integer = 0
            Dim totalprocesados As Integer = 0
            Dim agregar As Boolean = False
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim idImportacionPretups As String = ""
            Dim FechaActualizacion As String = Now.ToString
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO ImportacionesPretups (Archivo,Inicio) VALUES ('" + archivo + "', '" + FechaActualizacion + "')"
            SqlDataSourceSeleccion.Insert()
            SqlDataSourceSeleccion.SelectCommand = "SELECT idImportacionPretups FROM ImportacionesPretups WHERE Archivo = '" + archivo + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                idImportacionPretups = dr("idImportacionPretups").ToString
            Next
            lineas = contenido.Replace(Chr(13), "").Split(Chr(10))
            For i = 0 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    datoslinea = lineas(i).Split(";")
                    'Si la categoría no es VENDEDOR no importamos
                    categoria = Replace(HttpUtility.HtmlDecode(datoslinea(57)).ToString, Chr(34), "")
                    If categoria = "VENDEDOR" Then
                        totalregistros = totalregistros + 1
                        agregar = False
                        indicepretups = HttpUtility.HtmlDecode(datoslinea(51)).ToString
                        indicepretups = Replace(indicepretups, Chr(34), "").ToString
                        datocaminante = Split(Replace(HttpUtility.HtmlDecode(datoslinea(49)).ToString, Chr(34), ""), "(")
                        celcaminante = Replace(datocaminante(1).ToString, ")", "")
                        fechacarga = Replace(HttpUtility.HtmlDecode(datoslinea(55)).ToString, Chr(34), "")
                        fecha = CDate(fechacarga).Year.ToString + "-" + CDate(fechacarga).Month.ToString + "-" + CDate(fechacarga).Day.ToString
                        hora = CDate(fechacarga).Hour.ToString + ":" + CDate(fechacarga).Minute.ToString + ":" + CDate(fechacarga).Second.ToString
                        concepto = "1"
                        importe = Replace(HttpUtility.HtmlDecode(datoslinea(60)).ToString, Chr(34), "")
                        importe = Replace(importe, ",", "")
                        datopsr = Split(Replace(HttpUtility.HtmlDecode(datoslinea(50)).ToString, Chr(34), ""), "(")
                        pospsr = Replace(datopsr(1).ToString, ")", "")
                        'Verificamos el Caminante
                        idPersonal = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE Celular = '" + celcaminante + "' AND idPersonalCategoria = '1' AND Egreso = ''"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPersonal = dr("idPersonal").ToString
                            Next
                            indice = CDate(fechacarga).Year.ToString
                            If CDate(fechacarga).Month.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Month.ToString
                            Else
                                indice = indice + CDate(fechacarga).Month.ToString
                            End If
                            If CDate(fechacarga).Day.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Day.ToString
                            Else
                                indice = indice + CDate(fechacarga).Day.ToString
                            End If
                            If CDate(fechacarga).Hour.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Hour.ToString
                            Else
                                indice = indice + CDate(fechacarga).Hour.ToString
                            End If
                            If CDate(fechacarga).Minute.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Minute.ToString
                            Else
                                indice = indice + CDate(fechacarga).Minute.ToString
                            End If
                            If CDate(fechacarga).Second.ToString.Length = 1 Then
                                indice = indice + "0" + CDate(fechacarga).Second.ToString
                            Else
                                indice = indice + CDate(fechacarga).Second.ToString
                            End If
                            indice = indice + concepto + Right(celcaminante, 4)
                            'Verificamos el PSR
                            idPSR = ""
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
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT * FROM SelloutMovimientos WHERE Concepto = '1' AND IndicePretups = '" + indicepretups + "'"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    agregar = True
                                Else
                                    agregar = False
                                    'For Each dr1 As DataRow In dv1.Table.Rows
                                    '    indicepretupsactual = dr1("IndicePretups").ToString
                                    '    idselloutmovimiento = dr1("idSelloutMovimiento").ToString
                                    '    If indicepretupsactual <> indicepretups Then
                                    '        If indicepretupsactual = "NULL" Or indicepretupsactual = "" Then
                                    '            'Actualizamos el IndicePretups
                                    '            SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutMovimientos SET IndicePretups = '" + indicepretups + "' WHERE idSelloutMovimiento = '" + idselloutmovimiento + "'"
                                    '            SqlDataSourceSeleccion1.Update()
                                    '        End If
                                    '    End If
                                    'Next
                                End If
                                If agregar = True Then
                                    'A continuación guardamos los datos
                                    datos = "'" + fecha + "', '" + hora + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', 'pretups', '" + indicepretups + "'"
                                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                    SqlDataSourceSeleccion1.Insert()
                                    totalprocesados = totalprocesados + 1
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
                    If resultado <> "" Then
                        resultado = resultado + ". "
                    End If
                End If
            Next
            'sr.Close()
            resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados)
                'Guardamos el resultado incluyendo la fecha, archivo procesado y resultado
                FechaActualizacion = Now.ToString
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE ImportacionesPretupsPSR SET Procesamiento='" + FechaActualizacion + "', Resultado='" + resultado + "' WHERE idImportacionPretupsPSR = '" + idImportacionPretups + "'"
                SqlDataSourceSeleccion.Update()
                'Al final eliminamos el archivo     
                For Each filepath As String In Directory.GetFiles(myFilePath)
                    If filepath = archivo Then
                        File.Delete(filepath)
                    End If
                Next
            Next
    End Sub

    Private Sub ActualizarPretupsPSR()
        'Primero tenemos que ver si existe un archivo en la carpeta Pretups
        Dim myFilePath As String = Server.MapPath("~/Administracion/ArchivosCSV/PretupsPSR/")
        For Each archivo As String In Directory.GetFiles(myFilePath)
            Dim lineas() As String = Nothing
            Dim datoslinea() As String = Nothing
            Dim datoshora() As String = Nothing
            Dim datos As String = ""
            Dim actual As String = ""
            Dim dv As DataView
            Dim dv1 As DataView
            Dim fechacarga As String = ""
            Dim fecha As String = ""
            Dim hora As String = ""
            Dim horanew As String = ""
            Dim minutos As String = ""
            Dim segundos As String = ""
            Dim concepto As String = ""
            Dim importe As String = ""
            Dim Caminante As String = ""
            Dim celcaminante As String = ""
            Dim idPersonal As String = ""
            Dim pospsr As String = ""
            Dim categoria As String = ""
            Dim idPSR As String = ""
            Dim obs As String = ""
            Dim indice As String = ""
            Dim indicepretups As String = ""
            Dim indicepretupsactual As String = ""
            Dim idselloutmovimiento As String = ""
            Dim nim As String = ""
            Dim campos As String = "Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, NIM, Usuario, IndicePretups, Registro"
            Dim def As Encoding = Encoding.Default
            Dim resultado As String = ""
            Dim totalregistros As Integer = 0
            Dim totalprocesados As Integer = 0
            'Abro el archivo que se importó
            Dim sr As StreamReader = New StreamReader(archivo, System.Text.Encoding.UTF8)
            Dim contenido As String = sr.ReadToEnd()
            sr.Close()
            Dim idImportacionPretupsPSR As String = ""
            Dim FechaActualizacion As String = Now.ToString
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO ImportacionesPretupsPSR (Archivo,Inicio) VALUES ('" + archivo + "', '" + FechaActualizacion + "')"
            SqlDataSourceSeleccion.Insert()
            SqlDataSourceSeleccion.SelectCommand = "SELECT idImportacionPretupsPSR FROM ImportacionesPretupsPSR WHERE Archivo = '" + archivo + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                idImportacionPretupsPSR = dr("idImportacionPretupsPSR").ToString
            Next
            lineas = contenido.Replace(Chr(13), "").Split(Chr(10))
            concepto = "6"
            Dim agregar As Boolean = False
            For i = 0 To lineas.Count - 1
                If lineas(i).ToString <> "" Then
                    datoslinea = lineas(i).Split(";")
                    'Si la categoría no es VENDEDOR no importamos
                    categoria = Replace(HttpUtility.HtmlDecode(datoslinea(44)).ToString, Chr(34), "")
                    If categoria = "Recarga Cliente Final" Then
                        totalregistros = totalregistros + 1
                        agregar = False
                        indicepretups = HttpUtility.HtmlDecode(datoslinea(36)).ToString
                        pospsr = Replace(HttpUtility.HtmlDecode(datoslinea(40)).ToString, Chr(34), "")
                        importe = Replace(HttpUtility.HtmlDecode(datoslinea(47)).ToString, Chr(34), "")
                        importe = Replace(importe, ",", "")
                        nim = Replace(HttpUtility.HtmlDecode(datoslinea(42)).ToString, Chr(34), "")
                        fechacarga = Replace(HttpUtility.HtmlDecode(datoslinea(36)).ToString, Chr(34), "")
                        fecha = "20" + Mid(fechacarga, 5, 2) + "-" + Mid(fechacarga, 3, 2) + "-" + Mid(fechacarga, 1, 2)
                        hora = Mid(fechacarga, 7, 2)
                        datoshora = datoslinea(37).ToString.Split(":")
                        minutos = datoshora(1).ToString
                        segundos = Left(datoshora(2).ToString, 2)
                        'minutos = Mid(datoslinea(37).ToString, 5, 2).ToString
                        'segundos = Mid(datoslinea(37).ToString, 8, 2).ToString
                        horanew = hora + ":" + minutos + ":" + segundos
                        'Obtenemos idPSR y Caminante
                        idPersonal = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT idPSR, idCaminante, Celular PSR INNER JOIN Personal ON Personal.idPersonal = PSR.idCaminante WHERE NroPOS = '" + pospsr + "'"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        If dv.Table.Rows.Count > 0 Then
                            For Each dr As DataRow In dv.Table.Rows
                                idPSR = dr("idPSR").ToString
                                idPersonal = dr("idCaminante").ToString
                                celcaminante = dr("Celular").ToString
                            Next
                            indice = "20" + Mid(fechacarga, 5, 2) + Mid(fechacarga, 3, 2) + Mid(fechacarga, 1, 2)
                            indice = indice + hora + minutos + segundos
                            'indice = indice + Mid(fechacarga, 7, 2) + Mid(fechacarga, 9, 2) + hora                        
                            indice = indice + concepto + Right(pospsr, 4)
                            If idPersonal <> "" And idPSR <> "" Then
                                'Verificamos que no exista la misma acreditacion 
                                SqlDataSourceSeleccion1.SelectCommand = "SELECT idSelloutMovimiento FROM SelloutMovimientos WHERE IndicePretups = '" + indicepretups + "' AND Concepto = 6"
                                dv1 = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
                                If dv1.Table.Rows.Count = 0 Then
                                    agregar = True
                                Else
                                    agregar = False
                                    For Each dr1 As DataRow In dv1.Table.Rows
                                        indicepretupsactual = dr1("IndicePretups").ToString
                                        idselloutmovimiento = dr1("idSelloutMovimiento").ToString
                                        If indicepretupsactual <> indicepretups Then
                                            If indicepretupsactual = "NULL" Or indicepretupsactual = "" Then
                                                'Actualizamos el IndicePretups
                                                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE SelloutMovimientos SET IndicePretups = '" + indicepretups + "' WHERE idSelloutMovimiento = '" + idselloutmovimiento + "'"
                                                SqlDataSourceSeleccion1.Update()
                                            Else
                                                agregar = True
                                            End If
                                        End If
                                    Next
                                End If
                            End If
                            If agregar = True Then
                                'A continuación guardamos los datos
                                'Fecha, Hora, Concepto, Importe, CelCaminante, idPersonal, NroPosPSR, idPSR, Indice, NIM, Usuario
                                datos = "'" + fecha + "', '" + horanew + "', '" + concepto + "', '" + importe + "', '" + celcaminante + "', '" + idPersonal + "', '" + pospsr + "', '" + idPSR + "', '" + indice + "', '" + nim + "', 'pretups', '" + indicepretups + "', '" + Now + "'"
                                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutMovimientos (" + CStr(campos) + ") VALUES (" + CStr(datos) + ")"
                                SqlDataSourceSeleccion1.Insert()
                                totalprocesados = totalprocesados + 1
                            End If
                        Else
                            If resultado = "" Then
                                resultado = "NroPOS: " + pospsr
                            Else
                                resultado = resultado + ", NroPOS: " + pospsr
                            End If
                        End If
                    End If
                    If resultado <> "" Then
                        resultado = resultado + ". "
                    End If
                End If
            Next
            sr.Close()
            resultado = resultado + "Total Registros: " + CStr(totalregistros) + ". Total Procesados: " + CStr(totalprocesados)
            'Guardamos el resultado incluyendo la fecha, archivo procesado y resultado
            FechaActualizacion = Now.ToString
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE ImportacionesPretupsPSR SET Procesamiento='" + FechaActualizacion + "', Resultado='" + resultado + "' WHERE idImportacionPretupsPSR = '" + idImportacionPretupsPSR + "'"
            SqlDataSourceSeleccion.Update()
            'Al final eliminamos el archivo     
            For Each filepath As String In Directory.GetFiles(myFilePath)
                If filepath = archivo Then
                    File.Delete(filepath)
                End If
            Next
        Next
    End Sub

End Class