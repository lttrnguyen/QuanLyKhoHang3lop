using DataTransferObjectLayer;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
	public class DALqlkhohang
	{
		private DB db = new DB();

		public DataTable GetAll()
		{
			DataTable dt = new DataTable();
			string query = "SELECT * FROM tblChiTietKhoHang";
			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				db.Connection.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				dt.Load(reader);
				db.Connection.Close();
			}
			return dt;
		}

		public DataTable Search(string keyword)
		{
			DataTable dt = new DataTable();
			string query = @"SELECT * FROM tblChiTietKhoHang WHERE 
                            MaSanPham LIKE @kw OR 
                            TenSanPham LIKE @kw OR 
                            MaKho LIKE @kw 
                           ";

			using (SqlCommand cmd = new SqlCommand(query, db.Connection))
			{
				cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
				db.Connection.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				dt.Load(reader);
				db.Connection.Close();
			}
			return dt;
		}

		public bool CheckExists(string masp)
		{
			string query = "SELECT MaSanPham FROM tblChiTietKhoHang WHERE MaSanPham = @masp";
			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@masp", masp);

			db.Connection.Open();
			var result = cmd.ExecuteScalar();
			db.Connection.Close();

			return result != null;
		}

		public int Insert(DTOKhoHang kho)
		{
			string query = @"INSERT INTO tblChiTietKhoHang (MaSanPham, TenSanPham, SoLuong, NgaySanXuat, NgayHetHan, NgayCapNhat, MaKho)
                             VALUES (@MaSP, @TenSP, @SL, @NSX, @NHH, @NCN, @MaKho)";

			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaSP", kho.MaSanPham);
			cmd.Parameters.AddWithValue("@TenSP", kho.TenSanPham);
			cmd.Parameters.AddWithValue("@SL", kho.SoLuong);
			cmd.Parameters.AddWithValue("@NSX", kho.NgaySanXuat);
			cmd.Parameters.AddWithValue("@NHH", kho.NgayHetHan);
			cmd.Parameters.AddWithValue("@NCN", kho.NgayCapNhat);
			cmd.Parameters.AddWithValue("@MaKho", kho.MaKho);
			

			db.Connection.Open();
			int result = cmd.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}

		public int Update(DTOKhoHang kho)
		{
			string query = @"UPDATE tblChiTietKhoHang SET 
                             TenSanPham = @TenSP,
                             SoLuong = @SL,
                             NgaySanXuat = @NSX,
                             NgayHetHan = @NHH,
                             NgayCapNhat = @NCN,
                             MaKho = @MaKho
                           
                             WHERE MaSanPham = @MaSP";

			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaSP", kho.MaSanPham);
			cmd.Parameters.AddWithValue("@TenSP", kho.TenSanPham);
			cmd.Parameters.AddWithValue("@SL", kho.SoLuong);
			cmd.Parameters.AddWithValue("@NSX", kho.NgaySanXuat);
			cmd.Parameters.AddWithValue("@NHH", kho.NgayHetHan);
			cmd.Parameters.AddWithValue("@NCN", kho.NgayCapNhat);
			cmd.Parameters.AddWithValue("@MaKho", kho.MaKho);
		

			db.Connection.Open();
			int result = cmd.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}

		public int Delete(string masp)
		{
			string query = "DELETE FROM tblChiTietKhoHang WHERE MaSanPham = @MaSP";
			SqlCommand cmd = new SqlCommand(query, db.Connection);
			cmd.Parameters.AddWithValue("@MaSP", masp);

			db.Connection.Open();
			int result = cmd.ExecuteNonQuery();
			db.Connection.Close();

			return result;
		}
	}
}
