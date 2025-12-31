<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="FotoDeposito.aspx.vb" Inherits="Districell.FotoDeposito" %>

<!DOCTYPE html>
<html>
<head>
    <title>Ticket Depósito</title>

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

        <div class="txt">    
            <p>Fecha: <asp:Label ID="lblFecha" runat="server"></asp:Label> - Caminante: <asp:Label ID="lblCaminante" runat="server"></asp:Label></p>
            <p>Banco: <asp:Label ID="lblBanco" runat="server"></asp:Label> - Transacción: <asp:Label ID="lblTransaccion" runat="server"></asp:Label> - Monto $ <asp:Label ID="lblMonto" runat="server"></asp:Label></p>
        </div>
        <asp:Image ID="imgDeposito" runat="server" Height="600px" Width="550px" ImageUrl="~/Images/Icons/chofer.png" />
    </form>
</body>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</html>