<%@ Page Title="Parámetros -> Supervisores" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Supervisores.aspx.vb" Inherits="Districell.Supervisores" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>        
            <asp:Panel ID="panelExpandSupervisores" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver los Supervisores
                                            <asp:Label ID="textLabeSupervisor" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Supervisor" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelSupervisores" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="246px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Panel ID="PanelControlesSupervisores" runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 90px">
                                                <asp:Label ID="lblKeyword" runat="server" Text="Supervisor"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownListSupervisores" runat="server" AppendDataBoundItems="True" Width="400px" DataValueField="idPersonal"  DataSourceID="SqlDataSourceDatosSupervisores" DataTextField="Supervisor" AutoPostBack="True">
                                                    <asp:ListItem>Seleccionar</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                    
                    <table style="width: 100%; height: 214px;">
                    <tr>
                    <td colspan="2">
                    
                    <asp:Panel ID="PanelGrillaSupervisores" runat="server" Height="266px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" Visible="False" >
                        <table style="width: 100%; height: 165px;">
                            <tr>
                                <td>
                                    <asp:ImageButton ID="ImgBTodosPendientes" runat="server" Height="20px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Seleccionar Todos" Width="20px" />
                                    &nbsp;<asp:ImageButton ID="ImgBNingunoPendientes" runat="server" Height="20px" ImageUrl="~/Images/Icons/cancelarChico.png" ToolTip="Destildar Selección" Width="20px" />
                                </td>
                                <td>&nbsp;</td>
                                <td>
                                    <asp:ImageButton ID="ImgBTodosAsignados" runat="server" Height="20px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Seleccionar Todos" Width="20px" />
                                    &nbsp;<asp:ImageButton ID="ImgBNingunoAsignados" runat="server" Height="20px" ImageUrl="~/Images/Icons/cancelarChico.png" ToolTip="Destildar Selección" Width="20px" />
                                </td>
                            </tr>
                            <tr>
                                <td rowspan="4">
                                    <asp:Panel ID="PanelCaminantesDisponibles" runat="server" Height="230px" ScrollBars="Auto" Width="401px">

                                        <asp:GridView ID="GridViewDatosCaminantesDisponibles" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idCaminante" DataSourceID="SqlDataSourceDatosCaminantesDisponibles" GridLines="Vertical" Height="31px" ShowHeaderWhenEmpty="True" Width="348px">
                                            <Columns>
                                                <asp:BoundField DataField="idCaminante" HeaderText="idCaminante" InsertVisible="False" Visible="False" />
                                                <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkCaminantePendiente" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                            </Columns>
                                            <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                            <HeaderStyle CssClass="gridviewHeader" />
                                            <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="LightBlue" />
                                            <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                            <SortedDescendingCellStyle BackColor="LightGreen" />
                                        </asp:GridView>

                                    </asp:Panel>
                                </td>
                                <td>&nbsp;</td>
                                <td rowspan="4">
                                    <asp:Panel ID="PanelCaminantesAsignados" runat="server" Height="230px" ScrollBars="Auto" Width="401px">
                                        <asp:GridView ID="GridViewDatosCaminantesAsignados" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idSupervisorCaminante" DataSourceID="SqlDataSourceDatosCaminantesAsignados" GridLines="Vertical" Height="31px" ShowHeaderWhenEmpty="True" Width="348px">
                                            <Columns>
                                                <asp:BoundField DataField="idSupervisorCaminante" HeaderText="idSupervisorCaminante" InsertVisible="False" Visible="False" />
                                                <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkCaminanteAsignado" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                            </Columns>
                                            <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
                                            <HeaderStyle CssClass="gridviewHeader" />
                                            <SortedAscendingHeaderStyle BackColor="Blue" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="LightBlue" />
                                            <SortedDescendingHeaderStyle BackColor="Green" ForeColor="White" />
                                            <SortedDescendingCellStyle BackColor="LightGreen" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="ImgBAsignarCaminante" runat="server" Height="40px" ImageUrl="~/Images/Icons/flechaDE.png" Width="40px" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="ImgBQuitarCaminante" runat="server" Height="40px" ImageUrl="~/Images/Icons/flechaIZ.png" Width="40px" />
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                        </asp:Panel>
                    </td>
                </tr>
                </table>
                </asp:Panel>                
            <asp:CollapsiblePanelExtender ID="PanelSupervisores_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelSupervisores" CollapseControlID="panelExpandSupervisores" 
                Collapsed="True" ExpandControlID="panelExpandSupervisores" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Supervisor" TextLabelID="textLabelSupervisor">
                        </asp:CollapsiblePanelExtender>
            <input id="hideidSupervisorCaminante" runat="server" type="hidden" />
            <input id="hideidSupervisor" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosSupervisores" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesDisponibles" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesAsignados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    </asp:Content>
