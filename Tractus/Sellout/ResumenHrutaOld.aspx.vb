Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ResumenHrutaOld
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarFecha()
            'CerrarHojasRutaAbiertas()
            MostrarResumen()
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

    Private Sub CerrarHojasRutaAbiertas()
        'Verificamos las hojas de ruta abierta con otras abiertas anteriormente para el mismo caminante
        SqlDataSourceSeleccion.SelectCommand = "SELECT idCaminante, COUNT(*) AS Total FROM Vista_HojasdeRutaResumen WHERE Estado = 'Abierta' GROUP BY idCaminante HAVING count(*) > 1"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        Dim idCaminante As String = ""
        Dim total As Integer = 0
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                idCaminante = dr("idCaminante").ToString
                total = CInt(dr("Total").ToString) - 1
                'Para este índice tengo que cambiar el estado a Cerrada para las anteriores a la última fecha
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE Hrutas SET Estado = 'Cerrada' WHERE idHruta IN (SELECT TOP " + CStr(total) + " idHruta FROM Vista_HojasdeRutaResumen WHERE idCaminante = '" + idCaminante + "' AND Estado = 'Abierta' ORDER BY Fecha)"
                SqlDataSourceSeleccion1.Update()
            Next
        End If
    End Sub



    Private Sub MostrarResumen()
        labelMessageResultado.Text = ""
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Hrutas WHERE Fecha = '" + hidefecha.Value + "' AND PorCobrar IS NULL"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            labelMessageResultado.Text = "Importe Pretups Vta. Caminante"
            Exit Sub
        End If
        SqlDataSourceDatosResumen.SelectCommand = "SELECT * FROM Vista_HojasdeRutaResumen WHERE Fecha = '" + hidefecha.Value + "' ORDER BY Semaforo"
        GridViewDatosResumen.DataBind()
        PanelHruta.Visible = False
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidhruta.Value = GridViewDatosResumen.SelectedValue
        'Buscamos los datos y actualizamos
        SqlDataSourceDatosHruta.SelectCommand = "SELECT * FROM Vista_HojasdeRuta WHERE idHruta = '" + hideidhruta.Value + "' ORDER BY Fecha DESC, Hora DESC"
        GridViewHruta.DataBind()
        If GridViewHruta.Rows.Count > 0 Then
            PanelHruta.Visible = True
        Else
            PanelHruta.Visible = False
        End If
        'Si es viernes habilitamos los paneles del viernes y sábado y realizamos los cálculos        
        If Weekday(CDate(hidefecha.Value)) = 6 Then
            Dim dv As DataView
            PanelViernes.Visible = True
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idPSR) AS PSRViernes, SUM(Importe) AS CobradoViernes FROM Vista_HojasdeRuta WHERE idHruta = '" + hideidhruta.Value + "' AND Fecha = '" + hidefecha.Value + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtPSRViernes.Text = dr("PSRViernes").ToString
                txtCobradoViernes.Text = dr("CobradoViernes").ToString
            Next
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idPSR) AS PSRSabado, SUM(Importe) AS CobradoSabado FROM Vista_HojasdeRuta WHERE idHruta = '" + hideidhruta.Value + "' AND Fecha = DATEADD(DAY,1,CAST('" + hidefecha.Value + "' AS DATE))"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtPSRSabado.Text = dr("PSRSabado").ToString
                If dr("CobradoSabado").ToString = "" Then
                    txtCobradoSabado.Text = "0"
                Else
                    txtCobradoSabado.Text = dr("CobradoSabado").ToString
                End If
            Next
            SqlDataSourceSeleccion.SelectCommand = "SELECT COUNT(idPSR) AS PSRFueraRuta, SUM(Importe) AS CobradoFueraRuta FROM Vista_HojasdeRuta WHERE idHruta = '" + hideidhruta.Value + "' AND Dias not like '%VIE%' AND Dias not like '%SAB%'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtPSRFueraRuta.Text = dr("PSRFueraRuta").ToString
                If dr("CobradoFueraRuta").ToString = "" Then
                    txtCobradoFueraRuta.Text = "0"
                Else
                    txtCobradoFueraRuta.Text = dr("CobradoFueraRuta").ToString
                End If
            Next
        Else
            PanelViernes.Visible = False
        End If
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

End Class