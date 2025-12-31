<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/Site1.Master" %>
<%@ Register TagPrefix="dc" TagName="alphalinks" Src="~/_controls/alphalinks.ascx" %>

<script runat="server">
	private void Page_PreRender()
	{
		if (Alphalinks.Letter == "All")
		{
			Users.DataSource = Membership.GetAllUsers();
		}
		else
		{
			Users.DataSource = Membership.FindUsersByName(Alphalinks.Letter + "%");
		}
		Users.DataBind();
	}
</script>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <section class="usuarios">

<!-- #include file="_nav.aspx -->

<table class="webparts">
<tr>
	<th>Usuario por Nombre</th>
</tr>
<tr>
<td class="details" >

<!-- #include file="_nav3.aspx -->


User Name filter:&nbsp;&nbsp;&nbsp;
<dc:alphalinks runat="server" ID="Alphalinks" />

<br /><br />

<asp:GridView runat="server" ID="Users" AutoGenerateColumns="false"
	CssClass="list" AlternatingRowStyle-CssClass="odd" GridLines="none"
	>
<Columns>
	<asp:TemplateField>
		<HeaderTemplate>User Name</HeaderTemplate>
		<ItemTemplate>
		<a href="edit_user.aspx?username=<%# Eval("UserName") %>"><%# Eval("UserName") %></a>
		</ItemTemplate>
	</asp:TemplateField>
	<asp:BoundField DataField="email" HeaderText="Email" />
	<asp:BoundField DataField="comment" HeaderText="Comentarios" />
	<asp:BoundField DataField="creationdate" HeaderText="Fecha Creación" />
	<asp:BoundField DataField="lastlogindate" HeaderText="Fecha último acceso" />
	<asp:BoundField DataField="lastactivitydate" HeaderText="Fecha última actividad" />
	<asp:BoundField DataField="isapproved" HeaderText="Está Activo" />
	<asp:BoundField DataField="isonline" HeaderText="Está Conectado" />
	<asp:BoundField DataField="islockedout" HeaderText="Está Desconectado" />
</Columns>
</asp:GridView>

</td>

</tr></table>

</section>

</asp:Content>
