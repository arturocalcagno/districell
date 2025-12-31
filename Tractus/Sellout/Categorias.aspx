<%@ Page Title="Parámetros -> Categorías" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="Categorias.aspx.vb" Inherits="Districell.Categorias" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
        
        <asp:Panel ID="PanelCategorias" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="230px" Wrap="False">                       
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            &nbsp;<asp:ImageButton ID="ImgBModificar" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" />
                            <asp:ImageButton ID="ImgBCancelar" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardar" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;&nbsp;&nbsp;</td>
                        <td>
                            <asp:Label ID="labelMessageCategoria" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMCategoria" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px" Height="186px">           
                <asp:Panel ID="PanelICB" runat="server" BorderStyle="Solid" BorderWidth="1" GroupingText="Categorías ICB">
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" style="text-align: right" Text="Categoría A (a partir de)"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCatAICB" runat="server" Width="150px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCatAICB_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCatAICB"/>
                            </td>
                            <td>
                                <asp:Label ID="Label12" runat="server" style="text-align: right" Text="Categoría B (a partir de)"></asp:Label>

                            </td>
                            <td>
                                <asp:TextBox ID="txtCatBICB" runat="server" Width="150px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCatBICB_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCatBICB"/>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="PanelSellout" runat="server" BorderStyle="Solid" BorderWidth="1" GroupingText="Categorías Sellout">
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" style="text-align: right" Text="Categoría A (a partir de)"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCatASellout" runat="server" Width="150px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCatASellout_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCatASellout"/>
                            </td>
                            <td>
                                <asp:Label ID="Label2" runat="server" style="text-align: right" Text="Categoría B (a partir de)"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCatBSellout" runat="server" Width="150px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCatBSellout_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCatBSellout"/>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="PanelDiasVentas" runat="server" BorderStyle="Solid" BorderWidth="1" GroupingText="Días para el cálculo de Promedio de Ventas de Sellout">
                    <table style="width: 100%;">
                        <tr>
                            <td style="width: 206px">
                                <asp:Label ID="Label3" runat="server" style="text-align: right" Text="Días Ventas Sellout"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDiasVentas" runat="server" Width="150px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtDiasVentas_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtDiasVentas"/>
                            </td>                
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="PanelQuiebres" runat="server" BorderStyle="Solid" BorderWidth="1" GroupingText="Saldo de PSR para el cálculo de quiebre de Sellout">
    <table style="width: 100%;">
        <tr>
            <td style="width: 206px">
                <asp:Label ID="Label4" runat="server" style="text-align: right" Text="Saldo Sellout PSR a partir del cual se considera NO QUEBRADO"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txtQuiebre" runat="server" Width="150px"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtQuiebre"/>
            </td>                
        </tr>
    </table>
</asp:Panel>
                </asp:Panel>
            </asp:Panel>
            <input id="hideidCategoria" runat="server" type="hidden" />               
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosCategorias" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
