<%@ Page Title="Administración -> PSR" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="PSR.aspx.vb" Inherits="Districell.PSR" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
            <asp:Panel ID="PanelImportarPSR" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                   <table style="width: 100%;">
                        <tr>
                        <td class="auto-style28" style="text-align: center; width: 74px;" rowspan="2">
                            <asp:ImageButton ID="ImgBExportExcel" runat="server" Height="60px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar PSR a Excel" Width="60px" />
                        </td>
                            <td class="auto-style28" colspan="4" style="text-align: left; height: 21px; ">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Seleccione el archivo de PSR a Importar (.csv)"></asp:Label>
                            </td>
                    </tr>
                        <tr>
                            <td class="auto-style28" style="text-align: right; height: 47px; width: 214px;">
                                <asp:RadioButton ID="rbPuntosSIM" runat="server" AutoPostBack="True" CausesValidation="True" Checked="True" GroupName="Archivo" Text="PSR Agencia" ValidationGroup="Archivo" />                            
                                <asp:RadioButton ID="rbFrecuenciasPSR" runat="server" AutoPostBack="True" CausesValidation="True" GroupName="Archivo" Text="PSR Frecuencia" ValidationGroup="Archivo" Visible="False" />
                            </td>
                            <td style="width: 13px">
                                <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="20px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="500px" />
                            </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Subir Archivo PSR" Width="50px" />
                                &nbsp; </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="ImgBProcesar" runat="server" Enabled="False" Height="30px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Procesar Archivo" Width="30px" />
                            </td>
                        </tr>
                    <tr>
                        <td colspan="5">
                            <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    </table>
                </asp:Panel>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>        
            <asp:Panel ID="panelExpandPSR" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para ver los PSR
                                            <asp:Label ID="textLabelPSR" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1PSR" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelPSR" runat="server" BorderStyle="Groove" BorderWidth="1px" ScrollBars="Auto" Height="150px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                    <tr>
                    <td style="width: 28px">
                        <asp:ImageButton ID="ImgBTodos" runat="server" Height="20px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Seleccionar Todos" Width="20px" />
                    </td>
                        <td style="width: 32px">
                            <asp:ImageButton ID="ImgBNinguno" runat="server" Height="20px" ImageUrl="~/Images/Icons/cancelarChico.png" ToolTip="Destildar Selección" Width="20px" />
                        </td>
                        <td style="width: 54px">
                            <asp:Label ID="lblKeyword" runat="server" Text="Campo"></asp:Label>
                        </td>
                        <td style="width: 101px">
                            <asp:DropDownList ID="DropDownListCampos" runat="server" AppendDataBoundItems="True" Width="200px">
                                <asp:ListItem>Todos</asp:ListItem>
                                <asp:ListItem>Código PSR</asp:ListItem>
                                <asp:ListItem>Nombre PSR</asp:ListItem>
                                <asp:ListItem>Calle</asp:ListItem>
                                <asp:ListItem>Localidad</asp:ListItem>
                                <asp:ListItem>Provincia</asp:ListItem>
                                <asp:ListItem>Cód. Postal</asp:ListItem>
                                <asp:ListItem>Pop</asp:ListItem>
                                <asp:ListItem>Frecuencia</asp:ListItem>
                                <asp:ListItem>Rubro</asp:ListItem>
                                <asp:ListItem>Territorio</asp:ListItem>
                                <asp:ListItem>Visita</asp:ListItem>
                                <asp:ListItem>Caminante</asp:ListItem>
                                <asp:ListItem>Supervisor</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 17px; text-align: center;">                            
                        <asp:Label ID="Label8" runat="server" Text="="></asp:Label>
                        </td>
                        <td style="width: 163px">
                        <asp:TextBox ID="txtDato" runat="server" Width="150px"></asp:TextBox>
                        </td>
                        <td style="width: 33px">
                            <asp:ImageButton ID="ImgBConsulta" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Buscar" Width="20px" />
                        </td>
                        <td style="width: 97px; text-align: center;">
                            <asp:Label ID="Label9" runat="server" Text="Total PSR"></asp:Label>
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblTotalPSR" runat="server" Text="0"></asp:Label>
                        </td>
                        <td style="text-align: center; width: 80px;">
                            <asp:Label ID="Label10" runat="server" Text="Consulta"></asp:Label>
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblTotalConsulta" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                    </table>
                    <table style="width: 100%; height: 214px;">
                    <tr>
                    <td colspan="2">
                    <asp:Panel ID="PanelGrillaPSR" runat="server" Height="206px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" >
                    <asp:GridView ID="GridViewDatosPSR" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatosPSR" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idPSR" ShowHeaderWhenEmpty="True" >
                                        <Columns>
                                            <asp:BoundField DataField="idPSR" HeaderText="idPSR" InsertVisible="False" Visible="False" />
                                            <asp:TemplateField HeaderText="Sel.">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkPSR" runat="server" />
                                                    </ItemTemplate>
                                            </asp:TemplateField>                                          
                                            <asp:BoundField DataField="CodigoPSR" HeaderText="Código PSR" SortExpression="CodigoPSR" />
                                            <asp:BoundField DataField="NombrePSR" HeaderText="Nombre PSR" SortExpression="NombrePSR" />
                                            <asp:BoundField DataField="Calle" HeaderText="Calle" SortExpression="Calle" />
                                            <asp:BoundField DataField="Altura" HeaderText="Altura" SortExpression="Altura" />
                                            <asp:BoundField DataField="Localidad" HeaderText="Localidad" SortExpression="Localidad" />
                                            <asp:BoundField DataField="Provincia" HeaderText="Provincia" SortExpression="Provincia" />
                                            <asp:BoundField DataField="CodigoPostal" HeaderText="Cód.Postal" SortExpression="CodigoPostal" />
                                            <asp:BoundField DataField="Detalle" HeaderText="Detalle" SortExpression="Detalle" />
                                            <asp:BoundField DataField="Observacion" HeaderText="Observacion" SortExpression="Observacion" />
                                            <asp:BoundField DataField="FechaCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha Creación" SortExpression="FechaCreacion" />
                                            <asp:BoundField DataField="MaterialPop" HeaderText="Pop" SortExpression="MaterialPop" />
                                            <asp:BoundField DataField="Frecuencia" HeaderText="Frecuencia" SortExpression="Frecuencia" />
                                            <asp:BoundField DataField="Rubro" HeaderText="Rubro" SortExpression="Rubro" />
                                            <asp:BoundField DataField="Territorio" HeaderText="Territorio" SortExpression="Territorio" />
                                            <asp:BoundField DataField="Visita" HeaderText="Visita" SortExpression="Visita" />
                                            <asp:BoundField DataField="Caminante" HeaderText="Caminante" SortExpression="Caminante" />
                                            <asp:BoundField DataField="UltimaVisita" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ultima Visita" SortExpression="UltimaVisita" />
                                            <asp:BoundField DataField="SIMsEntregadas" HeaderText="SIMs Entregadas" SortExpression="SIMsEntregadas" />
                                            <asp:BoundField DataField="ProximaVisita" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Próxima Visita" SortExpression="ProximaVisita" />
                                            <asp:BoundField DataField="Supervisor" HeaderText="Supervisor" SortExpression="Supervisor" />
                                            <asp:BoundField DataField="ICB" HeaderText="ICB" SortExpression="ICB" />
                                            <asp:BoundField DataField="Stock" HeaderText="Stock" SortExpression="Stock" />
                                            <asp:BoundField DataField="Reponer" HeaderText="Reponer" SortExpression="Reponer" />
                                        </Columns>
                                        <SelectedRowStyle CSSCLASS="gridViewSelectedRow" />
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
            <asp:CollapsiblePanelExtender ID="PanelPSR_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelPSR" CollapseControlID="panelExpandPSR" 
                Collapsed="True" ExpandControlID="panelExpandPSR" 
                ExpandedSize="250" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1PSR" TextLabelID="textLabelCajas">
                        </asp:CollapsiblePanelExtender>
            <input id="hidepath" runat="server" type="hidden" />
            <input id="hideTotalPSR" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatosPSR" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>"
    SelectCommand="SELECT * FROM [Vista_PSRActivos] ORDER BY CodigoPSR DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
