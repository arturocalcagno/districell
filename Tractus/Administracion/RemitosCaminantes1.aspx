<%@ Page Title="Operaciones -> Remitos Caminantes" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="RemitosCaminantes1.aspx.vb" Inherits="Districell.RemitosCaminantes1" %>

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
                Height="355px" Wrap="False">
            <asp:Panel ID="PanelEncabezadoRemito" runat="server">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label16" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaBusqueda" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaBusqueda_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaBusqueda">
                            </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label8" runat="server" Text="Remito"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtRemitoBusqueda" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label10" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="DropDownListCaminantesBusqueda" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListCaminantesBusqueda" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesBusqueda" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="auto-style25">
                            <asp:ImageButton ID="ImgBBuscar" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td class="auto-style25">
                            <asp:ImageButton ID="ImgBUltimoMes" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Último mes" Width="20px" />
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label4" runat="server" Text="Total "></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtTotalConsulta" runat="server" Width="60px" Enabled="False"></asp:TextBox>
                        </td>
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
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaRemitosCaminantes" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosRemitosCaminantes" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosRemitosCaminantes" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="RemitoCaminante" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="FechaRtoCaminante" HeaderText="Fecha" SortExpression="FechaRtoCaminante" DataFormatString="{0:dd/MM/yyyy}" /> 
                                        <asp:BoundField DataField="RemitoCaminante" HeaderText="Remito" SortExpression="RemitoCaminante" />   
                                        <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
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
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px" Enabled="False">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px; height: 28px;">
                            <asp:ImageButton ID="ImgBModificarRemitoCaminante" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarRemitoCaminante" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarRemitoCaminante" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                        </td>
                        <td style="height: 28px">
                            <asp:Label ID="labelMessageRemitosCaminantes" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>               
            </asp:Panel>
            <asp:Panel ID="PanelABMRemitosCaminantes" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Fecha"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtFechaRemitoCaminante" runat="server" AutoPostBack="True" Height="15px" Width="80px" Enabled="False"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaBusqueda">
                            </asp:CalendarExtender>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label2" runat="server" Text="Remito"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtRemitoCaminante" runat="server" Width="150px" Enabled="False"></asp:TextBox>
                        </td>
                        <td class="auto-style25">
                            <asp:Label ID="Label3" runat="server" Text="Caminante"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="DropDownListCaminantesRemito" PromptText=""></asp:ListSearchExtender>
                            <asp:DropDownList ID="DropDownListCaminantesRemito" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantesRemito" DataTextField="Caminante" DataValueField="idPersonal" Width="250px">
                                <asp:ListItem>Todos</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            </asp:Panel> 
            <input id="hideidCaminanteBusqueda" runat="server" type="hidden" />
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideidCaminanteRemito" runat="server" type="hidden" />
            <input id="hideRemitoCaminante" runat="server" type="hidden" />
            <input id="hideidRemitoCaminante" runat="server" type="hidden" />
            <input id="hidemodificar" runat="server" type="hidden" />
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
