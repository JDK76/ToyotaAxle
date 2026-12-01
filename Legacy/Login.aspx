<%@ Page language="c#" Codebehind="Login.aspx.cs" AutoEventWireup="false" Inherits="ToyotaAxle.Login" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Login</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body>
		<form id="Form1" method="post" runat="server">
			<p style="FONT-WEIGHT: bold">You must log in to access restricted areas</p>
			<table cellpadding="3" cellspacing="0" border="0">
				<tr>
					<td>Username:</td>
					<td><asp:TextBox ID="txtUserName" Runat="server" Width="200"></asp:TextBox></td>
				</tr>
				<tr>
					<td>Password:</td>
					<td><asp:TextBox ID="txtPassword" Runat="server" Width="200" TextMode="Password"></asp:TextBox></td>
				</tr>
				<tr>
					<td colspan="2" align="right"><asp:Button ID="btnLogin" Runat="server" Text="Log in"></asp:Button></td>
				</tr>
			</table>
			<p><asp:Label ID="lblStatus" Runat="server" EnableViewState="False" ForeColor="red"></asp:Label></p>
		</form>
	</body>
</HTML>
