<%@ Page language="c#" Codebehind="Search.aspx.cs" AutoEventWireup="false" Inherits="ToyotaAxle.Search" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Search</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	    <LINK href="Style.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body>
		<form id="Form1" method="post" runat="server">
			<h2 align="center">Main Search Page</h1>
			<table cellpadding="3" cellspacing="0" border="0" align="center">
				<tr>
					<td colspan="4" align="center">
						<a href="AxleList.aspx">Show all</a>
					</td>
				</tr>
				<tr><td>&nbsp;</td></tr>
				<tr valign="top">
					<td>
						<asp:DataGrid id="grdModels" runat="server" AutoGenerateColumns="False">
							<Columns>
								<asp:HyperLinkColumn DataNavigateUrlField="ModelID" DataTextField="ModelDesc" DataNavigateUrlFormatString="AxleList.aspx?ModelID={0}"
									HeaderText="Model Name"></asp:HyperLinkColumn>
								<asp:BoundColumn DataField="AxleCount" HeaderText=""></asp:BoundColumn>
							</Columns>
							<HeaderStyle CssClass="TableHeader"></HeaderStyle>
							<ItemStyle CssClass="TableItem"></ItemStyle>
							<AlternatingItemStyle CssClass="TableItemAlt"></AlternatingItemStyle>
						</asp:DataGrid>
					</td>
					<td>
						<asp:DataGrid id="grdSeries" runat="server" AutoGenerateColumns="False">
							<Columns>
								<asp:HyperLinkColumn DataNavigateUrlField="SeriesCode" DataTextField="SeriesDesc" DataNavigateUrlFormatString="AxleList.aspx?SeriesCode={0}"
									HeaderText="Diff Series"></asp:HyperLinkColumn>
								<asp:BoundColumn DataField="AxleCount" HeaderText=""></asp:BoundColumn>
							</Columns>
							<HeaderStyle CssClass="TableHeader"></HeaderStyle>
							<ItemStyle CssClass="TableItem"></ItemStyle>
							<AlternatingItemStyle CssClass="TableItemAlt"></AlternatingItemStyle>
						</asp:DataGrid>
					</td>
					<td>
						<asp:DataGrid id="grdAxleType" runat="server" AutoGenerateColumns="False">
							<Columns>
								<asp:HyperLinkColumn DataNavigateUrlField="AxleTypeID" DataTextField="AxleTypeDesc" DataNavigateUrlFormatString="AxleList.aspx?AxleTypeID={0}"
									HeaderText="Axle Type"></asp:HyperLinkColumn>
								<asp:BoundColumn DataField="AxleCount" HeaderText=""></asp:BoundColumn>
							</Columns>
							<HeaderStyle CssClass="TableHeader"></HeaderStyle>
							<ItemStyle CssClass="TableItem"></ItemStyle>
							<AlternatingItemStyle CssClass="TableItemAlt"></AlternatingItemStyle>
						</asp:DataGrid>
					</td>
					<td>
						<asp:DataGrid id="grdStudPattern" runat="server" AutoGenerateColumns="False">
							<Columns>
								<asp:HyperLinkColumn DataNavigateUrlField="PatternID" DataTextField="PatternDesc" DataNavigateUrlFormatString="AxleList.aspx?PatternID={0}"
									HeaderText="Stud Pattern"></asp:HyperLinkColumn>
								<asp:BoundColumn DataField="AxleCount" HeaderText=""></asp:BoundColumn>
							</Columns>
							<HeaderStyle CssClass="TableHeader"></HeaderStyle>
							<ItemStyle CssClass="TableItem"></ItemStyle>
							<AlternatingItemStyle CssClass="TableItemAlt"></AlternatingItemStyle>
						</asp:DataGrid>
					</td>
				</tr>
			</table>
		</form>
	</body>
</HTML>
