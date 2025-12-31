<%@ Page Title="Operaciones -> Etiquetas" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteAdministracion.Master" CodeBehind="Etiquetas.aspx.vb" Inherits="Districell.Etiquetas" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
    <script type="text/javascript">
        function fnLoadNewWindow(strUrl) {
            window.open('/Administracion/etiquetas.pdf');
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanelEncabezado" runat="server">
        <ContentTemplate>
<asp:Panel ID="PanelEtiquetas" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1px" 
                Height="111px" Wrap="False">
<table style="width: 100%;">
                    <tr>
                        <td>
                            
                            <asp:Label ID="labelMessageEtiquetas" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                            
                        </td>
                    </tr>
</table>
<table style="width: 100%;">
                    <tr>
                        <td style="width: 103px">
                            <asp:Label ID="Label17" runat="server" Text="Primer NSE Caja"></asp:Label>
                        </td>
                        <td style="width: 175px">
                            <asp:TextBox ID="TxtPrimerNSE" runat="server" AutoPostBack="True" Width="160px" OnTextChanged="TxtPrimerNSE_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="TxtPrimerNSE_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="TxtPrimerNSE">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <td style="width: 106px">
                            <asp:Label ID="Label18" runat="server" Text="Último NSE Caja"></asp:Label>
                        </td>
                        <td style="width: 170px">
                            <asp:TextBox ID="txtUltimoNSE" runat="server" Enabled="False" Width="160px"></asp:TextBox>
                        </td>
                        <td style="width: 66px">
                            <asp:Label ID="Label19" runat="server" Text="N° Caja"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtNSECaja" runat="server" AutoPostBack="True" Enabled="False" Width="160px"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNSECaja_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtNSECaja">
                            </asp:FilteredTextBoxExtender>
                        </td>
                    </tr>
                </table>
    <asp:Panel ID="PanelReimprimir" runat="server">
    <asp:Panel ID="PanelCajas" runat="server" Enabled="False">
                <table style="width: 100%; height: 28px;">
                    <tr>
                        <td style="width: 103px">
                            <asp:Label ID="Label12" runat="server" Text="Producto"></asp:Label>
                        </td>
                        <td style="width: 175px">
                            <asp:TextBox ID="txtProducto" runat="server" Width="140px"></asp:TextBox>
                        </td>
                        <td style="width: 106px">
                            <asp:Label ID="Label13" runat="server" Text="Cant. SIMs"></asp:Label>
                        </td>
                        <td style="width: 170px">
                            <asp:TextBox ID="txtUnidadLogistica" runat="server" Width="50px"></asp:TextBox>
                        </td>
                        <td style="width: 66px">
                            <asp:Label ID="Label14" runat="server" Text="Activación"></asp:Label>
                        </td>
                        <td>
                         <asp:TextBox ID="txtFechaActivacion" runat="server" AutoPostBack="True" Height="15px" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaActivacion_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" TargetControlID="txtFechaActivacion">
                            </asp:CalendarExtender>
                        </td>
                    </tr>
                </table>
                </asp:Panel>
    <table style="width: 100%;">
        <tr>
            <td style="width: 103px">
                <asp:Label ID="Label20" runat="server" Text="Primer N°Lote"></asp:Label>
            </td>
            <td style="width: 70px">
                <asp:TextBox ID="txtPrimerRemitoLetras" runat="server" Width="50px" OnTextChanged="TxtPrimerRemito_TextChanged" AutoPostBack="True"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="txtPrimerRemitoLetras_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="UppercaseLetters" TargetControlID="txtPrimerRemitoLetras" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ" >
                            </asp:FilteredTextBoxExtender>
            </td>
            <td style="width: 8px">
                <asp:Label ID="Label24" runat="server" Text="-"></asp:Label>
            </td>
            <td style="width: 89px">
                <asp:TextBox ID="txtPrimerRemito" runat="server" Width="70px" OnTextChanged="TxtPrimerRemito_TextChanged" AutoPostBack="True"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="txtPrimerRemito_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtPrimerRemito" >
                </asp:FilteredTextBoxExtender>
            </td>
            <td style="width: 106px">
                <asp:Label ID="Label21" runat="server" Text="Agrupamiento"></asp:Label>
            </td>
            <td style="width: 169px">
                <asp:TextBox ID="txtAgrupamiento" runat="server" Width="50px">4</asp:TextBox>
                <asp:FilteredTextBoxExtender ID="txtAgrupamiento_FilteredTextBoxExtender1" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtAgrupamiento">
                </asp:FilteredTextBoxExtender>
                <asp:RequiredFieldValidator ID="RFV_txtAgrupamiento" runat="server" ControlToValidate="txtAgrupamiento" ErrorMessage="*" Font-Bold="True" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
                &nbsp;<asp:RangeValidator ID="RV_txtAgrupamiento" runat="server" ControlToValidate="txtAgrupamiento" ErrorMessage="<=100" Font-Bold="True" ForeColor="Red" MaximumValue="100" MinimumValue="1" Type="Integer"></asp:RangeValidator>
            </td>
            <td style="width: 67px">
                <asp:Label ID="Label22" runat="server" Text="Caminante"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="DropDownListCaminantes" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="SqlDataSourceDatosCaminantes" DataTextField="Caminante" DataValueField="idPersonal" Width="150px">
                                <asp:ListItem>Seleccionar</asp:ListItem>
                            </asp:DropDownList>
            </td>
        </tr>       
    </table>
    </asp:Panel>
</asp:Panel>
<asp:Panel ID="PanelInformeEtiquetas" runat="server" Width="900px" BorderStyle="Groove" BorderWidth="1">                
            <table style="width: 100%;">
                        <tr>
                            <td style="width: 108px">
                                <asp:Label ID="Label23" runat="server" Text="Incluir Activación"></asp:Label>
                            </td>
                            <td style="width: 82px">
                                <asp:RadioButton ID="rbIncluirFechasSI" runat="server" Checked="True" GroupName="IncluirFechas" Text="SI" ValidationGroup="IncluirFechas" />
                                <asp:RadioButton ID="rbIncluirFechasNO" runat="server" GroupName="IncluirFechas" Text="NO" ValidationGroup="IncluirFechas" />
                            </td>
                            <td>
                                <asp:Button ID="CmdGenerarEtiquetas" runat="server" cssclass="button" Enabled="False" Height="30px" OnClientClick="this.disabled=true" Text="Generar Etiquetas" UseSubmitBehavior="false" Width="300px" />
                                <asp:Button ID="CmdGenerarEtiquetasNew" runat="server" cssclass="button" Enabled="False" Height="30px" OnClientClick="this.disabled=true" Text="Generar Etiquetas Nuevas" UseSubmitBehavior="false" Width="300px" />
                            </td>
                            <td>
                                <asp:ImageButton ID="ImgBPDF" runat="server" Height="30px" ImageUrl="~/Images/Icons/Acrobat.png" Width="30px" Enabled="False" />
                            </td>
                            <td>
                                <asp:ImageButton ID="ImgBNuevasEtiquetas" runat="server" Height="30px" ImageUrl="~/Images/Icons/anular_habilitar.png" ToolTip="Nuevas Etiquetas" Width="30px" />
                            </td>
                        </tr>
                    </table>
</asp:Panel>
            <input id="hideidCaminante" runat="server" type="hidden" />
            <input id="hideprimerNSE" runat="server" type="hidden" />
            <input id="hideunidadlogistica" runat="server" type="hidden" />
            <input id="hideidRemitoCaminante" runat="server" type="hidden" />
            <input id="hideidCaja" runat="server" type="hidden" />
            <input id="hideExiste" runat="server" type="hidden" />
        </ContentTemplate>
    </asp:UpdatePanel>   
    <asp:UpdatePanel ID="UpdatePanelEtiquetas" runat="server">
        <ContentTemplate>                      
            <asp:Panel ID="PanelReport" runat="server" ScrollBars="Auto" Height="300" HorizontalAlign="NotSet" BorderStyle="Groove" BorderWidth="1px" Width="900px">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                        Height="300px" ShowBackButton="False" ShowFindControls="False" ShowRefreshButton="False"
                        ShowWaitControlCancelLink="False" ShowZoomControl="False" WaitMessageFont-Names="Verdana"
                        WaitMessageFont-Size="14pt" 
                        CssClass="aspNetDisabled" 
                        Width="900px" KeepSessionAlive="True" ShowPageNavigationControls="True" Enabled="False" EnableTheming="True" ExportContentDisposition="AlwaysInline">
                                        
                                    <LocalReport EnableExternalImages="True">
                                    </LocalReport>
                                        
                                    </rsweb:ReportViewer>
                </asp:Panel>   
        </ContentTemplate>
    </asp:UpdatePanel>  
    <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource> 
    <asp:SqlDataSource ID="SqlDataSourceDatosCaminantes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>" 
        SelectCommand="SELECT * FROM [Vista_Caminantes] ORDER BY Apellido DESC"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceDatosCajasRemito" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
