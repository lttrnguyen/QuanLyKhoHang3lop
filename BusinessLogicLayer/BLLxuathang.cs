using DataAccessLayer;
using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
	public class BLLChiTietXuatHang
	{
		DALChiTietXuatHang dal = new DALChiTietXuatHang();

		public bool ThemChiTietXuat(DTOChiTietXuatHang ct)
		{
			return dal.ThemChiTietXuat(ct);
		}

	}



}
