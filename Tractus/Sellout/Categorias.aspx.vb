Public Class Categorias
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ActualizarCategorias()
        End If
    End Sub

    Private Sub ActualizarCategorias()
        SqlDataSourceDatosCategorias.SelectCommand = "SELECT * FROM Categorias"
        Dim dv As DataView = CType(SqlDataSourceDatosCategorias.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidCategoria.Value = dr("idCategoria").ToString
            txtCatAICB.Text = dr("CatAICB").ToString
            txtCatBICB.Text = dr("CatBICB").ToString
            txtCatASellout.Text = dr("CatASellout").ToString
            txtCatBSellout.Text = dr("CatBSellout").ToString
            txtDiasVentas.Text = dr("DiasVentas").ToString
            txtQuiebre.Text = dr("QuiebreSellout").ToString
        Next
    End Sub

    Protected Sub ImgBModificar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificar.Click
        labelMessageCategoria.Text = ""
        PanelABMCategoria.Enabled = True
        ImgBCancelar.Enabled = True
        ImgBGuardar.Enabled = True
    End Sub

    Protected Sub ImgBCancelar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelar.Click
        labelMessageCategoria.Text = ""
        PanelABMCategoria.Enabled = False
        ImgBGuardar.Enabled = False
        ImgBCancelar.Enabled = False
        ImgBModificar.Enabled = True
    End Sub

    Protected Sub ImgBGuardar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardar.Click
        labelMessageCategoria.Text = ""
        'Verificamos que los valores sean mayores a cero
        If CInt(txtCatAICB.Text) = 0 Or CInt(txtCatBICB.Text) = 0 Or CInt(txtCatASellout.Text) = 0 Or CInt(txtCatBSellout.Text) = 0 Or CInt(txtDiasVentas.Text) = 0 Or CInt(txtQuiebre.Text) = 0 Then
            labelMessageCategoria.Text = "Todos los valores deben ser mayores que 0"
            Exit Sub
        End If
        'Verificamos que las categorías A sean mayores que las B
        If CInt(txtCatAICB.Text) <= CInt(txtCatBICB.Text) Then
            labelMessageCategoria.Text = "La Categoría A de ICB debe ser mayor que la B"
            Exit Sub
        End If
        If CInt(txtCatASellout.Text) <= CInt(txtCatBSellout.Text) Then
            labelMessageCategoria.Text = "La Categoría A de Sellout debe ser mayor que la B"
            Exit Sub
        End If
        'Finalmente actualizamos
        SqlDataSourceSeleccion.UpdateCommand = "UPDATE Categorias SET CatAICB='" + txtCatAICB.Text + "',CatBICB='" + txtCatBICB.Text + "',CatASellout='" + txtCatASellout.Text + "',CatBSellout='" + txtCatBSellout.Text + "',DiasVentas='" + txtDiasVentas.Text + "',QuiebreSellout='" + txtQuiebre.Text + "' WHERE idCategoria = '" + hideidCategoria.Value + "'"
        SqlDataSourceSeleccion.Update()
        ImgBGuardar.Enabled = False
        ImgBCancelar.Enabled = False
        ImgBModificar.Enabled = True
        PanelABMCategoria.Enabled = False
        labelMessageCategoria.Text = "Los valores se actualizaron correctamente"
    End Sub
End Class