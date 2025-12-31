<%@ Page Title="Consulta -> Saldos Sellout" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteCallCenter.Master" CodeBehind="SaldosSellout.aspx.vb" Inherits="Districell.SaldosSellout" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="Images/ajax-loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate> 
            <asp:Panel ID="PanelImportarSellout" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                   <table style="width: 100%;">
                        <tr>
                            <td style="width: 229px;">
                                <asp:Button ID="cmdImportar" runat="server" CssClass="button" Height="24px" Text="Importar Saldos Sellout" Width="294px" />
                            </td>
                            <td>
                                <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            <asp:Panel ID="PanelEncabezadoResumen" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td class="auto-style46">Resumen Saldo Sellout por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="384px" Wrap="False" >           
                <table style="width: 100%">
                    <tr>
                        <td style="width: 51px">

                            <asp:Label ID="Label50" runat="server" Text="Fecha"></asp:Label>

                        </td>
                        <td style="width: 97px">
                            <asp:CheckBox ID="chkFechaActual" runat="server" Text="Actual" AutoPostBack="True" Checked="True" />
                        </td>
                        <td style="width: 162px">                        
                            <asp:DropDownList ID="DropDownListFechas" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosFechasBalance" DataTextField="Fecha" DataValueField="Fecha" Width="200px" DataTextFormatString = "{0:dd/MM/yyyy}" Enabled="False">
                            </asp:DropDownList>                        
                        </td>
                        <td>
                            <asp:ImageButton ID="ImgBBuscar" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdTodosCaminantes" runat="server" CssClass="button" Height="24px" Text="Ver Saldos Sellout de Todos los Caminantes" OnClientClick="this.disabled=true"  UseSubmitBehavior="false" Width="294px" />
                        </td>
                    </tr>
            </table>
            <table style="width: 100%; height: 374px;">
                    <tr>
                        <td class="auto-style19" colspan="3">
                            <asp:Panel ID="PanelGrillaResumen" runat="server" Height="330px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" Visible="False" ScrollBars="Auto">
                                <asp:GridView ID="GridViewSelloutSaldosCaminantes" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosSelloutSaldosCaminantes" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idCaminante" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idCaminante" HeaderText="idCaminante" SortExpression="idCaminante" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy}"/>
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                        <asp:BoundField DataField="Celular" HeaderText="Celular" SortExpression="Celular" />
                                        <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                                        <asp:BoundField DataField="Saldo" HeaderText="Saldo" SortExpression="Saldo" />
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                    <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White"/>
                                    <SortedAscendingCellStyle BackColor="LightBlue" />
                                    <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                    <SortedDescendingCellStyle BackColor="LightGreen"/>
                                </asp:GridView>
                              </asp:Panel>  
                        </td>
                    </tr>
                </table>  
            </asp:Panel>                      
            <asp:Panel ID="panelExpandDepositosConfirmados" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="auto-style47" style="height: 24px">Resumen Saldo Sellout PSR para el Caminante Seleccionado
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelSelloutPSR" runat="server" Width="911px" ScrollBars="Auto">     
                 <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="911px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
            </asp:Panel> 
            <input id="hidefecha" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" /> 
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosFechasBalance" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT DISTINCT Fecha FROM SelloutSaldosPSR ORDER BY Fecha DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutSaldosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutSaldosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
