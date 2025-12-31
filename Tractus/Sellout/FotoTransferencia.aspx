<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="FotoTransferencia.aspx.vb" Inherits="Districell.FotoTransferencia" %>

<!DOCTYPE html>
<html>
<head>
    <title>Imagen Transferencia</title>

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
        <asp:Image ID="imgTransferencia" runat="server" Width="550px" Height="600px" Style="border:1px solid red;" ImageUrl="~/Images/Icons/chofer.png"/>
    </form>
</body>
    <asp:SqlDataSource ID="SqlDataSourceSeleccion" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SQLConnection %>">
    </asp:SqlDataSource>
</html>