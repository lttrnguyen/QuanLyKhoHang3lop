using DataAccessLayer;
using DataTransferObjectLayer;
using System.Data;

namespace BusinessLogicLayer
{
	public class BLLkhohang
	{
		private DALqlkhohang dalKho = new DALqlkhohang();

		// Lấy tất cả dữ liệu kho hàng
		public DataTable GetAllKhoHang()
		{
			return dalKho.GetAll();
		}

		// Tìm kiếm kho hàng theo từ khóa
		public DataTable SearchKhoHang(string keyword)
		{
			return dalKho.Search(keyword);
		}

		// Kiểm tra mã sản phẩm đã tồn tại chưa
		public bool CheckKhoHangExists(string masp)
		{
			return dalKho.CheckExists(masp);
		}

		// Thêm mới kho hàng
		public int AddKhoHang(DTOKhoHang kho)
		{
			return dalKho.Insert(kho);
		}

		// Cập nhật kho hàng
		public int UpdateKhoHang(DTOKhoHang kho)
		{
			return dalKho.Update(kho);
		}

		// Xóa kho hàng
		public int DeleteKhoHang(string masp)
		{
			return dalKho.Delete(masp);
		}
	}
}
