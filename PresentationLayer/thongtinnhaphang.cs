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
	public partial class thongtinnhaphang : Form
	{
		public thongtinnhaphang()
		{
			InitializeComponent();
		}

		private void thongtinnhaphang_Load(object sender, EventArgs e)
		{
			tblChiTietNhapHangTableAdapter adapter = new tblChiTietNhapHangTableAdapter();
			dataGridView1.DataSource = adapter.GetData();
		}
	}
}
