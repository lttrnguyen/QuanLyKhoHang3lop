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
	public partial class nhanvien : Form
	{
		public nhanvien()
		{
			InitializeComponent();
		}
		

		private void tblNhanVienBindingNavigatorSaveItem_Click(object sender, EventArgs e)
		{
            this.Validate();
            this.tblNhanVienBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.quanlykhohangDataSet);

        }

		private void nhanvien_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'quanlykhohangDataSet.tblNhanVien' table. You can move, or remove it, as needed.
			LoadData();
			AddEditDeleteButtons();

		}
		private void LoadData()
		{
			this.tblNhanVienTableAdapter.Fill(this.quanlykhohangDataSet.tblNhanVien);
		}

		private void AddEditDeleteButtons()
		{
			// Kiểm tra nếu cột đã tồn tại, tránh tạo trùng
			if (tblNhanVienDataGridView.Columns["btnSua"] == null)
			{
				DataGridViewButtonColumn btnSua = new DataGridViewButtonColumn();
				btnSua.Name = "btnSua";
				btnSua.HeaderText = "Sửa";
				btnSua.Text = "Sửa";
				btnSua.UseColumnTextForButtonValue = true;
				btnSua.Width = 50;
				tblNhanVienDataGridView.Columns.Add(btnSua);
			}

			if (tblNhanVienDataGridView.Columns["btnXoa"] == null)
			{
				DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
				btnXoa.Name = "btnXoa";
				btnXoa.HeaderText = "Xóa";
				btnXoa.Text = "Xóa";
				btnXoa.UseColumnTextForButtonValue = true;
				btnXoa.Width = 50;
				tblNhanVienDataGridView.Columns.Add(btnXoa);
			}
		}
		private bool CheckInputValue()
		{
			if (string.IsNullOrWhiteSpace(txtmanv.Text))
			{
				MessageBox.Show("Mã nhân viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtmanv.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txttennv.Text))
			{
				MessageBox.Show("Tên nhân viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txttennv.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtdiachi.Text))
			{
				MessageBox.Show("Địa chỉ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtdiachi.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtsdt.Text))
			{
				MessageBox.Show("Số điện thoại không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtsdt.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txttuoi.Text))
			{
				MessageBox.Show("Tuổi không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txttuoi.Focus();
				return false;
			}
			if (!int.TryParse(txttuoi.Text, out _))
			{
				MessageBox.Show("Tuổi phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txttuoi.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(cbBgioitinh.Text))
			{
				MessageBox.Show("Giới tính không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cbBgioitinh.Focus();
				return false;
			}
			return true;
		}
		private DTOnhanvien GetInfoNhanVien()
		{
			return new DTOnhanvien()
			{
				MaNhanVien = txtmanv.Text.Trim(),
				TenNhanVien = txttennv.Text.Trim(),
				DiaChi = txtdiachi.Text.Trim(),
				SDT = txtsdt.Text.Trim(),
				Tuoi=txttuoi.Text.Trim(),
				GioiTinh=cbBgioitinh.Text.Trim(),

			};
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
			BLLnhanvien bllNhanVien = new BLLnhanvien();
			string keyword = txtfindnv.Text.Trim();
			tblNhanVienDataGridView.DataSource = bllNhanVien.SearchNhanVien(keyword);
		}

		private void tblNhanVienDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == tblNhanVienDataGridView.Columns["btnXoa"].Index && e.RowIndex >= 0)
			{
				try
				{
					// Lấy mã nhân viên từ hàng được chọn
					string maNhanVien = tblNhanVienDataGridView.Rows[e.RowIndex].Cells[0].Value.ToString();

					// Hiển thị hộp thoại xác nhận
					DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận",
						MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

					if (result == DialogResult.Yes)
					{
						BLLnhanvien bllNhanVien = new BLLnhanvien();
						if (bllNhanVien.DeleteNhanVien(maNhanVien) != null)
						{
							// Xóa hàng trên DataGridView
							tblNhanVienDataGridView.Rows.RemoveAt(e.RowIndex);
							MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}

			// Lấy thông tin từ dòng được chọn
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = tblNhanVienDataGridView.Rows[e.RowIndex];

				txtmanv.Text = row.Cells[0].Value?.ToString(); // Mã nhân viên
				txttennv.Text = row.Cells[1].Value?.ToString(); // Tên nhân viên
				txtdiachi.Text = row.Cells[2].Value?.ToString(); // Địa chỉ
				txtsdt.Text = row.Cells[3].Value?.ToString(); // Số điện thoại
				txttuoi.Text = row.Cells[4].Value?.ToString(); // Tuổi
				cbBgioitinh.Text = row.Cells[5].Value?.ToString(); // Giới tính
			}

			// Nếu nhấn vào nút "Sửa" thì bật chế độ chỉnh sửa
			if (e.RowIndex >= 0 && tblNhanVienDataGridView.Columns[e.ColumnIndex].Name == "btnSua")
			{
				txtmanv.Enabled = true;
				txttennv.Enabled = true;
				txtdiachi.Enabled = true;
				txtsdt.Enabled = true;
				txttuoi.Enabled = true;
				cbBgioitinh.Enabled = true;
			}
			else
			{
				txtmanv.Enabled = false;
				txttennv.Enabled = false;
				txtdiachi.Enabled = false;
				txtsdt.Enabled = false;
				txttuoi.Enabled = false;
				cbBgioitinh.Enabled = false;
			}
		}

		private void btncra_Click(object sender, EventArgs e)
		{
			if (CheckInputValue())
			{
				BLLnhanvien bllNhanVien = new BLLnhanvien(); // Khởi tạo đối tượng BLL nhân viên

				int result = bllNhanVien.InsertNhanVien(GetInfoNhanVien()); // Gọi hàm thêm

				if (result == 0)
				{
					MessageBox.Show("Mã nhân viên đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtmanv.Focus();
				}
				else
				{
					MessageBox.Show("Thêm mới nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadData(); // Gọi hàm để load lại dữ liệu lên DataGridView
				}
			}
			else
			{
				MessageBox.Show("Vui lòng kiểm tra lại thông tin đầu vào!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnluu_Click(object sender, EventArgs e)
		{
			BLLnhanvien bllNhanVien = new BLLnhanvien();
			int result = bllNhanVien.UpdateNhanVien(GetInfoNhanVien()); // Gọi qua object
			if (result > 0)
			{
				MessageBox.Show("Cập nhật thông tin sản phẩm thành công!");
				LoadData();
				btncl.PerformClick();
			}
			else
			{
				MessageBox.Show("Cập nhật thất bại! Kiểm tra lại thông tin.");
			}
		}
	}
}
