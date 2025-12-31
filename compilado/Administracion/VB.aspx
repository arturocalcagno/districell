<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="VB.aspx.vb" Inherits="Districell.VB" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>GridView Export</title>
</head>
<body>
       <form id="form2" runat="server">
           <asp:ScriptManager runat="server" EnableScriptGlobalization="True" EnablePageMethods="True"></asp:ScriptManager>
            <asp:Panel ID="PanelPSR" runat="server">
      <asp:GridView ID="GridView1" runat="server" 
            AutoGenerateColumns = "false" Font-Names = "Arial" 
            Font-Size = "11pt" AlternatingRowStyle-BackColor = "#C2D69B"  
            HeaderStyle-BackColor = "green" AllowPaging = "true"  
            OnPageIndexChanging = "OnPaging" >
           <Columns>
            <asp:BoundField DataField="idPSR" HeaderText="idPSR" InsertVisible="False" Visible="False" />                                          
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
                                            <asp:BoundField DataField="Supervisor" HeaderText="Supervisor" SortExpression="Supervisor" />
           </Columns> 
        </asp:GridView>
       </asp:Panel>
        <br />
        <asp:Button ID="btnExportWord" runat="server" Text="ExportToWord" OnClick="btnExportWord_Click" />
        &nbsp;
        <asp:Button ID="btnExportExcel" runat="server" Text="ExportToExcel" OnClick="btnExportExcel_Click" />
        &nbsp;
        <asp:Button ID="btnExportPDF" runat="server" Text="ExportToPDF" OnClick="btnExportPDF_Click" />
         &nbsp;
        <asp:Button ID="Button1" runat="server" Text="ExportToCSV" OnClick="btnExportCSV_Click" />
    </form>
</body>
</html>
