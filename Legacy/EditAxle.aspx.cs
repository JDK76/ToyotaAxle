using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ToyotaAxle
{
	/// <summary>
	/// Summary description for EditAxle.
	/// </summary>
	public class EditAxle : System.Web.UI.Page
	{

		#region Variables

		protected System.Web.UI.WebControls.Label lblAxleID;
		protected System.Web.UI.WebControls.DropDownList ddlModel;
		protected System.Web.UI.WebControls.TextBox txtModelCode;
		protected System.Web.UI.WebControls.DropDownList ddlAxleSeries;
		protected System.Web.UI.WebControls.DropDownList ddlDiffCentreType;
		protected System.Web.UI.WebControls.DropDownList ddlAxleType;
		protected System.Web.UI.WebControls.DropDownList ddlStudPattern;
		protected System.Web.UI.WebControls.TextBox txtWidth;
		protected System.Web.UI.WebControls.DropDownList ddlBrakeType;
		protected System.Web.UI.WebControls.TextBox txtCaliperInfo;
		protected System.Web.UI.WebControls.TextBox txtComments;
		protected System.Web.UI.WebControls.Label lblUpdated;
		protected System.Web.UI.WebControls.Button btnSave;
		protected System.Web.UI.WebControls.TextBox txtAxleCodes;
		protected System.Web.UI.WebControls.Button btnCancel;

		#endregion

		#region Properties

		private int AxleID
		{
			get
			{
				if ( Request.QueryString["AxleID"] == null )
					return -1;
				else
					return int.Parse( Request.QueryString["AxleID"] );
			}
		}

		#endregion
	
		#region Event Handlers

		private void Page_Load(object sender, System.EventArgs e)
		{
			Login.CheckLogin();

			if ( !Page.IsPostBack )
			{
				RefreshLists();

				if ( AxleID == -1 ) 
					lblAxleID.Text = "<font color=\"red\">NEW</font>";
				else
					RefreshForm( AxleID );
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Response.Redirect( "Search.aspx" );
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if ( Page.IsValid ) SaveChanges( AxleID );
		}

		#endregion

		#region Methods

		private void RefreshLists()
		{
			// Axle Types
			ddlAxleType.DataSource = clsData.GetAxleTypes( false );
			ddlAxleType.DataValueField = "AxleTypeID";
			ddlAxleType.DataTextField = "AxleTypeDesc";
			ddlAxleType.DataBind();

			// Brake Types
			ddlBrakeType.DataSource = clsData.GetBrakeTypes( false );
			ddlBrakeType.DataValueField = "BrakeTypeID";
			ddlBrakeType.DataTextField = "BrakeTypeDesc";
			ddlBrakeType.DataBind();

			// Models
			ddlModel.DataSource = clsData.GetModels( false );
			ddlModel.DataValueField = "ModelID";
			ddlModel.DataTextField = "ModelDesc";
			ddlModel.DataBind();

			// Stud Patterns
			ddlStudPattern.DataSource = clsData.GetStudPatterns( false );
			ddlStudPattern.DataValueField = "PatternID";
			ddlStudPattern.DataTextField = "PatternDesc";
			ddlStudPattern.DataBind();
		}

		private void RefreshForm(int axleID)
		{
			DataTable dtAxle = clsData.GetAxleDetails( axleID );
			if ( dtAxle == null || dtAxle.Rows.Count == 0 )
			{
				lblAxleID.Text = string.Format( "<font color=\"red\">Could not find details for Axle ID {0}!</font>", axleID );
				btnSave.Enabled = false;
				return;
			}

			DataRow drRow = dtAxle.Rows[0];
			lblAxleID.Text = drRow["AxleID"].ToString();
			SelectDropdown( ddlModel, drRow["ModelID"] );
			txtModelCode.Text = drRow["ModelCode"].ToString();
			txtAxleCodes.Text = GetAxleCodes( axleID );
			SelectDropdown( ddlAxleType, drRow["AxleTypeID"] );
			SelectDropdown( ddlStudPattern, drRow["StudPatternID"] );
			txtWidth.Text = drRow["Width"].ToString();
			SelectDropdown( ddlBrakeType, drRow["BrakeTypeID"] );
			if ( !Convert.IsDBNull( drRow["CaliperInfo"] ) )
				txtCaliperInfo.Text = drRow["CaliperInfo"].ToString();
			if ( !Convert.IsDBNull( drRow["Comments"] ) )
				txtComments.Text = drRow["Comments"].ToString();

			lblUpdated.Text = string.Format( 
				"Created by {0} on {1}",
				drRow["CreatedBy"],
				drRow["CreatedDate"] );

			if ( !Convert.IsDBNull( drRow["UpdatedBy"] ) )
			{
				lblUpdated.Text += string.Format( 
					"<BR>Last updated by {0} on {1}",
					drRow["UpdatedBy"],
					drRow["UpdatedDate"] );
			}
		}

		private void SaveChanges(int axleID)
		{
			bool result = clsData.EditAxle(
				axleID,
				int.Parse( ddlModel.SelectedValue ),
				txtModelCode.Text,
				GetAxleCodeArray(),
				int.Parse( ddlAxleType.SelectedValue ),
				int.Parse( ddlStudPattern.SelectedValue ),
				int.Parse( txtWidth.Text ),
				int.Parse( ddlBrakeType.SelectedValue ),
				txtCaliperInfo.Text,
				txtComments.Text );

			if ( !result )
			{
				Response.Write( "There was an error saving the record!" );
				Response.End();
			}
			else
			{
				Response.Redirect( "AxleList.aspx" );
			}
		}

		private string GetAxleCodes(int axleID)
		{
			DataTable dt = clsData.GetAxleCodeDetails( axleID );
			if ( dt == null || dt.Rows.Count == 0 ) return string.Empty;

			string retVal = string.Empty;
			for ( int i=0; i<dt.Rows.Count; i++ )
			{
				if ( i > 0 ) retVal += ", ";
				retVal += dt.Rows[i]["AxleCode"].ToString();
			}

			return retVal;
		}

		private string[] GetAxleCodeArray()
		{
			if ( txtAxleCodes.Text.Trim() == string.Empty ) return new string[0];

			return txtAxleCodes.Text.Split( ",".ToCharArray() );
		}

		private void SelectDropdown(DropDownList ddl, object selectedValue)
		{
			ddl.SelectedIndex = -1;
			if ( selectedValue == null || Convert.IsDBNull( selectedValue ) ) return;

			ListItem li = ddl.Items.FindByValue( selectedValue.ToString() );
			if ( li != null ) li.Selected = true;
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
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion

	}
}
