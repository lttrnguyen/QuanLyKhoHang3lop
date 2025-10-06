using DataTransferObjectLayer;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
	public class DALnhacungcap
	{
		private DB db = new DB();

		public DataTable SearchNhaCungCap(string keyword)
		{
			DataTable dt = new DataTable();
			string query = @"SELECT * FROM tblNCC 
                            WHERE MaNCC LIKE @keyword 
                            OR TenNCC LIKE @keyword 
                            OR DiaChi LIKE @keyword 
                            OR SDT LIKE @keyword 
                            OR Email LIKE @keyword";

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

		public bool CheckNCCExists(string maNCC)
		{
			SqlCommand cmd = new SqlCommand();
			cmd.CommandText = "SELECT TenNCC FROM dbo.tblNCC WHERE MaNCC = @MaNCC";
			cmd.Parameters.AddWithValue("@MaNCC", maNCC);
			cmd.Connection = db.Connection;

			db.Connection.Open();
			var objreturn = cmd.ExecuteScalar();
			db.Connection.Close();
			return objreturn != null;
		}

		public int CreateNCC(DTOnhacungcap ncc)
		{
			int result;
			string query = "INSERT INTO tblNCC(MaNCC, TenNCC, DiaChi, SDT, Email) " +
						   "VALUES(@MaNCC, @TenNCC, @DiaChi, @SDT, @Email)";

			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
			cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
			cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
			cmd.Parameters.AddWithValue("@SDT", ncc.SDT);
			cmd.Parameters.AddWithValue("@Email", ncc.Email);

			db.Connection.Open();
			result = cmd.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}

		public int UpdateNCC(DTOnhacungcap ncc)
		{
			int result;
			string query = "UPDATE tblNCC SET TenNCC = @TenNCC, DiaChi = @DiaChi, SDT = @SDT, Email = @Email WHERE MaNCC = @MaNCC";

			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
				cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
				cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", ncc.SDT);
				cmd.Parameters.AddWithValue("@Email", ncc.Email);

				db.Connection.Open();
				result = cmd.ExecuteNonQuery();
				db.Connection.Close();
			}

			return result;
		}

		public int DeleteNCC(string maNCC)
		{
			int result;
			string query = "DELETE FROM tblNCC WHERE MaNCC = @MaNCC";
			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaNCC", maNCC);

			db.Connection.Open();
			result = cmd.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}
	}
}
