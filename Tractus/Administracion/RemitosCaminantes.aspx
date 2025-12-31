<%@ Page Title="Operaciones -> Remitos Caminantes" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="RemitosCaminantes.aspx.vb" Inherits="Districell.RemitosCaminantes" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelRemitosCaminantes" runat="server">
        <ContentTemplate>
        <asp:Panel ID="panelExpandRemitosCaminantes" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47" style="height: 24px">Remitos Caminantes
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelRemitosCaminantes" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="147px" Wrap="False">
            <asp:Panel ID="PanelEncabezadoRemito" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            NSE</td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtNSE" runat="server" AutoPostBack="True" Width="160px" OnTextChanged="txtNSE_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNSE_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtNSE">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Lote"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtRemitoBusqueda" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            &nbsp;</td>
                        <td class="auto-style25">
                            &nbsp;</td>
                        <td class="auto-style25">
                            <asp:ImageButton ID="ImgBBuscar" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td class="auto-style25">
                            &nbsp;</td>
                        <td class="auto-style25">
                            &nbsp;</td>
                        <td class="auto-style25">
                            &nbsp;</td>
                    </tr>                  
                </table>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="labelMessageResultado" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>
                </asp:Panel>     
                <table style="width: 100%; height: 90px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaRemitosCaminantes" runat="server" Height="80px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical" Enabled="True">
                                <asp:GridView ID="GridViewDatosRemitosCaminantes" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosRemitosCaminantes" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="55px" DataKeyNames="idRemitoCaminante" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField ButtonType="Image" CancelImageUrl="~/Images/Icons/undo.png" EditImageUrl="~/Images/Icons/pencil.png" ShowEditButton="True" UpdateImageUrl="~/Images/Icons/aceptar.png" >
                                        <ItemStyle Width="30px" />
                                        </asp:CommandField>
                                        <asp:BoundField DataField="idRemitoCaminante" HeaderText="idRemitoCaminante" SortExpression="idRemitoCaminante" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:TemplateField HeaderText="Caminante" SortExpression="idPersonal">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="idPersonal" Text='<%# Eval("Caminante")%>' Width="200px"/>                                            
                                                        </ItemTemplate>
                                                        <EditItemTemplate>                                                            
                                                            <asp:DropDownList ID="DropDownListCaminantesRemito" runat="server" DataSourceID="SqlDataSourceDatosCaminantesRemito" DataTextField="Caminante" DataValueField="idPersonal" SelectedValue='<%# Bind("idPersonal")%>' Width="250px" AppendDataBoundItems="true">
                                                            </asp:DropDownList> 
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                        <asp:BoundField DataField="FechaRtoCaminante" HeaderText="Fecha" SortExpression="FechaRtoCaminante" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True"/> 
                                        <asp:BoundField DataField="RemitoCaminante" HeaderText="Lote" SortExpression="RemitoCaminante" ReadOnly="True"/>                                            
                                        <asp:BoundField DataField="Caja" HeaderText="Caja" SortExpression="Caja" ReadOnly="True"/>
                                        <asp:BoundField DataField="PrimerNSE" HeaderText="PrimerNSE" SortExpression="PrimerNSE" ReadOnly="True"/>   
                                        <asp:BoundField DataField="UltimoNSE" HeaderText="UltimoNSE" SortExpression="UltimoNSE" ReadOnly="True"/>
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
            <input id="hideidCaminanteRemito" runat="server" type="hidden" />
            <input id="hideidCaja" runat="server" type="hidden" />
            <input id="hideidRemitoCaminante" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesBusqueda" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Caminantes] ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosRemitosCaminantes" runat="server" 
         ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantesRemito" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Caminantes] ORDER BY Apellido DESC"></asp:SqlDataSource>
</asp:Content>
