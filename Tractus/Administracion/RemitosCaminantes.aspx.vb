Public Class RemitosCaminantes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscar.Click
        Buscar()
    End Sub

    Private Sub Buscar()
        labelMessageResultado.Text = ""
        'Conformamos la consulta
        Dim consulta As String = ""
        If txtNSE.Text <> "" And txtNSE.Text <> " " Then
            'Buscamos por NSE
            consulta = "NSE = '" + txtNSE.Text.ToString + "'"
        Else
            'Buscamos por Lote
            If txtRemitoBusqueda.Text <> "" And txtRemitoBusqueda.Text <> " " Then
                consulta = "RemitoCaminante = '" + txtRemitoBusqueda.Text.ToString + "'"
            Else
                labelMessageResultado.Text = "Ingrese NSE o Lote"
                Exit Sub
            End If
        End If
        SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT TOP 1 * FROM Vista_NSE WHERE " + consulta + ""
        GridViewDatosRemitosCaminantes.DataBind()
        GridViewDatosRemitosCaminantes.SelectedIndex = -1
        If GridViewDatosRemitosCaminantes.Rows.Count > 0 Then
            Dim dv As DataView = CType(SqlDataSourceDatosRemitosCaminantes.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidCaja.Value = dr("idCaja").ToString
                hideidCaminanteRemito.Value = dr("idPersonal").ToString
            Next
            PanelGrillaRemitosCaminantes.Enabled = True
        Else
            PanelGrillaRemitosCaminantes.Enabled = False
            labelMessageResultado.Text = "No se encontraron datos"
        End If
    End Sub

    Protected Sub GridViewDatosRemitosCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosRemitosCaminantes.SelectedIndexChanged
        hideidRemitoCaminante.Value = GridViewDatosRemitosCaminantes.SelectedValue
    End Sub

    Private Sub GridViewDatosRemitosCaminantes_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs) Handles GridViewDatosRemitosCaminantes.RowCancelingEdit
        PanelGrillaRemitosCaminantes.Enabled = False
    End Sub

    Private Sub GridViewDatosRemitosCaminantes_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridViewDatosRemitosCaminantes.RowEditing
        GridViewDatosRemitosCaminantes.EditIndex = e.NewEditIndex
        Dim indice As Integer = e.NewEditIndex
        Buscar()
    End Sub

    Private Sub GridViewDatosRemitosCaminantes_RowUpdating(sender As Object, e As GridViewUpdateEventArgs) Handles GridViewDatosRemitosCaminantes.RowUpdating
        'Obtenemos los valores
        Dim caminantes As System.Web.UI.WebControls.DropDownList
        Dim row = GridViewDatosRemitosCaminantes.Rows(e.RowIndex)
        hideidRemitoCaminante.Value = GridViewDatosRemitosCaminantes.DataKeys(e.RowIndex).Value
        'Vemos qué pasa con el dropdownlist
        caminantes = row.FindControl("DropDownListCaminantesRemito")
        hideidCaminante.Value = caminantes.SelectedValue
        If hideidCaminante.Value <> hideidCaminanteRemito.Value Then
            'Actualizamos el Personal asociado a los NSE de la misma Caja
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE NSE SET idPersonal = '" + hideidCaminante.Value + "' WHERE idCaja = '" + hideidCaja.Value + "'"
            SqlDataSourceSeleccion.Update()
            'Actualizamos el Personal de los RemitosCaminantes 
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosCaminantes SET idPersonal = '" + hideidCaminante.Value + "' WHERE idRemitoCaminante IN (SELECT idRemitoCaminante FROM NSE WHERE idCaja = '" + hideidCaja.Value + "')"
            SqlDataSourceSeleccion.Update()
            labelMessageResultado.Text = "La información se actualizó correctamente"
        End If
        'Cerramos la edición
        GridViewDatosRemitosCaminantes.EditIndex = -1
        PanelGrillaRemitosCaminantes.Enabled = False
        e.Cancel = True
    End Sub

    Protected Sub txtNSE_TextChanged(sender As Object, e As EventArgs) Handles txtNSE.TextChanged
        CalcularNSE()
    End Sub

    Private Sub CalcularNSE()
        labelMessageResultado.Text = ""
        'Verificamos antes que nada que se hayan ingresado la cantidad de caracteres que debe tener el código, es decir 19
        If Len(txtNSE.Text) < 18 Or Len(txtNSE.Text) > 19 Then
            labelMessageResultado.Text = "Revise que el NSE tenga 18 ó 19 dígitos"
            Exit Sub
        End If
        'Si tiene 19 dígitos comprobamos que el verificador sea correcto
        Dim NSE As String = ""
        If Len(txtNSE.Text) = 19 Then
            If LuhnAlgorithm.ValidateNum(txtNSE.Text) = False Then
                labelMessageResultado.Text = "Verifique el NSE ingresado"
                Exit Sub
            End If
            NSE = Left(txtNSE.Text, 18)
        End If
        'Si tiene 18 dígitos agregamos el código de verificación
        If Len(txtNSE.Text) = 18 Then
            NSE = txtNSE.Text
            txtNSE.Text = LuhnAlgorithm.AddChkDigiToNum(txtNSE.Text)
        End If
    End Sub
End Class