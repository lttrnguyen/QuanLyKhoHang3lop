using DataTransferObjectLayer;
using System;
using System.Data;
	using System.Data.SqlClient;
	using System.Windows.Forms;

namespace DataAccessLayer
{
	public class DALnhaphang
	{
		private string connectionString = "Data Source=P1M2\\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";

		public void ThemNhapHang(string maNhapHang, string maKho, string maNhanVien)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				string query = "INSERT INTO tblNhapHang (MaNhapHang, MaKho, MaNhanVien) VALUES (@MaNhapHang, @MaKho, @MaNhanVien)";
				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@MaNhapHang", maNhapHang);
				command.Parameters.AddWithValue("@MaKho", maKho);
				command.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

				connection.Open();
				command.ExecuteNonQuery();
			}
		}
		public bool KiemTraMaNhapHangTonTai(string maNhapHang)
		{
			bool tonTai = false;
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT COUNT(*) FROM tblNhapHang WHERE MaNhapHang = @manh";
				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@manh", maNhapHang);
					conn.Open();
					int count = (int)cmd.ExecuteScalar();
					tonTai = count > 0;
				}
			}
			return tonTai;
		}
	

			public void ThemChiTietNhapHang(string maNhapHang, string maSanPham, string maNCC, string tenSanPham, int soLuong,decimal gia, DateTime ngayCapNhat)
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					string query = "INSERT INTO tblChiTietNhapHang (MaNhapHang, MaSanPham, MaNCC, TenSanPham, SoLuong, Gia, NgayCapNhat) VALUES (@MaNhapHang, @MaSanPham, @MaNCC, @TenSanPham, @SoLuong, @Gia, @NgayCapNhat)";

					SqlCommand command = new SqlCommand(query, connection);
					command.Parameters.AddWithValue("@MaNhapHang", maNhapHang);
					command.Parameters.AddWithValue("@MaSanPham", maSanPham);
					command.Parameters.AddWithValue("@MaNCC", maNCC);
					command.Parameters.AddWithValue("@TenSanPham", tenSanPham);
					command.Parameters.AddWithValue("@SoLuong", soLuong);
				command.Parameters.AddWithValue("@Gia", gia);             
					command.Parameters.AddWithValue("@NgayCapNhat", ngayCapNhat); 

					connection.Open();
					command.ExecuteNonQuery();
				}
			}

			public void ThemChiTietKhoHang(string maSanPham, string tenSanPham, int soLuong,DateTime ngaySanXuat,DateTime ngayHetHan,DateTime ngayCapNhat, string maKho, string maNhapHang)
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					string query = "INSERT INTO tblChiTietKhoHang (MaSanPham, TenSanPham, SoLuong,ngaySanXuat,ngayHetHan, NgayCapNhat, MaKho, MaNhapHang) VALUES (@MaSanPham, @TenSanPham, @SoLuong,@NgaySanXuat,@NgayHetHan,@NgayCapNhat, @MaKho, @MaNhapHang)";
					SqlCommand command = new SqlCommand(query, connection);
					command.Parameters.AddWithValue("@MaSanPham", maSanPham);
					command.Parameters.AddWithValue("@TenSanPham", tenSanPham);
					command.Parameters.AddWithValue("@SoLuong", soLuong);
					command.Parameters.AddWithValue("@NgaySanXuat", ngaySanXuat);
					command.Parameters.AddWithValue("@NgayHetHan", ngayHetHan);
					command.Parameters.AddWithValue("@NgayCapNhat", ngayCapNhat);
					command.Parameters.AddWithValue("@MaKho", maKho);
					command.Parameters.AddWithValue("@MaNhapHang", maNhapHang);

					connection.Open();
					command.ExecuteNonQuery();
				}
			}
	
			public void CapNhatSanPham(string maSanPham, string tenSanPham, string maDanhMuc)
			{
			
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					string query = "INSERT tblSanPham (MaSanPham, TenSanPham,MaDanhMuc) VALUES (@MaSanPham, @TenSanPham, @MaDanhMuc)";
					SqlCommand command = new SqlCommand(query, connection);
					command.Parameters.AddWithValue("@MaSanPham", maSanPham);
					command.Parameters.AddWithValue("@TenSanPham", tenSanPham);
					command.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);
					connection.Open();
					command.ExecuteNonQuery();
				}
			}

		public void Themkhohang(string maKho, DateTime ngayCapNhat)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				connection.Open();

				// Kiểm tra xem mã kho đã tồn tại chưa
				string checkQuery = "SELECT COUNT(*) FROM tblKhoHang WHERE MaKho = @MaKho";
				SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
				checkCmd.Parameters.AddWithValue("@MaKho", maKho);

				int count = (int)checkCmd.ExecuteScalar();

				if (count > 0)
				{
					// Nếu tồn tại thì cập nhật ngày cập nhật
					string updateQuery = "UPDATE tblKhoHang SET NgayCapNhat = @NgayCapNhat WHERE MaKho = @MaKho";
					SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
					updateCmd.Parameters.AddWithValue("@MaKho", maKho);
					updateCmd.Parameters.AddWithValue("@NgayCapNhat", ngayCapNhat);
					updateCmd.ExecuteNonQuery();
				}
				else
				{
					// Nếu chưa tồn tại thì thêm mới
					string insertQuery = "INSERT INTO tblKhoHang (MaKho, NgayCapNhat) VALUES (@MaKho, @NgayCapNhat)";
					SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
					insertCmd.Parameters.AddWithValue("@MaKho", maKho);
					insertCmd.Parameters.AddWithValue("@NgayCapNhat", ngayCapNhat);
					insertCmd.ExecuteNonQuery();
				}
			}
		}
		public int DeleteNhapHang(string maNhapHang)
		{
			int result = 0;

			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				string query = "DELETE FROM tblNhapHang WHERE MaNhapHang = @MaNhapHang";
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@MaNhapHang", maNhapHang);
					connection.Open();
					result = command.ExecuteNonQuery();
				}
			}

			return result;
		}
		public int CapNhatChiTietNhapHang(DTOChiTietNhapHang chiTietNhapHang)
		{
			int result;
			string query = "UPDATE tblChiTietNhapHang SET MaSanPham = @MaSanPham, MaNCC = @MaNCC, TenSanPham = @TenSanPham, SoLuong = @SoLuong, Gia = @Gia, NgayCapNhat = @NgayCapNhat WHERE MaNhapHang = @MaNhapHang AND MaSanPham = @MaSanPham";

			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				using (SqlCommand cmd = new SqlCommand(query, connection))
				{
					cmd.Parameters.Add("@MaNhapHang", SqlDbType.NVarChar).Value = chiTietNhapHang.MaNhapHang;
					cmd.Parameters.Add("@MaSanPham", SqlDbType.NVarChar).Value = chiTietNhapHang.MaSanPham;
					cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar).Value = chiTietNhapHang.MaNCC;
					cmd.Parameters.Add("@TenSanPham", SqlDbType.NVarChar).Value = chiTietNhapHang.TenSanPham;
					cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = chiTietNhapHang.SoLuong;
					cmd.Parameters.Add("@Gia", SqlDbType.Decimal).Value = chiTietNhapHang.Gia;
					cmd.Parameters.Add("@NgayCapNhat", SqlDbType.DateTime).Value = chiTietNhapHang.NgayCapNhat;

					connection.Open();
					result = cmd.ExecuteNonQuery();
					connection.Close();
				}
			}

			return result;
		}





		public void Themdanhmuc(string maDanhMuc)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				connection.Open();

				// Kiểm tra xem mã danh mục đã tồn tại chưa
				string checkQuery = "SELECT COUNT(*) FROM tblDanhMuc WHERE MaDanhMuc = @MaDanhMuc";
				SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
				checkCmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);

				int count = (int)checkCmd.ExecuteScalar();
				if (count > 0)
				{
					// Mã danh mục đã tồn tại, không thêm nữa
					return;
				}

				// Nếu chưa tồn tại thì thêm mới
				string insertQuery = "INSERT INTO tblDanhMuc (MaDanhMuc) VALUES (@MaDanhMuc)";
				SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
				insertCmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);

				insertCmd.ExecuteNonQuery();
			}
		}

		public bool ThemNCC(string maNCC)
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();

					// Bước 1: Kiểm tra mã nhà cung cấp đã tồn tại chưa
					string checkQuery = "SELECT COUNT(*) FROM tblNCC WHERE MaNCC = @MaNCC";
					using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
					{
						checkCmd.Parameters.AddWithValue("@MaNCC", maNCC);
						int count = (int)checkCmd.ExecuteScalar();

						if (count > 0)
							return false; // Đã tồn tại, không thêm
					}

					// Bước 2: Thêm nếu chưa có
					string insertQuery = "INSERT INTO tblNCC (MaNCC) VALUES (@MaNCC)";
					using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
					{
						insertCmd.Parameters.AddWithValue("@MaNCC", maNCC);
						insertCmd.ExecuteNonQuery();
						return true; // Thêm thành công
					}
				}
			}

		public DataTable LayDanhSachKhoHangSapXep(string tieuChi)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				// Sử dụng câu lệnh SQL chuẩn
				string query = "SELECT * FROM tblChiTietNhapHang ORDER BY ";

				// Xử lý điều kiện sắp xếp
				switch (tieuChi)
				{
					case "SoLuongTang":
						query += "SoLuong ASC";
						break;
					case "SoLuongGiam":
						query += "SoLuong DESC";
						break;
					case "NgayMoiNhat":
						query += "NgayCapNhat DESC";
						break;
					default:
						query += "MaSanPham"; // Nếu không có điều kiện, mặc định sắp xếp theo MaSanPham
						break;
				}

				SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
				DataTable dt = new DataTable();
				adapter.Fill(dt);
				return dt;
			}
		}


	}
}
