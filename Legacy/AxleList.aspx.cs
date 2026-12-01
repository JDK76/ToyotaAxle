using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace ToyotaAxle
{
	/// <summary>
	/// Summary description for Axles.
	/// </summary>
	public class AxleList : System.Web.UI.Page
	{

		#region Variables

		protected System.Web.UI.WebControls.Label lblStatus;
		protected System.Web.UI.WebControls.Repeater rptAxles;

		#endregion

		#region Properties

		private int ModelID
		{
			get
			{
				if ( Request.QueryString["ModelID"] == null )
					return 0;
				else
					return int.Parse( Request.QueryString["ModelID"] );
			}
		}

		private string SeriesCode
		{
			get
			{
				if ( Request.QueryString["SeriesCode"] == null )
					return string.Empty;
				else
					return Request.QueryString["SeriesCode"];
			}
		}

		private int AxleTypeID
		{
			get
			{
				if ( Request.QueryString["AxleTypeID"] == null )
					return 0;
				else
					return int.Parse( Request.QueryString["AxleTypeID"] );
			}
		}

		private int PatternID
		{
			get
			{
				if ( Request.QueryString["PatternID"] == null )
					return 0;
				else
					return int.Parse( Request.QueryString["PatternID"] );
			}
		}

		#endregion

		#region Event Handlers

		private void Page_Load(object sender, System.EventArgs e)
		{
			if ( !Page.IsPostBack )
				RefreshGrid();
		}

		private void rptAxles_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if ( e.Item.ItemType == ListItemType.Item ||
				e.Item.ItemType == ListItemType.AlternatingItem )
				BindRow( e );
		}

		#endregion

		#region Methods

		private void RefreshGrid()
		{
			DataTable dtAxles = new DataTable();

			if ( ModelID > 0 )						// Filter by model
				dtAxles = clsData.GetAxlesByModel( ModelID );
			else if ( SeriesCode != string.Empty )	// Filter by diff series
				dtAxles = clsData.GetAxlesByDiffSeries( SeriesCode );
			else if ( AxleTypeID > 0 )				// Filter by axle type
				dtAxles = clsData.GetAxlesByAxleType( AxleTypeID );
			else if ( PatternID > 0 )				// Filter by stud pattern
				dtAxles = clsData.GetAxlesByStudPattern( PatternID );
			else									// No filter
				dtAxles = clsData.GetAxlesAll();

			if ( dtAxles == null || dtAxles.Rows.Count == 0 )
			{
				lblStatus.Text = "No records found for the current filter. <a href=\"AxleList.aspx\">Click here</a> to show the complete list.";
				rptAxles.Visible = false;
			}
			else
			{
				lblStatus.Text = string.Format( "Found {0} records", dtAxles.Rows.Count );
				rptAxles.Visible = true;
				rptAxles.DataSource = dtAxles.Rows;
				rptAxles.DataBind();
			}
		}

		private void BindRow(RepeaterItemEventArgs e)
		{
			// Get data item
			if ( e.Item.DataItem == null ) return;
			DataRow drRow = (DataRow)e.Item.DataItem;

			// Get control reference
			Label lblModel = (Label)e.Item.FindControl( "lblModel" );
			Label lblAxleType = (Label)e.Item.FindControl( "lblAxleType" );
			Label lblDiffDetails = (Label)e.Item.FindControl( "lblDiffDetails" );
			Label lblStudPattern = (Label)e.Item.FindControl( "lblStudPattern" );
			Label lblWidth = (Label)e.Item.FindControl( "lblWidth" );
			Label lblBrakes = (Label)e.Item.FindControl( "lblBrakes" );
			HyperLink lnkEdit = (HyperLink)e.Item.FindControl( "lnkEdit" );
			Label lblComments = (Label)e.Item.FindControl( "lblComments" );
			HtmlTableRow trItems = (HtmlTableRow)e.Item.FindControl( "trItems" );
			HtmlTableRow trComments = (HtmlTableRow)e.Item.FindControl( "trComments" );

			// Set control properties
			lblModel.Text = drRow["ModelDesc"].ToString() + " - " + drRow["ModelCode"];
			lblAxleType.Text = drRow["AxleTypeDesc"].ToString();
			lblDiffDetails.Text = GetAxleDetails( (int)drRow["AxleID"] );
			lblStudPattern.Text = drRow["PatternDesc"].ToString();
			if ( (Int16)drRow["AxleTypeID"] != 1 )
				lblWidth.Text = "N/A";
			else if ( (Int16)drRow["Width"] == 0 )
				lblWidth.Text = "unknown";
			else
				lblWidth.Text = drRow["Width"].ToString() + "mm";
			lblBrakes.Text = drRow["BrakeTypeDesc"].ToString();
			if ( !Convert.IsDBNull( drRow["CaliperInfo"] ) )
				lblBrakes.Text += ", " + drRow["CaliperInfo"].ToString();
			lnkEdit.NavigateUrl = "EditAxle.aspx?AxleID=" + drRow["AxleID"].ToString();
			if ( !Convert.IsDBNull( drRow["Comments"] ) )
			{
				trComments.Visible = true;
				lblComments.Text = drRow["Comments"].ToString();
			}

			if ( e.Item.ItemIndex % 2 == 0 )
			{
				trItems.Attributes["class"] = "TableItem";
				trComments.Attributes["class"] = "TableItem";
			}
			else
			{
				trItems.Attributes["class"] = "TableItemAlt";
				trComments.Attributes["class"] = "TableItemAlt";
			}
		}

		private string GetAxleDetails(int axleID)
		{
			string retVal = string.Empty;
			DataTable dt = clsData.GetAxleCodeDetails( axleID );

			if ( dt != null )
			{
				foreach ( DataRow drRow in dt.Rows )
				{
					retVal += string.Format( 
						"{0}: {1} {2}, {3}:1, {4} pinions, {5}<BR>",
						drRow["AxleCode"],
						drRow["CWDiameter"],
						drRow["Units"],
						drRow["Ratio"],
						drRow["PinionCount"],
						drRow["LSDTypeDesc"] );
				}
			}

			return retVal;
		}

		#endregion

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
			this.Load += new System.EventHandler(this.Page_Load);
			this.rptAxles.ItemDataBound += new RepeaterItemEventHandler(rptAxles_ItemDataBound);
		}
		#endregion

	}
}
