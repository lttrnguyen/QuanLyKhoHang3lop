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
	public partial class danhmuchang : Form
	{
		public danhmuchang()
		{
			InitializeComponent();
		}

		private void danhmuchang_Load(object sender, EventArgs e)
		{
			tblDanhMucTableAdapter adapter = new tblDanhMucTableAdapter();
			dgvDanhMuc.DataSource = adapter.GetData();
			LoadData();
			AddEditDeleteButtons();
		}


		private void LoadData()
		{
			BLLdanhmuc bll = new BLLdanhmuc();
			dgvDanhMuc.DataSource = bll.SearchDanhMuc("");
			
		}

		private void AddEditDeleteButtons()
		{
			if (dgvDanhMuc.Columns["btnSua"] == null)
			{
				DataGridViewButtonColumn btnSua = new DataGridViewButtonColumn();
				btnSua.Name = "btnSua";
				btnSua.HeaderText = "Sửa";
				btnSua.Text = "Sửa";
				btnSua.UseColumnTextForButtonValue = true;
				btnSua.Width = 50;
				dgvDanhMuc.Columns.Add(btnSua);
			}

			if (dgvDanhMuc.Columns["btnXoa"] == null)
			{
				DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
				btnXoa.Name = "btnXoa";
				btnXoa.HeaderText = "Xóa";
				btnXoa.Text = "Xóa";
				btnXoa.UseColumnTextForButtonValue = true;
				btnXoa.Width = 50;
				dgvDanhMuc.Columns.Add(btnXoa);
			}
		}

		private bool CheckInputValue()
		{
			if (string.IsNullOrWhiteSpace(txtmadm.Text))
			{
				MessageBox.Show("Mã danh mục không được để trống!");
				txtmadm.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txttendm.Text))
			{
				MessageBox.Show("Tên danh mục không được để trống!");
				txttendm.Focus();
				return false;
			}
			return true;
		}

		private DTOdanhmuc GetInfoDanhMuc()
		{
			return new DTOdanhmuc()
			{
				MaDanhMuc = txtmadm.Text.Trim(),
				TenDanhMuc = txttendm.Text.Trim()
			};
		}


		private void btncr_Click(object sender, EventArgs e)
		{
			if (CheckInputValue())
			{
				BLLdanhmuc bll = new BLLdanhmuc();
				int kq = bll.CreateDanhMuc(GetInfoDanhMuc());
				if (kq == 1)
				{
					MessageBox.Show("Thêm thành công!");
					LoadData();
				}
				else if (kq == -1)
				{
					MessageBox.Show("Mã danh mục đã tồn tại!");
				}
				else
				{
					MessageBox.Show("Thêm thất bại!");
				}
			}
		}

		private void btsav_Click(object sender, EventArgs e)
		{
			if (CheckInputValue())
			{
				BLLdanhmuc bll = new BLLdanhmuc();
				int kq = bll.UpdateDanhMuc(GetInfoDanhMuc());
				if (kq > 0)
				{
					MessageBox.Show("Cập nhật thành công!");
					LoadData();
				}
				else
				{
					MessageBox.Show("Cập nhật thất bại hoặc mã không tồn tại!");
				}
			}
		}

		private void dgvDanhMuc_CellClick_1(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
				txtmadm.Text = row.Cells["MaDanhMuc"].Value?.ToString();
				txttendm.Text = row.Cells["TenDanhMuc"].Value?.ToString();

				// Sửa
				if (dgvDanhMuc.Columns[e.ColumnIndex].Name == "btnSua")
				{
					txtmadm.Enabled = true; // Không cho sửa mã
					txttendm.Enabled = true;
				}

				// Xóa
				if (dgvDanhMuc.Columns[e.ColumnIndex].Name == "btnXoa")
				{
					string ma = row.Cells["MaDanhMuc"].Value?.ToString();
					DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
					if (result == DialogResult.Yes)
					{
						BLLdanhmuc bll = new BLLdanhmuc();
						int kq = bll.DeleteDanhMuc(ma);
						if (kq > 0)
						{
							MessageBox.Show("Xóa thành công!");
							LoadData();
						}
						else
						{
							MessageBox.Show("Xóa thất bại hoặc không tồn tại.");
						}
					}
				}
			}
		}
	}
}
