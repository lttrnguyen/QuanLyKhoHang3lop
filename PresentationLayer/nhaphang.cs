using BusinessLogicLayer;
using DataTransferObjectLayer;
using PresentationLayer.QuanlykhohangDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
	public partial class nhaphang : Form
	{
		private List<DTOChiTietNhapHang> danhSachTam = new List<DTOChiTietNhapHang>();
		private BLLnhaphang nhapHangBLL = new BLLnhaphang();
		public nhaphang()
		{
			InitializeComponent();
		}
		private void LoadData()
		{
			tblChiTietNhapHangTableAdapter adapter = new tblChiTietNhapHangTableAdapter();
			dataGridView1.DataSource = adapter.GetData();
			tblNhanVienTableAdapter adapter1 = new tblNhanVienTableAdapter();
			tenNhanVienComboBox.DataSource = adapter1.GetDataBy4();
			tenNhanVienComboBox.DisplayMember = "TenNhanVien";
			tenNhanVienComboBox.ValueMember ="MaNhanVien";
		

		}
		private void AddEditDeleteButtons()
		{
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

		private void btnctnhap_Click(object sender, EventArgs e)
		{
			{

				string maNhapHang = txtmanh.Text;

				string maKho = txtmakho.Text;
				string maNhanVien = txtmanv.Text;
				DateTime ngayCapNhat = DateTime.Now;
				BLLnhaphang nhapHangBLL = new BLLnhaphang();
				if (nhapHangBLL.KiemTraMaNhapHangTonTai(maNhapHang))
				{
					MessageBox.Show("❌ Mã nhập hàng đã tồn tại. Vui lòng nhập mã khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}


				nhapHangBLL.ThemNhapHang(maNhapHang, maKho, maNhanVien);

				nhapHangBLL.Themkhohang(maKho, ngayCapNhat);

				MessageBox.Show("Đã tạo phiếu nhập hàng thành công, vui lòng nhập chi tiết nhập hàng");

				// Mở khóa chi tiết nhập hàng
				txtmanh.Enabled = false;
				txtmanv.Enabled = false;
				txtmakho.Enabled = false;
				groupBox1.Visible = true;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (danhSachTam.Count == 0)
			{
				MessageBox.Show("Vui lòng thêm chi tiết nhập hàng vào danh sách tạm.");
				return;
			}

			string maNhap = txtmanh.Text.Trim();
			string maKho = txtmakho.Text.Trim();
			string tenSP = btnluutt.Text.Trim();
			string maDanhMuc = txtdanhmuc.Text.Trim();
			DateTime ngayCapNhat = DateTime.Now;

			foreach (var ct in danhSachTam)
			{

				nhapHangBLL.ThemChiTietNhapHang(ct.MaNhapHang, ct.MaSanPham, ct.MaNCC, ct.TenSanPham, ct.SoLuong, ct.Gia, ct.NgayCapNhat);
				nhapHangBLL.ThemChiTietKhoHang(ct.MaSanPham, ct.TenSanPham, ct.SoLuong, ct.NgaySanXuat, ct.NgayHetHan, DateTime.Now, maKho, maNhap);
				nhapHangBLL.CapNhatSanPham(ct.MaSanPham, ct.TenSanPham, ct.MaDanhMuc);
				nhapHangBLL.Themdanhmuc(ct.MaDanhMuc);
				nhapHangBLL.ThemNCC(ct.MaNCC);
				nhapHangBLL.Themkhohang(maKho,ngayCapNhat);
			}


			DialogResult result = MessageBox.Show(
						"✅ Nhập hàng thành công. Bạn có muốn tạo hóa đơn nhập hàng?",
						"Thông báo",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Question);
			LoadData();
			if (result == DialogResult.Yes)
			{

				// 👉 Tại đây bạn gọi Crystal Report
				Formhoadonnhap report = new Formhoadonnhap(danhSachTam); // tạo form hiển thị báo cáo
				report.Show();

				// Reset form
				danhSachTam.Clear();
				dataGridView2.DataSource = null;
				groupBox1.Visible = false;
				txtmanh.Enabled = true;
				txtmakho.Enabled = true;
				txtmanv.Enabled = true;
				txtmasp.Clear();
				txtdanhmuc.Clear();
				txtgia.Clear();
				txtmancc.Clear();
				btnluutt.Clear();
				txtsoluong.Clear();
				dtPhsd.Value = DateTime.Now;
				dTPnsx.Value = DateTime.Now;
				txtmanh.Clear();
				txtmakho.Clear();
				txtmanv.Clear	();
				tenNhanVienComboBox.SelectedIndex = -1;

			}
			else if (result == DialogResult.No)
			{
				// Người dùng chọn "No"
				// Không tạo hóa đơn
				MessageBox.Show("Không tạo hóa đơn.");
				danhSachTam.Clear();
				dataGridView2.DataSource = null;
				groupBox1.Visible = false;
				txtmanh.Enabled = true;
				txtmakho.Enabled = true;
				txtmanv.Enabled = true;
				txtmasp.Clear();
				txtdanhmuc.Clear();
				txtgia.Clear();
				txtmancc.Clear();
				btnluutt.Clear();
				txtsoluong.Clear();
				dtPhsd.Value = DateTime.Now;
				dTPnsx.Value = DateTime.Now;
				txtmanh.Clear();
				txtmakho.Clear();
				txtmanv.Clear();
				tenNhanVienComboBox.SelectedIndex = -1;
			}
		}

		private void nhaphang_Load(object sender, EventArgs e)
		{
            // TODO: This line of code loads data into the 'quanlykhohangDataSet.tblNhanVien' table. You can move, or remove it, as needed.
            this.tblNhanVienTableAdapter.Fill(this.quanlykhohangDataSet.tblNhanVien);
            groupBox1.Visible = false;
			AddEditDeleteButtons();
			LoadData();
			comboBox1.SelectedIndex= 0;
			tenNhanVienComboBox.SelectedIndex = -1;
			
		}
		private BLLnhaphang bll = new BLLnhaphang();
		private void LoadDuLieu(string tieuChi)
		{
			dataGridView1.DataSource = bll.LayKhoHangTheoTieuChi(tieuChi);
		}
		private void button3_Click(object sender, EventArgs e)
		{
			txtmanh.Enabled = true;
			txtmanv.Enabled = true;
			txtmakho.Enabled = true;
			groupBox1.Visible = false;
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			string tieuChi = "";
			switch (comboBox1.SelectedItem.ToString())
			{
				case "Ngày cập nhật mới nhất":
					tieuChi = "NgayMoiNhat"; break;
				case "Số lượng tăng dần":
					tieuChi = "SoLuongTang"; break;
				case "Số lượng giảm dần":
					tieuChi = "SoLuongGiam"; break;
				
			}
			LoadDuLieu(tieuChi);
		}

		private void tenNhanVienComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{

			if (tenNhanVienComboBox.SelectedIndex >= 0 && tenNhanVienComboBox.SelectedValue != null)
			{
				if (tenNhanVienComboBox.SelectedValue is string || tenNhanVienComboBox.SelectedValue is int)
				{
					txtmanv.Text = tenNhanVienComboBox.SelectedValue.ToString();
				}
			}
			else
			{
				txtmanv.Text = "";
			}
		}

		private void txtmanv_TextChanged(object sender, EventArgs e)
		{
			string maNV = txtmanv.Text.Trim();

			if (tenNhanVienComboBox.DataSource != null && !string.IsNullOrEmpty(maNV))
			{
				for (int i = 0; i < tenNhanVienComboBox.Items.Count; i++)
				{
					var row = tenNhanVienComboBox.Items[i] as DataRowView;
					if (row != null && row["MaNhanVien"].ToString() == maNV)
					{
						tenNhanVienComboBox.SelectedIndex = i;
						return;
					}
				}
				tenNhanVienComboBox.SelectedIndex = -1;
			}

		}

		private void Btnthem_Click(object sender, EventArgs e)
		{

			string maNhap = txtmanh.Text.Trim();
			string maSP = txtmasp.Text.Trim();
			string tenSP = btnluutt.Text.Trim();
			string maDanhMuc = txtdanhmuc.Text.Trim();
			string maNCC = txtmancc.Text.Trim();

			if (!int.TryParse(txtsoluong.Text, out int soLuong) || !decimal.TryParse(txtgia.Text, out decimal gia))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
				return;
			}

			DateTime ngaySanXuat = dTPnsx.Value;
			DateTime ngayHetHan = dtPhsd.Value;
			DateTime ngayCapNhat = DateTime.Now;

			// Kiểm tra nếu đã có trong danh sách tạm thì cập nhật số lượng và giá
			var chiTiet = danhSachTam.FirstOrDefault(ct => ct.MaSanPham == maSP);
			if (chiTiet != null)
			{
				chiTiet.SoLuong += soLuong;
				chiTiet.Gia += gia; // hoặc giữ nguyên giá ban đầu nếu muốn
				chiTiet.NgayCapNhat = ngayCapNhat;
			}
			else
			{
				danhSachTam.Add(new DTOChiTietNhapHang
				{
					MaNhapHang = maNhap,
					MaSanPham = maSP,
					TenSanPham = tenSP,
					MaDanhMuc = maDanhMuc,
					MaNCC = maNCC,
					SoLuong = soLuong,
					Gia = gia,
					NgaySanXuat = ngaySanXuat,
					NgayHetHan = ngayHetHan,
					NgayCapNhat = ngayCapNhat
				});
			}
			if (!dataGridView2.Columns.Contains("Xoa"))
			{
				DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
				btnXoa.HeaderText = "Xóa";
				btnXoa.Text = "❌";
				btnXoa.UseColumnTextForButtonValue = true;
				btnXoa.Name = "Xoa";
				btnXoa.Width = 50;
				dataGridView2.Columns.Add(btnXoa);
			}

			// Refresh DataGridView
			dataGridView2.DataSource = null;
			dataGridView2.DataSource = danhSachTam;
		}
		private void btnxoact_Click(object sender, EventArgs e)
		{
			txtmasp.Clear();
			txtdanhmuc.Clear();
			txtgia.Clear();
			txtmancc.Clear();
			btnluutt.Clear();
			txtsoluong.Clear();
			dtPhsd.Value = DateTime.Now;
			dTPnsx.Value = DateTime.Now;
		
		}

		private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			
			// Kiểm tra nếu người dùng bấm vào cột "Xoa"
			if (e.ColumnIndex == dataGridView2.Columns["Xoa"].Index && e.RowIndex >= 0)
			{
				// Lấy mã sản phẩm từ hàng được chọn
				string maSP = dataGridView2.Rows[e.RowIndex].Cells["MaSanPham"].Value.ToString();

				// Xác nhận xóa
				DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm '{maSP}' khỏi danh sách tạm?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
				if (result == DialogResult.Yes)
				{
					// Xóa khỏi danh sách tạm
					danhSachTam.RemoveAll(x => x.MaSanPham == maSP);

					// Cập nhật lại DataGridView
					dataGridView2.Columns.Clear(); // Xóa hết cột cũ để tránh trùng cột "Xóa"
					dataGridView2.DataSource = null;
					dataGridView2.DataSource = danhSachTam;

					// Thêm lại nút "Xóa"
					if (!dataGridView2.Columns.Contains("Xoa"))
					{
						DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
						btnXoa.HeaderText = "Xóa";
						btnXoa.Text = "❌";
						btnXoa.UseColumnTextForButtonValue = true;
						btnXoa.Name = "Xoa";
						btnXoa.Width = 50;
						dataGridView2.Columns.Add(btnXoa);
					}
				}
			}
		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == dataGridView1.Columns["btnXoa"].Index && e.RowIndex >= 0)
			{
				try
				{
					// Lấy mã nhân viên từ hàng được chọn
					string maNhanVien = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

					// Hiển thị hộp thoại xác nhận
					DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn dòng nhập hàng này?", "Xác nhận",
						MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

					string maNhapHang = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

					if (result == DialogResult.Yes)
					{
						BLLnhaphang bLLnhaphang = new BLLnhaphang();

						if (bLLnhaphang.XoaNhapHang(maNhapHang) != null)
						{
							// Xóa hàng trên DataGridView
							dataGridView1.Rows.RemoveAt(e.RowIndex);
							MessageBox.Show("Xóa nhập hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("Xóa nhập hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			BLLnhaphang bll = new BLLnhaphang();

			foreach (DataGridViewRow row in dataGridView1.Rows)
			{
				if (!row.IsNewRow)
				{
					string maNhapHang = row.Cells["MaNhapHang"].Value?.ToString();
					string maSanPham = row.Cells["MaSanPham"].Value?.ToString();
					string maNCC = row.Cells["MaNCC"].Value?.ToString();
					string tenSanPham = row.Cells["TenSanPham"].Value?.ToString();
					int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
					decimal gia = Convert.ToDecimal(row.Cells["Gia"].Value);
					DateTime ngayCapNhat = Convert.ToDateTime(row.Cells["NgayCapNhat"].Value);

					bll.CapNhatChiTietNhapHang(maNhapHang, maSanPham, maNCC, tenSanPham, soLuong, gia, ngayCapNhat);
				}
			}

			MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}
}
