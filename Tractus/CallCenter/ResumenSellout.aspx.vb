Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ResumenSellout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarResumenEmpresa()
        End If
    End Sub

    Private Sub ActualizarCtaCteCaminantes()
        'Vamos a analizar 1 a 1 los resultados y guardarlos en la tabla CtaCteCaminante
        'Eliminamos los Caminantes que no están activos actualmente
        SqlDataSourceSeleccion.DeleteCommand = "DELETE FROM CtaCteCaminantes WHERE idPersonal NOT IN (SELECT idPersonal FROM Personal WHERE idPersonalCategoria = '1' AND Egreso = '')"
        SqlDataSourceSeleccion.Delete()
        'Calculamos el total de PSR
        Dim idPersonal As String = ""
        Dim Caminante As String = ""
        Dim TotalPSR As String = ""
        Dim ADepositar As String = ""
        Dim AConfirmar As String = ""
        Dim DeudaTotal As String = ""
        Dim DeudaVencida As String = ""
        Dim DeudaNoVencida As String = ""
        Dim Actualizacion As Date = DateTime.Now
        SqlDataSourceSeleccion.SelectCommand = "SELECT dbo.Personal.idPersonal, dbo.Personal.Apellido + ', ' + dbo.Personal.Nombre AS Caminante, (SELECT COUNT(idPSR) AS Expr1 FROM dbo.PSR WHERE (idCaminante = dbo.Personal.idPersonal) AND (Activo = '1')) AS TotalPSR, " _
                        & "dbo.Vista_SelloutADepositar.ADepositar, CASE WHEN dbo.Vista_SelloutDepositosAConfirmar.Confirmar IS NULL THEN 0 ELSE dbo.Vista_SelloutDepositosAConfirmar.Confirmar END AS AConfirmar, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaTotal Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaTotal END AS DeudaTotal, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaVencida END AS DeudaVencida, " _
                        & "CASE WHEN dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida Is NULL THEN 0 ELSE dbo.Vista_SelloutCaminantesDeudas.DeudaNoVencida END AS DeudaNoVencida " _
                        & "FROM dbo.Personal LEFT OUTER JOIN dbo.Vista_SelloutDepositosAConfirmar ON dbo.Vista_SelloutDepositosAConfirmar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN " _
                        & "dbo.Vista_SelloutADepositar ON dbo.Vista_SelloutADepositar.idPersonal = dbo.Personal.idPersonal LEFT OUTER JOIN dbo.Vista_SelloutCaminantesDeudas ON dbo.Vista_SelloutCaminantesDeudas.idCaminante = dbo.Personal.idPersonal WHERE (dbo.Personal.idPersonalCategoria = '1') AND (dbo.Personal.Egreso = '')"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            idPersonal = dr("idPersonal").ToString
            Caminante = dr("Caminante").ToString
            TotalPSR = dr("TotalPSR").ToString
            ADepositar = dr("ADepositar").ToString
            AConfirmar = dr("AConfirmar").ToString
            DeudaTotal = dr("DeudaTotal").ToString
            DeudaVencida = dr("DeudaVencida").ToString
            DeudaNoVencida = dr("DeudaNoVencida").ToString
            'Si ya tenemos datos de personal actualizamos de lo contrario agregamos
            SqlDataSourceSeleccion1.SelectCommand = "SELECT idPersonal FROM CtaCteCaminantes WHERE idPersonal = '" + idPersonal + "'"
            Dim dv1 As DataView = CType(SqlDataSourceSeleccion1.Select(DataSourceSelectArguments.Empty), DataView)
            If dv1.Table.Rows.Count > 0 Then
                'Actualizamos
                SqlDataSourceSeleccion1.UpdateCommand = "UPDATE CtaCteCaminantes SET TotalPSR = '" + TotalPSR + "', ADepositar = '" + CDbl(ADepositar).ToString + "', AConfirmar = '" + CDbl(AConfirmar).ToString + "', DeudaTotal = '" + CDbl(DeudaTotal).ToString + "', DeudaVencida = '" + CDbl(DeudaVencida).ToString + "', DeudaNoVencida = '" + CDbl(DeudaNoVencida).ToString + "', Actualizacion = '" + Actualizacion + "' WHERE idPersonal = '" + idPersonal + "'"
                SqlDataSourceSeleccion1.Update()
            Else
                'Agregamos
                SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO CtaCteCaminantes (idPersonal, Caminante, TotalPSR, ADepositar, AConfirmar, DeudaTotal, DeudaVencida, DeudaNoVencida, Actualizacion) VALUES ('" + idPersonal + "', '" + Caminante + "', '" + TotalPSR + "', '" + CDbl(ADepositar).ToString + "', '" + CDbl(AConfirmar).ToString + "', '" + CDbl(DeudaTotal).ToString + "', '" + CDbl(DeudaVencida).ToString + "', '" + CDbl(DeudaNoVencida).ToString + "', '" + Actualizacion + "')"
                SqlDataSourceSeleccion1.Insert()
            End If
        Next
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
        SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(TotalPSR) AS TotalPSR, SUM(ADepositar) AS ADepositar, SUM(AConfirmar) AS AConfirmar, SUM(DeudaTotal) AS DeudaTotal, SUM(DeudaVencida) AS DeudaVencida, SUM(DeudaNoVencida) AS DeudaNoVencida FROM Vista_SelloutCaminantesResumen2020"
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
        SqlDataSourceSeleccion.SelectCommand = "SELECT TOP 1 Actualizacion FROM CtaCteCaminantes"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtUltimaActualizacion.Text = dr("Actualizacion").ToString
        Next
        SqlDataSourceDatosSelloutCaminantes.SelectCommand = "SELECT * FROM [Vista_SelloutCaminantesResumen2020] WHERE TotalPSR > 0 ORDER BY Caminante"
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

    Protected Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        ActualizarCtaCteCaminantes()
        ActualizarResumenEmpresa()
    End Sub
End Class