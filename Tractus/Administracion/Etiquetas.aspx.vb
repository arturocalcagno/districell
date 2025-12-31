Imports System.Web.UI.WebControls
Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Reflection
Public Class Etiquetas
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack Then
            For Each elemento As RenderingExtension In ReportViewer1.LocalReport.ListRenderingExtensions
                'ponemos la condición para entrar a poner falso la exportación a Excel y a Word
                If elemento.Name = "EXCELOPENXML" Or elemento.Name = "WORDOPENXML" Then
                    'traemos la información del campo con sus respectivos flags
                    Dim infCampo As FieldInfo = elemento.[GetType]().GetField("m_isVisible", BindingFlags.Instance Or BindingFlags.NonPublic)
                    'colocamos el valor de false a la extension
                    infCampo.SetValue(elemento, False)
                End If
            Next
        End If
    End Sub

    Protected Sub ImgBNuevasEtiquetas_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBNuevasEtiquetas.Click
        'Borramos los datos ingresados
        txtPrimerNSE.Text = ""
        txtUltimoNSE.Text = ""
        txtNSECaja.Text = ""
        txtProducto.Text = ""
        txtUnidadLogistica.Text = ""
        txtFechaActivacion.Text = ""
        txtPrimerRemitoLetras.Text = ""
        txtPrimerRemito.Text = ""
        txtAgrupamiento.Text = "4"
        DropDownListCaminantes.SelectedIndex = -1
        hideprimerNSE.Value = ""
        hideunidadlogistica.Value = ""
        hideidCaminante.Value = ""
        hideidCaja.Value = ""
        labelMessageEtiquetas.Text = ""
        'PanelReimprimir.Enabled = False
        ReportViewer1.Reset()
        ImgBPDF.Enabled = False
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
    End Sub

    Protected Sub TxtPrimerNSE_TextChanged(sender As Object, e As EventArgs) Handles TxtPrimerNSE.TextChanged, TxtPrimerNSE.TextChanged
        ReportViewer1.Reset()
        CalcularNSE_New()
    End Sub

    Private Sub CalcularNSE_New()
        Dim rtoCaminante As String = ""
        labelMessageEtiquetas.Text = ""
        'PanelReimprimir.Enabled = False
        CmdGenerarEtiquetas.Enabled = False
        CmdGenerarEtiquetasNew.Enabled = False
        Dim dv As DataView
        'Verificamos antes que nada que se hayan ingresado la cantidad de caracteres que debe tener el código, es decir 19
        If Len(txtPrimerNSE.Text) < 18 Or Len(txtPrimerNSE.Text) > 19 Then
            labelMessageEtiquetas.Text = "Revise que el Primer NSE Caja tenga 18 ó 19 dígitos"
            Exit Sub
        End If
        'Si tiene 19 dígitos comprobamos que el verificador sea correcto
        Dim primerNSE As String = ""
        Dim ultimoNSE As String = ""
        If Len(txtPrimerNSE.Text) = 19 Then
            If LuhnAlgorithm.ValidateNum(txtPrimerNSE.Text) = False Then
                labelMessageEtiquetas.Text = "Verifique el Primer NSE ingresado"
                Exit Sub
            End If
            primerNSE = Left(txtPrimerNSE.Text, 18)
        End If
        'Si tiene 18 dígitos agregamos el código de verificación
        If Len(txtPrimerNSE.Text) = 18 Then
            primerNSE = txtPrimerNSE.Text
            txtPrimerNSE.Text = LuhnAlgorithm.AddChkDigiToNum(txtPrimerNSE.Text)
            'hideprimerNSE.Value = txtPrimerNSE.Text
        End If
        'Verificamos entonces si el NSE ingresado existe en la base de datos
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_NSE WHERE NSE = '" + txtPrimerNSE.Text + "' AND FechaNIM IS NOT NULL"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                If dr("PrimerNSE").ToString <> txtPrimerNSE.Text Then
                    labelMessageEtiquetas.Text = "El NSE ingresado no es el primero de la Caja, Verifique"
                    Exit Sub
                End If
                'Al existir cargamos los datos
                txtUltimoNSE.Text = dr("UltimoNSE").ToString
                txtNSECaja.Text = dr("Caja").ToString
                hideidCaja.Value = dr("idCaja").ToString
                txtProducto.Text = dr("CodigoProducto").ToString
                'txtUnidadLogistica.Text = dr("UnidadLogistica").ToString
                'Cambiamos por la cantidad de sims o nse de la caja
                txtUnidadLogistica.Text = dr("Cantidad").ToString
                hideunidadlogistica.Value = txtUnidadLogistica.Text
                RV_txtAgrupamiento.ErrorMessage = "<=" + hideunidadlogistica.Value
                RV_txtAgrupamiento.MaximumValue = CInt(hideunidadlogistica.Value)
                txtFechaActivacion.Text = CDate(dr("FechaNIM").ToString).Date.ToShortDateString
                If dr("RemitoCaminante").ToString <> "" Then
                    rtoCaminante = dr("RemitoCaminante").ToString
                    If Len(rtoCaminante) = 7 Then
                        txtPrimerRemitoLetras.Text = Left(rtoCaminante, 3)
                        txtPrimerRemito.Text = Right(rtoCaminante, 4)
                    Else
                        txtPrimerRemitoLetras.Text = ""
                        txtPrimerRemito.Text = rtoCaminante
                    End If
                    labelMessageEtiquetas.Text = "Atención: El Lote ya ha sido utilizado"
                    'Posicionamos el Caminante
                    hideidCaminante.Value = dr("idPersonal").ToString
                    DropDownListCaminantes.SelectedIndex = DropDownListCaminantes.Items.IndexOf(DropDownListCaminantes.Items.FindByValue(hideidCaminante.Value))
                    txtAgrupamiento.Text = dr("Agrupamiento").ToString
                    hideExiste.Value = True
                    CmdGenerarEtiquetas.Enabled = True
                    CmdGenerarEtiquetasNew.Enabled = True
                Else
                    txtPrimerRemitoLetras.Text = ""
                    txtPrimerRemito.Text = ""
                    hideidCaminante.Value = ""
                    txtAgrupamiento.Text = "4"
                    hideExiste.Value = False
                    DropDownListCaminantes.SelectedIndex = -1
                    'PanelReimprimir.Enabled = True
                    CmdGenerarEtiquetas.Enabled = True
                    CmdGenerarEtiquetasNew.Enabled = True
                End If
            Next
        Else
            'PanelReimprimir.Enabled = True
            labelMessageEtiquetas.Text = "El Primer NSE ingresado no está en el sistema o falta activar"
            CmdGenerarEtiquetas.Enabled = False
            CmdGenerarEtiquetasNew.Enabled = False
        End If
    End Sub

    Public Function Suma2(ByVal ParamArray nums() As String) As String
        Dim ad() As String

        ReDim ad(nums.Length - 1)
        For i As Integer = 0 To nums.Length - 1
            ad(i) = nums(i)
        Next
        '
        Return sumarFilas(ad)
    End Function

    Private Function SumarFilas(ByVal ad() As String) As String
        Dim m As Integer = 0
        Dim n As Integer = ad.Length - 1
        '
        ' m será el número de mayor longitud
        For k As Integer = 0 To n
            If ad(k).Length > m Then m = ad(k).Length
        Next
        '
        ' sumar las filas obtenidas
        Dim resto As String = "0"
        Dim total As String = ""
        Dim res As String = ""
        '
        For k As Integer = 0 To n
            ad(k) = Right(New String(" "c, m) & ad(k), m)
        Next
        For k As Integer = m - 1 To 0 Step -1
            res = resto
            For i As Integer = 0 To n
                res = (CInt(res) + CInt("0" & ad(i).Substring(k, 1))).ToString
            Next
            total = Right(res, 1) & total
            If res.Length - 1 < 1 Then
                resto = "0"
            Else
                resto = res.Substring(0, res.Length - 1)
            End If
        Next
        If resto <> "0" Then
            total = resto & total
        End If
        '
        Return total
    End Function

    Protected Sub txtPrimerRemito_TextChanged(sender As Object, e As EventArgs) Handles txtPrimerRemito.TextChanged, txtPrimerRemito.TextChanged
        ReportViewer1.Reset()
        labelMessageEtiquetas.Text = ""
        If txtPrimerRemitoLetras.Text = "" Or txtPrimerRemitoLetras.Text = " " Then
            labelMessageEtiquetas.Text = "Ingrese las 3 primeras letras del N° de Lote"
            Exit Sub
        End If
        If txtPrimerRemito.Text = "" Or txtPrimerRemito.Text = " " Or txtPrimerRemito.Text = "0" Then
            labelMessageEtiquetas.Text = "Ingrese el Número de Lote"
            Exit Sub
        End If
        'Validamos que el Lote tenga las primeras 3 letras y los 4 siguientes números
        If Len(txtPrimerRemitoLetras.Text) < 3 Or Len(txtPrimerRemitoLetras.Text) > 3 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote 3 letras"
            Exit Sub
        End If
        If Len(txtPrimerRemito.Text) > 4 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote máximo 4 números"
            Exit Sub
        End If
        'Acá tenemos que verificar que el remito no exista ya en la base de datos
        Dim remitoletras As String = txtPrimerRemitoLetras.Text
        Dim remitocaminantenumero As String = txtPrimerRemito.Text
        If Len(remitocaminantenumero) < 4 Then
            For j = 1 To (4 - Len(remitocaminantenumero))
                remitocaminantenumero = "0" + remitocaminantenumero
            Next
        End If
        Dim remito As String = remitoletras + remitocaminantenumero
        SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoCaminante FROM RemitosCaminantes WHERE RemitoCaminante = '" + remito + "' "
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageEtiquetas.Text = "ATENCIÓN: El Lote ingresado ya existe en el sistema"
        End If
    End Sub

    Protected Sub CmdGenerarEtiquetas_Click(sender As Object, e As EventArgs) Handles cmdGenerarEtiquetas.Click
        'Dim dv As DataView
        'Si no estamos reimprimiendo verificamos si este Remito existe
        labelMessageEtiquetas.Text = ""
        'If PanelReimprimir.Enabled = True Then
        'Verificamos los datos para ver si son válidos y generamos las etiquetas
        If txtPrimerRemitoLetras.Text = "" Or txtPrimerRemitoLetras.Text = " " Then
            labelMessageEtiquetas.Text = "Ingrese las 3 primeras letras del N° de Lote"
            Exit Sub
        End If
        If txtPrimerRemito.Text = "" Or txtPrimerRemito.Text = " " Or txtPrimerRemito.Text = "0" Then
            labelMessageEtiquetas.Text = "Ingrese el Número de Lote"
            Exit Sub
        End If
        'Validamos que el Lote tenga las primeras 3 letras y los 4 siguientes números
        If Len(txtPrimerRemitoLetras.Text) < 3 Or Len(txtPrimerRemitoLetras.Text) > 3 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote 3 letras"
            Exit Sub
        End If
        If Len(txtPrimerRemito.Text) > 4 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote máximo 4 números"
            Exit Sub
        End If
        'Validamos el Agrupamiento
        Dim proporcion As Double = hideunidadlogistica.Value / CInt(txtAgrupamiento.Text)
        If (proporcion - Fix(proporcion)) <> "0" Then
            labelMessageEtiquetas.Text = "El Agrupamiento debe ser proporcional a " + hideunidadlogistica.Value
            Exit Sub
        End If
        If hideidCaminante.Value = "" Then
            labelMessageEtiquetas.Text = "Debe seleccionar un Caminante"
            Exit Sub
        End If
        If hideExiste.Value = False Then
            GenerarRemitosCaminantes()
        Else
            ActualizarRemitosCaminantes()
        End If
        'End If
        'Vamos ahora con el código para pasar los datos al ReportViewer
        'PanelReimprimir.Enabled = False
        ImgBPDF.Enabled = False
        ReporteEtiquetas()
    End Sub

    Private Sub ReporteEtiquetas()
        SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_NSE WHERE idCaja = '" + hideidCaja.Value + "' ORDER BY NSE"
        Dim rds As ReportDataSource = New ReportDataSource With {
            .DataSourceId = "SqlDataSourceDatos",
            .Name = "DataSet1"
        }
        ReportViewer1.ProcessingMode = ProcessingMode.Local
        If rbIncluirFechasSI.Checked = True Then
            ReportViewer1.LocalReport.ReportPath = "Administracion\ReportEtiquetas.rdlc"
        Else
            ReportViewer1.LocalReport.ReportPath = "Administracion\ReportEtiquetasSinFecha.rdlc"
        End If
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
        ImgBPDF.Enabled = True
    End Sub

    Private Sub ReporteEtiquetasNew()
        SqlDataSourceDatos.SelectCommand = "SELECT * FROM Vista_NSE WHERE idCaja = '" + hideidCaja.Value + "' ORDER BY NSE"
        Dim rds As ReportDataSource = New ReportDataSource With {
            .DataSourceId = "SqlDataSourceDatos",
            .Name = "DataSet1"
        }
        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.LocalReport.ReportPath = "Administracion\ReportEtiquetasSinFechaNew.rdlc"
        ReportViewer1.LocalReport.EnableExternalImages = True
        ReportViewer1.LocalReport.DataSources.Add(rds)
        ReportViewer1.LocalReport.Refresh()
        ImgBPDF.Enabled = True
    End Sub

    Private Sub GenerarRemitosCaminantes()
        'Con todos los datos validados procedemos a generar los Remitos de los Caminantes   
        Dim alfabeto As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim remitoletras As String = txtPrimerRemitoLetras.Text
        Dim remito As String = ""
        Dim fechaRtoCaminante As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "FechaRtoCaminante, idPersonal, Agrupamiento, RemitoCaminante"
        Dim datos As String = " '" + fechaRtoCaminante + "', '" + hideidCaminante.Value + "', '" + txtAgrupamiento.Text + "', '"
        Dim datos1 As String = ""
        Dim remitocaminantenumero As String = txtPrimerRemito.Text
        Dim NSE As String = Left(txtPrimerNSE.Text, 18)
        Dim dv As DataView
        'Dim FechaFinComercial As Date
        ''Calculamos la fecha final
        'SqlDataSourceSeleccion.SelectCommand = "SELECT FechaNIM FROM Vista_NSE WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'"
        'dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        'For Each dr As DataRow In dv.Table.Rows
        '    FechaFinComercial = DateAdd(DateInterval.Day, 159, CDate(dr("FechaNIM").ToString))
        'Next
        For i = 1 To CInt(hideunidadlogistica.Value) / CInt(txtAgrupamiento.Text.ToString)
            If Len(remitocaminantenumero) < 4 Then
                For j = 1 To (4 - Len(remitocaminantenumero))
                    remitocaminantenumero = "0" + remitocaminantenumero
                Next
            End If
            remito = remitoletras + remitocaminantenumero
            datos1 = datos + remito + "'"
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO RemitosCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos1) + ")"
            SqlDataSourceSeleccion.Insert()
            'Finalmente obtenemos el id
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoCaminante FROM RemitosCaminantes WHERE RemitoCaminante = '" + remito + "' "
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidRemitoCaminante.Value = dr("idRemitoCaminante").ToString
            Next
            For k = 1 To CInt(txtAgrupamiento.Text.ToString)
                'SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idRemitoCaminante='" + hideidRemitoCaminante.Value + "', '" + FechaFinComercial.Year.ToString + "-" + FechaFinComercial.Month.ToString + "-" + FechaFinComercial.Day.ToString + "' WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'"
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idRemitoCaminante='" + hideidRemitoCaminante.Value + "' WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'"
                SqlDataSourceSeleccion.Update()
                'Incrementamos el NSE
                NSE = Suma2(NSE, 1)
            Next
            'Incrementamos el Remito del Caminante
            remitocaminantenumero = CStr(CInt(remitocaminantenumero) + 1)
            'Si es mayor a 9999 tengo que cambiar la letra y colocar el número en 0
            If remitocaminantenumero > 9999 Then
                remitocaminantenumero = 0
                If remitoletras = "ZZZ" Then
                    remitoletras = "AAA"
                Else
                    If Right(remitoletras, 2) = "ZZ" Then
                        'Incrementamos la letra de la izquierda
                        For j = 1 To Len(alfabeto)
                            If Left(remitoletras, 1) = Mid(alfabeto, j, 1) Then
                                remitoletras = Mid(alfabeto, j + 1, 1) + "AA"
                                j = Len(alfabeto)
                            End If
                        Next
                    Else
                        If Right(remitoletras, 1) = "Z" Then
                            For j = 1 To Len(alfabeto)
                                If Mid(remitoletras, 1, 1) = Mid(alfabeto, j, 1) Then
                                    remitoletras = Left(remitoletras, 1) + Mid(alfabeto, j + 1, 1) + "A"
                                    j = Len(alfabeto)
                                End If
                            Next
                        Else
                            'Se incrementa la letra final
                            For j = 1 To Len(alfabeto)
                                If Right(remitoletras, 1) = Mid(alfabeto, j, 1) Then
                                    remitoletras = Left(remitoletras, 2) + Mid(alfabeto, j + 1, 1)
                                    j = Len(alfabeto)
                                End If
                            Next
                        End If
                    End If
                End If
            End If
        Next
    End Sub

    Private Sub GenerarRemitosCaminantesOld()
        'Con todos los datos validados procedemos a generar los Remitos de los Caminantes       
        Dim fechaRtoCaminante As String = Today.Year.ToString + "-" + Today.Month.ToString + "-" + Today.Day.ToString
        Dim campos As String = "FechaRtoCaminante, idPersonal, Agrupamiento, RemitoCaminante"
        Dim datos As String = " '" + fechaRtoCaminante + "', '" + hideidCaminante.Value + "', '" + txtAgrupamiento.Text + "', '"
        Dim datos1 As String = ""
        Dim remitocaminante As String = txtPrimerRemitoLetras.Text
        Dim NSE As String = Left(txtPrimerNSE.Text, 18)
        Dim dv As DataView
        Dim FechaFinComercial As Date
        'Calculamos la fecha final
        SqlDataSourceSeleccion.SelectCommand = "SELECT FechaNIM FROM Vista_NSE WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            FechaFinComercial = DateAdd(DateInterval.Day, 159, CDate(dr("FechaNIM").ToString))
        Next
        For i = 1 To CInt(hideunidadlogistica.Value) / CInt(txtAgrupamiento.Text.ToString)
            datos1 = datos + remitocaminante + "'"
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO RemitosCaminantes (" + CStr(campos) + ") VALUES (" + CStr(datos1) + ")"
            SqlDataSourceSeleccion.Insert()
            'Finalmente obtenemos el id
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoCaminante FROM RemitosCaminantes WHERE RemitoCaminante = '" + remitocaminante + "' "
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidRemitoCaminante.Value = dr("idRemitoCaminante").ToString
            Next
            For k = 1 To CInt(txtAgrupamiento.Text.ToString)
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idRemitoCaminante='" + hideidRemitoCaminante.Value + "', FechaFinComercial='" + FechaFinComercial.Year.ToString + "-" + FechaFinComercial.Month.ToString + "-" + FechaFinComercial.Day.ToString + "' WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'"
                SqlDataSourceSeleccion.Update()
                'Incrementamos el NSE
                NSE = Suma2(NSE, 1)
            Next
            'Incrementamos el Remito del Caminante
            remitocaminante = CStr(CInt(remitocaminante) + 1)
        Next
    End Sub

    Private Sub ActualizarRemitosCaminantes()
        'Primero verificamos si el primer remito, el agrupamiento o el caminante varían
        'Si alguno de ellos lo hace eliminamos los datos vinculados de la tabla RemitosCaminantes y los genero nuevamente
        Dim remitocaminante As String = txtPrimerRemitoLetras.Text + txtPrimerRemito.Text
        Dim NSE As String = Left(txtPrimerNSE.Text, 18)
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "' AND RemitoCaminante = '" + remitocaminante + "' AND idPersonal = '" + hideidCaminante.Value + "' AND Agrupamiento = '" + txtAgrupamiento.Text + "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            Exit Sub
        End If
        'Eliminamos y regeneramos
        'Para esto vemos la caja asociada al primer NSE y borramos los remitos asociados a la misma
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM RemitosCaminantes WHERE idRemitoCaminante IN " _
            & "(SELECT DISTINCT idRemitoCaminante FROM NSE WHERE idCaja IN (SELECT idCaja FROM NSE WHERE NSE = '" + LuhnAlgorithm.AddChkDigiToNum(NSE) + "'))"
        SqlDataSourceSeleccion.Delete()
        'A continuación los generamos
        GenerarRemitosCaminantes()
    End Sub

    Protected Sub ImgBPDF_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBPDF.Click
        Dim warnings As Warning() = Nothing
        Dim streamids As String() = Nothing
        Dim mimeType As String = Nothing
        Dim encoding As String = Nothing
        Dim extension As String = Nothing
        Dim bytes As Byte()
        labelMessageEtiquetas.Text = ""
        bytes = ReportViewer1.LocalReport.Render("PDF",
        Nothing, mimeType,
        encoding, extension, streamids, warnings)
        Dim rutaOrigen As String = Server.MapPath("/Administracion/etiquetas.pdf")
        Try
            Dim fs As New FileStream(rutaOrigen, FileMode.Create)
            fs.Write(bytes, 0, bytes.Length)
            fs.Close()
            'Abrir otra pagina
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "/Administracion/etiquetas.pdf", "javascript:fnLoadNewWindow();", True)
        Catch ex As Exception
            ReportViewer1.Visible = False
            labelMessageEtiquetas.Text = ex.ToString
            Exit Sub
        End Try
    End Sub

    Protected Sub CmdGenerarEtiquetasNew_Click(sender As Object, e As EventArgs) Handles CmdGenerarEtiquetasNew.Click
        'Dim dv As DataView
        'Si no estamos reimprimiendo verificamos si este Remito existe
        labelMessageEtiquetas.Text = ""
        'If PanelReimprimir.Enabled = True Then
        'Verificamos los datos para ver si son válidos y generamos las etiquetas
        If txtPrimerRemitoLetras.Text = "" Or txtPrimerRemitoLetras.Text = " " Then
            labelMessageEtiquetas.Text = "Ingrese las 3 primeras letras del N° de Lote"
            Exit Sub
        End If
        If txtPrimerRemito.Text = "" Or txtPrimerRemito.Text = " " Or txtPrimerRemito.Text = "0" Then
            labelMessageEtiquetas.Text = "Ingrese el Número de Lote"
            Exit Sub
        End If
        'Validamos que el Lote tenga las primeras 3 letras y los 4 siguientes números
        If Len(txtPrimerRemitoLetras.Text) < 3 Or Len(txtPrimerRemitoLetras.Text) > 3 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote 3 letras"
            Exit Sub
        End If
        If Len(txtPrimerRemito.Text) > 4 Then
            labelMessageEtiquetas.Text = "Verifique Primer Lote máximo 4 números"
            Exit Sub
        End If
        'Validamos el Agrupamiento
        Dim proporcion As Double = hideunidadlogistica.Value / CInt(txtAgrupamiento.Text)
        If (proporcion - Fix(proporcion)) <> "0" Then
            labelMessageEtiquetas.Text = "El Agrupamiento debe ser proporcional a " + hideunidadlogistica.Value
            Exit Sub
        End If
        If hideidCaminante.Value = "" Then
            labelMessageEtiquetas.Text = "Debe seleccionar un Caminante"
            Exit Sub
        End If
        If hideExiste.Value = False Then
            GenerarRemitosCaminantes()
        Else
            ActualizarRemitosCaminantes()
        End If
        'End If
        'Vamos ahora con el código para pasar los datos al ReportViewer
        'PanelReimprimir.Enabled = False
        ImgBPDF.Enabled = False
        ReporteEtiquetasNew()
    End Sub

End Class