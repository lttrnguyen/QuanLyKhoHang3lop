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
	public class DALnhanvien
	{
		private DB db = new DB();

		public DataTable SearchNhanVien(string keyword)
		{
			DataTable dt = new DataTable();
			string query = @"SELECT * FROM tblNhanVien 
	                 WHERE MaNhanVien LIKE @keyword 
	                 OR TenNhanVien LIKE @keyword 
	                 OR DiaChi LIKE @keyword 
	                 OR SDT LIKE @keyword 
	                 OR Tuoi LIKE @keyword 
	                 OR GioiTinh LIKE @keyword";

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

		public bool CheckNhanVienExists(string MaNhanVien)
		{
			SqlCommand cmd = new SqlCommand();
			cmd.CommandText = "SELECT TenNhanVien FROM dbo.tblNhanVien WHERE MaNhanVien=@MaNhanVien";
			cmd.Parameters.AddWithValue("@MaNhanVien", MaNhanVien);
			cmd.Connection = db.Connection;

			db.Connection.Open();
			var objreturn = cmd.ExecuteScalar();
			db.Connection.Close();
			return objreturn != null;
		}

	
		public int CreateSanpham(DTOnhanvien nhanvien)
		{
			int result;

			string Command = "INSERT INTO tblNhanVien(MaNhanVien, TenNhanVien, DiaChi, SDT, Tuoi, GioiTinh) " +
							 "VALUES(@MaNhanVien, @TenNhanVien, @DiaChi, @SDT, @Tuoi, @GioiTinh)";

			SqlCommand sql = new SqlCommand(Command, db.Connection);
			sql.Parameters.AddWithValue("@MaNhanVien", nhanvien.MaNhanVien);
			sql.Parameters.AddWithValue("@TenNhanVien", nhanvien.TenNhanVien);
			sql.Parameters.AddWithValue("@DiaChi", nhanvien.DiaChi);
			sql.Parameters.AddWithValue("@SDT", nhanvien.SDT);
			sql.Parameters.AddWithValue("@Tuoi", nhanvien.Tuoi);
			sql.Parameters.AddWithValue("@GioiTinh", nhanvien.GioiTinh);

			db.Connection.Open();
			result = sql.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}
		public int UpdateSanpham(DTOnhanvien nhanvien)
		{
			int result;
			string query = "UPDATE tblNhanVien SET MaNhanVien= @MaNhanVien, TenNhanVien = @TenNhanVien, DiaChi = @DiaChi, SDT = @SDT, Tuoi = @Tuoi, GioiTinh = @GioiTinh WHERE MaNhanVien = @MaNhanVien";

			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				cmd.Parameters.AddWithValue("@MaNhanVien", nhanvien.MaNhanVien);
				cmd.Parameters.AddWithValue("@TenNhanVien", nhanvien.TenNhanVien);
				cmd.Parameters.AddWithValue("@DiaChi", nhanvien.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", nhanvien.SDT);
				cmd.Parameters.AddWithValue("@Tuoi", nhanvien.Tuoi);
				cmd.Parameters.AddWithValue("@GioiTinh", nhanvien.GioiTinh);

				db.Connection.Open();
				result = cmd.ExecuteNonQuery();
				db.Connection.Close();
			}

			return result;
		}
		public int DeleteNhanVien(string manv)
		{
			int result = 0;

			string Command = "DELETE FROM tblNhanVien WHERE MaNhanVien=@manv";
			SqlCommand sql = new SqlCommand(Command, db.Connection);
			sql.Parameters.AddWithValue("@manv", manv);

			db.Connection.Open();
			result = sql.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}



	}
}
