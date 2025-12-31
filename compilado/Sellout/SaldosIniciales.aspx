<%@ Page Title="Parámetros -> Saldos Iniciales" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="SaldosIniciales.aspx.vb" Inherits="Districell.SaldosIniciales" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandDisponibleCompra" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Saldo Inicial de Sellout Disponible para Distribuir
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelDisponibleCompra" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="61px" Wrap="False">            
                <table style="width: 100%; height: 60px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaDisponibleCompra" runat="server" Height="42px" 
                                Width="905px" Wrap="False" >
                                <asp:GridView ID="GridViewDatosDisponibleCompra" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosDisponibleCompra" GridLines="Vertical" Width="884px" 
                                    CaptionAlign="Top" Height="30px" DataKeyNames="idSelloutSaldoInicialDisponibleCompra" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField ButtonType="Image" CancelImageUrl="~/Images/Icons/undo.png" EditImageUrl="~/Images/Icons/pencil.png" ShowEditButton="True" UpdateImageUrl="~/Images/Icons/aceptar.png" >
                                        <ItemStyle Width="30px" />
                                        </asp:CommandField>
                                        <asp:BoundField DataField="idSelloutSaldoInicialDisponibleCompra" HeaderText="idSelloutSaldoInicialDisponibleCompra" SortExpression="idSelloutSaldoInicialDisponibleCompra" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:TemplateField HeaderText="Saldo Inicial Disponible para Distribuir">
                                            <ItemTemplate>
                                                      <asp:Label ID="LabelDisponibleCompra" runat="server" Text='<%# Eval("DisponibleCompra")%>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtDisponibleCompra" runat="server" Text='<%#Eval("DisponibleCompra")%>' Width="80px"></asp:TextBox>    
                                                <asp:FilteredTextBoxExtender ID="txtDisponibleCompra_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtDisponibleCompra" ValidChars=",.">
                                                </asp:FilteredTextBoxExtender>
                                            </EditItemTemplate>
                                        </asp:TemplateField>                                       
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel>  
                        </td>
                    </tr>
                </table>  
            </asp:Panel>  
            <input id="hideiddisponiblecompra" runat="server" type="hidden" /> 
            </ContentTemplate>
    </asp:UpdatePanel>       
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
            <asp:Panel ID="panelExpandSaldosInicialesCaminantes" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Saldos Iniciales de Sellout por Caminante
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelSaldosInicialesCaminantes" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="380px" Wrap="False">            
                <table style="width: 100%; height: 376px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaSaldosInicialesCaminantes" runat="server" Height="369px" 
                                Width="905px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosSaldosInicialesCaminantes" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosInicialesCaminantes" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idPersonal" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" >
                                    <Columns>
                                        <asp:CommandField ButtonType="Image" CancelImageUrl="~/Images/Icons/undo.png" EditImageUrl="~/Images/Icons/pencil.png" ShowEditButton="True" UpdateImageUrl="~/Images/Icons/aceptar.png" >
                                        <ItemStyle Width="30px" />
                                        </asp:CommandField>
                                        <asp:BoundField DataField="idPersonal" HeaderText="idPersonal" SortExpression="idPersonal" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" ReadOnly="True"/>
                                        <asp:TemplateField HeaderText="A Depositar">
                                            <ItemTemplate>
                                                      <asp:Label ID="LabelADepositar" runat="server" Text='<%# Eval("ADepositar")%>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtADepositar" runat="server" Text='<%#Eval("ADepositar")%>' Width="80px"></asp:TextBox>    
                                                <asp:FilteredTextBoxExtender ID="txtADepositar_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtADepositar" ValidChars="-,.">
                                                </asp:FilteredTextBoxExtender>
                                            </EditItemTemplate>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Saldo Distribuido">
                                            <ItemTemplate>
                                                      <asp:Label ID="LabelSaldoOk" runat="server" Text='<%# Eval("SaldoOk")%>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtSaldoOk" runat="server" Text='<%#Eval("SaldoOk")%>' Width="80px"></asp:TextBox>    
                                                <asp:FilteredTextBoxExtender ID="txtSaldoOk_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtSaldoOk" ValidChars=",.">
                                                </asp:FilteredTextBoxExtender>
                                            </EditItemTemplate>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Saldo Sin Distribuir">
                                            <ItemTemplate>
                                                     <asp:Label ID="LabelSinDistribuir" runat="server" Text='<%# Eval("SinDistribuir")%>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtSaldoSinDistribuir" runat="server" Text='<%#Eval("SinDistribuir")%>' Width="80px"></asp:TextBox>    
                                                <asp:FilteredTextBoxExtender ID="txtSaldoSinDistribuir_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers, Custom" TargetControlID="txtSaldoSinDistribuir" ValidChars=",.">
                                                </asp:FilteredTextBoxExtender> 
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <SelectedRowStyle cssclass="gridViewSelectedRow" />
                                    <HeaderStyle CssClass="gridviewHeader" />
                                </asp:GridView>
                              </asp:Panel>  
                        </td>
                    </tr>
                </table>  
            </asp:Panel>   
            <input id="hideidPersonal" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>       
    <br />
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosInicialesCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosDisponibleCompra" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>    
</asp:Content>
