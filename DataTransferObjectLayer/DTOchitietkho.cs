using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjectLayer
{
	public class DTOKhoHang
	{
		public string MaSanPham { get; set; }
		public string TenSanPham { get; set; }
		public int SoLuong { get; set; }
		public DateTime? NgaySanXuat { get; set; }
		public DateTime? NgayHetHan { get; set; }
		public DateTime? NgayCapNhat { get; set; }
		public string MaKho { get; set; }
		public String MaNhapHang {  get; set; }
	}

}
