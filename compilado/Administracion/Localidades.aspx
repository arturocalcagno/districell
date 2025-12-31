<%@ Page Title="Parámetros -> ICB Localidades" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Localidades.aspx.vb" Inherits="Districell.Localidades" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>      
            <asp:Panel ID="panelExpandObjetivos" runat="server" Width="911px" CssClass="panel">
                    <table style="width: 100%">
                        <tr>
                            <td align="left" class="auto-style46">Localidades y Objetivos Mensuales de ICB
                            </td>
                        </tr>
                    </table>
            </asp:Panel>
            <asp:Panel ID="PanelObjetivos" runat="server" BorderStyle="Solid" BorderWidth="1px" 
                Width="911px" Height="400px">
            <table class="style11">
                <tr>
                    <td>
                        <asp:Button ID="cmdEditarObjetivos" runat="server" CssClass="button" OnClientClick="this.disabled=true" Text="Editar Objetivos Mensuales ICB" UseSubmitBehavior="false" Width="400px" />
                        &nbsp;<asp:Button ID="cmdConfirmarObjetivos" runat="server" CssClass="button" OnClientClick="this.disabled=true" Text="Confirmar Objetivos Mensuales ICB" UseSubmitBehavior="false" Enabled="False" Width="400px" />                    
                    </td>
                </tr>
                    <tr>
                        <td class="auto-style4">
                            <asp:Panel ID="PanelGrillaObjetivos" runat="server" Height="351px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Auto" Enabled="False" >
                                <asp:GridView ID="GridViewDatosObjetivos" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosObjetivos" GridLines="Vertical" 
                                    PageSize="6" Width="614px" 
                                    CaptionAlign="Top" Height="16px" DataKeyNames="idLocalidadObjetivo" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:BoundField DataField="idLocalidadObjetivo" HeaderText="idLocalidadObjetivo" SortExpression="idLocalidadObjetivo" 
                                            Visible="False" />
                                        <asp:BoundField DataField="Localidad" HeaderText="Localidad" 
                                            SortExpression="Localidad" />
                                        <asp:TemplateField HeaderText="Objetivo Mensual ICB">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObjetivo" runat="server" Text='<%#Eval("Objetivo")%>' Width="50px"></asp:TextBox>    
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtObjetivo">
                                                </asp:FilteredTextBoxExtender>        
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                </asp:GridView>
                                </asp:Panel>
                        </td>
                    </tr>
                </table>
    </asp:Panel> 
            <input id="hideidLocalidadObjetivo" runat="server" type="hidden" />
            <input id="hideidLocalidad" runat="server" type="hidden" />
            <input id="hidemodificarObjetivo" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosLocalidades" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT DISTINCT Localidad FROM [PSR] WHERE Activo = 'True' GROUP BY Localidad ORDER BY Localidad"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosVistaBloques" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Bloques] ORDER BY DetalleBloque"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosObjetivos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [LocalidadesObjetivos] ORDER BY Localidad"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
