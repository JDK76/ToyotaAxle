<%@ Page language="c#" Codebehind="AxleList.aspx.cs" AutoEventWireup="false" Inherits="ToyotaAxle.AxleList" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 

<html>
  <head>
    <title>Axles</title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name=vs_defaultClientScript content="JavaScript">
    <meta name=vs_targetSchema content="http://schemas.microsoft.com/intellisense/ie5">
    <LINK href="Style.css" type="text/css" rel="stylesheet">
  </head>
  <body>
	
    <form id="Form1" method="post" runat="server">
		<h2 align="center">Axle List</h2>
		<p align="center"><asp:Label ID="lblStatus" Runat="server"></asp:Label></p>
		<asp:Repeater ID="rptAxles" Runat="server" Visible="False">
			<HeaderTemplate>
				<table width="100%" cellpadding="3" cellspacing="0" border="0">
					<tr class="TableHeader">
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Model</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Axle Type</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Diff Details</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Stud Pattern</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Width</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid">Brakes</td>
						<td style="BORDER-LEFT: black 1px solid; BORDER-TOP: black 1px solid; BORDER-BOTTOM: black 1px solid; BORDER-RIGHT: black 1px solid">Edit</td>
					</tr>
			</HeaderTemplate>
			<ItemTemplate>
					<tr id="trItems" runat="server" valign="top">
						<td><asp:Label ID="lblModel" Runat="server"></asp:Label></td>
						<td><asp:Label ID="lblAxleType" Runat="server"></asp:Label></td>
						<td><asp:Label ID="lblDiffDetails" Runat="server"></asp:Label></td>
						<td><asp:Label ID="lblStudPattern" Runat="server"></asp:Label></td>
						<td><asp:Label ID="lblWidth" Runat="server"></asp:Label></td>
						<td><asp:Label ID="lblBrakes" Runat="server"></asp:Label></td>
						<td><asp:HyperLink ID="lnkEdit" Runat="server">Edit</asp:HyperLink></td>
					</tr>
					<tr id="trComments" runat="server" Visible="False">
						<td colspan="8"><strong>Comments: </strong><asp:Label ID="lblComments" Runat="server"></asp:Label></td>
					</tr>
			</ItemTemplate>
			<FooterTemplate>
				</table>
			</FooterTemplate>
		</asp:Repeater>
		<p align="center"><input type="button" value="Create new..." style="FONT-SIZE: xx-small" onclick="javascript:window.navigate('EditAxle.aspx?AxleID=-1');"></p>
		<p align="center"><a href="Search.aspx">Return to main search page</a></p>
     </form>
	
  </body>
</html>
