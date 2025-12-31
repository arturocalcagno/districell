<%@ Page Title="Consulta -> Quiebres" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="Quiebres.aspx.vb" Inherits="Districell.Quiebres" %>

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
    <asp:UpdatePanel ID="UpdatePanelCaminantes" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="PanelEncabezadoCaminantes" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td class="auto-style46">Resumen PSR Quebrados por Caminante
                            </td>
                        </tr>
                    </table>
            </asp:Panel>  
            <asp:Panel ID="PanelQuiebresCaminantes" runat="server" Width="911px">     
                 <rsweb:ReportViewer ID="ReportViewerCaminantes" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="550px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="911px" KeepSessionAlive="True" ShowPageNavigationControls="True">                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport></rsweb:ReportViewer>
            </asp:Panel>           
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanelPSR" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="PanelEncabezadoPSR" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Resumen PSR Quebrados por PSR
                            </td>
                        </tr>
                    </table>
            </asp:Panel>    
        <asp:Panel ID="PaneResumen" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Wrap="False">  
                <table style="width: 100%;">    
                      <tr>
                        <td style="width: 32px">                           
                            <asp:Label ID="Label21" runat="server" Text="Caminante"></asp:Label>                            
                        </td>   
                          <td style="width: 250px">
                              <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
                                  <asp:ListItem>Todos</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                          <td style="width: 30px">
                              <asp:Button ID="cmdQuiebresPSR" runat="server" cssclass="button" Height="32px" Text="Buscar" Width="99px" />
                          </td>
                          <td style="width: 400px">
                              <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                          </td>
                      </tr>
                </table>            
            </asp:Panel> 
            <asp:Panel ID="PanelQuiebresPSR" runat="server" Width="911px">
                    <rsweb:ReportViewer ID="ReportViewerPSR" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" Enabled="False"
                        CssClass="aspNetDisabled" 
                        Width="911px" KeepSessionAlive="True" ShowPageNavigationControls="True">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel>
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            </ContentTemplate>            
    </asp:UpdatePanel>   
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT idPersonal, Caminante FROM [Vista_Caminantes] WHERE (Celular IS NOT NULL AND Celular <> '0') AND Situacion = 'Activo' ORDER BY Apellido">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosQuiebresCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosQuiebresPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
