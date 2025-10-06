using CrystalDecisions.CrystalReports.Engine;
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
	public partial class baocaoxuatngay : Form
	{
		public baocaoxuatngay()
		{
			InitializeComponent();
		}

		private void baocaoxuatngay_Load(object sender, EventArgs e)
		{
			ReportDocument rpt = new ReportDocument();

			// Nạp file báo cáo (.rpt) từ đường dẫn
			rpt.Load(@"C:\Users\nng19\source\repos\Quanlykhohang3lop\PresentationLayer\baocaoxuattheongay.rpt");

			// Gán báo cáo cho CrystalReportViewer
			crystalReportViewer1.ReportSource = rpt;
			crystalReportViewer1.Refresh();
		}
	}
}
