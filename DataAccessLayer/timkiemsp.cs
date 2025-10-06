using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DataAccessLayer
{
	public class TimKiemSP
	{
		private string connectionString = "Data Source=P1M2\\SQLEXPRESS01;Initial Catalog=Quanlykhohang;Integrated Security=True";

		public List<DTOSanPham> GetProducts(string searchTerm)
		{
			List<DTOSanPham> products = new List<DTOSanPham>();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = @"
                    SELECT * FROM tblSanPham 
                    WHERE 
                        MaSanPham LIKE @searchTerm OR
                        TenSanPham LIKE @searchTerm OR
                        MoTa LIKE @searchTerm OR
                        Gia LIKE @searchTerm OR
                        MaDanhMuc LIKE @searchTerm";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							DTOSanPham sp = new DTOSanPham
							{
								MaSanPham = reader["MaSanPham"].ToString(),
								TenSanPham = reader["TenSanPham"].ToString(),
								MoTa = reader["MoTa"].ToString(),
								Gia = Convert.ToDecimal(reader["Gia"]),
								MaDanhMuc = reader["MaDanhMuc"].ToString(),
								
							};
							products.Add(sp);
						}
					}
				}
			}

			return products;
		}
	}
}
