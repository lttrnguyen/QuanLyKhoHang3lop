using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
	public class DALdanhmuc
	{
		private DB db = new DB();

		public DataTable SearchDanhMuc(string keyword)
		{
			DataTable dt = new DataTable();
			string query = @"SELECT * FROM tblDanhMuc 
	                         WHERE MaDanhMuc LIKE @keyword 
	                         OR TenDanhMuc LIKE @keyword";

			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

				db.Connection.Open();
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					dt.Load(reader);
				}
				db.Connection.Close();
			}

			return dt;
		}

		public bool CheckDanhMucExists(string MaDanhMuc)
		{
			string query = "SELECT TenDanhMuc FROM dbo.tblDanhMuc WHERE MaDanhMuc=@MaDanhMuc";
			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaDanhMuc", MaDanhMuc);

			db.Connection.Open();
			var objreturn = cmd.ExecuteScalar();
			db.Connection.Close();
			return objreturn != null;
		}

		public int CreateDanhMuc(DTOdanhmuc danhMuc)
		{
			int result;

			string Command = "INSERT INTO tblDanhMuc(MaDanhMuc, TenDanhMuc) VALUES(@MaDanhMuc, @TenDanhMuc)";
			SqlCommand sql = new SqlCommand(Command, db.Connection);
			sql.Parameters.AddWithValue("@MaDanhMuc", danhMuc.MaDanhMuc);
			sql.Parameters.AddWithValue("@TenDanhMuc", danhMuc.TenDanhMuc);

			db.Connection.Open();
			result = sql.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}

		public int UpdateDanhMuc(DTOdanhmuc danhMuc)
		{
			int result;
			string query = "UPDATE tblDanhMuc SET TenDanhMuc = @TenDanhMuc WHERE MaDanhMuc = @MaDanhMuc";

			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				cmd.Parameters.AddWithValue("@MaDanhMuc", danhMuc.MaDanhMuc);
				cmd.Parameters.AddWithValue("@TenDanhMuc", danhMuc.TenDanhMuc);

				db.Connection.Open();
				result = cmd.ExecuteNonQuery();
				db.Connection.Close();
			}

			return result;
		}

		public int DeleteDanhMuc(string maDanhMuc)
		{
			int result = 0;

			string Command = "DELETE FROM tblDanhMuc WHERE MaDanhMuc=@maDanhMuc";
			SqlCommand sql = new SqlCommand(Command, db.Connection);
			sql.Parameters.AddWithValue("@maDanhMuc", maDanhMuc);

			db.Connection.Open();
			result = sql.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}
	}
}
