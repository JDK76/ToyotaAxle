<%@ Page language="c#" Codebehind="EditAxle.aspx.cs" AutoEventWireup="false" Inherits="ToyotaAxle.EditAxle" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>EditAxle</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body>
		<form id="Form1" method="post" runat="server">
			<h1 align="center">Add/Edit axle details</h1>
			<table cellpadding="3" cellspacing="0" border="0" width="100%">
				<tr>
					<td width="120">Axle ID</td>
					<td><asp:Label id="lblAxleID" Runat="server"></asp:Label></td>
				</tr>
				<tr>
					<td>Model</td>
					<td><asp:DropDownList ID="ddlModel" Runat="server"></asp:DropDownList></td>
				</tr>
				<tr>
					<td>Model Code</td>
					<td><asp:TextBox ID="txtModelCode" Runat="server" MaxLength="6" Width="60"></asp:TextBox></td>
				</tr>
				<tr>
					<td>Axle Code(s)</td>
					<td><asp:TextBox ID="txtAxleCodes" Runat="server" Width="400"></asp:TextBox></td>
				</tr>
				<tr>
					<td>Axle Type</td>
					<td><asp:DropDownList ID="ddlAxleType" Runat="server"></asp:DropDownList></td>
				</tr>
				<tr>
					<td>Stud Pattern</td>
					<td><asp:DropDownList ID="ddlStudPattern" Runat="server"></asp:DropDownList></td>
				</tr>
				<tr>
					<td>Axle Width</td>
					<td><asp:TextBox ID="txtWidth" Runat="server" MaxLength="4" Width="40"></asp:TextBox>&nbsp;(mm)</td>
				</tr>
				<tr>
					<td>Brakes</td>
					<td><asp:DropDownList ID="ddlBrakeType" Runat="server"></asp:DropDownList></td>
				</tr>
				<tr>
					<td>Calipers</td>
					<td><asp:TextBox ID="txtCaliperInfo" Runat="server" Width="100%"></asp:TextBox></td>
				</tr>
				<tr>
					<td valign="top">Comments</td>
					<td>
						<asp:TextBox ID="txtComments" Runat="server" Width="100%" TextMode="MultiLine" Rows="6"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td valign="top">Update History</td>
					<td>
						<asp:Label ID="lblUpdated" Runat="server"></asp:Label>
					</td>
				</tr>
				<tr>
					<td colspan="2">&nbsp;</td>
				</tr>
				<tr>
					<td>&nbsp;</td>
					<td>
						<asp:Button id="btnSave" Runat="server" Text="Save Changes"></asp:Button>&nbsp;
						<asp:Button ID="btnCancel" Runat="server" Text="Cancel Changes"></asp:Button>
					</td>
				</tr>
			</table>
		</form>
	</body>
</HTML>
