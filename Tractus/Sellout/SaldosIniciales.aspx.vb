Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class SaldosIniciales
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            'Si falta algún caminante en la tabla lo agrego directamente
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPersonal FROM Personal WHERE idPersonal NOT IN (SELECT idPersonal FROM SelloutSaldosInicialesCaminantes) AND idPersonalCategoria = '1' ORDER BY idPersonal"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            If dv.Table.Rows.Count > 0 Then
                'Tengo que agregar
                For Each dr As DataRow In dv.Table.Rows
                    SqlDataSourceSeleccion1.InsertCommand = "INSERT INTO SelloutSaldosInicialesCaminantes (idPersonal, ADepositar, SaldoOk, SinDistribuir) VALUES ('" + dr("idPersonal").ToString + "', '0', '0', '0')"
                    SqlDataSourceSeleccion1.Insert()
                Next
            End If
            'Refrescamos entonces la Grilla con los saldos iniciales para su edición
            RefrescarSaldosInicialesCaminantes()
            RefrescarSaldoInicialDisponibleCompra()
        End If
    End Sub

    Private Sub RefrescarSaldosInicialesCaminantes()
        SqlDataSourceDatosInicialesCaminantes.SelectCommand = "SELECT * FROM Vista_SelloutSaldosInicialesCaminantes ORDER BY Caminante"
        GridViewDatosSaldosInicialesCaminantes.DataBind()
    End Sub

    Private Sub RefrescarSaldoInicialDisponibleCompra()
        SqlDataSourceDatosDisponibleCompra.SelectCommand = "SELECT * FROM SelloutSaldoInicialDisponibleCompra"
        GridViewDatosDisponibleCompra.DataBind()
    End Sub

    Private Sub GridViewDatosSaldosInicialesCaminantes_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs) Handles GridViewDatosSaldosInicialesCaminantes.RowCancelingEdit
        GridViewDatosSaldosInicialesCaminantes.EditIndex = -1
        RefrescarSaldosInicialesCaminantes()
    End Sub

    Private Sub GridViewDatosSaldosInicialesCaminantes_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridViewDatosSaldosInicialesCaminantes.RowEditing
        GridViewDatosSaldosInicialesCaminantes.EditIndex = e.NewEditIndex
        Dim indice As Integer = e.NewEditIndex
        RefrescarSaldosInicialesCaminantes()
    End Sub

    Private Sub GridViewDatosSaldosInicialesCaminantes_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosSaldosInicialesCaminantes.RowUpdating
        'Actualizamos los valores
        Dim datos As String = ""
        Dim adepositar As TextBox
        Dim saldook As TextBox
        Dim sindistribuir As TextBox
        Dim row = GridViewDatosSaldosInicialesCaminantes.Rows(e.RowIndex)
        hideidPersonal.Value = GridViewDatosSaldosInicialesCaminantes.DataKeys(e.RowIndex).Value
        adepositar = GridViewDatosSaldosInicialesCaminantes.Rows(e.RowIndex).FindControl("txtADepositar")
        saldook = GridViewDatosSaldosInicialesCaminantes.Rows(e.RowIndex).FindControl("txtSaldoOk")
        sindistribuir = GridViewDatosSaldosInicialesCaminantes.Rows(e.RowIndex).FindControl("txtSaldoSinDistribuir")
        datos = "ADepositar = '" + Replace(adepositar.Text.ToString, ",", ".") + "', SaldoOk = '" + Replace(saldook.Text.ToString, ",", ".") + "', SinDistribuir = '" + Replace(sindistribuir.Text.ToString, ",", ".") + "'"
        'Finalmente actualizo la tabla
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutSaldosInicialesCaminantes SET " + datos + " WHERE idPersonal = '" + hideidPersonal.Value + "'"
        SqlDataSourceSeleccion.Update()
        'Cerramos la edición
        GridViewDatosSaldosInicialesCaminantes.EditIndex = -1
        RefrescarSaldosInicialesCaminantes()
        e.Cancel = True
    End Sub

    Protected Sub GridViewDatosSaldosInicialesCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosSaldosInicialesCaminantes.SelectedIndexChanged
        hideidPersonal.Value = GridViewDatosSaldosInicialesCaminantes.SelectedValue
    End Sub

    Private Sub GridViewDatosDisponibleCompra_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs) Handles GridViewDatosDisponibleCompra.RowCancelingEdit
        GridViewDatosDisponibleCompra.EditIndex = -1
        RefrescarSaldoInicialDisponibleCompra()
    End Sub

    Private Sub GridViewDatosDisponibleCompra_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridViewDatosDisponibleCompra.RowEditing
        GridViewDatosDisponibleCompra.EditIndex = e.NewEditIndex
        Dim indice2 As Integer = e.NewEditIndex
        RefrescarSaldoInicialDisponibleCompra()
    End Sub

    Private Sub GridViewDatosDisponibleCompra_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosDisponibleCompra.RowUpdating
        'Actualizamos los valores
        Dim datos As String = ""
        Dim disponiblecompra As TextBox
        Dim row = GridViewDatosDisponibleCompra.Rows(e.RowIndex)
        hideiddisponiblecompra.Value = GridViewDatosDisponibleCompra.DataKeys(e.RowIndex).Value
        disponiblecompra = GridViewDatosDisponibleCompra.Rows(e.RowIndex).FindControl("txtDisponibleCompra")
        datos = "DisponibleCompra = '" + Replace(disponiblecompra.Text.ToString, ",", ".") + "'"
        'Finalmente actualizo la tabla
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE SelloutSaldoInicialDisponibleCompra SET " + datos + " WHERE idSelloutSaldoInicialDisponibleCompra = '" + hideiddisponiblecompra.Value + "'"
        SqlDataSourceSeleccion.Update()
        'Cerramos la edición
        GridViewDatosDisponibleCompra.EditIndex = -1
        RefrescarSaldoInicialDisponibleCompra()
        e.Cancel = True
    End Sub

    Protected Sub GridViewDatosDisponibleCompra_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDisponibleCompra.SelectedIndexChanged
        hideiddisponiblecompra.Value = GridViewDatosDisponibleCompra.SelectedValue
    End Sub
End Class