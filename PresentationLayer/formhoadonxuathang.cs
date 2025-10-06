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
	public partial class formhoadonxuathang : Form
	{
		private List<DTOChiTietXuatHang> danhSach;
		public formhoadonxuathang(List<DTOChiTietXuatHang> ds)
		{

			InitializeComponent();
			this.danhSach = ds;
		}

		private void formhoadonxuathang_Load(object sender, EventArgs e)
		{
			rpthoadonxuathang report = new rpthoadonxuathang();
			report.SetDataSource(danhSach);
			crystalReportViewer1.ReportSource = report;
		}
	}
}
