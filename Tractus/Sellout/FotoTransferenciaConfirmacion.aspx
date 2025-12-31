<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="FotoTransferenciaConfirmacion.aspx.vb" Inherits="Districell.FotoTransferenciaConfirmacion" %>

<!DOCTYPE html>
<html>
<head>
    <title>Imagen Transferencia Confirmada</title>

    <style type="text/css">
        .txt {
            font-family: 'Open Sans', sans-serif;
	        font-size: medium;
	        color: #4F4F4F;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

       <%-- <div class="txt">    
            <p>Fecha: <asp:Label ID="lblFecha" runat="server"></asp:Label> - Carga: <asp:Label ID="lblCarga" runat="server"></asp:Label> - Boca: <asp:Label ID="lblBoca" runat="server"></asp:Label> - Remito: <asp:Label ID="lblRemito" runat="server"></asp:Label></p>
            <p>AN 8: <asp:Label ID="lblCliente" runat="server"></asp:Label> - Raz.Social: <asp:Label ID="lblRazSocial" runat="server"></asp:Label></p>
            <p>Domicilio: <asp:Label ID="lblDomicilio" runat="server"></asp:Label></p>
        </div>--%>
        <asp:Image ID="imgTransferencia" runat="server" Height="600px" Width="550px" ImageUrl="~/Images/Icons/chofer.png" />
    </form>
</body>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</html>