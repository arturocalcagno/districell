Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WebForms

Public Class ReporteVisitas
    Inherits System.Web.UI.Page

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
        PanelGrillaHruta.Visible = False
        Dim consulta As String = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        hideidPSR.Value = DropDownListPSRFiltro.SelectedValue
        If hideidCaminante.Value = "Todos" And hideidPSR.Value = "Todos" Then
            labelMessageResultado.Text = "Seleccione Caminante / PSR"
            Exit Sub
        End If
        Dim mes As String = DropDownListMes.SelectedValue
        Dim anio As String = DropDownListAnio.SelectedValue
        'A continuación hacemos la consulta
        If hideidPSR.Value <> "Todos" Then
            SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_HojasdeRutaVisitas WHERE Año = '" + anio + "' AND Mes = '" + mes + "' AND idPSR = '" + hideidPSR.Value + "' ORDER BY Caminante, DetallePSR"
        Else
            If hideidCaminante.Value <> "Todos" Then
                SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_HojasdeRutaVisitas WHERE Año = '" + anio + "' AND Mes = '" + mes + "' AND idCaminante = '" + hideidCaminante.Value + "' ORDER BY Caminante, DetallePSR"
            End If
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
        DropDownListPSRFiltro.Items.Clear()
        DropDownListPSRFiltro.Items.Add("Todos")
        If hideidCaminante.Value <> "Todos" Then
            SqlDataSourceDatosPSRFiltro.SelectCommand = "SELECT idPSR, DetallePSR FROM [Vista_PSRActivos] WHERE idCaminante = '" + hideidCaminante.Value + "'"
            DropDownListPSRFiltro.DataBind()
            DropDownListPSRFiltro.SelectedIndex = -1
            DropDownListPSRFiltro.Enabled = True
        Else
            DropDownListPSRFiltro.SelectedIndex = -1
            DropDownListPSRFiltro.Enabled = False
        End If
        hideidPSR.Value = "Todos"
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPSRGrilla.Value = GridViewDatosResumen.SelectedValue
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
        SqlDataSourceDatosHruta.SelectCommand = "SELECT * FROM Vista_HojasdeRuta WHERE idPSR = '" + hideidPSRGrilla.Value + "' AND Fecha >= '" + desde + "' AND Fecha <= '" + hasta + "' ORDER BY Fecha, Hora"
        GridViewHruta.DataBind()
    End Sub

End Class