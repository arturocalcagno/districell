Imports System.IO
Imports System.Net   'HttpWeb functions
Imports System.IO.Compression
Imports Microsoft.Reporting.WebForms

Public Class Quiebres
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarQuiebresCaminantes()
        End If
    End Sub

    Private Sub ActualizarQuiebresCaminantes()
        'Buscamos los PSR de todos los Caminantes y actualizamos la grilla
        SqlDataSourceDatosQuiebresCaminantes.SelectCommand = "SELECT * FROM Vista_CaminantesPSRQuebrados ORDER BY Caminante"
        Dim rds As ReportDataSource = New ReportDataSource
        rds.DataSourceId = "SqlDataSourceDatosQuiebresCaminantes"
        'Crear el dataset y el informe
        rds.Name = "DataSetCaminantesPSRQuebrados"
        ReportViewerCaminantes.LocalReport.ReportPath = "Sellout\ReportCaminantesPSRQuebrados.rdlc"
        ReportViewerCaminantes.LocalReport.EnableExternalImages = True
        ReportViewerCaminantes.LocalReport.DataSources.Add(rds)
        ReportViewerCaminantes.LocalReport.Refresh()
    End Sub

    Private Sub ActualizarQuiebresPSR()
        'Buscamos los PSR de todos los Caminantes y actualizamos la grilla
        If hideidCaminante.Value = "Todos" Then
            SqlDataSourceDatosQuiebresPSR.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas30dias WHERE Activo = 'SI' AND (Actividad = 'COMPLETO' OR Actividad = 'SELLOUT') ORDER BY Caminante, Saldo DESC"
        Else
            SqlDataSourceDatosQuiebresPSR.SelectCommand = "SELECT * FROM Vista_PSRCategoriaTodas30dias WHERE idCaminante = '" + hideidCaminante.Value + "' AND Activo = 'SI' AND (Actividad = 'COMPLETO' OR Actividad = 'SELLOUT') ORDER BY Saldo DESC"
        End If
        Dim rds1 As ReportDataSource = New ReportDataSource
        rds1.DataSourceId = "SqlDataSourceDatosQuiebresPSR"
        'Crear el dataset y el informe
        rds1.Name = "DataSetPSRQuebrados"
        ReportViewerPSR.LocalReport.ReportPath = "Sellout\ReportPSRQuebrados.rdlc"
        ReportViewerPSR.LocalReport.EnableExternalImages = True
        ReportViewerPSR.LocalReport.DataSources.Add(rds1)
        ReportViewerPSR.LocalReport.Refresh()
    End Sub

    Protected Sub cmdQuiebresPSR_Click(sender As Object, e As EventArgs) Handles cmdQuiebresPSR.Click
        labelMessageResultado.Text = ""
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        ActualizarQuiebresPSR()
    End Sub
End Class