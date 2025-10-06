using DataAccessLayer;
using DataTransferObjectLayer;
using System;
using System.Data;

namespace BusinessLogicLayer
{
	public class BLLdanhmuc
	{
		DALdanhmuc dal = new DALdanhmuc();

		// Lấy danh sách danh mục có chứa từ khóa (tìm kiếm)
		public DataTable SearchDanhMuc(string keyword)
		{
			return dal.SearchDanhMuc(keyword);
		}

		// Kiểm tra danh mục đã tồn tại hay chưa
		public bool CheckDanhMucExists(string maDanhMuc)
		{
			return dal.CheckDanhMucExists(maDanhMuc);
		}

		// Thêm mới danh mục
		public int CreateDanhMuc(DTOdanhmuc danhMuc)
		{
			if (!CheckDanhMucExists(danhMuc.MaDanhMuc))
			{
				return dal.CreateDanhMuc(danhMuc);
			}
			else
			{
				// Trả về -1 nếu mã danh mục đã tồn tại
				return -1;
			}
		}

		// Cập nhật danh mục
		public int UpdateDanhMuc(DTOdanhmuc danhMuc)
		{
			if (CheckDanhMucExists(danhMuc.MaDanhMuc))
			{
				return dal.UpdateDanhMuc(danhMuc);
			}
			else
			{
				// Trả về -1 nếu mã danh mục không tồn tại
				return -1;
			}
		}

		// Xóa danh mục
		public int DeleteDanhMuc(string maDanhMuc)
		{
			if (CheckDanhMucExists(maDanhMuc))
			{
				return dal.DeleteDanhMuc(maDanhMuc);
			}
			else
			{
				// Trả về -1 nếu mã danh mục không tồn tại
				return -1;
			}
		}
	}
}
