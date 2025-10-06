using PresentationLayer.QuanlykhohangDataSetTableAdapters;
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
	public partial class Thongtinxuathang : Form
	{
		public Thongtinxuathang()
		{
			InitializeComponent();
		}

		private void Thongtinxuathang_Load(object sender, EventArgs e)
		{
			tblChiTietXuatHangTableAdapter adapter = new tblChiTietXuatHangTableAdapter();
			dataGridView1.DataSource = adapter.GetData();
		}
	}
}
