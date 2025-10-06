using BusinessLogicLayer;
using DataTransferObjectLayer;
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
	public partial class nhacungcap : Form
	{
		private readonly BLLnhacungcap bllNCC = new BLLnhacungcap();
		public nhacungcap()
		{
			InitializeComponent();
		}

		private void nhacungcap_Load(object sender, EventArgs e)
		{
			LoadData();
			AddActionButtonsToGrid();
			
		}
		private void LoadData()
		{
			tblNCCTableAdapter adapter = new tblNCCTableAdapter();

			dataGridView1.DataSource = adapter.GetData();

		}
		private void AddActionButtonsToGrid()
		{
			if (dataGridView1.Columns["btnSua"] == null)
			{
				var btnSua = new DataGridViewButtonColumn
				{
					Name = "btnSua",
					HeaderText = "Sửa",
					Text = "Sửa",
					UseColumnTextForButtonValue = true
				};
				dataGridView1.Columns.Add(btnSua);
			}

			if (dataGridView1.Columns["btnXoa"] == null)
			{
				var btnXoa = new DataGridViewButtonColumn
				{
					Name = "btnXoa",
					HeaderText = "Xóa",
					Text = "Xóa",
					UseColumnTextForButtonValue = true
				};
				dataGridView1.Columns.Add(btnXoa);
			}
		}

		private bool ValidateInput()
		{
			if (string.IsNullOrWhiteSpace(txtmcc.Text))
			{
				MessageBox.Show("Mã nhà cung cấp không được để trống!");
				txtmcc.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txttenncc.Text))
			{
				MessageBox.Show("Tên nhà cung cấp không được để trống!");
				txttenncc.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtdiachi.Text))
			{
				MessageBox.Show("Địa chỉ không được để trống!");
				txtdiachi.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtsdt.Text))
			{
				MessageBox.Show("SĐT không được để trống!");
				txtsdt.Focus();
				return false;
			}
			return true;
		}

		private DTOnhacungcap GetNCCFromInput()
		{
			return new DTOnhacungcap
			{
				MaNCC = txtmcc.Text.Trim(),
				TenNCC = txttenncc.Text.Trim(),
				DiaChi = txtdiachi.Text.Trim(),
				SDT = txtsdt.Text.Trim(),
				Email = txtemail.Text.Trim(),
			};
		}

		private void btncra_Click(object sender, EventArgs e)
		{
			if (!ValidateInput()) return;

			var ncc = GetNCCFromInput();
			int result = bllNCC.InsertNhaCungCap(ncc);

			if (result == 0)
			{
				MessageBox.Show("Mã nhà cung cấp đã tồn tại!");
			}
			else
			{
				MessageBox.Show("Thêm nhà cung cấp thành công!");
				LoadData();
			}
		}

		private void btnluu_Click(object sender, EventArgs e)
		{
			var ncc = GetNCCFromInput();
			int result = bllNCC.UpdateNhaCungCap(ncc);

			if (result > 0)
			{
				MessageBox.Show("Cập nhật thành công!");
				LoadData();
			}
			else
			{
				MessageBox.Show("Cập nhật thất bại!");
			}
		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			{
				if (e.RowIndex >= 0)
				{
					DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
					txtmcc.Text = row.Cells["MaNCC"].Value?.ToString();
					txttenncc.Text = row.Cells["TenNCC"].Value?.ToString();
					txtdiachi.Text = row.Cells["DiaChi"].Value?.ToString();
					txtsdt.Text = row.Cells["SDT"].Value?.ToString();
					txtemail.Text = row.Cells["Email"].Value?.ToString();

					if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnSua")
					{
						txtmcc.Enabled = true;
						txttenncc.Enabled = true;
						txtdiachi.Enabled = true;
						txtsdt.Enabled = true;
						txtemail.Enabled = true;
					
					}
					if (dataGridView1.Columns[e.ColumnIndex].Name == "btnXoa")
					{
						string maNCC = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

						// Hiển thị hộp thoại xác nhận
						DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này này?", "Xác nhận",
							MessageBoxButtons.YesNo);

						if (result == DialogResult.Yes)
						{
							
							if (bllNCC.DeleteNhaCungCap(maNCC) != null)
							{
								// Xóa hàng trên DataGridView
								dataGridView1.Rows.RemoveAt(e.RowIndex);
								MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
							}
							else
							{
								MessageBox.Show("Xóa nhà cung cấp thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
							}
						}
					}
				}
			}
		}

		private void txtfind_TextChanged(object sender, EventArgs e)
		{
			string keyword = txtfind.Text.Trim();
			dataGridView1.DataSource = bllNCC.SearchNhaCungCap(keyword);
		}

		
		
		

	


		

		

	
	}
}
