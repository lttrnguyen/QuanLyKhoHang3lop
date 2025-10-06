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
	public partial class chitietkhohang : Form
	{
		public chitietkhohang()
		{
			InitializeComponent();
		}

		private void chitietkhohang_Load(object sender, EventArgs e)
		{
			LoadData();
			AddEditDeleteButtons();
		
		}
		private void LoadData()
		{
			tblChiTietKhoHangTableAdapter adapter = new tblChiTietKhoHangTableAdapter();
			dataGridView1.DataSource = adapter.GetData();

		}

		private void AddEditDeleteButtons()
		{
			// Kiểm tra nếu cột đã tồn tại, tránh tạo trùng
			if (dataGridView1.Columns["btnSua"] == null)
			{
				DataGridViewButtonColumn btnSua = new DataGridViewButtonColumn();
				btnSua.Name = "btnSua";
				btnSua.HeaderText = "Sửa";
				btnSua.Text = "Sửa";
				btnSua.UseColumnTextForButtonValue = true;
				btnSua.Width = 50;
				dataGridView1.Columns.Add(btnSua);
			}

			if (dataGridView1.Columns["btnXoa"] == null)
			{
				DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
				btnXoa.Name = "btnXoa";
				btnXoa.HeaderText = "Xóa";
				btnXoa.Text = "Xóa";
				btnXoa.UseColumnTextForButtonValue = true;
				btnXoa.Width = 50;
				dataGridView1.Columns.Add(btnXoa);
			}
		}
		private bool CheckInputValue()
		{
			if (string.IsNullOrWhiteSpace(txtmasp.Text))
			{
				MessageBox.Show("Mã sản phẩm không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtmasp.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txttensp.Text))
			{
				MessageBox.Show("Tên sản phẩm không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txttensp.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtsl.Text))
			{
				MessageBox.Show("số lượng không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtsl.Focus();
				return false;
			}
			return true;
		}
		private DTOKhoHang GetInfoKhoHang()
		{

			DTOKhoHang kho = new DTOKhoHang();
			kho.MaSanPham = txtmasp.Text.Trim();
			kho.TenSanPham = txttensp.Text.Trim();
			kho.SoLuong = int.Parse(txtsl.Text.Trim());
			kho.NgaySanXuat = dTPnsx.Value;
			kho.NgayHetHan = dTPnhh.Value;
			kho.MaKho = txtmakho.Text.Trim();
			kho.NgayCapNhat = DateTime.Now;
			return kho;
		}

		private void btncra_Click(object sender, EventArgs e)
		{
			if (CheckInputValue())
			{
				BLLkhohang bLLkhohang = new BLLkhohang();

				int result = bLLkhohang.AddKhoHang(GetInfoKhoHang()); // Gọi hàm thêm

				if (result == 0)
				{
					MessageBox.Show("Mã sản phẩm đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtmasp.Focus();
				}
				else
				{
					MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
			BLLkhohang bLLkhohang = new BLLkhohang();
			int result = bLLkhohang.UpdateKhoHang(GetInfoKhoHang()); // Gọi qua object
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
			txtmasp.Clear();
			txttensp.Clear();
			txtsl.Clear	();
			txtmakho.Clear();
			dTPnhh.Value=DateTime.Now;
			dTPnsx.Value=DateTime.Now;

		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == dataGridView1.Columns["btnXoa"].Index && e.RowIndex >= 0)
			{
				try
				{
					// Lấy mã nhân viên từ hàng được chọn
					string maSanPham = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

					// Hiển thị hộp thoại xác nhận
					DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sản phẩm này này?", "Xác nhận",
						MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

					if (result == DialogResult.Yes)
					{
						BLLkhohang bLLkhohang = new BLLkhohang();
						if (bLLkhohang.DeleteKhoHang(maSanPham) != null)
						{
							// Xóa hàng trên DataGridView
							dataGridView1.Rows.RemoveAt(e.RowIndex);
							MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("Xóa sản phẩm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
				DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

				txtmasp.Text = row.Cells["MaSanPham"].Value?.ToString(); 
				txttensp.Text = row.Cells["TenSanPham"].Value?.ToString();
				txtsl.Text = row.Cells["SoLuong"].Value?.ToString();
				dTPnsx.Text = row.Cells["NgaySanXuat"].Value?.ToString(); 
				dTPnhh.Text = row.Cells["NgayHetHan"].Value?.ToString(); 
				txtmakho.Text = row.Cells["MaKho"].Value?.ToString();
			
			}

			// Nếu nhấn vào nút "Sửa" thì bật chế độ chỉnh sửa
			if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnSua")
			{
				txtmasp.Enabled = true;
				txttensp.Enabled = true;
				txtsl.Enabled = true;
				dTPnsx.Enabled = true;
				dTPnhh.Enabled = true;
				txtmakho.Enabled = true;
			
				
			}
			else
			{
				txtmasp.Enabled = false;
				txttensp.Enabled = false;
				txtsl.Enabled = false;
				dTPnsx.Enabled = false;
				dTPnhh.Enabled =	false;
				txtmakho.Enabled = false;
			
			}
		}


		private void txtfindnv_TextChanged(object sender, EventArgs e)
		{
			BLLkhohang bLLkhohang = new BLLkhohang();
			
			string keyword = txtfindnv.Text.Trim();
			dataGridView1.DataSource = bLLkhohang.SearchKhoHang(keyword);
		}
	}
}
