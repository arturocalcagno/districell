<%@ Page Title="Usuarios Conectados" Language="C#" MasterPageFile="~/Site1.Master" %>

<script runat="server">
	private void Page_PreRender()
	{
		MembershipUserCollection allUsers = Membership.GetAllUsers();
		MembershipUserCollection filteredUsers = new MembershipUserCollection();
		bool isOnline = true;
		foreach (MembershipUser user in allUsers)
		{
			if (user.IsOnline == isOnline)
			{
				filteredUsers.Add(user);
			}
		}
		Users.DataSource = filteredUsers;
		Users.DataBind();
	}
</script>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <section class="usuarios conectados">

<!-- #include file="_nav.aspx -->


<table class="webparts">
<tr>
	<th>Usuarios Conectados</th>
</tr>
<tr>
<td class="details" >

<!-- #include file="_nav3.aspx -->

<br />
<asp:GridView runat="server" ID="Users" AutoGenerateColumns="false"
	CssClass="list" AlternatingRowStyle-CssClass="odd" GridLines="none"
	AllowSorting="true"
	>
<Columns>
	<asp:TemplateField>
		<HeaderTemplate>User Name</HeaderTemplate>
		<ItemTemplate>
		<a href="edit_user.aspx?username=<%# Eval("Usuario") %>"><%# Eval("Usuario") %></a>
		</ItemTemplate>
	</asp:TemplateField>
	<asp:BoundField DataField="email" HeaderText="Email" />
	<asp:BoundField DataField="comment" HeaderText="Comentarios" />
	<asp:BoundField DataField="creationdate" HeaderText="Fecha Creación" />
	<asp:BoundField DataField="lastlogindate" HeaderText="Fecha último acceso" />
	<asp:BoundField DataField="lastactivitydate" HeaderText="Fecha última actividad" />
	<asp:BoundField DataField="isapproved" HeaderText="Está Activo" />
	<asp:BoundField DataField="isonline" HeaderText="Está Activo" />
	<asp:BoundField DataField="islockedout" HeaderText="Está Bloqueado" />
</Columns>
</asp:GridView>


</td>

</tr></table>
</section>
</asp:Content>
