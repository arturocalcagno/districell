Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ResumenDepositosBancoOld
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            txtFechaDesde.Text = Today.ToShortDateString
            txtFechaHasta.Text = Today.ToShortDateString
            lblResultado.Text = ""
        End If
    End Sub

    Protected Sub GridViewDatosDepositosConfirmados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridViewDatosDepositosConfirmados.SelectedIndexChanged
        lblResultado.Text = ""
        hideidDeposito.Value = GridViewDatosDepositosConfirmados.SelectedValue
        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT DISTINCT idHruta FROM Vista_DepositosTicketsConfirmacion WHERE idDeposito = '" + hideidDeposito.Value + "' GROUP BY idHruta"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRow In dv.Table.Rows
            hideidHruta.Value = dr("idHruta").ToString
        Next
        ActualizarGrillaDatosDepositos()
    End Sub

    Private Sub ActualizarGrillaDatosDepositos()
        SqlDataSourceDatosDepositos.SelectCommand = "SELECT * FROM [Vista_SelloutMovimientos] WHERE Concepto = '4' AND idHruta = '" + hideidHruta.Value + "' ORDER BY Caminante, Fecha, Hora"
        GridViewDatosDeposito.DataBind()
        PanelDatosDeposito.Visible = True
    End Sub

    Protected Sub ImgBBuscarMovimientos_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBBuscarMovimientos.Click
        'Validamos los datos para realizar la búsqueda
        'Verificamos las secuencias de las fechas
        lblResultado.Text = ""
        PanelDatosDeposito.Visible = False
        If CDate(txtFechaDesde.Text) > CDate(txtFechaHasta.Text) Then
            lblResultado.Text = "Verifique las fechas"
            Exit Sub
        End If
        If CDate(txtFechaDesde.Text.ToString).Year <> CDate(txtFechaHasta.Text.ToString).Year Then
            lblResultado.Text = "Las Fechas deben ser del mismo año"
            Exit Sub
        End If
        'Conformamos la consulta
        Dim consulta As String = ""
        hideidBanco.Value = DdlBancos.SelectedValue
        If hideidBanco.Value <> "Todos" Then
            consulta = " AND idBanco = '" + hideidBanco.Value + "'"
        End If
        hideidCaminante.Value = DropDownListCaminantes.SelectedValue
        If hideidCaminante.Value <> "Todos" Then
            consulta = consulta + " AND idPersonal = '" + hideidCaminante.Value + "'"
        End If
        SqlDataSourceDatosDepositosConfirmados.SelectCommand = "SELECT * FROM Vista_DepositosTicketsConfirmacion WHERE FechaDeposito >= '" + CDate(txtFechaDesde.Text) + "' AND FechaDeposito <= '" + CDate(txtFechaHasta.Text) + "'" + consulta + " ORDER BY FechaDeposito"
        GridViewDatosDepositosConfirmados.DataBind()
        If GridViewDatosDepositosConfirmados.Rows.Count > 0 Then
            PanelGrillaDepositosConfirmados.Visible = True
            'Mostrar suma total
            SqlDataSourceSeleccion.SelectCommand = "SELECT SUM(MontoDeposito) AS Total FROM Vista_DepositosTicketsConfirmacion WHERE FechaDeposito >= '" + CDate(txtFechaDesde.Text) + "' AND FechaDeposito <= '" + CDate(txtFechaHasta.Text) + "'" + consulta + ""
            Dim dv As DataView = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)
            For Each dr As DataRow In dv.Table.Rows
                txtTotal.Text = dr("Total").ToString
            Next
        Else
            PanelGrillaDepositosConfirmados.Visible = False
            PanelDatosDeposito.Visible = False
            txtTotal.Text = "0"
        End If
    End Sub

    Protected Sub ImgBTodosAcreditacion_Click(sender As Object, e As ImageClickEventArgs) Handles ImgBTodosAcreditacion.Click
        lblResultado.Text = ""
        DdlBancos.SelectedIndex = -1
        DropDownListCaminantes.SelectedIndex = -1
        txtTotal.Text = "0"
        PanelGrillaDepositosConfirmados.Visible = False
        PanelDatosDeposito.Visible = False
    End Sub
End Class