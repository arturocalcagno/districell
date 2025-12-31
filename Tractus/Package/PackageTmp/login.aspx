<%@ Page Title="Ingresar" Language="C#" MasterPageFile="~/Site.Master" %>
<script runat="server">
	private void Page_Load()
	{
		Login1.Focus();
	}

    protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
    {

    }
</script>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <section class="ingresar">

	<asp:Login ID="Login1" runat="server" BackColor="#FFFFCC" BorderColor="#666666" 
        BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="10pt" 
        OnAuthenticate="Login1_Authenticate" >
		<TitleTextStyle BackColor="#4444AA" Font-Bold="True" ForeColor="#FFFFFF" />
	</asp:Login>
	
</section>

</asp:Content>

