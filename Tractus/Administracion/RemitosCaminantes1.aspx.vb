Public Class RemitosCaminantes1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBUltimoMes_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBUltimoMes.Click
        txtFechaBusqueda.Text = ""
        txtRemitoBusqueda.Text = ""
        DropDownListCaminantesBusqueda.SelectedIndex = -1
        SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT TOP 500 * FROM Vista_RemitosCaminantesSIM ORDER BY FechaRtoCaminante DESC"
        'WHERE FechaRtoCaminante >= DATEADD(day, -30, getdate())
        GridViewDatosRemitosCaminantes.DataBind()
        GridViewDatosRemitosCaminantes.SelectedIndex = -1
        txtTotalConsulta.Text = GridViewDatosRemitosCaminantes.Rows.Count.ToString
        PanelControles.Enabled = False
        PanelABMRemitosCaminantes.Enabled = False
    End Sub

    Protected Sub DropDownListCaminantesBusqueda_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesBusqueda.SelectedIndexChanged

    End Sub

    Protected Sub ImgBBuscar_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscar.Click
        Buscar()
    End Sub

    Private Sub Buscar()
        labelMessageResultado.Text = ""
        hideidCaminanteBusqueda.Value = DropDownListCaminantesBusqueda.SelectedValue
        If (txtFechaBusqueda.Text = "" Or txtFechaBusqueda.Text = " ") And (txtRemitoBusqueda.Text = "" Or txtRemitoBusqueda.Text = " ") And hideidCaminanteBusqueda.Value = "Todos" Then
            labelMessageResultado.Text = "Ingrese Fecha, Remito y/o Caminante"
            Exit Sub
        End If
        'Conformamos la consulta
        Dim consulta As String = ""
        If txtFechaBusqueda.Text <> "" And txtFechaBusqueda.Text <> " " Then
            consulta = "FechaRtoCaminante = '" + CDate(txtFechaBusqueda.Text).Year.ToString + "-" + CDate(txtFechaBusqueda.Text).Month.ToString + "-" + CDate(txtFechaBusqueda.Text).Day.ToString + "'"
        End If
        If txtRemitoBusqueda.Text <> "" And txtRemitoBusqueda.Text <> " " Then
            If consulta = "" Then
                consulta = "RemitoCaminante = '" + txtRemitoBusqueda.Text + "'"
            Else
                consulta = consulta + " AND RemitoCaminante = '" + txtRemitoBusqueda.Text + "'"
            End If
        End If
        If hideidCaminanteBusqueda.Value <> "Todos" Then
            If consulta = "" Then
                consulta = consulta + "idPersonal = '" + hideidCaminanteBusqueda.Value + "'"
            Else
                consulta = consulta + " AND idPersonal = '" + hideidCaminanteBusqueda.Value + "'"
            End If
        End If
        SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT TOP 500 * FROM Vista_RemitosCaminantesSIM WHERE " + consulta + " ORDER BY FechaRtoCaminante DESC"
        GridViewDatosRemitosCaminantes.DataBind()
        GridViewDatosRemitosCaminantes.SelectedIndex = -1
        txtTotalConsulta.Text = GridViewDatosRemitosCaminantes.Rows.Count.ToString
        PanelControles.Enabled = False
        PanelABMRemitosCaminantes.Enabled = False
    End Sub

    Protected Sub GridViewDatosRemitosCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosRemitosCaminantes.SelectedIndexChanged
        hideRemitoCaminante.Value = GridViewDatosRemitosCaminantes.SelectedValue
        SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_RemitosCaminantesSIM WHERE RemitoCaminante = '" + hideRemitoCaminante.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFechaRemitoCaminante.Text = CDate(dr("FechaRtoCaminante").ToString).ToShortDateString.ToString
            txtRemitoCaminante.Text = dr("RemitoCaminante").ToString
            hideidCaminanteRemito.Value = dr("idPersonal").ToString
            hideidRemitoCaminante.Value = hideidCaminanteRemito.Value
            DropDownListCaminantesRemito.SelectedIndex = DropDownListCaminantesRemito.Items.IndexOf(DropDownListCaminantesRemito.Items.FindByValue(hideidCaminanteRemito.Value))
        Next
        PanelControles.Enabled = True
        PanelABMRemitosCaminantes.Enabled = False
        ImgBModificarRemitoCaminante.Enabled = True
        ImgBCancelarRemitoCaminante.Enabled = False
        ImgBGuardarRemitoCaminante.Enabled = False
        labelMessageRemitosCaminantes.Text = ""
    End Sub

    Protected Sub DropDownListCaminantesRemito_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantesRemito.SelectedIndexChanged
        hideidRemitoCaminante.Value = DropDownListCaminantesRemito.SelectedValue
    End Sub

    Protected Sub ImgBModificarRemitoCaminante_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarRemitoCaminante.Click
        PanelABMRemitosCaminantes.Enabled = True
        ImgBModificarRemitoCaminante.Enabled = False
        ImgBCancelarRemitoCaminante.Enabled = True
        ImgBGuardarRemitoCaminante.Enabled = True
    End Sub

    Protected Sub ImgBCancelarRemitoCaminante_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarRemitoCaminante.Click
        PanelABMRemitosCaminantes.Enabled = False
        ImgBModificarRemitoCaminante.Enabled = True
        ImgBCancelarRemitoCaminante.Enabled = False
        ImgBGuardarRemitoCaminante.Enabled = False
    End Sub

    Protected Sub ImgBGuardarRemitoCaminante_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarRemitoCaminante.Click
        labelMessageRemitosCaminantes.Text = ""
        If hideidRemitoCaminante.Value = hideidCaminanteRemito.Value Then
            'No hay que actualizar nada
            PanelABMRemitosCaminantes.Enabled = False
            ImgBModificarRemitoCaminante.Enabled = True
            ImgBGuardarRemitoCaminante.Enabled = False
            ImgBCancelarRemitoCaminante.Enabled = False
        Else
            'Tengo que actualizar el Caminante
            SqlDataSourceSeleccion.UpdateCommand = "UPDATE RemitosCaminantes SET idPersonal = '" + hideidRemitoCaminante.Value + "' WHERE RemitoCaminante = '" + txtRemitoCaminante.Text.ToString + "'"
            SqlDataSourceSeleccion.Update()
            Buscar()
            PanelABMRemitosCaminantes.Enabled = False
            PanelControles.Enabled = False
            labelMessageRemitosCaminantes.Text = "El Remito ha sido asignado al nuevo Caminante"
        End If
    End Sub
End Class