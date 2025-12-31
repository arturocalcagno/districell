<%@ Page Title="Consulta -> Saldos Sellout" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="ImpoSaldosNew2.aspx.vb" Inherits="Districell.ImpoSaldosNew2" %>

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
                            <td style="width: 203px">
                                <asp:Button ID="cmdImportarCaminates" runat="server" CssClass="button" Height="24px" Text="Importar Saldos" Width="200px" />
                            </td>
                            <td>

                                <asp:Button ID="cmdTodosCaminantes" runat="server" CssClass="button" Height="24px" OnClientClick="this.disabled=true" Text="Ver Saldos Sellout de Todos los Caminantes" UseSubmitBehavior="false" Width="294px" />

                            </td>
                            <td style="height: 28px">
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
            <table style="width: 100%; height: 374px;">
                    <tr>
                        <td class="auto-style19" colspan="3">
                            <asp:Panel ID="PanelGrillaResumen" runat="server" Height="370px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto">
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
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}"/>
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
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hidefecha" runat="server" type="hidden" /> 
            <input id="hidefechafinal" runat="server" type="hidden" /> 
     </ContentTemplate>
    </asp:UpdatePanel>
     <asp:UpdatePanel ID="UpdatePanelResumenSellout" runat="server" UpdateMode="Conditional">
        <ContentTemplate>        
            <asp:Panel ID="panelExpandResumenSellout" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="auto-style47" style="height: 24px">Resumen Saldo Sellout PSR para el Caminante Seleccionado
                                             <asp:Label ID="textLabelResumenSellout" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1ResumenSellout" runat="server" ImageUrl="~/Images/downarrow2.png" />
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
            <asp:CollapsiblePanelExtender ID="PanelSelloutPSR_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelSelloutPSR" CollapseControlID="panelExpandResumenSellout" 
                Collapsed="True" ExpandControlID="panelExpandResumenSellout" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1ResumenSellout" TextLabelID="textLabelResumenSellout">
            </asp:CollapsiblePanelExtender>
            </ContentTemplate>
         <Triggers>
             <asp:AsyncPostBackTrigger ControlID="cmdTodosCaminantes" EventName="Click" />
         </Triggers>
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
        SelectCommand="SELECT DISTINCT Fecha FROM SelloutSaldosCaminantes ORDER BY Fecha DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutSaldosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
        SelectCommand="SELECT * FROM Vista_SelloutSaldosCaminantesNew ORDER BY Caminante">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosSelloutSaldosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosQuiebres" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
