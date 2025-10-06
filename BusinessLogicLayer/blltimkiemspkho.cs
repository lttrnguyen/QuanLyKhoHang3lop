using DataAccessLayer;
using DataTransferObjectLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer
{
	public class BLLtimkiemspkho
	{
		private DALtimkiemspkho dal = new DALtimkiemspkho();

		public List<DTOKhoHang> TimKiem(string keyword)
		{
			return dal.TimKiem(keyword);
		}
	}
}
