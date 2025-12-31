Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml
Imports System.IO
Imports System.Reflection
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Public Class Zonificacion
    Inherits System.Web.UI.Page
    Public col As String
    Public idFiltroInterno As String
    Public Color As System.Drawing.Color

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarGrillaZonas()
            ActualizarTotales()
        End If
    End Sub

    Protected Sub ImgNuevaZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgNuevaZona.Click
        'Compruebo que se haya ingresado un nombre y que no esté en la base de datos
        If txtNombreZona.Text = "" Or txtNombreZona.Text = " " Then
            lblAviso.Text = "Falta nombre Zona"
            lblAviso.Visible = True
            Exit Sub
        End If
        If txtColorZona.Text = "" Or txtColorZona.Text = " " Then
            lblAviso.Text = "Falta color Zona"
            lblAviso.Visible = True
            Exit Sub
        End If
        hideidZonaTipo.Value = DropDownListZonasTipos.SelectedValue
        If hideidZonaTipo.Value = "Seleccionar" Then
            lblAviso.Text = "Falta tipo Zona"
            lblAviso.Visible = True
            Exit Sub
        End If
        Dim idZona As String = ""
        hidecolor.Value = "#" + txtColorZona.Text.ToString
        SqlDataSourcePoly.SelectCommand = "SELECT idZona FROM Zonas WHERE Zona = '" + CStr(txtNombreZona.Text) + "' AND idZonaTipo = '" + hideidZonaTipo.Value + "'"
        Dim dvPDV As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Zonas WHERE Zona = '" + CStr(txtNombreZona.Text) + "' AND idZonaTipo = '" + hideidZonaTipo.Value + "'"
        'Dim dvPDV As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dvPDV.Table.Rows.Count <> 0 Then
            lblAviso.Text = "Zona existente"
            lblAviso.Visible = True
            ImgGuardarZona.Enabled = False
            Exit Sub
        End If
        lblAviso.Text = ""
        lblAviso.Visible = False
        'Borro el registro de otro polígono para que no lo tome guardar si no se dibujó nada
        hidepolygon.Value = ""
        'Finalmente habilito la edición
        txtNombreZona.Enabled = False
        cmdColorZona.Enabled = False
        DropDownListZonasTipos.Enabled = False
        ImgNuevaZona.Enabled = False
        ImgEliminarZona.Enabled = False
        ImgGuardarZona.Enabled = False
        ImgDibujarZona.Enabled = True
        ImgCancelarZona.Enabled = True
        ImgModificarZona.Enabled = False
        hidenuevazona.Value = "True"
        hidenombrezona.Value = txtNombreZona.Text
        'Guardo la zona para seleccionar un id para el dibujo
        SqlDataSourcePoly.InsertCommand = "INSERT INTO Zonas (Zona,Color,idZonaTipo) VALUES ('" + hidenombrezona.Value + "','" + hidecolor.Value + "','" + hideidZonaTipo.Value + "')"
        SqlDataSourcePoly.Insert()
        SqlDataSourcePoly.DataBind()
        'A continuación obtengo el idZona
        SqlDataSourcePoly.SelectCommand = "SELECT idZona FROM Zonas WHERE Zona = '" + txtNombreZona.Text.ToString + "' AND idZonaTipo = '" + DropDownListZonasTipos.SelectedValue.ToString + "'"
        Dim dvPDV1 As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dvPDV1.Table.Rows
            idZona = dr("idZona").ToString
            hidepolygonid.Value = idZona
        Next
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "poli(true)", True)
    End Sub

    Protected Sub cmdColorZona_Click(sender As Object, e As EventArgs) Handles cmdColorZona.Click

    End Sub

    Protected Sub ImgGuardarZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgGuardarZona.Click
        'Finalmente tanto si guardamos o editamos una zona tenemos que actualizar los clientes que se encuentran dentro
        'de la misma lo que implica 
        '1. Borrar de la tabla ZonasPuntos todos los campos con idZona
        '2. Verificar para todos los clientes si están dentro de la zona y actualizar la base de datos
        'Dim idZona As String = ""
        ImgDibujarZona.Enabled = False
        ImgGuardarZona.Enabled = False
        If hidenuevazona.Value = "True" Then
            'Si realmente se dibujaron puntos guardo la zona
            If hidepolygon.Value <> "" Then
                ''Agrego la nueva zona
                'SqlDataSourcePoly.InsertCommand = "INSERT INTO Zonas (Zona,Color,idZonaTipo) VALUES ('" + hidenombrezona.Value + "','" + hidecolor.Value + "','" + hideidZonaTipo.Value + "')"
                'SqlDataSourcePoly.Insert()
                'SqlDataSourcePoly.DataBind()
                ''A continuación obtengo el idZona
                'SqlDataSourcePoly.SelectCommand = "SELECT * FROM Zonas WHERE Zona = '" + hidenombrezona.Value + "' AND idZonaTipo = '" + hideidZonaTipo.Value + "'"
                'Dim dvPDV1 As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
                'For Each dr As DataRow In dvPDV1.Table.Rows
                '    idZona = dr("idZona").ToString
                '    hidepolygonid.Value = idZona
                'Next
                'Ahora agrego los puntos en ZonasPuntos
                GuardarPuntosZonas(hidepolygonid.Value, True)
            Else
                'La zona no tiene puntos así que directamente la elimino
                SqlDataSourcePoly.DeleteCommand = "DELETE FROM Zonas WHERE idZona = '" + hidepolygonid.Value + "'"
                SqlDataSourcePoly.Delete()
                lblAviso.Text = "Polígono sin puntos la zona se eliminó"
                Exit Sub
            End If
        Else
            'Es una zona que estoy editando por lo cuál tengo que borrar todos los puntos y agregar los nuevos
            GuardarPuntosZonas(hidepolygonid.Value, False)
        End If
        'A continuación eliminamos entonces los clientes asociados a dicha zona para verificar ahora cuáles están incluidos
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM ClientesZonas WHERE idZona = '" + hidepolygonid.Value + "'"
        SqlDataSourceSeleccion.Delete()
        'Cargamos todos los clientes y verificamos si a partir de su latitud y longitud están dentro de la zona
        SqlDataSourceClientesZonas.SelectCommand = "SELECT idCliente, Latitud, Longitud FROM Clientes WHERE Latitud IS NOT NULL"
        Dim dv As DataView = CType(SqlDataSourceClientesZonas.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer
        For i = 0 To dv.Table.Rows.Count - 1
            'Llamamos a la función que comprobará si está el cliente dentro del domicilio para agregarlo o no
            'a la base de datos ClientesZonas
            If VerificarDomicilioPoliSQL(hidepolygonid.Value, dv.Table.Rows(i)("Latitud"), dv.Table.Rows(i)("Longitud")) = True Then
                'Agrego a la base de datos
                SqlDataSourcePoly.InsertCommand = "INSERT INTO ClientesZonas (idCliente, idZona) VALUES ('" + CStr(dv.Table.Rows(i)("idCliente")) + "','" + CStr(hidepolygonid.Value) + "')"
                SqlDataSourcePoly.Insert()
                SqlDataSourcePoly.DataBind()
            End If
        Next i
        'Actualizamos la grilla
        ActualizarZonas()
        CancelarTerminar()
        ActualizarTotales()
        'Finalmente dejamos de mostrar la zona en el mapa
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "quitarpoligono()", True)
    End Sub

    Protected Sub ImgDibujarZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgDibujarZona.Click
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "poli(true)", True)
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "poli(false)", True)
        ImgGuardarZona.Enabled = True
    End Sub

    Protected Sub GuardarPuntosZonas(ByVal idZona As String, ByVal nueva As Boolean)
        Dim puntos() As String
        Dim datospuntos() As String
        'Para esto tengo que dividir los datos de latitud y longitud que se encuentran separados por / para cada
        'punto y por , entre latitud y longitud en la variable oculta hidepolygon
        'Leemos 1 a 1 los datos de la línea separados por comas y los agregamos a la base de datos
        If nueva = False Then
            'Eliminamos los puntos
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM ZonasPuntos WHERE idZona = " + CStr(idZona)
            SqlDataSourcePoly.Delete()
            SqlDataSourcePoly.DataBind()
        End If
        puntos = hidepolygon.Value.ToString.Split(")")
        'Agregamos los datos en la tabla ZonaPuntos
        Dim latitud As String = ""
        Dim longitud As String = ""
        For i = 0 To puntos.Length - 1
            datospuntos = puntos(i).ToString.Split(",")
            If datospuntos(0).ToString <> "" Then
                latitud = Replace(datospuntos(0), "(", "")
                latitud = Replace(latitud, "(", "")
                longitud = Replace(datospuntos(1), " ", "")
                SqlDataSourcePoly.InsertCommand = "INSERT INTO ZonasPuntos (idZona,Latitud,Longitud) VALUES (" + idZona + "," + latitud + "," + longitud + ")"
                SqlDataSourcePoly.Insert()
                SqlDataSourcePoly.DataBind()
            End If
        Next
        'SqlDataSourceZonas.SelectCommand = "SELECT * FROM Zonas ORDER BY Zona"
        'GridViewZonas.DataBind()
        'CancelarTerminar()
    End Sub

    Private Sub CancelarTerminar()
        txtNombreZona.Text = ""
        txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml("#ffffff")
        txtColorZona.Text = ""
        txtNombreZona.Enabled = True
        cmdColorZona.Enabled = True
        ImgNuevaZona.Enabled = True
        ImgEliminarZona.Enabled = False
        ImgGuardarZona.Enabled = False
        chkTodosNinguno.Checked = False
        'cmdModificar.Disabled = True
        'ImgDibujarZona.Disabled = False
        lblAviso.Text = ""
        lblAviso.Visible = False
    End Sub

    Private Sub ActualizarGrillaZonas()
        'Actualizamos grilla
        SqlDataSourceZonas.SelectCommand = "SELECT * FROM Vista_Zonas ORDER BY Zona"
        GridViewZonas.DataBind()
        'GridViewZonas se completa solo por lo que hay que mostrar el color en la columna col
        Dim dv As DataView = CType(SqlDataSourceZonas.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer
        For i = 0 To dv.Table.Rows.Count - 1
            hidecolor.Value = dv.Table.Rows(i)("Color").ToString
            GridViewZonas.Rows(i).Cells(6).BackColor = System.Drawing.ColorTranslator.FromHtml(dv.Table.Rows(i)("Color").ToString)
        Next i
    End Sub

    Public Function MostrarPoligono() As String
        Dim dt As New DataTable()
        Using con As New SqlConnection("Data Source=milfoil.arvixe.com;Initial Catalog=Distrosol;Persist Security Info=True;User ID=admin09;Password=Adi+2012")
            Using cmd As New SqlCommand("select title=RazSocial,lat=latitud,lng=longitud from Clientes", con)
                con.Open()
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
                Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
                Dim rows As New List(Of Dictionary(Of String, Object))()
                Dim row As Dictionary(Of String, Object)
                For Each dr As DataRow In dt.Rows
                    row = New Dictionary(Of String, Object)()
                    For Each col As DataColumn In dt.Columns
                        row.Add(col.ColumnName, dr(col))
                    Next
                    rows.Add(row)
                Next
                Return serializer.Serialize(rows)
            End Using
        End Using
    End Function

    Protected Sub ImgVerMapa_Click(sender As Object, e As ImageClickEventArgs) Handles ImgVerMapa.Click
        'System.Threading.Thread.Sleep(5000)
        'Llamamos a una función javascript para borrar los polígonos existentes
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "borrarpoligonos()", True)
        Dim i As Integer
        Dim row As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim puntospoligono As String = ""
        Dim dv As DataView
        hideresultado.Value = ""
        ImgNuevaZona.Enabled = True
        ImgDibujarZona.Enabled = False
        ImgGuardarZona.Enabled = False
        ImgModificarZona.Enabled = False
        ImgEliminarZona.Enabled = False
        ImgCancelarZona.Enabled = False
        Dim zonas As Integer = 0
        hideidZonaTipoBuscar.Value = DropDownListZonasTiposBuscar.SelectedValue
        For i = 0 To GridViewZonas.Rows.Count - 1
            row = GridViewZonas.Rows(i)
            hideidzona.Value = GridViewZonas.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Obtnemos el color de la zona
                    SqlDataSourceSeleccion.SelectCommand = "SELECT Color FROM Zonas WHERE idZona = '" + hideidzona.Value + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hidecolor.Value = dr("Color").ToString
                    Next
                    hideresultado.Value = hideresultado.Value + "Z" + hideidzona.Value + "C" + hidecolor.Value + "W"
                    zonas = zonas + 1
                    DibujarZona()
                End If
            End If
        Next i
        txtTotalClientesConsulta.Text = "0"
        txtTotalZonasConsulta.Text = "0"
        'Eliminamos los datos del reporte
        'ReportViewerResultados.Reset()
        'ReportViewerResultados.LocalReport.Refresh()
        'cmdInforme.Enabled = False
        hidezonas.Value = zonas.ToString
        hidezonaedicion.Value = "false"
        'Llamamos a una función javascript
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "dibujarpoligonos()", True)
    End Sub

    Public Sub DibujarZona()
        SqlDataSourceSeleccion.SelectCommand = "SELECT Latitud AS lat, Longitud AS lng From ZonasPuntos WHERE idZona = '" + hideidzona.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        For Each dr As DataRow In dv.Table.Rows
            If i = 0 Then
                hideresultado.Value = hideresultado.Value + Replace(dr("lat").ToString, ",", ".") + "," + Replace(dr("lng").ToString, ",", ".")
            Else
                hideresultado.Value = hideresultado.Value + "/" + Replace(dr("lat").ToString, ",", ".") + "," + Replace(dr("lng").ToString, ",", ".")
            End If
            i = i + 1
        Next
    End Sub

    Protected Sub chkTodosNinguno_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosNinguno.CheckedChanged
        If chkTodosNinguno.Checked = True Then
            ToggleCheckState(True, GridViewZonas)
        Else
            ToggleCheckState(False, GridViewZonas)
        End If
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

    Protected Sub ChequearZonas()
        Dim cb As System.Web.UI.WebControls.CheckBox
        Dim idzona As String = ""
        Dim zonas As String()
        Dim zonaspuntos As String()
        zonas = hidepolygon.Value.ToString.Split("Z")
        If zonas(0) <> "" Then
            For i = 0 To zonas.Length - 1
                zonaspuntos = zonas(i).ToString.Split("C")
                idzona = zonaspuntos(0).ToString
                For Each row As GridViewRow In GridViewZonas.Rows
                    If idzona = GridViewZonas.DataKeys(row.DataItemIndex).Value Then
                        cb = row.FindControl("chk")
                        cb.Checked = True
                    End If
                Next
            Next
        End If
    End Sub

    Protected Sub GridViewZonas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewZonas.SelectedIndexChanged
        'Seleccionamos esta fila entonces cargamos los datos de la zona para editar, o eliminar
        Dim color As String = ""
        hidepolygonid.Value = GridViewZonas.SelectedValue.ToString
        hideresultado.Value = ""
        'Buscamos los datos de la zona para cargarlos
        'SqlDataSourcePoly.SelectCommand = "SELECT Z.idZona, Z.Zona, Z.Color, Z.idZonaTipo, P.Latitud, P.Longitud From Zonas AS Z INNER JOIN " _
        '                              & " ZonasPuntos AS P ON P.idZona = Z.idZona WHERE Z.idZona = " + CStr(GridViewZonas.SelectedValue)
        SqlDataSourcePoly.SelectCommand = "SELECT Z.idZona, Z.Zona, Z.Color, Z.idZonaTipo, P.Latitud, P.Longitud From Zonas AS Z INNER JOIN " _
                                      & " ZonasPuntos AS P ON P.idZona = Z.idZona WHERE Z.idZona = '" + hidepolygonid.Value + "'"
        Dim dv As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer = 0
        If dv.Table.Rows.Count = 0 Then
            SqlDataSourcePoly.SelectCommand = "SELECT Zona, Color, idZonaTipo FROM Zonas WHERE idZona = '" + hidepolygonid.Value + "'"
            Dim dv1 As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr1 As DataRow In dv1.Table.Rows
                txtNombreZona.Text = dv1.Table.Rows(i)("Zona").ToString
                hidenombrezona.Value = dv1.Table.Rows(i)("Zona").ToString
                hidecolor.Value = dv1.Table.Rows(i)("Color")
                hideidZonaTipo.Value = dv1.Table.Rows(i)("idZonaTipo").ToString
                DropDownListZonasTipos.SelectedIndex = DropDownListZonasTipos.Items.IndexOf(DropDownListZonasTipos.Items.FindByValue(hideidZonaTipo.Value))
                txtColor_ColorPickerExtender.SelectedColor = hidecolor.Value
                'txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml("#333399")
                txtColorZona.Text = Replace(hidecolor.Value, "#", "").ToString
                'txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml(hidecolor.Value)
                'hideresultado.Value = hideresultado.Value + "Z" + hideidzona.Value + "C" + hidecolor.Value + "W"
                hideresultado.Value = hidecolor.Value + "W"
                txtColor_ColorPickerExtender.SelectedColor = hidecolor.Value
                'txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml("#333399")
                txtColorZona.Text = Replace(hidecolor.Value, "#", "").ToString
            Next
            ImgNuevaZona.Enabled = True
            ImgDibujarZona.Enabled = False
            ImgGuardarZona.Enabled = False
            ImgModificarZona.Enabled = False
            ImgEliminarZona.Enabled = True
            ImgCancelarZona.Enabled = False
            lblAviso.Text = "Zona sin Puntos"
            Exit Sub
        End If
        For Each dr As DataRow In dv.Table.Rows
            If i = 0 Then
                txtNombreZona.Text = dv.Table.Rows(i)("Zona").ToString
                hidenombrezona.Value = dv.Table.Rows(i)("Zona").ToString
                hidecolor.Value = dv.Table.Rows(i)("Color")
                hideidZonaTipo.Value = dv.Table.Rows(i)("idZonaTipo").ToString
                DropDownListZonasTipos.SelectedIndex = DropDownListZonasTipos.Items.IndexOf(DropDownListZonasTipos.Items.FindByValue(hideidZonaTipo.Value))
                txtColor_ColorPickerExtender.SelectedColor = hidecolor.Value
                'txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml("#333399")
                txtColorZona.Text = Replace(hidecolor.Value, "#", "").ToString
                'txtNombreZona.BackColor = System.Drawing.ColorTranslator.FromHtml(hidecolor.Value)
                'hideresultado.Value = hideresultado.Value + "Z" + hideidzona.Value + "C" + hidecolor.Value + "W"
                hideresultado.Value = hidecolor.Value + "W"
            End If
            If i = 0 Then
                hideresultado.Value = hideresultado.Value + Replace(dr("Latitud").ToString, ",", ".") + "," + Replace(dr("Longitud").ToString, ",", ".")
            Else
                hideresultado.Value = hideresultado.Value + "/" + Replace(dr("Latitud").ToString, ",", ".") + "," + Replace(dr("Longitud").ToString, ",", ".")
            End If
            i = i + 1
        Next
        lblAviso.Text = ""
        ImgNuevaZona.Enabled = True
        ImgDibujarZona.Enabled = False
        ImgGuardarZona.Enabled = False
        ImgModificarZona.Enabled = True
        ImgEliminarZona.Enabled = True
        ImgCancelarZona.Enabled = False

        hidenuevazona.Value = "False"

        ''En este punto tenemos que ver si hay otras zonas visualizadas que se edite la seleccionada y no la última de las anteriores
        ''Para eso tenemos que recorrer la grilla hasta llegar a la zona seleccionada, si antes encontramos una tildada sumamos
        'Dim posicion As Integer = 0
        'Dim row As GridViewRow
        'Dim ch As System.Web.UI.WebControls.CheckBox
        'For i = 0 To GridViewZonas.Rows.Count - 1
        '    Row = GridViewZonas.Rows(i)
        '    hideidzona.Value = GridViewZonas.DataKeys(i).Value
        '    If Row.RowType = DataControlRowType.DataRow Then
        '        ch = Row.FindControl("chk")
        '        If ch.Checked = True Then
        '            'Sumamos 1
        '            If i > 0 Then
        '                posicion = posicion + 1
        '            End If
        '        End If
        '        If hidepolygonid.Value = hideidzona.Value Then
        '            i = GridViewZonas.Rows.Count - 1
        '        End If
        '    End If
        'Next i
        ''Finalmente indicamos la posición actual de la zona a editar
        'hidezonaposicion.Value = posicion.ToString

        'Llamamos a una función javascript en este caso tiene que ser para editar
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "dibujarpoligono1()", True)

        'If hidezonas.Value = "" Then
        '    hidezonas.Value = "0"
        'Else
        '    hidezonas.Value = (CInt(hidezonas.Value.ToString) + 1).ToString
        'End If
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "ocultarpoligono()", True)
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "dibujarpoligono3()", True)
        'hidezonaedicion.Value = "true"
    End Sub

    Protected Sub ImgModificarZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgModificarZona.Click
        ImgGuardarZona.Enabled = False
        ImgModificarZona.Enabled = False
        ImgCancelarZona.Enabled = True
        lblAviso.Text = ""
        hidenuevazona.Value = "False"
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "editarpoligono1(true)", True)
    End Sub

    Protected Sub ImgEliminarZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgEliminarZona.Click
        'El id del polígono está en la variable oculta hidepolygonid
        'Verificamos si la zona tenía puntos asociados
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM ZonasPuntos WHERE idZona = " + CStr(hidepolygonid.Value)
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            'Eliminamos el polígono de la base de datos, lo sacamos del mapa y actualizamos la grilla
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM ZonasPuntos WHERE idZona = " + CStr(hidepolygonid.Value)
            SqlDataSourcePoly.Delete()
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM ClientesZonas WHERE idZona = " + CStr(hidepolygonid.Value)
            SqlDataSourcePoly.Delete()
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM Zonas WHERE idZona = " + CStr(hidepolygonid.Value)
            SqlDataSourcePoly.Delete()
            ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "quitarpoligono()", True)
        Else
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM ClientesZonas WHERE idZona = " + CStr(hidepolygonid.Value)
            SqlDataSourcePoly.Delete()
            SqlDataSourcePoly.DeleteCommand = "DELETE FROM Zonas WHERE idZona = " + CStr(hidepolygonid.Value)
            SqlDataSourcePoly.Delete()
        End If
        'Actualizamos la grilla
        ActualizarZonas()
        CancelarTerminar()
        ActualizarTotales()
        'If hideconsulta.Value <> "" Then
        '    MostrarReporte()
        'End If
    End Sub

    Protected Sub ImgCancelarZona_Click(sender As Object, e As ImageClickEventArgs) Handles ImgCancelarZona.Click
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "editarpoligono1(false)", True)
        ImgCancelarZona.Enabled = False
        ImgGuardarZona.Enabled = True
    End Sub

    Protected Sub DropDownListZonasTiposBuscar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListZonasTiposBuscar.SelectedIndexChanged
        ActualizarZonas()
    End Sub

    Private Sub ActualizarZonas()
        hideidZonaTipoBuscar.Value = DropDownListZonasTiposBuscar.SelectedValue
        If hideidZonaTipoBuscar.Value = "Todos Tipos" Then
            'Actualizo la grilla con todos
            SqlDataSourceZonas.SelectCommand = "SELECT * FROM Vista_Zonas ORDER BY Zona, ZonaTipo"
        Else
            SqlDataSourceZonas.SelectCommand = "SELECT * FROM Vista_Zonas WHERE idZonaTipo = '" + hideidZonaTipoBuscar.Value + "' ORDER BY Zona"
        End If
        GridViewZonas.DataBind()
        Dim dv As DataView = CType(SqlDataSourceZonas.Select(DataSourceSelectArguments.Empty), DataView)
        Dim i As Integer
        For i = 0 To dv.Table.Rows.Count - 1
            GridViewZonas.Rows(i).Cells(6).BackColor = System.Drawing.ColorTranslator.FromHtml(dv.Table.Rows(i)("Color").ToString)
        Next i
        If chkTodosNinguno.Checked = True Then
            ToggleCheckState(True, GridViewZonas)
        Else
            'Chequeamos las que estaban antes de la actualización
            If hideresultado.Value <> "" Then
                ChequearZonas()
            End If
            'ToggleCheckState(False, GridViewZonas)
        End If
    End Sub

    Protected Sub ImgBAgregarFiltro_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBAgregarFiltro.Click
        LimpiarFiltros()
        hidemodificarfiltro.Value = False
        PanelABMFiltros.Enabled = True
        ImgBAgregarFiltro.Enabled = False
        ImgBCancelarFiltro.Enabled = True
        ImgBGuardarFiltro.Enabled = True
        ImgBModificarFiltro.Enabled = False
        ImgBEliminarFiltro.Enabled = False
    End Sub

    Private Sub LimpiarFiltros()
        labelMessageFiltros.Text = ""
        txtFiltro.Text = ""
        DropDownListIconos.SelectedIndex = -1
        DropDownListCampo1.SelectedIndex = -1
        txtContiene1.Text = ""
        rbY.Checked = True
        rbO.Checked = False
        DropDownListCampo2.SelectedIndex = -1
        txtContiene2.Text = ""
    End Sub

    Protected Sub ImgBCancelarFiltro_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarFiltro.Click
        PanelABMFiltros.Enabled = False
        ImgBAgregarFiltro.Enabled = True
        ImgBCancelarFiltro.Enabled = False
        ImgBGuardarFiltro.Enabled = False
        ImgBModificarFiltro.Enabled = True
        ImgBEliminarFiltro.Enabled = False
    End Sub

    Protected Sub ImgBGuardarFiltro_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarFiltro.Click
        Dim dv As DataView
        Dim dr As DataRow
        Dim existe As Boolean = False
        hideicono.Value = DropDownListIconos.SelectedValue
        hidecampo1.Value = DropDownListCampo1.SelectedValue
        hidecampo2.Value = DropDownListCampo2.SelectedValue
        'Significa que los valores ingresados son válidos
        If txtFiltro.Text = "" Or txtFiltro.Text = " " Then
            labelMessageFiltros.Text = "Ingrese el Filtro"
            Exit Sub
        End If
        If txtContiene1.Text = "" Or txtContiene1.Text = " " Then
            labelMessageFiltros.Text = "Ingrese el Contenido1 del Filtro"
            Exit Sub
        End If
        If hidecampo2.Value <> "Ninguno" And (txtContiene2.Text = "" Or txtContiene2.Text = " ") Then
            labelMessageFiltros.Text = "Ingrese el Contenido2 del Filtro"
            Exit Sub
        End If
        If hidemodificarfiltro.Value = True Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT Filtro From Filtros WHERE Filtro = '" + txtFiltro.Text.ToString + "' AND idFiltro <> '" + hideidfiltroeditar.Value + "'"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT Filtro From Filtros WHERE Filtro = '" + txtFiltro.Text.ToString + "'"
        End If
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageFiltros.Text = "Nombre de Filtro EXISTENTE - NO SE GUARDARÁ"
            Exit Sub
        End If
        Dim datos As String = ""
        Dim actual As String = ""
        'Guardamos o actualizamos
        If hidemodificarfiltro.Value = False Then
            'Agregamos
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO Filtros (Filtro,Icono) VALUES ('" + txtFiltro.Text.ToString + "','" + hideicono.Value + "')"
            SqlDataSourceSeleccion.Insert()
            'labelMessageZonasTipos.Text = "Los nuevos valores han sido agregados"
            'Obenemos el idFiltro
            SqlDataSourceSeleccion.SelectCommand = "SELECT idFiltro FROM Filtros WHERE Filtro = '" + CStr(txtFiltro.Text.ToString) + "' "
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr In dv.Table.Rows
                hideidfiltro.Value = dr("idFiltro").ToString
            Next
            'Guardo entonces los campos
            datos = "'" + hideidfiltro.Value + "','" + hidecampo1.Value + "','" + txtContiene1.Text + "','"
            If hidecampo2.Value <> "Ninguno" Then
                If rbY.Checked = True Then
                    datos = datos + "AND','"
                Else
                    datos = datos + "OR','"
                End If
                datos = datos + hidecampo2.Value + "','" + txtContiene2.Text + "'"
            Else
                datos = datos + "','',''"
            End If
            SqlDataSourceSeleccion.InsertCommand = "INSERT INTO FiltrosCampos (idFiltro,Campo1,Contiene1,Condicion,Campo2,Contiene2) VALUES (" + datos + ")"
            SqlDataSourceSeleccion.Insert()
            labelMessageFiltros.Text = "Se agregó correctamente el nuevo filtro"
        Else
            'Actualizamos primero el Filtro
            actual = "Filtro='" + txtFiltro.Text + "',Icono='" + hideicono.Value + "'"
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE Filtros SET " + CStr(actual) + " WHERE idFiltro = '" + hideidfiltroeditar.Value + "'"
            SqlDataSourceSeleccion.Update()
            'Actualizamos los datos del Filtro
            actual = "Campo1='" + hidecampo1.Value + "',Contiene1='" + txtContiene1.Text + "',"
            If hidecampo2.Value <> "Ninguno" Then
                If rbY.Checked = True Then
                    actual = actual + "Condicion='AND',"
                Else
                    actual = actual + "Condicion='OR',"
                End If
                actual = actual + "Campo2='" + hidecampo2.Value + "',Contiene2='" + txtContiene2.Text + "'"
            Else
                actual = actual + "Campo2='',Contiene2=''"
            End If
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE FiltrosCampos SET " + CStr(actual) + " WHERE idFiltro = '" + hideidfiltroeditar.Value + "'"
            SqlDataSourceSeleccion.Update()
            labelMessageFiltros.Text = "Los valores han sido actualizados"
        End If
        'Reconfiguramos los controles
        PanelABMFiltros.Enabled = False
        ImgBAgregarFiltro.Enabled = True
        ImgBCancelarFiltro.Enabled = False
        ImgBGuardarFiltro.Enabled = False
        ImgBModificarFiltro.Enabled = False
        ImgBEliminarFiltro.Enabled = False
        'Actualizamos las grillas
        ActualizarGrillaFiltros()
        ActualizarGrillaFiltrosNew()
    End Sub

    Private Sub ActualizarGrillaFiltrosNew()
        'Actualizamos grilla
        SqlDataSourceDatosFiltrosNew.SelectCommand = "SELECT * FROM Vista_Filtros ORDER BY Filtro"
        GridViewDatosFiltrosNew.DataBind()
    End Sub

    Private Sub ActualizarGrillaFiltros()
        'Actualizamos grilla
        SqlDataSourceDatosFiltros.SelectCommand = "SELECT * FROM Vista_Filtros ORDER BY Filtro"
        GridViewDatosFiltros.DataBind()
        ActualizarListaFiltros()
    End Sub

    Protected Sub ImgBModificarFiltro_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarFiltro.Click
        labelMessageFiltros.Text = ""
        hidemodificarfiltro.Value = True
        PanelABMFiltros.Enabled = True
        ImgBAgregarFiltro.Enabled = False
        ImgBCancelarFiltro.Enabled = True
        ImgBGuardarFiltro.Enabled = True
        ImgBModificarFiltro.Enabled = False
        ImgBEliminarFiltro.Enabled = False
    End Sub

    Protected Sub ImgBEliminarFiltro_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBEliminarFiltro.Click
        'Primero eliminamos las condiciones
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM FiltrosCampos WHERE idFiltro = '" + hideidfiltroeditar.Value + "'"
        SqlDataSourceSeleccion.Delete()
        'Ahora eliminamos el filtro
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM Filtros WHERE idFiltro = '" + hideidfiltroeditar.Value + "'"
        SqlDataSourceSeleccion.Delete()
        LimpiarFiltros()
        ActualizarGrillaFiltros()
        ImgBAgregarFiltro.Enabled = True
        ImgBCancelarFiltro.Enabled = False
        ImgBGuardarFiltro.Enabled = False
        ImgBModificarFiltro.Enabled = False
        ImgBEliminarFiltro.Enabled = False
        PanelABMFiltros.Enabled = False
        labelMessageFiltros.Text = "El Filtro ha sido eliminado"
    End Sub

    Private Sub ActualizarListaFiltros()
        SqlDataSourceDatosListaFiltros.SelectCommand = "SELECT * FROM Vista_Filtros ORDER BY Filtro"
        DropDownListFiltros.Items.Clear()
        DropDownListFiltros.Items.Add("Todos")
        DropDownListFiltros.DataBind()
        DropDownListFiltros.SelectedIndex = -1
        hideidlistafiltro.Value = ""
    End Sub

    Protected Sub chkTodosFiltros_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosFiltros.CheckedChanged
        If chkTodosFiltros.Checked = True Then
            ToggleCheckState(True, GridViewDatosFiltros)
        Else
            ToggleCheckState(False, GridViewDatosFiltros)
        End If
    End Sub

    Protected Sub DropDownListFiltros_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListFiltros.SelectedIndexChanged
        ActualizarFiltros()
    End Sub

    Private Sub ActualizarFiltros()
        hideidlistafiltro.Value = DropDownListFiltros.SelectedValue
        If hideidlistafiltro.Value = "Todos" Then
            'Actualizo la grilla con todos
            SqlDataSourceDatosFiltros.SelectCommand = "SELECT * FROM Vista_Filtros ORDER BY Filtro"
        Else
            SqlDataSourceDatosFiltros.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidlistafiltro.Value + "'"
        End If
        GridViewDatosFiltros.DataBind()
        'If chkTodosFiltros.Checked = True Then
        '    ToggleCheckState(True, GridViewDatosFiltros)
        'Else
        '    ToggleCheckState(False, GridViewDatosFiltros)
        'End If
    End Sub

    Protected Sub ImgBBuscarClientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarClientes.Click
        SqlDataSourceDatosClientes.SelectCommand = "SELECT * FROM Clientes WHERE RazSocial like '%" + txt_BuscarClientes.Text + "%' ORDER BY RazSocial"
        GridViewDatosClientes.DataBind()
        txtTotalConsultaClientes.Text = GridViewDatosClientes.Rows.Count.ToString
    End Sub

    Protected Sub ImgBTodosClientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosClientes.Click
        SqlDataSourceDatosClientes.SelectCommand = "SELECT * FROM Clientes ORDER BY RazSocial"
        GridViewDatosClientes.DataBind()
        txtTotalConsultaClientes.Text = GridViewDatosClientes.Rows.Count.ToString
    End Sub

    Protected Sub ImgBuscarFiltros_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBuscarFiltros.Click
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "borrarmarcadores()", True)
        MostrarFiltrado3()
    End Sub

    Private Sub MostrarFiltrado1()
        'hideresultado.Value = "CImages/Icons/g_blue.png;Punto1;-32.9265136;-68.7930956CImages/Icons/g_red.png;Punto2;-32.870012;-68.846562"
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "mostrarmarca1()", True)
        'Exit Sub
        'Acá tenemos que hacer la ingeniería de consultas
        Dim i As Integer
        Dim j As Integer
        Dim row As GridViewRow
        Dim rowzona As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim chzona As System.Web.UI.WebControls.CheckBox
        Dim puntospoligono As String = ""
        Dim dv As DataView
        Dim consulta As String = ""
        Dim consultazonas As String = ""
        hideresultado.Value = ""
        'Primero recorremos la grilla de filtros detectando los que están seleccionados para buscar los clientes que cumplen con los mismos
        For i = 0 To GridViewDatosFiltros.Rows.Count - 1
            row = GridViewDatosFiltros.Rows(i)
            hideidfiltro.Value = GridViewDatosFiltros.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Armamos la consulta
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidfiltro.Value + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideicono.Value = dr("Icono").ToString
                        If consulta = "" Then
                            consulta = consulta + " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consulta = consulta + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        Else
                            consulta = consulta + " OR " + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consulta = consulta + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        End If
                    Next
                    'consulta = consulta + ")"
                End If
            End If
        Next i
        Dim totalzonas As Integer = 0
        'Luego si está tildada las zonas activas recorro la grilla y agrego la condición que incluye esas zonas
        If chkZonasActivas.Checked = True Then
            'Recorremos la grilla de zonas a ver cuál está activa para agregar a la consulta
            For j = 0 To GridViewZonas.Rows.Count - 1
                rowzona = GridViewZonas.Rows(j)
                hideidzona.Value = GridViewZonas.DataKeys(j).Value
                If rowzona.RowType = DataControlRowType.DataRow Then
                    chzona = rowzona.FindControl("chk")
                    If chzona.Checked = True Then
                        totalzonas = totalzonas + 1
                        If consultazonas = "" Then
                            consultazonas = consultazonas + ") AND (idZona='" + hideidzona.Value + "'"
                        Else
                            consultazonas = consultazonas + " OR idZona='" + hideidzona.Value + "'"
                        End If
                    End If
                End If
            Next j
            'If consultazonas.Contains("AND") Then
            '    consultazonas = consultazonas + ")"
            'End If
        End If
        hidezonasfiltro.Value = totalzonas.ToString
        'Hay que hacer la consulta completa para mostrar en la grilla inferior y las sumatorias correspondiente sobre la vista Vista_ClientesZonas
        If consultazonas <> "" Then
            consulta = consulta + " " + consultazonas
        End If
        consulta = consulta + ")"
        hideconsulta.Value = consulta
        ActualizarTotalesConsulta()
        MostrarReporte()
        'Finalmente si no está checkeado sin mapa significa que tengo que mostrar el resultado en el mismo        
        If chkSinMapa.Checked = False Then
            'Para lo cual utilizaremos el ícono del último filtro seleccionado (tema a revisar)
            'Asimismo al hacer clic en el icono debo mostrar los datos del cliente (código y razón social)
            SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + hideconsulta.Value + " ORDER BY RazSocial"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideresultado.Value = hideresultado.Value + "#" + hideicono.Value + ";" + dr("CodCte").ToString + "-" + dr("RazSocial").ToString + ";" + dr("Latitud").ToString + ";" + dr("Longitud").ToString
            Next
            ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2()", True)
        End If
    End Sub

    Private Sub MostrarFiltrado2()
        'hideresultado.Value = "CImages/Icons/g_blue.png;Punto1;-32.9265136;-68.7930956CImages/Icons/g_red.png;Punto2;-32.870012;-68.846562"
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "mostrarmarca1()", True)
        'Exit Sub
        'Acá tenemos que hacer la ingeniería de consultas
        Dim i As Integer
        Dim j As Integer
        Dim row As GridViewRow
        Dim rowzona As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim chzona As System.Web.UI.WebControls.CheckBox
        Dim puntospoligono As String = ""
        Dim dv As DataView
        Dim consulta As String = ""
        Dim consultafiltro As String = ""
        Dim consultazonas As String = ""
        Dim consultazonasfiltro As String = ""
        hideresultado.Value = ""
        Dim totalzonas As Integer = 0
        Dim primero As Boolean = True
        Dim existefiltro As Boolean = False
        'Primero recorremos la grilla de filtros detectando los que están seleccionados para buscar los clientes que cumplen con los mismos
        For i = 0 To GridViewDatosFiltros.Rows.Count - 1
            row = GridViewDatosFiltros.Rows(i)
            hideidfiltro.Value = GridViewDatosFiltros.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Armamos la consulta
                    existefiltro = True
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidfiltro.Value + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideicono.Value = dr("Icono").ToString
                        consulta = " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                        If dr("Contiene2").ToString <> "" Then
                            consulta = consulta + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                        End If
                        If consultafiltro = "" Then
                            consultafiltro = consultafiltro + " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        Else
                            consultafiltro = consultafiltro + " OR " + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        End If
                    Next
                    consulta = consulta + ")"
                    If chkSinMapa.Checked = False Then
                        'Asimismo al hacer clic en el icono debo mostrar los datos del cliente (código y razón social)
                        'hideresultado.Value = ""
                        SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consulta + " ORDER BY RazSocial"
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            hideresultado.Value = hideresultado.Value + "#" + hideicono.Value + ";" + dr("CodCte").ToString + "-" + dr("RazSocial").ToString + ";" + dr("Latitud").ToString + ";" + dr("Longitud").ToString
                        Next
                    End If
                End If
            End If
            ''Hay que hacer la consulta completa para mostrar en la grilla inferior y las sumatorias correspondiente sobre la vista Vista_ClientesZonas
            'If consultazonas <> "" Then
            '    consulta = consulta + " " + consultazonas
            'End If
            'consulta = consulta + ")"
            'If chkSinMapa.Checked = False Then
            '    'Para lo cual utilizaremos el ícono del último filtro seleccionado (tema a revisar)
            '    'Asimismo al hacer clic en el icono debo mostrar los datos del cliente (código y razón social)
            '    SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consulta + " ORDER BY RazSocial"
            '    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            '    For Each dr As DataRow In dv.Table.Rows
            '        hideresultado.Value = hideresultado.Value + "#" + hideicono.Value + ";" + dr("CodCte").ToString + "-" + dr("RazSocial").ToString + ";" + dr("Latitud").ToString + ";" + dr("Longitud").ToString
            '    Next
            '    ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca3()", True)
            'End If
        Next i
        'Luego si está tildada las zonas activas recorro la grilla y agrego la condición que incluye esas zonas
        If chkZonasActivas.Checked = True And existefiltro = True Then
            'Recorremos la grilla de zonas a ver cuál está activa para agregar a la consulta
            For j = 0 To GridViewZonas.Rows.Count - 1
                rowzona = GridViewZonas.Rows(j)
                hideidzona.Value = GridViewZonas.DataKeys(j).Value
                If rowzona.RowType = DataControlRowType.DataRow Then
                    chzona = rowzona.FindControl("chk")
                    If chzona.Checked = True Then
                        totalzonas = totalzonas + 1
                        If consultazonas = "" Then
                            consultazonas = consultazonas + ") AND (idZona='" + hideidzona.Value + "'"
                        Else
                            consultazonas = consultazonas + " OR idZona='" + hideidzona.Value + "'"
                        End If
                    End If
                End If
            Next j
        End If

        hidezonasfiltro.Value = totalzonas.ToString
        'Hay que hacer la consulta completa para mostrar en la grilla inferior y las sumatorias correspondiente sobre la vista Vista_ClientesZonas
        If consultazonas <> "" Then
            consultafiltro = consultafiltro + " " + consultazonas
        End If
        consultafiltro = consultafiltro + ")"
        hideconsulta.Value = consultafiltro
        ActualizarTotalesConsulta()
        MostrarReporte()
        If chkSinMapa.Checked = False Then
            If chkIconosAgrupados.Checked = True Then
                ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(true)", True)
            Else
                ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
            End If
        End If

        'hidezonasfiltro.Value = totalzonas.ToString
        'hideconsulta.Value = consulta
        'ActualizarTotalesConsulta()
        'MostrarReporte()
        'Finalmente si no está checkeado sin mapa significa que tengo que mostrar el resultado en el mismo        

    End Sub

    Private Sub MostrarFiltrado3()
        'hideresultado.Value = "CImages/Icons/g_blue.png;Punto1;-32.9265136;-68.7930956CImages/Icons/g_red.png;Punto2;-32.870012;-68.846562"
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "mostrarmarca1()", True)
        'Exit Sub
        'Acá tenemos que hacer la ingeniería de consultas
        Dim i As Integer
        Dim row As GridViewRow
        Dim rowzona As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim chzona As System.Web.UI.WebControls.CheckBox
        Dim puntospoligono As String = ""
        Dim dv As DataView
        Dim consulta As String = ""
        Dim consultafiltro As String = ""
        Dim consultazonas As String = ""
        Dim consultazonasfiltro As String = ""
        hideresultado.Value = ""
        Dim totalzonas As Integer = 0
        Dim primero As Boolean = True
        Dim filtrozona As Boolean = False
        Dim existefiltro As Boolean = False
        'Primero verificamos si aplica el filtro de zonas para agregarlo
        If chkZonasActivas.Checked = True Then
            filtrozona = True
            'Recorremos la grilla de zonas a ver cuál está activa para agregar a la consulta
            For i = 0 To GridViewZonas.Rows.Count - 1
                rowzona = GridViewZonas.Rows(i)
                hideidzona.Value = GridViewZonas.DataKeys(i).Value
                If rowzona.RowType = DataControlRowType.DataRow Then
                    chzona = rowzona.FindControl("chk")
                    If chzona.Checked = True Then
                        totalzonas = totalzonas + 1
                        If consultazonas = "" Then
                            consultazonas = " (idZona='" + hideidzona.Value + "'"
                        Else
                            consultazonas = consultazonas + " OR idZona='" + hideidzona.Value + "'"
                        End If
                    End If
                End If
            Next i
            If consultazonas <> "" Then
                consultazonas = consultazonas + ") "
            End If
        End If
        'Luego recorremos la grilla de filtros detectando los que están seleccionados para buscar los clientes que cumplen con los mismos
        For i = 0 To GridViewDatosFiltros.Rows.Count - 1
            row = GridViewDatosFiltros.Rows(i)
            hideidfiltro.Value = GridViewDatosFiltros.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Armamos la consulta
                    existefiltro = True
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidfiltro.Value + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideicono.Value = dr("Icono").ToString
                        consulta = " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                        If dr("Contiene2").ToString <> "" Then
                            consulta = consulta + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                        End If
                        If consultafiltro = "" Then
                            consultafiltro = consultafiltro + " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        Else
                            consultafiltro = consultafiltro + " OR " + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        End If
                    Next
                    consulta = consulta + ")"
                    If chkSinMapa.Checked = False Then
                        'Si hay zonas involucradas las agrego en la consulta
                        If filtrozona = True And consultazonas <> "" Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consultazonas + " AND " + consulta + " ORDER BY RazSocial"
                        Else
                            SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consulta + " ORDER BY RazSocial"
                        End If
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            hideresultado.Value = hideresultado.Value + "#" + hideicono.Value + ";" + dr("CodCte").ToString + "-" + dr("RazSocial").ToString + ";" + dr("Latitud").ToString + ";" + dr("Longitud").ToString
                        Next
                    End If
                End If
            End If
        Next i
        hidezonasfiltro.Value = totalzonas.ToString
        'Hay que hacer la consulta completa para mostrar en la grilla inferior y las sumatorias correspondiente sobre la vista Vista_ClientesZonas
        If consultafiltro <> "" Then
            If consultazonas <> "" Then
                consultafiltro = consultafiltro + ") AND " + consultazonas
            Else
                consultafiltro = consultafiltro + ")"
            End If
            hideconsulta.Value = consultafiltro
            ActualizarTotalesConsulta()
            'MostrarReporte()
            If chkSinMapa.Checked = False Then
                If chkIconosAgrupados.Checked = True Then
                    ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(true)", True)
                Else
                    ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
                End If
            End If
        Else
            labelMessageFiltros.Text = "Seleccione un filtro"
        End If
    End Sub

    Private Sub MostrarFiltrado4()
        'hideresultado.Value = "CImages/Icons/g_blue.png;Punto1;-32.9265136;-68.7930956CImages/Icons/g_red.png;Punto2;-32.870012;-68.846562"
        'ScriptManager.RegisterStartupScript(Me.UpdatePanelControles, GetType(Page), "Script", "mostrarmarca1()", True)
        'Exit Sub
        'Acá tenemos que hacer la ingeniería de consultas
        labelmessageinforme.Text = ""
        Dim i As Integer
        Dim row As GridViewRow
        Dim rowzona As GridViewRow
        Dim ch As System.Web.UI.WebControls.CheckBox
        Dim chzona As System.Web.UI.WebControls.CheckBox
        Dim puntospoligono As String = ""
        Dim dv As DataView
        Dim consulta As String = ""
        Dim consultafiltro As String = ""
        Dim consultazonas As String = ""
        Dim consultazonasfiltro As String = ""
        hideresultado.Value = ""
        Dim totalzonas As Integer = 0
        Dim primero As Boolean = True
        Dim filtrozona As Boolean = False
        Dim existefiltro As Boolean = False
        'Primero verificamos si aplica el filtro de zonas para agregarlo
        If chkZonasActivasNew.Checked = True Then
            filtrozona = True
            'Recorremos la grilla de zonas a ver cuál está activa para agregar a la consulta
            For i = 0 To GridViewZonas.Rows.Count - 1
                rowzona = GridViewZonas.Rows(i)
                hideidzona.Value = GridViewZonas.DataKeys(i).Value
                If rowzona.RowType = DataControlRowType.DataRow Then
                    chzona = rowzona.FindControl("chk")
                    If chzona.Checked = True Then
                        totalzonas = totalzonas + 1
                        If consultazonas = "" Then
                            consultazonas = " (idZona='" + hideidzona.Value + "'"
                        Else
                            consultazonas = consultazonas + " OR idZona='" + hideidzona.Value + "'"
                        End If
                    End If
                End If
            Next i
            If consultazonas <> "" Then
                consultazonas = consultazonas + ") "
            End If
        End If
        'Luego recorremos la grilla de filtros detectando los que están seleccionados para buscar los clientes que cumplen con los mismos
        For i = 0 To GridViewDatosFiltrosNew.Rows.Count - 1
            row = GridViewDatosFiltrosNew.Rows(i)
            hideidfiltro.Value = GridViewDatosFiltrosNew.DataKeys(i).Value
            If row.RowType = DataControlRowType.DataRow Then
                ch = row.FindControl("chk")
                If ch.Checked = True Then
                    'Armamos la consulta
                    existefiltro = True
                    SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidfiltro.Value + "'"
                    dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each dr As DataRow In dv.Table.Rows
                        hideicono.Value = dr("Icono").ToString
                        consulta = " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                        If dr("Contiene2").ToString <> "" Then
                            consulta = consulta + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                        End If
                        If consultafiltro = "" Then
                            consultafiltro = consultafiltro + " (" + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        Else
                            consultafiltro = consultafiltro + " OR " + dr("Campo1").ToString + " like '%" + dr("Contiene1") + "%'"
                            If dr("Contiene2").ToString <> "" Then
                                consultafiltro = consultafiltro + " " + dr("Condicion").ToString + " " + dr("Campo2").ToString + " like '%" + dr("Contiene2") + "%'"
                            End If
                        End If
                    Next
                    consulta = consulta + ")"
                    If chkSinMapa.Checked = False Then
                        'Si hay zonas involucradas las agrego en la consulta
                        If filtrozona = True And consultazonas <> "" Then
                            SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consultazonas + " AND " + consulta + " ORDER BY RazSocial"
                        Else
                            SqlDataSourceSeleccion.SelectCommand = "SELECT CodCte, RazSocial, Latitud, Longitud FROM Vista_ClientesZonas WHERE " + consulta + " ORDER BY RazSocial"
                        End If
                        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
                        For Each dr As DataRow In dv.Table.Rows
                            hideresultado.Value = hideresultado.Value + "#" + hideicono.Value + ";" + dr("CodCte").ToString + "-" + dr("RazSocial").ToString + ";" + dr("Latitud").ToString + ";" + dr("Longitud").ToString
                        Next
                    End If
                End If
            End If
        Next i
        hidezonasfiltro.Value = totalzonas.ToString
        'Hay que hacer la consulta completa para mostrar en la grilla inferior y las sumatorias correspondiente sobre la vista Vista_ClientesZonas
        If consultafiltro <> "" Then
            If consultazonas <> "" Then
                consultafiltro = consultafiltro + ") AND " + consultazonas
            Else
                consultafiltro = consultafiltro + ")"
            End If
            hideconsulta.Value = consultafiltro
            ' ActualizarTotalesConsulta()
            'MostrarReporte()
            'ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
            'If chkSinMapa.Checked = False Then
            '    If chkIconosAgrupados.Checked = True Then
            '        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(true)", True)
            '    Else
            '        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
            '    End If
            'End If
        Else
            labelmessageinforme.Text = "Seleccione un filtro"
        End If
    End Sub

    Private Sub MostrarReporte()
        Dim dv As DataView
        'Acá tengo que hacer la consulta completa de la tabla Vista_ClientesZonas que se verá en el reporte
        If chkZonasActivasNew.Checked = True Then
            SqlDataSourceReporte.SelectCommand = "SELECT * FROM Vista_ClientesZonas WHERE " + hideconsultainforme.Value + " ORDER BY RazSocial"
            dv = CType(SqlDataSourceReporte.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceReporte"
                rds.Name = "DataSetClientesZonas"
                ReportViewerResultados.LocalReport.ReportPath = "Zonificacion\ReportClientesZonas.rdlc"
                ReportViewerResultados.LocalReport.EnableExternalImages = True
                ReportViewerResultados.LocalReport.DataSources.Add(rds)
                ReportViewerResultados.LocalReport.Refresh()
            Else
                SqlDataSourceReporte.SelectCommand = "SELECT * FROM Vista_ClientesZonas WHERE idCliente = '0'"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceReporte"
                rds.Name = "DataSetClientesZonas"
                ReportViewerResultados.LocalReport.ReportPath = "Zonificacion\ReportClientesZonas.rdlc"
                ReportViewerResultados.LocalReport.EnableExternalImages = True
                ReportViewerResultados.LocalReport.DataSources.Add(rds)
                ReportViewerResultados.LocalReport.Refresh()
            End If
        Else
            SqlDataSourceReporte.SelectCommand = "SELECT DISTINCT CodCte, RazSocial, Calle, Altura, Localidad, Latitud, Longitud, Dato1, Dato2, Dato3, Dato4, Dato5, Dato6, Dato7, Dato8, Dato9, Dato10, Dato11, Dato12, Dato13, Dato14, Dato15, Dato16, Dato17 FROM Vista_ClientesZonas WHERE " + hideconsultainforme.Value + " GROUP BY CodCte, RazSocial, Calle, Altura, Localidad, Latitud, Longitud, Dato1, Dato2, Dato3, Dato4, Dato5, Dato6, Dato7, Dato8, Dato9, Dato10, Dato11, Dato12, Dato13, Dato14, Dato15, Dato16, Dato17 ORDER BY RazSocial"
            dv = CType(SqlDataSourceReporte.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceReporte"
                rds.Name = "DataSetClientesZonas"
                ReportViewerResultados.LocalReport.ReportPath = "Zonificacion\ReportClientes.rdlc"
                ReportViewerResultados.LocalReport.EnableExternalImages = True
                ReportViewerResultados.LocalReport.DataSources.Add(rds)
                ReportViewerResultados.LocalReport.Refresh()
            Else
                SqlDataSourceReporte.SelectCommand = "SELECT * FROM Vista_ClientesZonas WHERE idCliente = '0'"
                Dim rds As ReportDataSource = New ReportDataSource
                rds.DataSourceId = "SqlDataSourceReporte"
                rds.Name = "DataSetClientesZonas"
                ReportViewerResultados.LocalReport.ReportPath = "Zonificacion\ReportClientes.rdlc"
                ReportViewerResultados.LocalReport.EnableExternalImages = True
                ReportViewerResultados.LocalReport.DataSources.Add(rds)
                ReportViewerResultados.LocalReport.Refresh()
            End If
        End If
        'dv = CType(SqlDataSourceReporte.Select(DataSourceSelectArguments.Empty), DataView)
        'hideclientesfiltro.Value = dv.Table.Rows.Count
        ''Calculo los totales
        'Dim Porcentaje As Double
        'Porcentaje = Math.Round((CDbl(hideclientesfiltro.Value) / CDbl(hidetotalclientes.Value)), 2) * 100
        'txtTotalClientesConsulta.Text = hideclientesfiltro.Value + " (" + Porcentaje.ToString + "%)"
        'Porcentaje = Math.Round((CDbl(hidezonasfiltro.Value) / CDbl(hidetotalzonas.Value)), 2) * 100
        'txtTotalZonasConsulta.Text = hidezonasfiltro.Value + " (" + Porcentaje.ToString + "%)"

    End Sub

    Private Sub ActualizarTotales()
        Dim Porcentaje As Double
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM (SELECT COUNT(idCliente) AS TotalClientes FROM Clientes) t1, " _
            & "(SELECT COUNT(idZona) AS TotalZonas FROM Zonas) t2, " _
            & "(SELECT COUNT(idCliente) AS Clientes FROM ClientesZonas WHERE idCliente IN (SELECT DISTINCT idCliente FROM ClientesZonas)) t3"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                hidetotalclientes.Value = FormatNumber(dr("TotalClientes").ToString, 0, , , TriState.True)
                txtTotalClientes.Text = hidetotalclientes.Value + " (100%)"
                hidetotalzonas.Value = FormatNumber(dr("TotalZonas").ToString, 0, , , TriState.True)
                txtTotalZonas.Text = hidetotalzonas.Value + " (100%)"
                Porcentaje = Math.Round((CDbl(dr("Clientes").ToString) / CDbl(dr("TotalClientes").ToString)), 2) * 100
                txtTotalClientesZonas.Text = dr("Clientes").ToString + " (" + Porcentaje.ToString + "%)"
            Next
        End If
    End Sub

    Private Function VerificarDomicilioPoliSQL(ByVal zona As String, ByVal pointLat As String, ByVal pointLon As String) As Boolean
        Dim insidePolygon As Integer
        Dim nvert As Integer
        Dim lineLat1 As String
        Dim lineLon1 As String
        Dim lineLat2 As String
        Dim lineLon2 As String
        Dim i As Integer
        Dim j As Integer
        SqlDataSourcePoly.SelectCommand = "SELECT Latitud, Longitud FROM ZonasPuntos WHERE idZona = " + CStr(zona)
        Dim dv1 As DataView = CType(SqlDataSourcePoly.Select(DataSourceSelectArguments.Empty), DataView)
        nvert = dv1.Table.Rows.Count
        insidePolygon = -1
        i = 0
        j = nvert - 1
        'pointLat = pointLat.Replace(".", ",")
        'pointLon = pointLon.Replace(".", ",")
        While i < nvert
            'CAMBIAR
            'PC
            'lineLat1 = dv1.Table.Rows(i)("Latitud").ToString.Replace(".", ",")
            'lineLon1 = dv1.Table.Rows(i)("Longitud").ToString.Replace(".", ",")
            'lineLat2 = dv1.Table.Rows(j)("Latitud").ToString.Replace(".", ",")
            'lineLon2 = dv1.Table.Rows(j)("Longitud").ToString.Replace(".", ",")
            'WEB
            lineLat1 = dv1.Table.Rows(i)("Latitud").ToString
            lineLon1 = dv1.Table.Rows(i)("Longitud").ToString
            lineLat2 = dv1.Table.Rows(j)("Latitud").ToString
            lineLon2 = dv1.Table.Rows(j)("Longitud").ToString
            If (((lineLon1 > pointLon And lineLon2 <= pointLon) Or (lineLon1 <= pointLon And lineLon2 > pointLon)) _
             And (pointLat < (
                         (lineLat2 - lineLat1) * (pointLon - lineLon1) / (lineLon2 - lineLon1) + lineLat1))) Then
                insidePolygon = -1 * insidePolygon
            End If
            j = i
            i = i + 1
        End While
        If insidePolygon = -1 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub ActualizarTotalesConsulta()
        Dim dv As DataView
        'Acá tengo que hacer la consulta completa de la tabla Vista_ClientesZonas que se verá en el reporte
        If chkZonasActivasNew.Checked = True Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_ClientesZonas WHERE " + hideconsulta.Value + " ORDER BY RazSocial"
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT CodCte, RazSocial, Calle, Altura, Localidad, Latitud, Longitud, Dato1, Dato2, Dato3, Dato4, Dato5, Dato6, Dato7, Dato8, Dato9, Dato10, Dato11, Dato12, Dato13, Dato14, Dato15, Dato16, Dato17 FROM Vista_ClientesZonas WHERE " + hideconsulta.Value + " GROUP BY CodCte, RazSocial, Calle, Altura, Localidad, Latitud, Longitud, Dato1, Dato2, Dato3, Dato4, Dato5, Dato6, Dato7, Dato8, Dato9, Dato10, Dato11, Dato12, Dato13, Dato14, Dato15, Dato16, Dato17 ORDER BY RazSocial"
        End If
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        hideclientesfiltro.Value = dv.Table.Rows.Count
        'Calculo los totales
        Dim Porcentaje As Double
        Porcentaje = Math.Round((CDbl(hideclientesfiltro.Value) / CDbl(hidetotalclientes.Value)), 2) * 100
        txtTotalClientesConsulta.Text = hideclientesfiltro.Value + " (" + Porcentaje.ToString + "%)"
        If hidetotalzonas.Value = "0" Then
            txtTotalZonasConsulta.Text = "0 (0%)"
        Else
            Porcentaje = Math.Round((CDbl(hidezonasfiltro.Value) / CDbl(hidetotalzonas.Value)), 2) * 100
            txtTotalZonasConsulta.Text = hidezonasfiltro.Value + " (" + Porcentaje.ToString + "%)"
        End If
        ''Eliminamos los datos del reporte
        'ReportViewerResultados.Reset()
        'ReportViewerResultados.LocalReport.Refresh()
        hideconsultainforme.Value = hideconsulta.Value
        'If dv.Table.Rows.Count > 0 Then
        '    'cmdInforme.Enabled = True
        'Else
        '    'cmdInforme.Enabled = False
        'End If
    End Sub

    Protected Sub GridViewDatosFiltros_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosFiltros.SelectedIndexChanged
        hideidfiltroeditar.Value = GridViewDatosFiltros.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Filtros WHERE idFiltro = '" + hideidfiltroeditar.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFiltro.Text = dr("Filtro").ToString
            hideicono.Value = dr("Icono").ToString
            DropDownListIconos.SelectedIndex = DropDownListIconos.Items.IndexOf(DropDownListIconos.Items.FindByValue(hideicono.Value))
            hidecampo1.Value = dr("Campo1").ToString
            DropDownListCampo1.SelectedIndex = DropDownListCampo1.Items.IndexOf(DropDownListCampo1.Items.FindByValue(hidecampo1.Value))
            txtContiene1.Text = dr("Contiene1").ToString
            hidecampo2.Value = dr("Campo2").ToString
            If hidecampo2.Value = "" Then
                DropDownListCampo2.SelectedIndex = -1
                txtContiene2.Text = ""
            Else
                DropDownListCampo2.SelectedIndex = DropDownListCampo2.Items.IndexOf(DropDownListCampo2.Items.FindByValue(hidecampo2.Value))
                txtContiene2.Text = dr("Contiene2").ToString
            End If
            If dr("Condicion").ToString = "AND" Or dr("Condicion").ToString = "" Then
                rbY.Checked = True
                rbO.Checked = False
            Else
                rbY.Checked = False
                rbO.Checked = True
            End If
        Next
        labelMessageFiltros.Text = ""
        ImgBAgregarFiltro.Enabled = True
        ImgBCancelarFiltro.Enabled = False
        ImgBGuardarFiltro.Enabled = False
        ImgBModificarFiltro.Enabled = True
        ImgBEliminarFiltro.Enabled = True
        PanelABMFiltros.Enabled = False
    End Sub

    Protected Sub ImgBuscarFiltrosNew_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBuscarFiltrosNew.Click
        MostrarFiltrado4()
        ActualizarTotalesConsulta()
        'MostrarReporte()
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "mostrarmarca2(false)", True)
    End Sub

    Protected Sub chkTodosFiltrosNew_CheckedChanged(sender As Object, e As EventArgs) Handles chkTodosFiltrosNew.CheckedChanged
        If chkTodosFiltrosNew.Checked = True Then
            ToggleCheckState(True, GridViewDatosFiltrosNew)
        Else
            ToggleCheckState(False, GridViewDatosFiltrosNew)
        End If
    End Sub

    Protected Sub cmdInforme_Click(sender As Object, e As EventArgs) Handles cmdInforme.Click
        MostrarFiltrado4()
        ActualizarTotalesConsulta()
        MostrarReporte()
    End Sub

    Protected Sub ImgLimpiarClientes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgLimpiarClientes.Click
        'Llamamos a una función javascript
        ScriptManager.RegisterStartupScript(Me.UpdatePanelMap, GetType(Page), "Script", "borrarmarcadores()", True)
    End Sub

End Class