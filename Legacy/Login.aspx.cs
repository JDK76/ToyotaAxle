using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ToyotaAxle
{
	/// <summary>
	/// Summary description for Login.
	/// </summary>
	public class Login : System.Web.UI.Page
	{

		#region Event Handlers

		protected System.Web.UI.WebControls.TextBox txtUserName;
		protected System.Web.UI.WebControls.TextBox txtPassword;
		protected System.Web.UI.WebControls.Label lblStatus;
		protected System.Web.UI.WebControls.Button btnLogin;

		#endregion

		#region Properties

		private string ReturnURL
		{
			get
			{
				if ( Request.QueryString["ReturnURL"] == null )
					return "Search.aspx";
				else
					return Server.UrlDecode( Request.QueryString["ReturnURL"] );
			}
		}

		#endregion
	
		#region Event Handlers

		private void Page_Load(object sender, System.EventArgs e)
		{
			if ( clsSession.LoginAttempts > 5 )
			{
				Response.Write( "<H1 align=\"center\">Maximum login attempts exceeded</H1>" );
				Response.End();
			}
		}

		private void btnLogin_Click(object sender, System.EventArgs e)
		{
			DataTable dt = clsData.Login( txtUserName.Text, txtPassword.Text );

			if ( dt == null || dt.Rows.Count == 0 )
			{
				lblStatus.Text = "Username and/or password incorrect.  Please try again.";
				clsSession.LoginAttempts++;
			}
			else
			{
				clsSession.UserID = (int)dt.Rows[0]["UserID"];
				clsSession.UserName = (string)dt.Rows[0]["UserName"];
				Response.Redirect( ReturnURL );
			}
		}

		#endregion

		#region Methods

		public static void CheckLogin()
		{
			if ( clsSession.UserID == -1 )
			{
				string url = HttpContext.Current.Server.UrlEncode( HttpContext.Current.Request.RawUrl );
				HttpContext.Current.Response.Redirect( "Login.aspx?ReturnURL=" + url );
			}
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
			this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion

	}
}
