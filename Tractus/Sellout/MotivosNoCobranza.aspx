<%@ Page Title="Parámetros -> Motivos No Cobranza" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteSellout.Master" CodeBehind="MotivosNoCobranza.aspx.vb" Inherits="Districell.MotivosNoCobranza" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <asp:UpdatePanel ID="UpdatePanelMotivosNoCobranza" runat="server">
        <ContentTemplate>
        <asp:Panel ID="panelExpandMotivosNoCobranza" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="auto-style47" style="height: 24px">Motivos No Cobranza
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>    
        <asp:Panel ID="PanelMotivosNoCobranza" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1px" 
                Height="320px" Wrap="False">
                
            <asp:Label ID="lblKeyword" runat="server" Text="Motivo de No Cobranza a buscar "></asp:Label>
            <asp:TextBox ID="txtBuscarMotivosNoCobranza" runat="server" Width="150px"></asp:TextBox>
            &nbsp;<asp:ImageButton ID="ImgBBuscarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
            &nbsp;<asp:ImageButton ID="ImgBTodosMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/todos.png" ToolTip="Todos" Width="20px" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Total Consulta "></asp:Label>
            <asp:TextBox ID="txtTotalConsultaMotivosNoCobranza" runat="server" Width="60px" 
                  Enabled="False"></asp:TextBox>
            
            <br />
                <table style="width: 100%; height: 228px;">
                    <tr>
                        <td class="auto-style19">
                            <asp:Panel ID="PanelGrillaMotivosNoCobranza" runat="server" Height="213px" 
                                Width="896px" Wrap="False" BorderStyle="Groove" 
                                BorderWidth="1px" ScrollBars="Vertical">
                                <asp:GridView ID="GridViewDatosMotivosNoCobranza" runat="server" AutoGenerateColumns="False" cssclass="gridView"
                                    DataSourceID="SqlDataSourceDatosMotivosNoCobranza" GridLines="Vertical" 
                                    PageSize="6" Width="884px" 
                                    CaptionAlign="Top" Height="68px" DataKeyNames="idMotivoSelloutNoCobranza" 
                                    EnablePersistedSelection="True" EnableSortingAndPagingCallbacks="True" 
                                    ShowHeaderWhenEmpty="True" HorizontalAlign="Left" AllowSorting="True" >
                                    <Columns>
                                        <asp:CommandField SelectText="Sel" ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/Images/Icons/aceptar.png" />
                                        <asp:BoundField DataField="idMotivoSelloutNoCobranza" HeaderText="idMotivoSelloutNoCobranza" SortExpression="idMotivoSelloutNoCobranza" 
                                            Visible="False" InsertVisible="False" ReadOnly="True" />
                                        <asp:BoundField DataField="Motivo" HeaderText="Motivo No Cobranza" SortExpression="Motivo" />
                                        <asp:BoundField DataField="Editable" HeaderText="Editable" SortExpression="Editable" />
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
            <asp:Panel ID="PanelControles" runat="server" Width="900px" BorderWidth="0px">
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style32" style="width: 170px">
                            <asp:ImageButton ID="ImgBAgregarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/agregar.png" ToolTip="Agregar" Width="20px" />
                            &nbsp;<asp:ImageButton ID="ImgBCancelarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/close_mini.png" ToolTip="Cancelar" Width="20px" Enabled="False" />  
                            &nbsp;<asp:ImageButton ID="ImgBGuardarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/guardarChico.png" ToolTip="Guardar" Width="20px" Enabled="False" />              
                            &nbsp;<asp:ImageButton ID="ImgBModificarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/pencil.png" ToolTip="Modificar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBBorrarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/borrar.png" ToolTip="Borrar" Width="20px" Enabled="False" />
                            &nbsp;<asp:ImageButton ID="ImgBEliminarMotivosNoCobranza" runat="server" Height="20px" ImageUrl="~/Images/Icons/menos.png" OnClientClick="return confirm('¿Está seguro que desea eliminar el Motivo de No Cobranza seleccionado?')" ToolTip="Eliminar" Width="20px" Enabled="False" />
                        </td>
                        <td>
                            <asp:Label ID="labelMessageMotivosNoCobranza" runat="server" ForeColor="Red" style="font-weight: 700"></asp:Label>
                        </td>
                    </tr>
                </table>                              
            </asp:Panel>
            <asp:Panel ID="PanelABMMotivosNoCobranza" runat="server" BorderStyle="Groove" BorderWidth="1px" Enabled="False" Width="900px">           
                <table style="width: 100%;">
                    <tr>
                        <td class="auto-style30">
                            <asp:Label ID="Label1" runat="server" Text="Motivos No Cobranza"></asp:Label>
                        </td>
                        <td class="auto-style25">
                            <asp:TextBox ID="txtMotivosNoCobranza" runat="server" Width="450px"></asp:TextBox>
                        </td>
                    </tr>                  
                </table>
            </asp:Panel>
            </asp:Panel> 
            <input id="hideidMotivosNoCobranza" runat="server" type="hidden" />
            <input id="hidemodificarMotivosNoCobranza" runat="server" type="hidden" />
            </ContentTemplate>
            </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosMotivosNoCobranza" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [MotivosSelloutNoCobranza] ORDER BY Motivo"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
