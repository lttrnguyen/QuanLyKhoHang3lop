using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
	public class DALtimkiemspkho
	{
		private string connectionString = "Data Source=P1M2\\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";
		public List<DTOKhoHang> TimKiem(string tuKhoa)
		{
			List<DTOKhoHang> ds = new List<DTOKhoHang>();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string query = @"
			SELECT * FROM tblChiTietKhoHang
			WHERE 
				MaSanPham LIKE @tuKhoa OR
				TenSanPham LIKE @tuKhoa OR
				MaKho LIKE @tuKhoa OR
				CONVERT(VARCHAR, SoLuong) LIKE @tuKhoa OR
				CONVERT(VARCHAR, NgaySanXuat, 120) LIKE @tuKhoa OR
				CONVERT(VARCHAR, NgayHetHan, 120) LIKE @tuKhoa OR
				CONVERT(VARCHAR, NgayCapNhat, 120) LIKE @tuKhoa";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

				SqlDataReader reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					DTOKhoHang kho = new DTOKhoHang
					{
						MaSanPham = reader["MaSanPham"].ToString(),
						TenSanPham = reader["TenSanPham"].ToString(),
						SoLuong = Convert.ToInt32(reader["SoLuong"]),
						NgaySanXuat = Convert.ToDateTime(reader["NgaySanXuat"]),
						NgayHetHan = Convert.ToDateTime(reader["NgayHetHan"]),
						NgayCapNhat = Convert.ToDateTime(reader["NgayCapNhat"]),
						MaKho = reader["MaKho"].ToString()
					};
					ds.Add(kho);
				}
			}

			return ds;
		}

	}
}