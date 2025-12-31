Public Class Solicitudes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ImgBBuscarSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarSolicitud.Click
        hideidCaminanteFiltro.Value = DropDownListCaminantesFiltro.SelectedValue
        If hideidCaminanteFiltro.Value = "Todos" Then
            SqlDataSourceDatosSolicitud.SelectCommand = "SELECT * FROM [Vista_Solicitudes] WHERE Estado = '2' ORDER BY FechaSolicitud"
        Else
            SqlDataSourceDatosSolicitud.SelectCommand = "SELECT * FROM [Vista_Solicitudes] WHERE idCaminante = '" + hideidCaminanteFiltro.Value + "' ORDER BY Estado, FechaSolicitud"
        End If
        GridViewDatosSolicitud.DataBind()
        txtTotalConsultaSolicitud.Text = GridViewDatosSolicitud.Rows.Count.ToString
    End Sub

    Protected Sub ImgBModificarSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBModificarSolicitud.Click
        PanelDespacharSolicitud.Enabled = True
        labelMessageSolicitud.Text = ""
        ImgBModificarSolicitud.Enabled = False
        ImgBGuardarSolicitud.Enabled = True
        ImgBCancelarSolicitud.Enabled = True
    End Sub

    Protected Sub ImgBGuardarSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBGuardarSolicitud.Click
        GuardarSolicitud()
    End Sub

    Private Sub GuardarSolicitud()
        labelMessageSolicitud.Text = ""
        If Page.IsValid Then
            If txtFechaEnvio.Text = "" Or txtFechaEnvio.Text = " " Then
                labelMessageSolicitud.Text = "Ingrese la Fecha de Envío / Cancelación"
                Exit Sub
            End If
            If CDate(txtFechaEnvio.Text) > Today Then
                txtFechaEnvio.Text = "Verifique la Fecha de Envío / Cancelación"
                Exit Sub
            End If
            If txtDetalleEnvio.Text = "" Or txtDetalleEnvio.Text = " " Then
                labelMessageSolicitud.Text = "Ingrese el Detalle del Envío"
                Exit Sub
            End If
            If txtCantidadEnviada.Text = "" Or txtCantidadEnviada.Text = " " Then
                labelMessageSolicitud.Text = "Ingrese la Cantidad Enviada"
                Exit Sub
            End If
            If CInt(txtCantidadEnviada.Text.ToString) > 0 Then
                If txtEmpresa.Text = "" Or txtEmpresa.Text = " " Then
                    labelMessageSolicitud.Text = "Ingrese la Empresa"
                    Exit Sub
                End If
                If txtGuia.Text = "" Or txtGuia.Text = " " Then
                    labelMessageSolicitud.Text = "Ingrese la Guía"
                    Exit Sub
                End If
                'Finalmente actualizamos
                Dim fechaenvio As String = CDate(txtFechaEnvio.Text.ToString).Year.ToString + "-" + CDate(txtFechaEnvio.Text.ToString).Month.ToString + "-" + CDate(txtFechaEnvio.Text.ToString).Day.ToString
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE Solicitudes SET FechaEnvio = '" + fechaenvio + "', Empresa =  '" + txtEmpresa.Text.ToString + "', Guia = '" + txtGuia.Text.ToString + "', CantidadEnviada = '" + txtCantidadEnviada.Text.ToString + "', DetalleEnvio = '" + txtDetalleEnvio.Text.ToString + "', Usuario = '" + Membership.GetUser.ToString + "', Estado = '3', Semaforo = '~/Images/Icons/amarillo.png' WHERE idSolicitud = '" + hideidSolicitud.Value + "'"
                SqlDataSourceSeleccion.Update()
            Else
                'Finalmente actualizamos la cancelación
                Dim fechaenvio As String = CDate(txtFechaEnvio.Text.ToString).Year.ToString + "-" + CDate(txtFechaEnvio.Text.ToString).Month.ToString + "-" + CDate(txtFechaEnvio.Text.ToString).Day.ToString
                SqlDataSourceSeleccion.UpdateCommand = "UPDATE Solicitudes SET FechaEnvio = '" + fechaenvio + "', Empresa = ' ', Guia = ' ', CantidadEnviada = '0', DetalleEnvio = '" + txtDetalleEnvio.Text.ToString + "', Usuario = '" + Membership.GetUser.ToString + "', Estado = '5', Semaforo = '~/Images/Icons/cancelarChico.png' WHERE idSolicitud = '" + hideidSolicitud.Value + "'"
                SqlDataSourceSeleccion.Update()
            End If
        Else
            Exit Sub
        End If
        PanelDespacharSolicitud.Enabled = False
        PanelControles.Enabled = False
        ImgBGuardarSolicitud.Enabled = False
        ImgBCancelarSolicitud.Enabled = False
        DropDownListCaminantesFiltro.SelectedIndex = -1
        SqlDataSourceDatosSolicitud.SelectCommand = "SELECT * FROM [Vista_Solicitudes] WHERE Estado = '2' ORDER BY FechaSolicitud"
        GridViewDatosSolicitud.DataBind()
        txtTotalConsultaSolicitud.Text = GridViewDatosSolicitud.Rows.Count.ToString
    End Sub

    Protected Sub GridViewDatosSolicitud_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosSolicitud.SelectedIndexChanged
        hideidSolicitud.Value = GridViewDatosSolicitud.SelectedValue
        labelMessageSolicitud.Text = ""
        Dim estado As Integer
        txtDetalle.Text = ""
        'SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Solicitudes WHERE idSolicitud = '" + hideidSolicitud.Value + "'"
        SqlDataSourceSeleccion.SelectCommand = "SELECT S.FechaSolicitud, S.Solicitud, VC.Caminante, TS.TipoSolicitud, S.Cantidad, S.Detalle, S.Estado, S.FechaEnvio, S.Empresa, S.Guia, S.CantidadEnviada, S.DetalleEnvio FROM Solicitudes S INNER JOIN TipoSolicitud TS ON S.idTipoSolicitud = TS.idTipoSolicitud INNER JOIN Vista_Caminantes VC ON S.idCaminante = VC.idPersonal WHERE S.idSolicitud = '" + hideidSolicitud.Value + "'"
        Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            txtFechaSolicitud.Text = CDate(dr("FechaSolicitud").ToString).ToShortDateString.ToString
            txtSolicitud.Text = dr("Solicitud").ToString
            txtCaminante.Text = dr("Caminante").ToString
            txtTipo.Text = dr("TipoSolicitud").ToString
            txtCantidad.Text = dr("Cantidad").ToString
            txtDetalle.Text = dr("Detalle").ToString
            estado = CInt(dr("Estado").ToString)
            If estado > 2 Then
                txtFechaEnvio.Text = CDate(dr("FechaEnvio").ToString).ToShortDateString.ToString
                txtEmpresa.Text = dr("Empresa").ToString
                txtGuia.Text = dr("Guia").ToString
                txtCantidadEnviada.Text = dr("CantidadEnviada").ToString
                txtDetalleEnvio.Text = dr("DetalleEnvio").ToString
            Else
                txtFechaEnvio.Text = ""
                txtEmpresa.Text = ""
                txtGuia.Text = ""
                txtCantidadEnviada.Text = txtCantidad.Text
                txtDetalleEnvio.Text = ""
            End If
        Next
        'Si el estado es 2 permito enviar o cancelar si coloco 0 en la cantidad
        If estado = 2 Then
            PanelControles.Enabled = True
            ImgBModificarSolicitud.Enabled = True
            ImgBCancelarSolicitud.Enabled = False
            ImgBGuardarSolicitud.Enabled = False
        Else
            PanelControles.Enabled = False
            PanelDespacharSolicitud.Enabled = False
        End If
    End Sub

    Protected Sub ImgBCancelarSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBCancelarSolicitud.Click
        ImgBModificarSolicitud.Enabled = True
        ImgBGuardarSolicitud.Enabled = False
        ImgBCancelarSolicitud.Enabled = False
        PanelDespacharSolicitud.Enabled = False
    End Sub
End Class