using System;

namespace DataTransferObjectLayer
{
	public class DTOChiTietXuatHang
	{
		public string MaXuatHang { get; set; }
		public string MaSanPham { get; set; }
		public int SoLuong { get; set; }
		public DateTime NgayCapNhat { get; set; }

		public DTOChiTietXuatHang() { }

		public DTOChiTietXuatHang(string maXuatHang, string maSanPham, int soLuong, DateTime ngayCapNhat)
		{
			MaXuatHang = maXuatHang;
			MaSanPham = maSanPham;
			SoLuong = soLuong;
			NgayCapNhat = ngayCapNhat;
		}
	}
	

}
