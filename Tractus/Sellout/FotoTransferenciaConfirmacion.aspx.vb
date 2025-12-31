Public Class FotoTransferenciaConfirmacion
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim indice As String = Request.QueryString("Indice").ToString
        Dim dv As DataView
        If indice <> "0" Then
            SqlDataSourceSeleccion.SelectCommand = "SELECT FotoComprobante FROM DepositosTicketsConfirmacion WHERE idDepositoTicketConfirmacion = '" + indice + "'"
            dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                imgTransferencia.ImageUrl = "data:image/png;base64," + dr("FotoComprobante").ToString
            Next
        End If
    End Sub

End Class