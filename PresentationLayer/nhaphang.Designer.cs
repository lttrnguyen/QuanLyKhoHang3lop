namespace PresentationLayer
{
	partial class nhaphang
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.Windows.Forms.Label tenNhanVienLabel;
			this.button3 = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.btnctnhap = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtmakho = new System.Windows.Forms.TextBox();
			this.txtmanh = new System.Windows.Forms.TextBox();
			this.button2 = new System.Windows.Forms.Button();
			this.txtsoluong = new System.Windows.Forms.TextBox();
			this.txtmasp = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.btnxoact = new System.Windows.Forms.Button();
			this.dtPhsd = new System.Windows.Forms.DateTimePicker();
			this.dTPnsx = new System.Windows.Forms.DateTimePicker();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.txtdanhmuc = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.txtgia = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.btnluutt = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.txtmancc = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label6 = new System.Windows.Forms.Label();
			this.txtmanv = new System.Windows.Forms.TextBox();
			this.tblXuatHangTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblXuatHangTableAdapter();
			this.tableAdapterManager = new PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager();
			this.quanlykhohangDataSet = new PresentationLayer.QuanlykhohangDataSet();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.tblNhapXuatBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.tblNhanVienBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.tblNhanVienTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter();
			this.tenNhanVienComboBox = new System.Windows.Forms.ComboBox();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.Btnthem = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			tenNhanVienLabel = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhapXuatBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
			this.SuspendLayout();
			// 
			// tenNhanVienLabel
			// 
			tenNhanVienLabel.AutoSize = true;
			tenNhanVienLabel.Location = new System.Drawing.Point(890, 75);
			tenNhanVienLabel.Name = "tenNhanVienLabel";
			tenNhanVienLabel.Size = new System.Drawing.Size(79, 13);
			tenNhanVienLabel.TabIndex = 27;
			tenNhanVienLabel.Text = "Tên nhân viên:";
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(1080, 132);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(128, 23);
			this.button3.TabIndex = 24;
			this.button3.Text = "thay đổi mã nhập hàng";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(893, 48);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(46, 13);
			this.label2.TabIndex = 21;
			this.label2.Text = "Mã kho:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(893, 22);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(76, 13);
			this.label1.TabIndex = 20;
			this.label1.Text = "Mã nhâp hàng";
			// 
			// btnctnhap
			// 
			this.btnctnhap.Location = new System.Drawing.Point(893, 132);
			this.btnctnhap.Name = "btnctnhap";
			this.btnctnhap.Size = new System.Drawing.Size(137, 23);
			this.btnctnhap.TabIndex = 19;
			this.btnctnhap.Text = "Nhập chi tiết nhập hàng";
			this.btnctnhap.UseVisualStyleBackColor = true;
			this.btnctnhap.Click += new System.EventHandler(this.btnctnhap_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(17, 130);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(52, 13);
			this.label4.TabIndex = 12;
			this.label4.Text = "Số lượng:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(18, 32);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(74, 13);
			this.label3.TabIndex = 11;
			this.label3.Text = "Mã sản phẩm:";
			// 
			// txtmakho
			// 
			this.txtmakho.Location = new System.Drawing.Point(1003, 45);
			this.txtmakho.Name = "txtmakho";
			this.txtmakho.Size = new System.Drawing.Size(187, 20);
			this.txtmakho.TabIndex = 17;
			// 
			// txtmanh
			// 
			this.txtmanh.Location = new System.Drawing.Point(1003, 19);
			this.txtmanh.Name = "txtmanh";
			this.txtmanh.Size = new System.Drawing.Size(187, 20);
			this.txtmanh.TabIndex = 16;
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(1157, 575);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 23);
			this.button2.TabIndex = 3;
			this.button2.Text = "Nhập hàng";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// txtsoluong
			// 
			this.txtsoluong.Location = new System.Drawing.Point(110, 127);
			this.txtsoluong.Name = "txtsoluong";
			this.txtsoluong.Size = new System.Drawing.Size(168, 20);
			this.txtsoluong.TabIndex = 1;
			// 
			// txtmasp
			// 
			this.txtmasp.Location = new System.Drawing.Point(110, 29);
			this.txtmasp.Name = "txtmasp";
			this.txtmasp.Size = new System.Drawing.Size(168, 20);
			this.txtmasp.TabIndex = 0;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.btnxoact);
			this.groupBox1.Controls.Add(this.dtPhsd);
			this.groupBox1.Controls.Add(this.dTPnsx);
			this.groupBox1.Controls.Add(this.label11);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.txtdanhmuc);
			this.groupBox1.Controls.Add(this.label10);
			this.groupBox1.Controls.Add(this.txtgia);
			this.groupBox1.Controls.Add(this.label9);
			this.groupBox1.Controls.Add(this.btnluutt);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.txtmancc);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.txtsoluong);
			this.groupBox1.Controls.Add(this.txtmasp);
			this.groupBox1.Location = new System.Drawing.Point(872, 178);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(336, 275);
			this.groupBox1.TabIndex = 18;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chi tiết nhập hàng";
			// 
			// btnxoact
			// 
			this.btnxoact.Location = new System.Drawing.Point(208, 246);
			this.btnxoact.Name = "btnxoact";
			this.btnxoact.Size = new System.Drawing.Size(110, 23);
			this.btnxoact.TabIndex = 31;
			this.btnxoact.Text = "Xóa thông tin";
			this.btnxoact.UseVisualStyleBackColor = true;
			this.btnxoact.Click += new System.EventHandler(this.btnxoact_Click);
			// 
			// dtPhsd
			// 
			this.dtPhsd.Location = new System.Drawing.Point(111, 207);
			this.dtPhsd.Name = "dtPhsd";
			this.dtPhsd.Size = new System.Drawing.Size(168, 20);
			this.dtPhsd.TabIndex = 26;
			// 
			// dTPnsx
			// 
			this.dTPnsx.Location = new System.Drawing.Point(111, 181);
			this.dTPnsx.Name = "dTPnsx";
			this.dTPnsx.Size = new System.Drawing.Size(168, 20);
			this.dTPnsx.TabIndex = 25;
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(18, 187);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(78, 13);
			this.label11.TabIndex = 24;
			this.label11.Text = "Ngày sản xuất:";
			// 
			// label12
			// 
			this.label12.AutoSize = true;
			this.label12.Location = new System.Drawing.Point(18, 214);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(74, 13);
			this.label12.TabIndex = 23;
			this.label12.Text = "Ngày hết hạn:";
			// 
			// txtdanhmuc
			// 
			this.txtdanhmuc.Location = new System.Drawing.Point(110, 54);
			this.txtdanhmuc.Name = "txtdanhmuc";
			this.txtdanhmuc.Size = new System.Drawing.Size(168, 20);
			this.txtdanhmuc.TabIndex = 20;
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(17, 57);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(75, 13);
			this.label10.TabIndex = 19;
			this.label10.Text = "Mã danh mục:";
			// 
			// txtgia
			// 
			this.txtgia.Location = new System.Drawing.Point(110, 154);
			this.txtgia.Name = "txtgia";
			this.txtgia.Size = new System.Drawing.Size(168, 20);
			this.txtgia.TabIndex = 18;
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(17, 157);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(26, 13);
			this.label9.TabIndex = 17;
			this.label9.Text = "Giá:";
			// 
			// btnluutt
			// 
			this.btnluutt.Location = new System.Drawing.Point(110, 104);
			this.btnluutt.Name = "btnluutt";
			this.btnluutt.Size = new System.Drawing.Size(168, 20);
			this.btnluutt.TabIndex = 16;
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(17, 107);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(75, 13);
			this.label8.TabIndex = 15;
			this.label8.Text = "Tên sản phẩm";
			// 
			// txtmancc
			// 
			this.txtmancc.Location = new System.Drawing.Point(110, 78);
			this.txtmancc.Name = "txtmancc";
			this.txtmancc.Size = new System.Drawing.Size(168, 20);
			this.txtmancc.TabIndex = 14;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(17, 81);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(94, 13);
			this.label7.TabIndex = 13;
			this.label7.Text = "Mã nhà cung cấp:";
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(37, 48);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(813, 405);
			this.dataGridView1.TabIndex = 15;
			this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(892, 103);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(75, 13);
			this.label6.TabIndex = 25;
			this.label6.Text = "Mã nhân viên:";
			// 
			// txtmanv
			// 
			this.txtmanv.Location = new System.Drawing.Point(1003, 96);
			this.txtmanv.Name = "txtmanv";
			this.txtmanv.Size = new System.Drawing.Size(187, 20);
			this.txtmanv.TabIndex = 26;
			this.txtmanv.TextChanged += new System.EventHandler(this.txtmanv_TextChanged);
			// 
			// tblXuatHangTableAdapter
			// 
			this.tblXuatHangTableAdapter.ClearBeforeFill = true;
			// 
			// tableAdapterManager
			// 
			this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
			this.tableAdapterManager.Connection = null;
			this.tableAdapterManager.tblChiTietKhoHangTableAdapter = null;
			this.tableAdapterManager.tblChiTietNhapHangTableAdapter = null;
			this.tableAdapterManager.tblChiTietXuatHangTableAdapter = null;
			this.tableAdapterManager.tblDanhMucTableAdapter = null;
			this.tableAdapterManager.tblKhoHangTableAdapter = null;
			this.tableAdapterManager.tblNCCTableAdapter = null;
			this.tableAdapterManager.tblNhanVienTableAdapter = null;
			this.tableAdapterManager.tblNhapHangTableAdapter = null;
			this.tableAdapterManager.tblSanPhamTableAdapter = null;
			this.tableAdapterManager.tblXuatHangTableAdapter = null;
			this.tableAdapterManager.UpdateOrder = PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
			// 
			// quanlykhohangDataSet
			// 
			this.quanlykhohangDataSet.DataSetName = "QuanlykhohangDataSet";
			this.quanlykhohangDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// comboBox1
			// 
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[] {
            "Ngày cập nhật mới nhất",
            "Số lượng tăng dần",
            "Số lượng giảm dần"});
			this.comboBox1.Location = new System.Drawing.Point(607, 22);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 21);
			this.comboBox1.TabIndex = 27;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			// 
			// tblNhapXuatBindingSource
			// 
			this.tblNhapXuatBindingSource.DataMember = "tblNhapXuat";
			// 
			// tblNhanVienBindingSource
			// 
			this.tblNhanVienBindingSource.DataMember = "tblNhanVien";
			this.tblNhanVienBindingSource.DataSource = this.quanlykhohangDataSet;
			// 
			// tblNhanVienTableAdapter
			// 
			this.tblNhanVienTableAdapter.ClearBeforeFill = true;
			// 
			// tenNhanVienComboBox
			// 
			this.tenNhanVienComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblNhanVienBindingSource, "TenNhanVien", true));
			this.tenNhanVienComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.tenNhanVienComboBox.FormattingEnabled = true;
			this.tenNhanVienComboBox.Location = new System.Drawing.Point(1003, 70);
			this.tenNhanVienComboBox.Name = "tenNhanVienComboBox";
			this.tenNhanVienComboBox.Size = new System.Drawing.Size(187, 21);
			this.tenNhanVienComboBox.TabIndex = 28;
			this.tenNhanVienComboBox.SelectedIndexChanged += new System.EventHandler(this.tenNhanVienComboBox_SelectedIndexChanged);
			// 
			// dataGridView2
			// 
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Location = new System.Drawing.Point(225, 481);
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.Size = new System.Drawing.Size(926, 215);
			this.dataGridView2.TabIndex = 29;
			this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
			// 
			// Btnthem
			// 
			this.Btnthem.Location = new System.Drawing.Point(1003, 452);
			this.Btnthem.Name = "Btnthem";
			this.Btnthem.Size = new System.Drawing.Size(75, 23);
			this.Btnthem.TabIndex = 30;
			this.Btnthem.Text = "Thêm";
			this.Btnthem.UseVisualStyleBackColor = true;
			this.Btnthem.Click += new System.EventHandler(this.Btnthem_Click);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(336, 22);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(137, 23);
			this.button1.TabIndex = 31;
			this.button1.Text = "Lưu thông tin";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// nhaphang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1337, 749);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.Btnthem);
			this.Controls.Add(this.dataGridView2);
			this.Controls.Add(tenNhanVienLabel);
			this.Controls.Add(this.tenNhanVienComboBox);
			this.Controls.Add(this.comboBox1);
			this.Controls.Add(this.txtmanv);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnctnhap);
			this.Controls.Add(this.txtmakho);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.txtmanh);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.dataGridView1);
			this.Name = "nhaphang";
			this.Text = "nhaphang";
			this.Load += new System.EventHandler(this.nhaphang_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhapXuatBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnctnhap;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtmakho;
		private System.Windows.Forms.TextBox txtmanh;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.TextBox txtsoluong;
		private System.Windows.Forms.TextBox txtmasp;
		private QuanlykhohangDataSetTableAdapters.tblXuatHangTableAdapter tblXuatHangTableAdapter;
		private QuanlykhohangDataSetTableAdapters.TableAdapterManager tableAdapterManager;
		private QuanlykhohangDataSet quanlykhohangDataSet;
		private System.Windows.Forms.BindingSource tblNhapXuatBindingSource;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtmanv;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.TextBox btnluutt;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.TextBox txtmancc;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtgia;
		private System.Windows.Forms.TextBox txtdanhmuc;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.DateTimePicker dtPhsd;
		private System.Windows.Forms.DateTimePicker dTPnsx;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.BindingSource tblNhanVienBindingSource;
		private QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter tblNhanVienTableAdapter;
		private System.Windows.Forms.ComboBox tenNhanVienComboBox;
		private System.Windows.Forms.DataGridView dataGridView2;
		private System.Windows.Forms.Button Btnthem;
		private System.Windows.Forms.Button btnxoact;
		private System.Windows.Forms.Button button1;
	}
}