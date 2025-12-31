<%@ Page Title="Operaciones -> Baja NSE" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="BajaNSE.aspx.vb" Inherits="Districell.BajaNSE" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>     
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>        
            <asp:Panel ID="panelExpandBajaNSE" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver los PSR y NSE a dar de Baja
                                            <asp:Label ID="textLabeBajaNSE" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1BajaNSE" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelBajaNSE" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="246px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Panel ID="PanelControlesBajaNSE" runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 90px">
                                                <asp:Label ID="lblKeyword" runat="server" Text="Caminante"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" Width="250px" DataValueField="idPersonal"  DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" AutoPostBack="True">
                                                    <asp:ListItem>Seleccionar</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblKeyword0" runat="server" Text="PSR"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownListPSR" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosPSR" DataTextField="PSR" DataValueField="idPSR" Width="350px">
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
                    
                    <asp:Panel ID="PanelGrillaBajaNSE" runat="server" Height="266px" 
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
                                    <asp:Panel ID="PanelNSEDisponibles" runat="server" Height="230px" ScrollBars="Auto" Width="401px">

                                        <asp:GridView ID="GridViewDatosNSEActivos" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idNSE" DataSourceID="SqlDataSourceDatosNSEActivos" GridLines="Vertical" Height="31px" ShowHeaderWhenEmpty="True" Width="348px">
                                            <Columns>
                                                <asp:BoundField DataField="idNSE" HeaderText="idNSE" InsertVisible="False" Visible="False" />
                                                <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkNSEActivo" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="NSE" HeaderText="NSE Activo" SortExpression="NSE" />
                                                <asp:BoundField DataField="FechaEntrega" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha Entrega" SortExpression="FechaEntrega" />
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
                                    <asp:Panel ID="PanelNSEBaja" runat="server" Height="230px" ScrollBars="Auto" Width="401px">
                                        <asp:GridView ID="GridViewDatosNSEBaja" runat="server" AutoGenerateColumns="False" cssclass="gridView" DataKeyNames="idNSE" DataSourceID="SqlDataSourceDatosNSEBaja" GridLines="Vertical" Height="31px" ShowHeaderWhenEmpty="True" Width="348px">
                                            <Columns>
                                                <asp:BoundField DataField="idNSE" HeaderText="idNSE" InsertVisible="False" Visible="False" />
                                                <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkNSEBaja" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="NSE" HeaderText="NSE Baja" SortExpression="NSE" />
                                                <asp:BoundField DataField="FechaBaja" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha Baja" SortExpression="FechaBaja" />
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
            <asp:CollapsiblePanelExtender ID="PanelBajaNSE_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelBajaNSE" CollapseControlID="panelExpandBajaNSE" 
                Collapsed="True" ExpandControlID="panelExpandBajaNSE" 
                ExpandedSize="350" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1BajaNSE" TextLabelID="textLabelBajaNSE">
                        </asp:CollapsiblePanelExtender>
            <input id="hideidPersonal" runat="server" type="hidden" />
            <input id="hideidPSR" runat="server" type="hidden" />
            <input id="hideidNSE" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNSEActivos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosNSEBaja" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
