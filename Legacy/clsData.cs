using System;
using System.Data;
using System.Data.OleDb;

namespace ToyotaAxle
{
	/// <summary>
	/// Summary description for clsData.
	/// </summary>
	public class clsData
	{

		#region Constructors

		public clsData()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		#endregion

		#region Variables

		private static OleDbConnection _conn = null;

		#endregion

		#region Properties

		#endregion

		#region Utility Methods

		private static void CheckConnection()
		{
			if ( _conn == null ) 
			{
				string dbPath = System.Web.HttpContext.Current.Server.MapPath( System.Configuration.ConfigurationSettings.AppSettings["DBPath"] );
				string connStr = string.Format( 
					"Jet OLEDB:Global Partial Bulk Ops=2;Jet OLEDB:Registry Path=;Jet OLEDB:Database Locking Mode=1;Jet OLEDB:Database Password=;Data Source=\"{0}\";Password=;Jet OLEDB:Engine Type=5;Jet OLEDB:Global Bulk Transactions=1;Provider=\"Microsoft.Jet.OLEDB.4.0\";Jet OLEDB:System database=;Jet OLEDB:SFP=False;Extended Properties=;Mode=Share Deny None;Jet OLEDB:New Database Password=;Jet OLEDB:Create System Database=False;Jet OLEDB:Don't Copy Locale on Compact=False;Jet OLEDB:Compact Without Replica Repair=False;User ID=Admin;Jet OLEDB:Encrypt Database=False",
					dbPath );
				_conn = new OleDbConnection( connStr );
			}

			if ( _conn.State != ConnectionState.Open )
				_conn.Open();
		}

		private static DataTable GetDT(OleDbCommand comm)
		{
			CheckConnection();
			DataTable dt = new DataTable();

			try
			{

				comm.Connection = _conn;
				OleDbDataAdapter da = new OleDbDataAdapter( comm );
				da.Fill( dt );

				return dt;
			}
			catch ( Exception ex )
			{
				throw ex;
			}
		}

		private static int ExecSQL(string sql)
		{
			CheckConnection();

			try
			{
				OleDbCommand comm = new OleDbCommand( sql );
				comm.Connection = _conn;
				return comm.ExecuteNonQuery();
			}
			catch ( Exception ex )
			{
				throw ex;
			}
		}

		private static object GetScalar(string sql)
		{
			CheckConnection();

			try
			{
				OleDbCommand comm = new OleDbCommand( sql );
				comm.Connection = _conn;
				return comm.ExecuteScalar();
			}
			catch ( Exception ex )
			{
				throw ex;
			}
		}

		private static string CheckSQL(string val)
		{
			if ( val == string.Empty )
				return "NULL";
			else
				return "'" + val.Replace( "'", "''" ) + "'";
		}

		#endregion

		#region Select Methods

		public static DataTable Login(string userName, string password)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = string.Format(
				"SELECT * FROM [User] WHERE [UserName] = {0} and [Password] = {1}",
				CheckSQL( userName ),
				CheckSQL( password ) );

			return GetDT( comm );
		}

		public static DataTable GetModels(bool filter)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM ModelList";
			if ( filter )
				comm.CommandText += " WHERE AxleCount > 0";

