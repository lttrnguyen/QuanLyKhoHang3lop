using System;
using System.Collections.Generic;
using System.Data;
using DataAccessLayer;
using DataTransferObjectLayer;
using static BusinessLogicLayer.BLLnhaphang;

namespace BusinessLogicLayer
{
	public class BLLnhaphang
	{
		private DALnhaphang nhapHangDAL = new DALnhaphang();

		public void ThemNhapHang(string maNhapHang, string maKho, string maNhanVien)
		{
			nhapHangDAL.ThemNhapHang(maNhapHang, maKho, maNhanVien);
		}
		
			

			public bool KiemTraMaNhapHangTonTai(string maNhapHang)
			{
				return nhapHangDAL.KiemTraMaNhapHangTonTai(maNhapHang);
			}
		

		public bool XoaNhapHang(string maNhapHang)
		{
			int kq = nhapHangDAL.DeleteNhapHang(maNhapHang);
			return kq > 0;
		}
		public void CapNhatChiTietNhapHang(string maNhapHang, string maSanPham, string maNCC, string tenSanPham, int soLuong, decimal gia, DateTime ngayCapNhat)
		{
			// Tạo đối tượng DTOChiTietNhapHang
			DTOChiTietNhapHang chiTietNhapHang = new DTOChiTietNhapHang
			{
				MaNhapHang = maNhapHang,
				MaSanPham = maSanPham,
				MaNCC = maNCC,
				TenSanPham = tenSanPham,
				SoLuong = soLuong,
				Gia = gia,
				NgayCapNhat = ngayCapNhat
			};

			// Gọi phương thức CapNhatChiTietNhapHang của DAL và truyền đối tượng DTO
			nhapHangDAL.CapNhatChiTietNhapHang(chiTietNhapHang);
		}


		// Thêm đầy đủ một danh sách chi tiết nhập hàng
		public void XuLyNhapHang(List<DTOChiTietNhapHang> danhSachCT, string maKho)
		{
			foreach (DTOChiTietNhapHang ct in danhSachCT)
			{
				// Thêm nhà cung cấp nếu chưa có
				ThemNCC(ct.MaNCC);

				// Thêm danh mục nếu chưa có
				Themdanhmuc(ct.MaDanhMuc);

				// Cập nhật hoặc thêm sản phẩm
				CapNhatSanPham(ct.MaSanPham, ct.TenSanPham, ct.MaDanhMuc);

				// Thêm chi tiết nhập hàng
				ThemChiTietNhapHang(
					ct.MaNhapHang,
					ct.MaSanPham,
					ct.MaNCC,
					ct.TenSanPham,
					ct.SoLuong,
					ct.Gia,
					ct.NgayCapNhat
				);
				
				// Cập nhật chi tiết kho hàng
				ThemChiTietKhoHang(
					ct.MaSanPham,
					ct.TenSanPham,
					ct.SoLuong,
					ct.NgaySanXuat,
					ct.NgayHetHan,
					ct.NgayCapNhat,
					maKho,
					ct.MaNhapHang
				);
			}
		}

		// Các phương thức hỗ trợ gọi DAL phía dưới
		public void ThemChiTietNhapHang(string maNhapHang, string maSanPham, string maNCC, string tenSanPham, int soLuong, decimal gia, DateTime ngayCapNhat)
		{
			nhapHangDAL.ThemChiTietNhapHang(maNhapHang, maSanPham, maNCC, tenSanPham, soLuong, gia, ngayCapNhat);
		}

		public void ThemChiTietKhoHang(string maSanPham, string tenSanPham, int soLuong, DateTime ngaySanXuat, DateTime ngayHetHan, DateTime ngayCapNhat, string maKho, string maNhapHang)
		{
			nhapHangDAL.ThemChiTietKhoHang(maSanPham, tenSanPham, soLuong, ngaySanXuat, ngayHetHan, ngayCapNhat, maKho, maNhapHang);
		}

		public void CapNhatSanPham(string maSanPham, string tenSanPham, string maDanhMuc)
		{
			nhapHangDAL.CapNhatSanPham(maSanPham, tenSanPham, maDanhMuc);
		}

		public void Themkhohang(string maKho, DateTime ngayCapNhat)
		{
			nhapHangDAL.Themkhohang(maKho, ngayCapNhat);
		}
		
		public void ThemNCC(string maNCC)
		{
			nhapHangDAL.ThemNCC(maNCC);
		}

		public void Themdanhmuc(string maDanhmuc)
		{
			nhapHangDAL.Themdanhmuc(maDanhmuc);
		}

		public DataTable LayKhoHangTheoTieuChi(string tieuChi)
		{
			return nhapHangDAL.LayDanhSachKhoHangSapXep(tieuChi);
		}
	}
}
