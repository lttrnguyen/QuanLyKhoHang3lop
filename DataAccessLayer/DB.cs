using System;
using System.Data.SqlClient;

namespace DataAccessLayer
{
	public class DB
	{
		private string connectionString = "Data Source=P1M2\\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";
		public SqlConnection Connection { get; private set; }

		public DB()
		{
			Connection = new SqlConnection(connectionString);
		}
		public SqlConnection GetConnection()
		{
			return new SqlConnection(connectionString);
		}
		public void OpenConnection()
		{
			if (Connection.State == System.Data.ConnectionState.Closed)
				Connection.Open();
		}

		public void CloseConnection()
		{
			if (Connection.State == System.Data.ConnectionState.Open)
				Connection.Close();
		}
	}
}
