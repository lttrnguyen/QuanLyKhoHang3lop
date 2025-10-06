namespace PresentationLayer
{
	partial class xuathang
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
			this.tblNhapXuatBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.txtmaxh = new System.Windows.Forms.TextBox();
			this.txtmanv = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtsoluong = new System.Windows.Forms.TextBox();
			this.txtmasp = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.tenNhanVienComboBox = new System.Windows.Forms.ComboBox();
			this.tblNhanVienBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.quanlykhohangDataSet = new PresentationLayer.QuanlykhohangDataSet();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.tableAdapterManager = new PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager();
			this.tblXuatHangTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblXuatHangTableAdapter();
			this.tblXuatHangBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.tblNhanVienTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter();
			this.dataGridView3 = new System.Windows.Forms.DataGridView();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			tenNhanVienLabel = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.tblNhapXuatBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblXuatHangBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
			this.SuspendLayout();
			// 
			// tenNhanVienLabel
			// 
			tenNhanVienLabel.AutoSize = true;
			tenNhanVienLabel.Location = new System.Drawing.Point(208, 441);
			tenNhanVienLabel.Name = "tenNhanVienLabel";
			tenNhanVienLabel.Size = new System.Drawing.Size(79, 13);
			tenNhanVienLabel.TabIndex = 14;
			tenNhanVienLabel.Text = "Tên nhân viên:";
			// 
			// tblNhapXuatBindingSource
			// 
			this.tblNhapXuatBindingSource.DataMember = "tblNhapXuat";
			// 
			// dataGridView1
			// 
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(754, 56);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(431, 313);
			this.dataGridView1.TabIndex = 5;
			// 
			// txtmaxh
			// 
			this.txtmaxh.Location = new System.Drawing.Point(322, 411);
			this.txtmaxh.Name = "txtmaxh";
			this.txtmaxh.Size = new System.Drawing.Size(187, 20);
			this.txtmaxh.TabIndex = 6;
			// 
			// txtmanv
			// 
			this.txtmanv.Location = new System.Drawing.Point(322, 461);
			this.txtmanv.Name = "txtmanv";
			this.txtmanv.Size = new System.Drawing.Size(187, 20);
			this.txtmanv.TabIndex = 7;
			this.txtmanv.TextChanged += new System.EventHandler(this.txtmanv_TextChanged);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.txtsoluong);
			this.groupBox1.Controls.Add(this.txtmasp);
			this.groupBox1.Location = new System.Drawing.Point(193, 534);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(336, 160);
			this.groupBox1.TabIndex = 8;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chi tiết xuất hàng";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(18, 66);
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
			// txtsoluong
			// 
			this.txtsoluong.Location = new System.Drawing.Point(110, 63);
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
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(213, 492);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(126, 23);
			this.button1.TabIndex = 9;
			this.button1.Text = "Nhập chi tiết xuất hàng";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(210, 415);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(75, 13);
			this.label1.TabIndex = 10;
			this.label1.Text = "Mã xuất hàng:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(209, 462);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(75, 13);
			this.label2.TabIndex = 11;
			this.label2.Text = "Mã nhân viên:";
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(384, 491);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(128, 23);
			this.button3.TabIndex = 14;
			this.button3.Text = "thay đổi mã xuất hàng";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// tenNhanVienComboBox
			// 
			this.tenNhanVienComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblNhanVienBindingSource, "TenNhanVien", true));
			this.tenNhanVienComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.tenNhanVienComboBox.FormattingEnabled = true;
			this.tenNhanVienComboBox.Location = new System.Drawing.Point(322, 435);
			this.tenNhanVienComboBox.Name = "tenNhanVienComboBox";
			this.tenNhanVienComboBox.Size = new System.Drawing.Size(187, 21);
			this.tenNhanVienComboBox.TabIndex = 15;
			this.tenNhanVienComboBox.SelectedIndexChanged += new System.EventHandler(this.tenNhanVienComboBox_SelectedIndexChanged);
			// 
			// tblNhanVienBindingSource
			// 
			this.tblNhanVienBindingSource.DataMember = "tblNhanVien";
			this.tblNhanVienBindingSource.DataSource = this.quanlykhohangDataSet;
			// 
			// quanlykhohangDataSet
			// 
			this.quanlykhohangDataSet.DataSetName = "QuanlykhohangDataSet";
			this.quanlykhohangDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// dataGridView2
			// 
			this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Location = new System.Drawing.Point(193, 56);
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.Size = new System.Drawing.Size(325, 313);
			this.dataGridView2.TabIndex = 16;
			this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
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
			// tblXuatHangTableAdapter
			// 
			this.tblXuatHangTableAdapter.ClearBeforeFill = true;
			// 
			// tblXuatHangBindingSource
			// 
			this.tblXuatHangBindingSource.DataMember = "tblXuatHang";
			this.tblXuatHangBindingSource.DataSource = this.quanlykhohangDataSet;
			// 
			// tblNhanVienTableAdapter
			// 
			this.tblNhanVienTableAdapter.ClearBeforeFill = true;
			// 
			// dataGridView3
			// 
			this.dataGridView3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView3.Location = new System.Drawing.Point(754, 435);
			this.dataGridView3.Name = "dataGridView3";
			this.dataGridView3.Size = new System.Drawing.Size(424, 255);
			this.dataGridView3.TabIndex = 18;
			// 
			// button5
			// 
			this.button5.Location = new System.Drawing.Point(1202, 597);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(75, 23);
			this.button5.TabIndex = 19;
			this.button5.Text = "Xuất hàng";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(621, 494);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(75, 23);
			this.button4.TabIndex = 14;
			this.button4.Text = "Thêm";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(317, 29);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(80, 13);
			this.label5.TabIndex = 20;
			this.label5.Text = "Bảng kho hàng";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(939, 29);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(82, 13);
			this.label6.TabIndex = 21;
			this.label6.Text = "Bảng xuất hàng";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(916, 411);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(122, 13);
			this.label7.TabIndex = 22;
			this.label7.Text = "Bảng xuất hàng tạm thời";
			// 
			// xuathang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1335, 749);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.dataGridView3);
			this.Controls.Add(this.dataGridView2);
			this.Controls.Add(tenNhanVienLabel);
			this.Controls.Add(this.tenNhanVienComboBox);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.txtmanv);
			this.Controls.Add(this.txtmaxh);
			this.Controls.Add(this.dataGridView1);
			this.Name = "xuathang";
			this.Text = "xuathang";
			this.Load += new System.EventHandler(this.xuathang_Load);
			((System.ComponentModel.ISupportInitialize)(this.tblNhapXuatBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblXuatHangBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.BindingSource tblNhapXuatBindingSource;
		private QuanlykhohangDataSet quanlykhohangDataSet;
		private QuanlykhohangDataSetTableAdapters.TableAdapterManager tableAdapterManager;
		private QuanlykhohangDataSetTableAdapters.tblXuatHangTableAdapter tblXuatHangTableAdapter;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.TextBox txtmaxh;
		private System.Windows.Forms.TextBox txtmanv;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.TextBox txtsoluong;
		private System.Windows.Forms.TextBox txtmasp;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.BindingSource tblXuatHangBindingSource;
		private System.Windows.Forms.BindingSource tblNhanVienBindingSource;
		private QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter tblNhanVienTableAdapter;
		private System.Windows.Forms.ComboBox tenNhanVienComboBox;
		private System.Windows.Forms.DataGridView dataGridView2;
		private System.Windows.Forms.DataGridView dataGridView3;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label7;
	}
}