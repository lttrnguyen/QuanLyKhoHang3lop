using DataAccessLayer;
using DataTransferObjectLayer;
using System.Collections.Generic;
using System.Data;

namespace BusinessLogicLayer
{
	public class BLLnhanvien
	{
		DALnhanvien dal_nhanvien = new DALnhanvien();

		public int InsertNhanVien(DTOnhanvien nhanvien)
		{
			bool MaSPExist = dal_nhanvien.CheckNhanVienExists(nhanvien.MaNhanVien);
			if (MaSPExist)
				return 0;
			else
				return dal_nhanvien.CreateSanpham(nhanvien);
		}
		public int UpdateNhanVien(DTOnhanvien nhanvien)
		{
			return dal_nhanvien.UpdateSanpham(nhanvien);
		}
		public int DeleteNhanVien(string manv)
		{
			return dal_nhanvien.DeleteNhanVien(manv);
		}
		private DALnhanvien dalNhanVien = new DALnhanvien();

		
		public DataTable SearchNhanVien(string keyword)
		{
			return dalNhanVien.SearchNhanVien(keyword);
		}
	}
}
