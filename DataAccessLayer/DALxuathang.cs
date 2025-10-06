using DataTransferObjectLayer;
using System;
using System.Data.SqlClient;

namespace DataAccessLayer
{
	public class DALChiTietXuatHang
	{
		private string connectionString = @"Data Source=P1M2\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";

		public bool ThemChiTietXuat(DTOChiTietXuatHang ct)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				// Kiểm tra mã sản phẩm tồn tại
				string checkProductQuery = "SELECT COUNT(*) FROM tblChiTietKhoHang WHERE MaSanPham = @MaSanPham";
				using (SqlCommand checkCmd = new SqlCommand(checkProductQuery, conn))
				{
					checkCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
					int productCount = (int)checkCmd.ExecuteScalar();
					if (productCount == 0)
						throw new Exception("❌ Mã sản phẩm không tồn tại trong kho.");
				}

				// Lấy số lượng hiện tại trong kho
				int soLuongKho = 0;
				string qtyQuery = "SELECT SoLuong FROM tblChiTietKhoHang WHERE MaSanPham = @MaSanPham";
				using (SqlCommand qtyCmd = new SqlCommand(qtyQuery, conn))
				{
					qtyCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
					soLuongKho = (int)qtyCmd.ExecuteScalar();
				}

				if (ct.SoLuong <= 0)
					throw new Exception("⚠️ Số lượng xuất phải lớn hơn 0.");
				if (ct.SoLuong > soLuongKho)
					throw new Exception("⚠️ Số lượng trong kho không đủ để xuất.");

				// Kiểm tra bản ghi chi tiết xuất đã tồn tại chưa
				// Kiểm tra xem chi tiết xuất hàng đã tồn tại chưa
				string checkExistQuery = "SELECT COUNT(*) FROM tblChiTietXuatHang WHERE MaXuatHang = @MaXuatHang AND MaSanPham = @MaSanPham";
				using (SqlCommand checkExistCmd = new SqlCommand(checkExistQuery, conn))
				{
					checkExistCmd.Parameters.AddWithValue("@MaXuatHang", ct.MaXuatHang);
					checkExistCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
					int exists = (int)checkExistCmd.ExecuteScalar();

					if (exists > 0)
					{
						// Nếu đã có -> cập nhật số lượng
						string updateQuery = "UPDATE tblChiTietXuatHang SET SoLuong = SoLuong + @SoLuong, NgayCapNhat = @NgayCapNhat " +
											 "WHERE MaXuatHang = @MaXuatHang AND MaSanPham = @MaSanPham";
						using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
						{
							updateCmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
							updateCmd.Parameters.AddWithValue("@NgayCapNhat", ct.NgayCapNhat);
							updateCmd.Parameters.AddWithValue("@MaXuatHang", ct.MaXuatHang);
							updateCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
							updateCmd.ExecuteNonQuery();
						}
					}
					else
					{
						// Nếu chưa có -> thêm mới
						string insertQuery = "INSERT INTO tblChiTietXuatHang (MaXuatHang, MaSanPham, SoLuong, NgayCapNhat) " +
											 "VALUES (@MaXuatHang, @MaSanPham, @SoLuong, @NgayCapNhat)";
						using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
						{
							insertCmd.Parameters.AddWithValue("@MaXuatHang", ct.MaXuatHang);
							insertCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
							insertCmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
							insertCmd.Parameters.AddWithValue("@NgayCapNhat", ct.NgayCapNhat);
							insertCmd.ExecuteNonQuery();
						}
					}

					// Trừ số lượng sản phẩm trong kho
					string updateKhoQuery = "UPDATE tblChiTietKhoHang SET SoLuong = SoLuong - @SoLuong WHERE MaSanPham = @MaSanPham";
					using (SqlCommand updateKhoCmd = new SqlCommand(updateKhoQuery, conn))
					{
						updateKhoCmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
						updateKhoCmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
						updateKhoCmd.ExecuteNonQuery();
					}
				}

				return true;
			}
		}


	}

	// ✅ Giữ nguyên DALXuatHang như hiện tại (chỉ thêm phiếu xuất)
	public class DALXuatHang
	{
		private string connectionString = @"Data Source=P1M2\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";

		public bool ThemXuatHang(DTOXuatHang xh)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string checkNV = "SELECT COUNT(*) FROM tblNhanVien WHERE MaNhanVien = @MaNhanVien";
				using (SqlCommand cmd = new SqlCommand(checkNV, conn))
				{
					cmd.Parameters.AddWithValue("@MaNhanVien", xh.MaNhanVien);
					int count = (int)cmd.ExecuteScalar();
					if (count == 0) throw new Exception("❌ Mã nhân viên không tồn tại.");
				}

				string insert = "INSERT INTO tblXuatHang (MaXuatHang, MaNhanVien) VALUES (@MaXuatHang, @MaNhanVien)";
				using (SqlCommand cmd = new SqlCommand(insert, conn))
				{
					cmd.Parameters.AddWithValue("@MaXuatHang", xh.MaXuatHang);
					cmd.Parameters.AddWithValue("@MaNhanVien", xh.MaNhanVien);
					return cmd.ExecuteNonQuery() > 0;
				}
			}
		}
		public bool KiemTraMaXuatHangTonTai(string maXuatHang)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT COUNT(*) FROM tblXuatHang WHERE MaXuatHang = @maxh";
				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@maxh", maXuatHang);
					conn.Open();
					int count = (int)cmd.ExecuteScalar();
					return count > 0;
				}
			}
		}


	}

}
