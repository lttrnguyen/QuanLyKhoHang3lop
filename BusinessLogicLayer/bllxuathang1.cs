using DataAccessLayer;
using DataTransferObjectLayer;

namespace BusinessLogicLayer
{
	public class BLLXuatHang
	{
		private DALXuatHang dal = new DALXuatHang();

		public bool ThemXuatHang(DTOXuatHang xh)
		{
			return dal.ThemXuatHang(xh);
		}
		public bool KiemTraMaXuatHangTonTai(string maXH)
		{
			return dal.KiemTraMaXuatHangTonTai(maXH);
		}

	}
}
