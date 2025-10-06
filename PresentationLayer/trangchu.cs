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
	public partial class trangchu : Form
	{
		public trangchu()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			sanpham frm = new sanpham();
			frm.ShowDialog();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			nhanvien frm = new nhanvien();
			frm.ShowDialog();

		}

		private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn có chắc chắn muốn thoát ứng dụng quản lý kho?",
				"Xác nhận thoát", 
				MessageBoxButtons.YesNo, 
				MessageBoxIcon.Question); 

			
			if (result == DialogResult.Yes)
			{
			
				Application.Exit();
			}
		
		}

		private void button5_Click(object sender, EventArgs e)
		{
			nhaphang frm = new nhaphang();
			frm.ShowDialog();
		}

		private void btnxuat_Click(object sender, EventArgs e)
		{
			xuathang frm = new xuathang();
			frm.ShowDialog();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			nhacungcap frm = new nhacungcap();
			frm.ShowDialog();
		}

		private void btnkho_Click(object sender, EventArgs e)
		{
			chitietkhohang frm = new chitietkhohang();
			frm.ShowDialog();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			danhmuchang frm = new danhmuchang();
			frm.ShowDialog();
		}

		private void btnnhap_Click(object sender, EventArgs e)
		{
			thongtinnhaphang frm = new thongtinnhaphang();
			frm.ShowDialog();
		}

		private void btnx_Click(object sender, EventArgs e)
		{
			Thongtinxuathang frm = new Thongtinxuathang();
			frm.ShowDialog();
		}

		private void báoCáoNhậpXuấtTheoNgàyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			formbaocao frm = new formbaocao();
			frm.ShowDialog();
		}

		private void báoCáoXuấtHàngTheoNgàyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			baocaoxuat frm = new baocaoxuat();
			frm.ShowDialog();
			
		}

		private void trangchu_Load(object sender, EventArgs e)
		{

		}

		private void báiCáoXuấtHàngTheoNgàyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			baocaoxuatngay fr = new baocaoxuatngay();
			fr.ShowDialog();

		}
	}
}
