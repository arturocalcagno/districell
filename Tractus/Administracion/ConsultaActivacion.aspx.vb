Public Class ConsultaActivacion
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub rbFechasTodas_CheckedChanged(sender As Object, e As EventArgs) Handles rbFechasTodas.CheckedChanged
        If rbFechasTodas.Checked = True Then
            rbFechasRango.Checked = False
            txtFechaDesde.Text = ""
            txtFechaHasta.Text = ""
            PanelFechas.Enabled = False
        End If
    End Sub

    Protected Sub rbFechasRango_CheckedChanged(sender As Object, e As EventArgs) Handles rbFechasRango.CheckedChanged
        If rbFechasRango.Checked = True Then
            rbFechasTodas.Checked = False
            txtFechaDesde.Text = Today.Date.ToShortDateString.ToString
            txtFechaHasta.Text = Today.Date.ToShortDateString.ToString
            PanelFechas.Enabled = True
        End If
    End Sub

    Protected Sub DropDownListPedidos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListPedidos.SelectedIndexChanged
        hideidPedido.Value = DropDownListPedidos.SelectedValue
        If hideidPedido.Value = "Todos" Then
            ActualizarTodo()
        Else
            'El Pedido me condiciona el Remito de Ingreso, Producto, el Producto las Cajas y las Cajas los NSE
            'ActualizarListaRemitosIngresos("Pedidos")
            ActualizarListaProductos("Pedidos")
            'Si seleccioné un Pedido el mismo tiene asociado un Remito
            SqlDataSourceSeleccion.SelectCommand = "SELECT idRemitoIngreso, idProducto FROM Vista_RemitosIngreso WHERE idPedido = '" + hideidPedido.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidRemitoIngreso.Value = dr("idRemitoIngreso").ToString
                DropDownListRemitosIngreso.SelectedIndex = DropDownListRemitosIngreso.Items.IndexOf(DropDownListRemitosIngreso.Items.FindByValue(hideidRemitoIngreso.Value))
                hideidProducto.Value = dr("idProducto").ToString
                DropDownListProducto.SelectedIndex = DropDownListProducto.Items.IndexOf(DropDownListProducto.Items.FindByValue(hideidProducto.Value))
            Next
            ActualizarListaCajas("Pedidos")
            ActualizarListaNSE("Pedidos")
        End If      
    End Sub

    Private Sub ActualizarTodo()
        'Pedidos
        'SqlDataSourceDatosPedidos.SelectCommand = "SELECT idPedido, Pedido FROM [Pedidos] ORDER BY Pedido DESC"
        'DropDownListPedidos.Items.Clear()
        'DropDownListPedidos.Items.Add("Todos")
        'DropDownListPedidos.DataBind()
        DropDownListPedidos.SelectedIndex = -1
        hideidPedido.Value = ""
        'RemitosIngreso
        'SqlDataSourceDatosRemitosIngreso.SelectCommand = "SELECT idRemitoIngreso, Remito FROM [RemitosIngreso] ORDER BY Remito"
        'DropDownListRemitosIngreso.Items.Clear()
        'DropDownListRemitosIngreso.Items.Add("Todos")
        'DropDownListRemitosIngreso.DataBind()
        DropDownListRemitosIngreso.SelectedIndex = -1
        hideidRemitoIngreso.Value = ""
        'Productos
        SqlDataSourceDatosProducto.SelectCommand = "SELECT idProducto, CodigoProducto FROM Productos ORDER BY CodigoProducto"
        DropDownListProducto.Items.Clear()
        DropDownListProducto.Items.Add("Todos")
        DropDownListProducto.DataBind()
        DropDownListProducto.SelectedIndex = -1
        hideidProducto.Value = ""
        'Cajas
        SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja FROM Cajas ORDER BY Caja"
        DropDownListCaja.Items.Clear()
        DropDownListCaja.Items.Add("Todas")
        DropDownListCaja.DataBind()
        DropDownListCaja.SelectedIndex = -1
        hideidCaja.Value = ""
        'NSE
        If rbNSETodos.Checked = True Then            
            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM NSE ORDER BY NSE"
        End If
        If rbNSESinActivar.Checked = True Then
            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE Estado <> 'NIM ACTIVO' ORDER BY NSE"
        End If
        If rbNSEActivados.Checked = True Then
            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE Estado = 'NIM ACTIVO' ORDER BY NSE"
        End If
        DropDownListNSE.Items.Clear()
        DropDownListNSE.Items.Add("Todos")
        DropDownListNSE.DataBind()
        DropDownListNSE.SelectedIndex = -1
        hideidNSE.Value = ""
    End Sub

    Private Sub ActualizarListaRemitosIngresos(ByVal Origen As String)
        If Origen = "Pedidos" Then
            SqlDataSourceDatosRemitosIngreso.SelectCommand = "SELECT idRemitoIngreso, Remito FROM RemitosIngreso WHERE idPedido = '" + hideidPedido.Value + "' ORDER BY Remito"
            DropDownListRemitosIngreso.Items.Clear()
            DropDownListRemitosIngreso.Items.Add("Todos")
            DropDownListRemitosIngreso.DataBind()
            DropDownListRemitosIngreso.SelectedIndex = -1
            hideidRemitoIngreso.Value = ""
        End If
    End Sub

    Private Sub ActualizarListaPedido(ByVal Origen As String)
        If Origen = "Producto" Then
            SqlDataSourceDatosPedidos.SelectCommand = "SELECT idPedido, Pedido FROM Pedidos WHERE idProducto = '" + hideidProducto.Value + "' ORDER BY Pedidos"
            DropDownListPedidos.Items.Clear()
            DropDownListPedidos.Items.Add("Todos")
            DropDownListPedidos.DataBind()
            DropDownListPedidos.SelectedIndex = -1
            hideidPedido.Value = ""
        End If
    End Sub

    Private Sub ActualizarListaProductos(ByVal Origen As String)
        'Si seleccioné un Pedido estará limitada a los mismos
        If Origen = "Pedidos" Then
            SqlDataSourceDatosProducto.SelectCommand = "SELECT idProducto, CodigoProducto FROM Productos WHERE idProducto IN (SELECT idProducto FROM Pedidos WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY CodigoProducto"
            DropDownListProducto.Items.Clear()
            DropDownListProducto.Items.Add("Todos")
            DropDownListProducto.DataBind()
            DropDownListProducto.SelectedIndex = -1
            'hideidProducto.Value = ""
        End If
    End Sub

    Private Sub ActualizarListaCajas(ByVal Origen As String)
        'Si seleccioné un Producto tengo que listar las cajas asociadas al mismo
        If Origen = "Pedidos" Then
            'SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja, idPedido FROM Cajas WHERE idPedido IN (SELECT idPedido FROM Pedidos WHERE idProducto = '" + hideidProducto.Value + "') ORDER BY Caja"
            SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja, idPedido FROM Cajas WHERE idPedido = '" + hideidPedido.Value + "' ORDER BY Caja"
            DropDownListCaja.Items.Clear()
            DropDownListCaja.Items.Add("Todas")
            DropDownListCaja.DataBind()
            DropDownListCaja.SelectedIndex = -1
            hideidCaja.Value = ""
        End If
        'Si seleccioné un Pedido tengo que listar todas las cajas asociadas al pedido
        If Origen = "RemitoIngreso" Then
            SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja FROM Cajas WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' ORDER BY Caja"
            DropDownListCaja.Items.Clear()
            DropDownListCaja.Items.Add("Todas")
            DropDownListCaja.DataBind()
            DropDownListCaja.SelectedIndex = -1
            hideidCaja.Value = ""
        End If
        If Origen = "Producto" Then
            SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja, idPedido FROM Cajas WHERE idPedido IN (SELECT idPedido, idProducto FROM Pedidos WHERE idProducto = '" + hideidProducto.Value + "') ORDER BY Caja"
            DropDownListCaja.Items.Clear()
            DropDownListCaja.Items.Add("Todas")
            DropDownListCaja.DataBind()
            DropDownListCaja.SelectedIndex = -1
            hideidCaja.Value = ""
        End If
        If Origen = "PedidoProducto" Then
            SqlDataSourceDatosCaja.SelectCommand = "SELECT idCaja, Caja FROM Vista_Cajas WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' ORDER BY Caja"
            DropDownListCaja.Items.Clear()
            DropDownListCaja.Items.Add("Todas")
            DropDownListCaja.DataBind()
            DropDownListCaja.SelectedIndex = -1
            hideidCaja.Value = ""
        End If
    End Sub

    Private Sub ActualizarListaNSE(ByVal Origen As String)
        'Si seleccioné un Producto tengo que listar las cajas asociadas al mismo
        If Origen = "Pedidos" Then
            If rbNSETodos.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idPedido FROM NSE WHERE idPedido = '" + hideidPedido.Value + "' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idPedido FROM NSE WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idPedido FROM NSE WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM NSE WHERE idPedido = '" + hideidPedido.Value + "' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM NSE WHERE idPedido = '" + hideidPedido.Value + "' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
            If rbNSESinActivar.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idPedido FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"                
            End If
            If rbNSEActivados.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idPedido FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
        End If
        'Si seleccioné un Pedido tengo que listar los NSE asociados a las Cajas del mismo
        If Origen = "RemitoIngreso" Then
            If rbNSETodos.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idRemitoIngreso FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idRemitoIngreso FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
            If rbNSESinActivar.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
            End If
            If rbNSEActivados.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
        End If
        'Si seleccioné un Producto tengo que listar los NSE asociados a los mismos
        If Origen = "Producto" Then
            If rbNSETodos.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
            If rbNSESinActivar.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
            End If
            If rbNSEActivados.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
        End If
        If Origen = "PedidoProducto" Then
            If rbNSETodos.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
            If rbNSESinActivar.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
            End If
            If rbNSEActivados.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
        End If
        If Origen = "PedidoProductoCaja" Then
            If rbNSETodos.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
            If rbNSESinActivar.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
            End If
            If rbNSEActivados.Checked = True Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatos.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                Dim dv As DataView = CType(SqlDataSourceDatos.Select(DataSourceSelectArguments.Empty), DataView)
                If dv.Table.Rows.Count > 0 Then
                    PanelNIM.Enabled = True
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO') ORDER BY NIM"
                    SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idBloque"
                    SqlDataSourceDatosRemitosCaminantes.SelectCommand = "SELECT idRemitoCaminante FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idRemitoCaminante"
                    SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND idProducto = '" + hideidProducto.Value + "' AND idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO' GROUP BY idPersonal"
                    DropDownListNIM.Items.Clear()
                    DropDownListNIM.Items.Add("Todos")
                    DropDownListNIM.DataBind()
                    DropDownListNIM.SelectedIndex = -1
                    hideidNIM.Value = ""
                    DropDownListBloque.Items.Clear()
                    DropDownListBloque.Items.Add("Todos")
                    DropDownListBloque.DataBind()
                    DropDownListBloque.SelectedIndex = -1
                    hideidBloque.Value = ""
                    DropDownListRemitosCaminantes.Items.Clear()
                    DropDownListRemitosCaminantes.Items.Add("Todos")
                    DropDownListRemitosCaminantes.DataBind()
                    DropDownListRemitosCaminantes.SelectedIndex = -1
                    hideidRemitoCaminante.Value = ""
                    DropDownListCaminantes.Items.Clear()
                    DropDownListCaminantes.Items.Add("Todos")
                    DropDownListCaminantes.DataBind()
                    DropDownListCaminantes.SelectedIndex = -1
                    hideidPersonal.Value = ""
                Else
                    PanelNIM.Enabled = False
                End If
            End If
        End If
        DropDownListNSE.Items.Clear()
        DropDownListNSE.Items.Add("Todos")
        DropDownListNSE.DataBind()
        DropDownListNSE.SelectedIndex = -1
        hideidNSE.Value = ""
    End Sub

    Protected Sub DropDownListRemitosIngreso_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListRemitosIngreso.SelectedIndexChanged
        hideidRemitoIngreso.Value = DropDownListRemitosIngreso.SelectedValue
        If hideidRemitoIngreso.Value = "Todos" Then
            ActualizarTodo()
        Else
            'Si seleccioné un Remito el mismo tiene asociado un Pedido
            SqlDataSourceSeleccion.SelectCommand = "SELECT idPedido, idProducto FROM Vista_RemitosIngreso WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                hideidPedido.Value = dr("idPedido").ToString
                DropDownListPedidos.SelectedIndex = DropDownListPedidos.Items.IndexOf(DropDownListPedidos.Items.FindByValue(hideidPedido.Value))
                hideidProducto.Value = dr("idProducto").ToString
            Next
            'El Remito me condiciona el Producto, el Producto las Cajas y las Cajas los NSE
            ActualizarListaProductos("Pedidos")
            DropDownListProducto.SelectedIndex = DropDownListProducto.Items.IndexOf(DropDownListProducto.Items.FindByValue(hideidProducto.Value))
            ActualizarListaCajas("RemitoIngreso")
            ActualizarListaNSE("RemitoIngreso")
        End If       
    End Sub

    Protected Sub DropDownListProducto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListProducto.SelectedIndexChanged
        hideidProducto.Value = DropDownListProducto.SelectedValue
        If hideidProducto.Value = "Todos" Then
            hideidProducto.Value = ""
        Else
            'Si no seleccionamos antes un Pedido lo buscamos
            If hideidPedido.Value = "" Then
                ActualizarListaPedido("Producto")
                ActualizarListaRemitosIngresos("Producto")
                ActualizarListaCajas("Producto")
                ActualizarListaNSE("Producto")
            Else
                If hideidCaja.Value = "" Then
                    ActualizarListaCajas("PedidoProducto")
                    ActualizarListaNSE("PedidoProducto")
                Else
                    ActualizarListaNSE("PedidoProductoCaja")
                End If
            End If
        End If        
    End Sub

    Protected Sub rbNSETodos_CheckedChanged(sender As Object, e As EventArgs) Handles rbNSETodos.CheckedChanged
        If rbNSETodos.Checked = True Then
            If hideidCaja.Value <> "" Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idCaja FROM NSE WHERE idCaja = '" + hideidCaja.Value + "' ORDER BY NSE"
                SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM NSE WHERE idCaja = '" + hideidCaja.Value + "') ORDER BY NIM"
            Else
                If hideidProducto.Value <> "" Then
                    SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' ORDER BY NSE"
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "') ORDER BY NIM"
                Else
                    If hideidRemitoIngreso.Value <> "" Then
                        SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' ORDER BY NSE"
                        SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "') ORDER BY NIM"
                    Else
                        If hideidPedido.Value <> "" Then
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' ORDER BY NSE"
                            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "') ORDER BY NIM"
                        Else
                            'Todos
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM NSE ORDER BY NSE"
                            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM FROM NIM ORDER BY NIM"
                        End If
                    End If
                End If
            End If
            DropDownListNSE.Items.Clear()
            DropDownListNSE.Items.Add("Todos")
            DropDownListNSE.DataBind()
            DropDownListNSE.SelectedIndex = -1
            hideidNSE.Value = ""
            'Idem para NIM
            DropDownListNIM.Items.Clear()
            DropDownListNIM.Items.Add("Todos")
            DropDownListNIM.DataBind()
            DropDownListNIM.SelectedIndex = -1
            hideidNIM.Value = ""
            'El PanelNIM en este caso se habilita
            PanelNIM.Enabled = True
        End If
    End Sub

    Protected Sub DropDownListCaja_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaja.SelectedIndexChanged
        hideidCaja.Value = DropDownListCaja.SelectedValue
        If hideidCaja.Value = "Todas" Then
            hideidCaja.Value = ""
            If hideidProducto.Value = "" Then
                ActualizarListaNSE("Pedidos")
            Else
                ActualizarListaNSE("PedidoProducto")
            End If
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_Cajas WHERE idCaja = '" + hideidCaja.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                If hideidPedido.Value = "" Then
                    hideidPedido.Value = dr("idPedido").ToString
                    DropDownListPedidos.SelectedIndex = DropDownListPedidos.Items.IndexOf(DropDownListPedidos.Items.FindByValue(hideidPedido.Value))
                End If
                If hideidRemitoIngreso.Value = "" Then
                    hideidRemitoIngreso.Value = dr("idRemitoIngreso").ToString
                    DropDownListRemitosIngreso.SelectedIndex = DropDownListRemitosIngreso.Items.IndexOf(DropDownListRemitosIngreso.Items.FindByValue(hideidRemitoIngreso.Value))
                End If
                If hideidProducto.Value = "" Then
                    hideidProducto.Value = dr("idProducto").ToString
                    DropDownListProducto.SelectedIndex = DropDownListProducto.Items.IndexOf(DropDownListProducto.Items.FindByValue(hideidProducto.Value))
                End If
                If dr("Activada").ToString = False Then
                    rbNSETodos.Checked = False
                    rbNSESinActivar.Checked = True
                    rbNSEActivados.Checked = False
                    PanelNIM.Enabled = False
                Else
                    rbNSETodos.Checked = True
                    rbNSESinActivar.Checked = False
                    rbNSEActivados.Checked = False
                    PanelNIM.Enabled = True
                End If
            Next
            ActualizarListaNSE("PedidoProductoCaja")
        End If        
    End Sub

    Protected Sub rbNSESinActivar_CheckedChanged(sender As Object, e As EventArgs) Handles rbNSESinActivar.CheckedChanged
        If rbNSESinActivar.Checked = True Then
            If hideidCaja.Value <> "" Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idCaja FROM Vista_NSE WHERE idCaja = '" + hideidCaja.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
            Else
                If hideidProducto.Value <> "" Then
                    SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
                Else
                    If hideidRemitoIngreso.Value <> "" Then
                        SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
                    Else
                        If hideidPedido.Value <> "" Then
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado <> 'NIM ACTIVO' ORDER BY NSE"
                        Else
                            'Todos
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE Estado <> 'NIM ACTIVO' ORDER BY NSE"
                        End If
                    End If
                End If
            End If
            DropDownListNSE.Items.Clear()
            DropDownListNSE.Items.Add("Todos")
            DropDownListNSE.DataBind()
            DropDownListNSE.SelectedIndex = -1
            hideidNSE.Value = ""
            'El PanelNIM en este caso se deshabilita
            PanelNIM.Enabled = False
            DropDownListNIM.SelectedIndex = -1
            hideidNIM.Value = ""
            DropDownListBloque.SelectedIndex = -1
            hideidBloque.Value = ""
            DropDownListCaminantes.SelectedIndex = -1
            hideidPersonal.Value = ""
        End If        
    End Sub

    Protected Sub rbNSEActivados_CheckedChanged(sender As Object, e As EventArgs) Handles rbNSEActivados.CheckedChanged
        If rbNSEActivados.Checked = True Then
            If hideidCaja.Value <> "" Then
                SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idCaja FROM Vista_NSE WHERE idCaja = '" + hideidCaja.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM NSE WHERE idCaja = '" + hideidCaja.Value + "') AND Estado = 'NIM ACTIVO' ORDER BY NIM"
            Else
                If hideidProducto.Value <> "" Then
                    SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                    SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idProducto = '" + hideidProducto.Value + "') AND Estado = 'NIM ACTIVO' ORDER BY NIM"
                Else
                    If hideidRemitoIngreso.Value <> "" Then
                        SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                        SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idRemitoIngreso = '" + hideidRemitoIngreso.Value + "') AND Estado = 'NIM ACTIVO' ORDER BY NIM"
                    Else
                        If hideidPedido.Value <> "" Then
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE, idProducto FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "' AND Estado = 'NIM ACTIVO' ORDER BY NSE"
                            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM, idNSE FROM NIM WHERE idNSE IN (SELECT idNSE FROM Vista_NSE WHERE idPedido = '" + hideidPedido.Value + "') AND Estado = 'NIM ACTIVO'  ORDER BY NIM"
                        Else
                            'Todos
                            SqlDataSourceDatosNSE.SelectCommand = "SELECT idNSE, NSE FROM Vista_NSE WHERE Estado = 'NIM ACTIVO' ORDER BY NSE"
                            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM FROM NIM WHERE Estado = 'NIM ACTIVO' ORDER BY NIM"
                        End If
                    End If
                End If
            End If
            DropDownListNSE.Items.Clear()
            DropDownListNSE.Items.Add("Todos")
            DropDownListNSE.DataBind()
            DropDownListNSE.SelectedIndex = -1
            hideidNSE.Value = ""
            'El PanelNIM en este caso se habilita
            PanelNIM.Enabled = True
        End If
    End Sub

    Protected Sub DropDownListNIM_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListNIM.SelectedIndexChanged
        hideidNIM.Value = DropDownListNIM.SelectedValue
    End Sub

    Protected Sub DropDownListBloque_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListBloque.SelectedIndexChanged
        hideidBloque.Value = DropDownListBloque.SelectedValue
    End Sub

    Protected Sub DropDownListRemitosCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListRemitosCaminantes.SelectedIndexChanged
        hideidRemitoCaminante.Value = DropDownListRemitosCaminantes.SelectedValue
    End Sub

    Protected Sub DropDownListCaminantes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListCaminantes.SelectedIndexChanged
        hideidPersonal.Value = DropDownListCaminantes.SelectedValue
    End Sub

    Protected Sub DropDownListNSE_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownListNSE.SelectedIndexChanged
        hideidNSE.Value = DropDownListNSE.SelectedValue
        If hideidNSE.Value = "Todos" Then
            hideidNSE.Value = ""
        Else
            SqlDataSourceSeleccion.SelectCommand = "SELECT * FROM Vista_NSE WHERE idNSE = '" + hideidNSE.Value + "'"
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                If hideidPedido.Value = "" Then
                    hideidPedido.Value = dr("idPedido").ToString
                    DropDownListPedidos.SelectedIndex = DropDownListPedidos.Items.IndexOf(DropDownListPedidos.Items.FindByValue(hideidPedido.Value))
                    hideidRemitoIngreso.Value = dr("idRemitoIngreso").ToString
                    DropDownListRemitosIngreso.SelectedIndex = DropDownListRemitosIngreso.Items.IndexOf(DropDownListRemitosIngreso.Items.FindByValue(hideidRemitoIngreso.Value))
                End If
                If hideidProducto.Value = "" Then
                    hideidProducto.Value = dr("idProducto").ToString
                    DropDownListProducto.SelectedIndex = DropDownListProducto.Items.IndexOf(DropDownListProducto.Items.FindByValue(hideidProducto.Value))
                End If
                If hideidCaja.Value = "" Then
                    hideidCaja.Value = dr("idCaja").ToString
                    DropDownListCaja.SelectedIndex = DropDownListCaja.Items.IndexOf(DropDownListCaja.Items.FindByValue(hideidCaja.Value))
                End If
            Next
            If PanelNIM.Enabled = True Then
                ActualizarListaNIM("NSE")
                ActualizarListaBloque()
                ActualizarListaCaminantes()
            End If
        End If        
    End Sub

    Private Sub ActualizarListaNIM(ByVal Origen As String)
        hideidNIM.Value = ""
        If Origen = "" Then
            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM FROM NIM ORDER BY NIM"
            DropDownListNIM.Items.Clear()
            DropDownListNIM.Items.Add("Todos")
            DropDownListNIM.DataBind()
            DropDownListNIM.SelectedIndex = -1
        End If
        If Origen = "NSE" Then
            SqlDataSourceDatosNIM.SelectCommand = "SELECT idNIM, NIM FROM NIM WHERE idNSE = '" + hideidNSE.Value + "' ORDER BY NIM"
            DropDownListNIM.Items.Clear()
            DropDownListNIM.Items.Add("Todos")
            DropDownListNIM.DataBind()
            DropDownListNIM.SelectedIndex = -1
        End If
    End Sub

    Private Sub ActualizarListaBloque()
        SqlDataSourceDatosBloque.SelectCommand = "SELECT idBloque, DetalleBloque FROM Vista_Bloques ORDER BY DetalleBloque"
        DropDownListBloque.Items.Clear()
        DropDownListBloque.Items.Add("Todos")
        DropDownListBloque.DataBind()
        DropDownListBloque.SelectedIndex = -1
        hideidBloque.Value = ""
    End Sub

    Private Sub ActualizarListaCaminantes()
        SqlDataSourceDatosCaminantes.SelectCommand = "SELECT idPersonal, Caminante FROM Vista_Caminantes ORDER BY Caminante"
        DropDownListCaminantes.Items.Clear()
        DropDownListCaminantes.Items.Add("Todos")
        DropDownListCaminantes.DataBind()
        DropDownListCaminantes.SelectedIndex = -1
        hideidPersonal.Value = ""
    End Sub

End Class