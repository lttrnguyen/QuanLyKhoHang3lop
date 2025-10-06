using BusinessLogicLayer;
using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
	public partial class sanpham : Form
	{
		private blltimkiemsp blltimkiem;
		public sanpham()
		{
			InitializeComponent();
			blltimkiem = new blltimkiemsp();
		}

		private void tblSanPhamBindingNavigatorSaveItem_Click(object sender, EventArgs e)
		{
			this.Validate();
			this.tblSanPhamBindingSource.EndEdit();
			this.tableAdapterManager.UpdateAll(this.quanlykhohangDataSet);

		}

		private void sanpham_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'quanlykhohangDataSet.tblSanPham' table. You can move, or remove it, as needed.
		
			this.tblSanPhamTableAdapter.Fill(this.quanlykhohangDataSet.tblSanPham);

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

			string keyword = txttimkiemsp.Text.Trim();
			List<DTOSanPham> result = blltimkiem.SearchProducts(keyword);
			tblSanPhamDataGridView.DataSource = result;
		}

	}
}
