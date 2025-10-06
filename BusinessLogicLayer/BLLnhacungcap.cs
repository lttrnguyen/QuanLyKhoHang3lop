using DataAccessLayer;
using DataTransferObjectLayer;
using System.Data;

namespace BusinessLogicLayer
{
	public class BLLnhacungcap
	{
		private DALnhacungcap dal_ncc = new DALnhacungcap();

		public int InsertNhaCungCap(DTOnhacungcap ncc)
		{
			bool exists = dal_ncc.CheckNCCExists(ncc.MaNCC);
			if (exists)
				return 0;
			else
				return dal_ncc.CreateNCC(ncc);
		}

		public int UpdateNhaCungCap(DTOnhacungcap ncc)
		{
			return dal_ncc.UpdateNCC(ncc);
		}

		public int DeleteNhaCungCap(string maNCC)
		{
			return dal_ncc.DeleteNCC(maNCC);
		}

		public DataTable SearchNhaCungCap(string keyword)
		{
			return dal_ncc.SearchNhaCungCap(keyword);
		}
	}
}
