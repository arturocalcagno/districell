Imports iTextSharp.text.xml.xmp

Public Class FotoDeposito
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Val(Request.QueryString("idDepositoTicket")) <> 0 Then
            Dim fecha As Date
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_DepositosTickets WHERE idDepositoTicket = '" + Val(Request.QueryString("idDepositoTicket")).ToString + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                fecha = dr("FechaDeposito").ToString
                lblFecha.Text = fecha.ToString("dd/MM/yyyy")
                lblCaminante.Text = dr("Caminante").ToString
                lblBanco.Text = dr("Banco").ToString
                lblTransaccion.Text = dr("Transaccion").ToString
                lblMonto.Text = dr("MontoDeposito").ToString
                imgDeposito.ImageUrl = "data:image/png;base64," + dr("FotoComprobante").ToString
            Next
        End If
    End Sub

End Class