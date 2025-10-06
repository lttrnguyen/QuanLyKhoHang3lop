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
	public partial class dangnhap : Form
	{
		public dangnhap()
		{
			InitializeComponent();
		}

		private void btndangnhap_Click(object sender, EventArgs e)
		{
		
			string username = txttk.Text.Trim();
			string password = txtmk.Text.Trim();


			if (username == "admin" && password == "123456")
			{
				MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.Hide();
				trangchu mainForm = new trangchu();
				mainForm.ShowDialog();
				this.Close();
			}
			else
			{
				MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtmk_TextChanged(object sender, EventArgs e)
		{
			txtmk.UseSystemPasswordChar = true;
		}

		private void dangnhap_Load(object sender, EventArgs e)
		{

		}
	}
}
