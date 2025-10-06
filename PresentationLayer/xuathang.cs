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
	public partial class xuathang : Form
	{
		private List<DTOChiTietXuatHang> danhSachTam = new List<DTOChiTietXuatHang>();
		public xuathang()
		{
			InitializeComponent();
		}

		private void LoadData()
		{
			tblChiTietXuatHangTableAdapter adapter = new tblChiTietXuatHangTableAdapter();
			dataGridView1.DataSource = adapter.GetData();
			tblChiTietKhoHangTableAdapter ttkho = new tblChiTietKhoHangTableAdapter();
			dataGridView2.DataSource = ttkho.GetDataBy();
			foreach (DataGridViewColumn col in dataGridView2.Columns)
			{
				if (col.Name != "MaSanPham" && col.Name != "TenSanPham" && col.Name != "SoLuong")
				{
					col.Visible = false;
				}
			}
			tblNhanVienTableAdapter adapter1 = new tblNhanVienTableAdapter();
			tenNhanVienComboBox.DataSource = adapter1.GetDataBy4();

			tenNhanVienComboBox.DisplayMember = "TenNhanVien"; // Hiển thị tên nhân viên
			tenNhanVienComboBox.ValueMember = "MaNhanVien";

		}


		private void xuathang_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'quanlykhohangDataSet.tblNhanVien' table. You can move, or remove it, as needed.

			LoadData();
			groupBox1.Visible = false;
			tenNhanVienComboBox.SelectedIndex = -1;
			

		}
		private BLLXuatHang bllXH = new BLLXuatHang();
		private void button1_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtmaxh.Text) || string.IsNullOrWhiteSpace(txtmanv.Text))
			{
				MessageBox.Show("⚠️ Vui lòng nhập đầy đủ Mã xuất hàng và Mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			string maXH = txtmaxh.Text.Trim();
			string maNV = txtmanv.Text.Trim();
			if (bllXH.KiemTraMaXuatHangTonTai(maXH))
			{
				MessageBox.Show("❌ Mã xuất hàng đã tồn tại. Vui lòng nhập mã khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			DTOXuatHang xh = new DTOXuatHang
			{
				MaXuatHang = maXH,
				MaNhanVien = maNV
			};

			try
			{
				bool result = bllXH.ThemXuatHang(xh);
				if (result)
				{
					MessageBox.Show("✅ Tạo phiếu xuất hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					txtmaxh.Enabled = false;
					txtmanv.Enabled = false;
					groupBox1.Visible = true;
				}
				else
				{
					MessageBox.Show("❌ Tạo phiếu xuất hàng thất bại. Vui lòng kiểm tra lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			catch (Exception ex)
			{
				// Hiển thị thông báo lỗi từ tầng DAL (ví dụ: mã nhân viên không tồn tại)
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private BLLChiTietXuatHang bllCT = new BLLChiTietXuatHang();
	
	

		private void button3_Click(object sender, EventArgs e)
		{
			txtmaxh.Enabled = true;
			txtmanv.Enabled = true;
			groupBox1.Visible = false;
		}

		private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
		{


		}

		private void maNhanVienListBox_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void maNhanVienLabel_Click(object sender, EventArgs e)
		{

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

		private void button4_Click(object sender, EventArgs e)
		{
			if(txtmaxh.Text.Trim()==""&&txtmanv.Text.Trim()=="")
			{
				MessageBox.Show("Hãy nhập đầy đủ thông tin.");
				return;

			}	
			string maSP = txtmasp.Text.Trim();
			string soLuongText = txtsoluong.Text.Trim();
			string maXuat = txtmaxh.Text.Trim();

			if (string.IsNullOrEmpty(maSP))
			{
				MessageBox.Show("Vui lòng chọn sản phẩm cần xuất.");
				return;
			}

			if (string.IsNullOrEmpty(soLuongText) || !int.TryParse(soLuongText, out int soLuongMoi) || soLuongMoi <= 0)
			{
				MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).");
				return;
			}

			var adapter = new tblChiTietKhoHangTableAdapter();
			var dt = adapter.GetData().Where(row => row.MaSanPham == maSP).ToList();

			if (dt.Count == 0)
			{
				MessageBox.Show("❌ Mã sản phẩm không tồn tại trong kho!");
				return;
			}

			int soLuongTon = dt[0].SoLuong;
			var spTonTai = danhSachTam.FirstOrDefault(x => x.MaSanPham == maSP);
			int tongSoLuong = soLuongMoi + (spTonTai != null ? spTonTai.SoLuong : 0);

			if (tongSoLuong > soLuongTon)
			{
				MessageBox.Show("❌ Số lượng trong kho không đủ! Tồn kho hiện tại: " + soLuongTon);
				return;
			}

			if (spTonTai != null)
			{
				spTonTai.SoLuong += soLuongMoi;
				spTonTai.NgayCapNhat = DateTime.Now;
			}
			else
			{
				DTOChiTietXuatHang ct = new DTOChiTietXuatHang()
				{
					MaXuatHang = maXuat,
					MaSanPham = maSP,
					SoLuong = soLuongMoi,
					NgayCapNhat = DateTime.Now
				};

				danhSachTam.Add(ct);
			}

			// Cập nhật lại DataGridView
			dataGridView3.DataSource = null;
			dataGridView3.DataSource = danhSachTam;

			txtmasp.Clear();
			txtsoluong.Clear();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			if (danhSachTam.Count == 0)
			{
				MessageBox.Show("Danh sách xuất hàng đang trống!");
				return;
			}

			bool allSuccess = true;

			foreach (var ct in danhSachTam)
			{
				bool result = bllCT.ThemChiTietXuat(ct);
				if (!result)
				{
					allSuccess = false;
					break;
				}
			}

			if (allSuccess)
			{
				{
					DialogResult result = MessageBox.Show(
						"✅ Xuất hàng thành công. Bạn có muốn tạo hóa đơn xuất hàng?",
						"Thông báo",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Question);
					if (result == DialogResult.Yes)
					{
						// ✅ Hiển thị báo cáo
						formhoadonxuathang frm = new formhoadonxuathang(danhSachTam);
						frm.ShowDialog();
						LoadData();
						// Xóa danh sách tạm và làm sạch giao diện
						danhSachTam.Clear();
						dataGridView3.DataSource = null;
					}
					else if (result == DialogResult.No)
					{
						// Người dùng chọn "No"
						// Không tạo hóa đơn
						MessageBox.Show("Không tạo hóa đơn.");
						danhSachTam.Clear();
						dataGridView3.DataSource = null;
					}
				}

				}
			else
			{
				MessageBox.Show("❌ Xuất hàng thất bại trong quá trình ghi vào CSDL.");
			}
		}

		private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				txtmasp.Text = dataGridView2.Rows[e.RowIndex].Cells["MaSanPham"].Value.ToString();
			}
		}
	}
}

