<%@ Page Title="Operaciones -> Liquidaciones" Language="vb" EnableEventValidation ="false" AutoEventWireup="false" MasterPageFile="~/SiteGestion.Master" CodeBehind="LiquidacionesOld.aspx.vb" Inherits="Districell.LiquidacionesOld" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>
            <asp:Panel ID="PanelImportarLiquidaciones" runat="server" Width="911px" BorderStyle="Groove" BorderWidth="1">
                   <table style="width: 100%;">
                        <tr>
                            <td class="auto-style28" style="text-align: right; height: 47px; ">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Seleccione el archivo de Liquidaciones a Importar (.csv)"></asp:Label>
                            </td>
                            <td class="auto-style28" style="text-align: right; height: 47px; ">
                                <asp:AsyncFileUpload ID="AFUploader" runat="server" Height="20px" style="margin-left: 0px" UploaderStyle="Modern" UploadingBackColor="#CCFFFF" Width="430px" />
                            </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="IBProcesarArchivo" runat="server" EnableTheming="True" Height="40px" ImageUrl="~/Images/findHosting.png" ToolTip="Subir Archivo Liquidaciones" Width="50px" />
                                &nbsp; </td>
                            <td class="auto-style20" style="height: 47px">
                                <asp:ImageButton ID="ImgBProcesar" runat="server" Enabled="False" Height="30px" ImageUrl="~/Images/Icons/aceptar.png" ToolTip="Procesar Archivo" Width="30px" />
                            </td>
                        </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="labelMessageResultado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    </table>
                </asp:Panel>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>        
            <asp:Panel ID="panelExpandLiquidaciones" runat="server" Width="911px" CssClass="panel">
                                <table style="width: 100%">
                                    <tr>
                                        <td align="left" class="auto-style47">Clic aquí para buscar las Liquidaciones
                                            <asp:Label ID="textLabelLiquidaciones" runat="server" />
                                        </td>
                                        <td align="right" class="auto-style41" width="10px">
                                            <asp:Image ID="Image1Liquidaciones" runat="server" 
                                                ImageUrl="~/Images/downarrow2.png" />
                                        </td>
                                    </tr>
                                </table>
                        </asp:Panel>            
                <asp:Panel ID="PanelLiquidaciones" runat="server" BorderStyle="Groove" BorderWidth="1px" Height="329px" Width="911px" Wrap="False">                   
                    <table style="width: 100%;">
                    <tr>
                        <td style="width: 36px">
                            <asp:Label ID="Label13" runat="server" Text="Año"></asp:Label>
                        </td>
                        <td style="width: 102px">
                            <asp:DropDownList ID="DropDownListAnioLiquidaciones" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td style="width: 35px">
                            <asp:Label ID="Label14" runat="server" Text="Mes"></asp:Label>
                        </td>
                        <td style="width: 130px">
                            <asp:DropDownList ID="DropDownListMesLiquidaciones" runat="server" Width="120px">
                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                <asp:ListItem Value="9">Septiembre</asp:ListItem>
                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 26px">
                            <asp:ImageButton ID="ImgBBuscarLiquidaciones" runat="server" Height="20px" ImageUrl="~/Images/Icons/buscar.png" ToolTip="Seleccionar SIMs Recargadas" Width="20px" />
                        </td>
                        <td style="text-align: center; width: 41px;">
                            <asp:ImageButton ID="ImgBExportExcel" runat="server" Height="25px" ImageUrl="~/Images/Icons/excel.png" ToolTip="Exportar Liquidaciones a Excel" Width="25px" />
                        </td>
                        <td style="text-align: center">
                            <asp:Label ID="lblLiquidaciones" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
                    <table style="width: 100%; height: 290px;">
                    <tr>
                    <td colspan="2">
                    <asp:Panel ID="PanelGrillaLiquidaciones" runat="server" Height="270px" 
                                                    Width="896px" ScrollBars="Auto" Wrap="False" BorderStyle="Groove" 
                                                    BorderWidth="1px" Visible="False" >
                    <asp:GridView ID="GridViewDatosLiquidaciones" runat="server" AutoGenerateColumns="False" cssclass="gridView" 
                                       DataSourceID="SqlDataSourceDatos" GridLines="Vertical" Height="34px" Width="851px" DataKeyNames="idLiquidacionDetalle" ShowHeaderWhenEmpty="True" AllowSorting="True" >
                                        <Columns>
                                            <asp:BoundField DataField="idLiquidacionDetalle" HeaderText="idLiquidacionDetalle" InsertVisible="False" Visible="False" />                                         
                                            <asp:BoundField DataField="Liquidacion" HeaderText="Liquidación" SortExpression="Liquidacion" />
                                            <asp:BoundField DataField="FechaDesde" HeaderText="FechaDesde" SortExpression="FechaDesde" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="FechaHasta" HeaderText="FechaHasta" SortExpression="FechaHasta" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="id_sds" HeaderText="id_sds" SortExpression="id_sds" />
                                            <asp:BoundField DataField="NIM" HeaderText="NIM" SortExpression="NIM" />
                                            <asp:BoundField DataField="sds_parte1" HeaderText="sds_parte1" SortExpression="sds_parte1" />
                                            <asp:BoundField DataField="sds_parte2" HeaderText="sds_parte2" SortExpression="sds_parte2" />
                                            <asp:BoundField DataField="nro_cuenta" HeaderText="nro_cuenta" SortExpression="nro_cuenta" />
                                            <asp:BoundField DataField="preId_fec_activacion" HeaderText="preId_fec_activacion" SortExpression="preId_fec_activacion" />
                                            <asp:BoundField DataField="preId_item" HeaderText="preId_item" SortExpression="preId_item" />
                                            <asp:BoundField DataField="id_concepto" HeaderText="id_concepto" SortExpression="id_concepto" />
                                            <asp:BoundField DataField="con_descrip" HeaderText="con_descrip" SortExpression="con_descrip" />
                                            <asp:BoundField DataField="sds_fec_venta" HeaderText="sds_fec_venta" SortExpression="sds_fec_venta" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:BoundField DataField="id_cliente" HeaderText="id_cliente" SortExpression="id_cliente" />
                                            <asp:BoundField DataField="cli_ape" HeaderText="cli_ape" SortExpression="cli_ape" />
                                            <asp:BoundField DataField="cli_nom" HeaderText="cli_nom" SortExpression="cli_nom" />
                                            <asp:BoundField DataField="id_promocion_liquidacion" HeaderText="id_promocion_liquidacion" SortExpression="id_promocion_liquidacion" />
                                            <asp:BoundField DataField="id_abono_liquidacion" HeaderText="id_abono_liquidacion" SortExpression="id_abono_liquidacion" />
                                            <asp:BoundField DataField="id_promocion_sds" HeaderText="id_promocion_sds" SortExpression="id_promocion_sds" />
                                            <asp:BoundField DataField="id_abono_sds" HeaderText="id_abono_sds" SortExpression="id_abono_sds" />
                                            <asp:BoundField DataField="id_promocion_interna_sds" HeaderText="id_promocion_interna_sds" SortExpression="id_promocion_interna_sds" />
                                            <asp:BoundField DataField="id_vendedor" HeaderText="id_vendedor" SortExpression="id_vendedor" />
                                            <asp:BoundField DataField="vend_ape" HeaderText="vend_ape" SortExpression="vend_ape" />
                                            <asp:BoundField DataField="vend_nom" HeaderText="vend_nom" SortExpression="vend_nom" />
                                            <asp:BoundField DataField="cod_vendedor" HeaderText="cod_vendedor" SortExpression="cod_vendedor" />
                                            <asp:BoundField DataField="id_estado_activacion" HeaderText="id_estado_activacion" SortExpression="id_estado_activacion" />
                                            <asp:BoundField DataField="estado_activacion" HeaderText="estado_activacion" SortExpression="estado_activacion" />
                                            <asp:BoundField DataField="preId_penalizacion" HeaderText="preId_penalizacion" SortExpression="preId_penalizacion" />
                                            <asp:BoundField DataField="preId_importe_neto" HeaderText="preId_importe_neto" SortExpression="preId_importe_neto" />
                                            <asp:BoundField DataField="cantidad" HeaderText="cantidad" SortExpression="cantidad" />
                                            <asp:BoundField DataField="cod_sucursal" HeaderText="cod_sucursal" SortExpression="cod_sucursal" />
                                            <asp:BoundField DataField="cod_punto_venta" HeaderText="cod_punto_venta" SortExpression="cod_punto_venta" />
                                            <asp:BoundField DataField="cod_estado_legajo" HeaderText="cod_estado_legajo" SortExpression="cod_estado_legajo" />
                                            <asp:BoundField DataField="preliquidacion_proveedor_codigo" HeaderText="preliquidacion_proveedor_codigo" SortExpression="preliquidacion_proveedor_codigo" />
                                            <asp:BoundField DataField="preliquidacion_proveedor_descrip" HeaderText="preliquidacion_proveedor_descrip" SortExpression="preliquidacion_proveedor_descrip" />
                                            <asp:BoundField DataField="ns_equipo" HeaderText="ns_equipo" SortExpression="ns_equipo" />
                                            <asp:BoundField DataField="ns_simm" HeaderText="ns_simm" SortExpression="ns_simm" />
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
            <asp:CollapsiblePanelExtender ID="PanelLiquidaciones_CollapsiblePanelExtender" runat="server" Enabled="True" 
                TargetControlID="PanelLiquidaciones" CollapseControlID="panelExpandLiquidaciones" 
                Collapsed="True" ExpandControlID="panelExpandLiquidaciones" 
                ExpandedSize="450" BehaviorID="cpe" CollapsedImage="~/Images/downarrow2_m.png" 
                CollapsedSize="0" CollapsedText="(Abrir...)" 
                ExpandedImage="~/Images/uparrow2_m.png" ExpandedText="(Cerrar...)" 
                ImageControlID="Image1Liquidaciones" TextLabelID="textLabelLiquidaciones">
                        </asp:CollapsiblePanelExtender>
            <input id="hidepath" runat="server" type="hidden" />
            <input id="hideTotalLiquidaciones" runat="server" type="hidden" />
            </ContentTemplate>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SqlDataSourceDatos" runat="server" 
         ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</asp:Content>
