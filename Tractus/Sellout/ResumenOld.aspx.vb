Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ResumenOld
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarResumenEmpresa()
        End If
    End Sub

    Private Sub ActualizarResumenEmpresa()
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_SelloutResumenEmpresa"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        If dv.Table.Rows.Count > 0 Then
            For Each dr As DataRow In dv.Table.Rows
                txtSinDistribuir.Text = dr("SinDistribuir").ToString
                'txtNoDepositado.Text = dr("NoDepositado").ToString
                txtCtasCtes.Text = dr("CuentaCorriente").ToString
                txtDisponibleCompra.Text = dr("DisponibleCompra").ToString
            Next
            'txtKTrabajoTotal.Text = CStr(CDbl(txtSinDistribuir.Text) + CDbl(txtNoDepositado.Text) + CDbl(txtCtasCtes.Text) + CDbl(txtDisponibleCompra.Text))
        End If
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(TotalPSR) AS TotalPSR, SUM(ADepositar) AS ADepositar, SUM(AConfirmar) AS AConfirmar, SUM(DeudaTotal) AS DeudaTotal, SUM(DeudaVencida) AS DeudaVencida, SUM(DeudaNoVencida) AS DeudaNoVencida FROM Vista_SelloutCaminantesResumenNew"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtTotalPSR.Text = dr("TotalPSR").ToString
            txtTotalADepositar.Text = dr("ADepositar").ToString
            txtNoDepositado.Text = dr("ADepositar").ToString
            txtTotalDepaConfirmar.Text = dr("Aconfirmar").ToString
            txtTotalDeudaTotal.Text = dr("DeudaTotal").ToString
            'txtCtasCtes.Text = dr("CuentaCorriente").ToString
            txtTotalNoVencido.Text = dr("DeudaTotal").ToString
            txtTotalVencido.Text = dr("DeudaVencida").ToString
            txtTotalAtrasada.Text = Math.Round(CDbl(dr("DeudaVencida").ToString) / CDbl(dr("DeudaTotal").ToString) * 100).ToString
        Next
        SqlDataSourceDatosSelloutCaminantes.SelectCommand = "SELECT * FROM [Vista_SelloutCaminantesResumenNew] WHERE TotalPSR > 0 ORDER BY Caminante"
        GridViewDatosResumen.DataBind()
    End Sub

    Protected Sub GridViewDatosResumen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosResumen.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosResumen.SelectedValue
        'Buscamos los PSR y actualizamos la grilla
        SqlDataSourceDatosSelloutPSR.SelectCommand = "SELECT * FROM Vista_SelloutPSRResumenNew WHERE idCaminante = '" + hideidPersonal.Value + "' ORDER BY Semaforo, DeudaTotal DESC, DetallePSR"
        GridViewSelloutDepositos.DataBind()
        If GridViewSelloutDepositos.Rows.Count > 0 Then
            PanelGrillaSelloutPSR.Visible = True
        Else
            PanelGrillaSelloutPSR.Visible = False
        End If
    End Sub
End Class