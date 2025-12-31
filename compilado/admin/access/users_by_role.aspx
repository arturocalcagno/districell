<%@ Page Title="Usuarios por Rol" Language="C#" MasterPageFile="~/Site1.Master" %>

<script runat="server">
	private void Page_Init()
	{
		UserRoles.DataSource = Roles.GetAllRoles();
		UserRoles.DataBind();
	}
	
	private void Page_PreRender()
	{
		/*
		 * Dan Clem, 3/7/2007 and 4/27/2007.
		 * The logic here is necessitated by the limitations of the built-in object model.
		 * The Membership class does not provide a method to get users by role.
		 * The Roles class DOES provide a GetUsersInRole method, but it returns an array of UserName strings
		 * rather than a proper collection of MembershipUser objects.
		 * 
		 * This is my workaround.
		 * 
		 * Note to self: the two-collection approach is necessitated because you can't remove items from a collection
		 * while iterating through it: "Collection was modified; enumeration operation may not execute."
		 */
		
		MembershipUserCollection allUsers = Membership.GetAllUsers();
		MembershipUserCollection filteredUsers = new MembershipUserCollection();
		
		if (UserRoles.SelectedIndex > 0)
		{
			string[] usersInRole = Roles.GetUsersInRole(UserRoles.SelectedValue);
			foreach (MembershipUser user in allUsers)
			{
				foreach (string userInRole in usersInRole)
				{
					if (userInRole == user.UserName)
					{
						filteredUsers.Add(user);
						break; // Breaks out of the inner foreach loop to avoid unneeded checking.
					}
				}
			}
		}
		else
		{
			filteredUsers = allUsers;
		}
		Users.DataSource = filteredUsers;
		Users.DataBind();
	}
</script>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">
    <hgroup class="title">
        <h1><%: Page.Title %></h1>
    </hgroup>

    <section class="usuarios por rol">

<!-- #include file="_nav.aspx -->

<table class="webparts">
<tr>
	<th>Users by Role</th>
</tr>
<tr>
<td class="details" >

<!-- #include file="_nav3.aspx -->

Filtro de Rol:

<asp:DropDownList ID="UserRoles" runat="server" AppendDataBoundItems="true" AutoPostBack="true">
<asp:ListItem>Mostrar Todos</asp:ListItem>
</asp:DropDownList>


<br /><br />

<asp:GridView runat="server" ID="Users" AutoGenerateColumns="false"
	CssClass="list" AlternatingRowStyle-CssClass="odd" GridLines="none"
	AllowSorting="true"
	>
<Columns>
	<asp:TemplateField>
		<HeaderTemplate>User Name</HeaderTemplate>
		<ItemTemplate>
		<a href="edit_user.aspx?username=<%# Eval("UserName") %>"><%# Eval("UserName") %></a>
		</ItemTemplate>
	</asp:TemplateField>
	<asp:BoundField DataField="email" HeaderText="Email" />
	<asp:BoundField DataField="comment" HeaderText="Commentario" />
	<asp:BoundField DataField="creationdate" HeaderText="Fecha de Creación" />
	<asp:BoundField DataField="lastlogindate" HeaderText="Fecha último Acceso" />
	<asp:BoundField DataField="lastactivitydate" HeaderText="Fecha última Actividad" />
	<asp:BoundField DataField="isapproved" HeaderText="Está Activo" />
	<asp:BoundField DataField="isonline" HeaderText="Está Conectado" />
	<asp:BoundField DataField="islockedout" HeaderText="Está Bloqueado" />
</Columns>
</asp:GridView>

</td></tr></table>

</section>

</asp:Content>
