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
	public partial class Formhoadonnhap : Form
	{
		private List<DTOChiTietNhapHang> danhSach;
		public Formhoadonnhap(List<DTOChiTietNhapHang> ds)
		{
			InitializeComponent();
			this.danhSach = ds;
		}

		private void Formhoadonnhap_Load(object sender, EventArgs e)
		{
			rpthoadonnhaphang report = new rpthoadonnhaphang();
			report.SetDataSource(danhSach);
			crystalReportViewer1.ReportSource = report;

		}
	}
}
