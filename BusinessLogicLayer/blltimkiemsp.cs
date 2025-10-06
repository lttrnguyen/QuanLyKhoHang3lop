using DataAccessLayer;
using DataTransferObjectLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer
{
	public class blltimkiemsp
	{
		private TimKiemSP dal = new TimKiemSP();

		public List<DTOSanPham> SearchProducts(string searchTerm)
		{
			return dal.GetProducts(searchTerm);
		}
	}
}
