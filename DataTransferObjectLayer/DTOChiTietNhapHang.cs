using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataTransferObjectLayer
{
	public class DTOChiTietNhapHang
	{
		public string MaNhapHang { get; set; }
		public string MaSanPham { get; set; }
		public string TenSanPham { get; set; }
		public string MaDanhMuc { get; set; }
		public string MaNCC { get; set; }

		public int SoLuong { get; set; }
		public decimal Gia { get; set; }
		public DateTime NgaySanXuat { get; set; }
		public DateTime NgayHetHan { get; set; }
		public DateTime NgayCapNhat { get; set; }

		public DTOChiTietNhapHang() { }

		public DTOChiTietNhapHang(string maNhapHang, string maSanPham, string tenSanPham, string maDanhMuc, string maNCC,
								   int soLuong, decimal gia, DateTime ngaySanXuat, DateTime ngayHetHan, DateTime ngayCapNhat)
		{
			MaNhapHang = maNhapHang;
			MaSanPham = maSanPham;
			TenSanPham = tenSanPham;
			MaDanhMuc = maDanhMuc;
			MaNCC = maNCC;
			SoLuong = soLuong;
			Gia = gia;
			NgaySanXuat = ngaySanXuat;
			NgayHetHan = ngayHetHan;
			NgayCapNhat = ngayCapNhat;
		}
	}
}