			return GetDT( comm );
		}

		public static DataTable GetDiffSeries(bool filter)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM DiffSeriesList";
			if ( filter )
				comm.CommandText += " WHERE AxleCount > 0";

			return GetDT( comm );
		}

		public static DataTable GetAxleTypes(bool filter)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM AxleTypeList";
			if ( filter )
				comm.CommandText += " WHERE AxleCount > 0";

			return GetDT( comm );
		}

		public static DataTable GetStudPatterns(bool filter)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM StudPatternList";
			if ( filter )
				comm.CommandText += " WHERE AxleCount > 0";

			return GetDT( comm );
		}

		public static DataTable GetBrakeTypes(bool filter)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM BrakeTypeList";
			if ( filter )
				comm.CommandText += " WHERE AxleCount > 0";

			return GetDT( comm );
		}

		public static DataTable GetAxleDetails(int axleID)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM vwAxleDetails WHERE AxleID = " + axleID.ToString();

			return GetDT( comm );
		}

		public static DataTable GetAxlesAll()
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM vwAxleDetails";

			return GetDT( comm );
		}

		public static DataTable GetAxlesByModel(int modelID)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM vwAxleDetails WHERE ModelID = " + modelID.ToString();

			return GetDT( comm );
		}

		public static DataTable GetAxlesByDiffSeries(string seriesCode)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = string.Format( "SELECT * FROM vwAxleDetails WHERE AxleID IN( SELECT DISTINCT AxleID FROM AxleAxleCode WHERE LEFT(AxleCode,1) = '{0}')", seriesCode );

			return GetDT( comm );
		}

		public static DataTable GetAxlesByAxleType(int axleTypeID)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM vwAxleDetails WHERE AxleTypeID = " + axleTypeID.ToString();

			return GetDT( comm );
		}

		public static DataTable GetAxlesByStudPattern(int studPatternID)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.Text;
			comm.CommandText = "SELECT * FROM vwAxleDetails WHERE StudPatternID = " + studPatternID.ToString();

			return GetDT( comm );
		}

		public static DataTable GetAxleCodeDetails(int axleID)
		{
			OleDbCommand comm = new OleDbCommand();
			comm.CommandType = CommandType.StoredProcedure;
			comm.CommandText = "AxleCodeDetails";
			comm.Parameters.Add( "@AxleID", axleID );

			return GetDT( comm );
		}

		#endregion

		#region Update Methods

		public static bool EditAxle(
			int axleID,
			int modelID,
			string modelCode,
			string[] axleCodes,
			int axleTypeID,
			int studPatternID,
			int axleWidth,
			int brakeTypeID,
			string caliperInfo,
			string comments)
		{
			string sql = string.Empty;
			bool result = true;
			int newAxleID = -1;

			if ( axleID == -1 )
			{
				sql = "INSERT INTO Axle ( ModelID, ModelCode, AxleTypeID, StudPatternID, Width, BrakeTypeID, CaliperInfo, Comments, CreatedBy )";
				sql += " VALUES ";
				sql += string.Format( 
					"( {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7} )",
					modelID,
					CheckSQL( modelCode ),
					axleTypeID,
					studPatternID,
					axleWidth,
					brakeTypeID,
					CheckSQL( caliperInfo ),
					CheckSQL( comments ),
					clsSession.UserID );

				result = result && ( ExecSQL( sql ) > 0 );
				if ( result )
				{
					object retVal = GetScalar( "SELECT @@IDENTITY" );
					if ( retVal == null )
						result = false;
					else
						newAxleID = Convert.ToInt32( retVal );
				}
			}
			else
			{
				sql = string.Format(
					"UPDATE Axle SET ModelID = {0}, ModelCode = {1}, AxleTypeID = {2}, StudPatternID = {3}, Width = {4}, BrakeTypeID = {5}, CaliperInfo = {6}, Comments = {7}, UpdatedBy = {8}, UpdatedDate = NOW() WHERE AxleID = {9}",
					modelID,
					CheckSQL( modelCode ),
					axleTypeID,
					studPatternID,
					axleWidth,
					brakeTypeID,
					CheckSQL( caliperInfo ),
					CheckSQL( comments ),
					clsSession.UserID,
					axleID );

					result = result && ( ExecSQL( sql ) > 0 );
					newAxleID = axleID;
			}

			if ( result && newAxleID > -1 )
			{
				sql = "DELETE FROM AxleAxleCode WHERE AxleID = " + newAxleID;
				ExecSQL( sql );

				foreach ( string ac in axleCodes )
				{
					sql = string.Format( 
						"INSERT INTO AxleAxleCode ( AxleID, AxleCode ) VALUES ( {0}, {1} )",
						newAxleID,
						CheckSQL( ac.Trim() ) );
					result = result && ( ExecSQL( sql ) > 0 );
				}
			}

			return result;
		}

		#endregion

	}
}
