using System;
using System.Web;

namespace ToyotaAxle
{
	/// <summary>
	/// Summary description for clsSession.
	/// </summary>
	public class clsSession
	{
		public clsSession()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		public static int UserID
		{
			get
			{
				if ( HttpContext.Current.Session["UserID"] == null )
					return -1;
				else
					return (int)HttpContext.Current.Session["UserID"];
			}
			set
			{
				HttpContext.Current.Session["UserID"] = value;
			}
		}

		public static string UserName
		{
			get
			{
				if ( HttpContext.Current.Session["UserName"] == null )
					return string.Empty;
				else
					return (string)HttpContext.Current.Session["UserName"];
			}
			set
			{
				HttpContext.Current.Session["UserName"] = value;
			}
		}

		public static int LoginAttempts
		{
			get
			{
				if ( HttpContext.Current.Session["LoginAttempts"] == null )
					return 0;
				else
					return (int)HttpContext.Current.Session["LoginAttempts"];
			}
			set
			{
				HttpContext.Current.Session["LoginAttempts"] = value;
			}
		}
	}
}
