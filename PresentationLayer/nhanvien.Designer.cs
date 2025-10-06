namespace PresentationLayer
{
	partial class nhanvien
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
			this.quanlykhohangDataSet = new PresentationLayer.QuanlykhohangDataSet();
			this.tblNhanVienBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.tblNhanVienTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter();
			this.tableAdapterManager = new PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager();
			this.panel1 = new System.Windows.Forms.Panel();
			this.tblNhanVienDataGridView = new System.Windows.Forms.DataGridView();
			this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.txtfindnv = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btnluu = new System.Windows.Forms.Button();
			this.btncl = new System.Windows.Forms.Button();
			this.btncra = new System.Windows.Forms.Button();
			this.txttuoi = new System.Windows.Forms.TextBox();
			this.txtsdt = new System.Windows.Forms.TextBox();
			this.txtdiachi = new System.Windows.Forms.TextBox();
			this.txttennv = new System.Windows.Forms.TextBox();
			this.txtmanv = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.cbBgioitinh = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienDataGridView)).BeginInit();
			this.SuspendLayout();
			// 
			// quanlykhohangDataSet
			// 
			this.quanlykhohangDataSet.DataSetName = "QuanlykhohangDataSet";
			this.quanlykhohangDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
			// tableAdapterManager
			// 
			this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
			this.tableAdapterManager.tblChiTietKhoHangTableAdapter = null;
			this.tableAdapterManager.tblChiTietNhapHangTableAdapter = null;
			this.tableAdapterManager.tblChiTietXuatHangTableAdapter = null;
			this.tableAdapterManager.tblDanhMucTableAdapter = null;
			this.tableAdapterManager.tblKhoHangTableAdapter = null;
			this.tableAdapterManager.tblNCCTableAdapter = null;
			this.tableAdapterManager.tblNhanVienTableAdapter = this.tblNhanVienTableAdapter;
			this.tableAdapterManager.tblNhapHangTableAdapter = null;
			this.tableAdapterManager.tblSanPhamTableAdapter = null;
			this.tableAdapterManager.tblXuatHangTableAdapter = null;
			this.tableAdapterManager.UpdateOrder = PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.tblNhanVienDataGridView);
			this.panel1.Location = new System.Drawing.Point(12, 88);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(758, 350);
			this.panel1.TabIndex = 0;
			// 
			// tblNhanVienDataGridView
			// 
			this.tblNhanVienDataGridView.AutoGenerateColumns = false;
			this.tblNhanVienDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.tblNhanVienDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
			this.tblNhanVienDataGridView.DataSource = this.tblNhanVienBindingSource;
			this.tblNhanVienDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tblNhanVienDataGridView.Location = new System.Drawing.Point(0, 0);
			this.tblNhanVienDataGridView.Name = "tblNhanVienDataGridView";
			this.tblNhanVienDataGridView.Size = new System.Drawing.Size(758, 350);
			this.tblNhanVienDataGridView.TabIndex = 0;
			this.tblNhanVienDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tblNhanVienDataGridView_CellClick);
			// 
			// dataGridViewTextBoxColumn1
			// 
			this.dataGridViewTextBoxColumn1.DataPropertyName = "MaNhanVien";
			this.dataGridViewTextBoxColumn1.HeaderText = "MaNhanVien";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			// 
			// dataGridViewTextBoxColumn2
			// 
			this.dataGridViewTextBoxColumn2.DataPropertyName = "TenNhanVien";
			this.dataGridViewTextBoxColumn2.HeaderText = "TenNhanVien";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			// 
			// dataGridViewTextBoxColumn3
			// 
			this.dataGridViewTextBoxColumn3.DataPropertyName = "DiaChi";
			this.dataGridViewTextBoxColumn3.HeaderText = "DiaChi";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			// 
			// dataGridViewTextBoxColumn4
			// 
			this.dataGridViewTextBoxColumn4.DataPropertyName = "SDT";
			this.dataGridViewTextBoxColumn4.HeaderText = "SDT";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			// 
			// dataGridViewTextBoxColumn5
			// 
			this.dataGridViewTextBoxColumn5.DataPropertyName = "Tuoi";
			this.dataGridViewTextBoxColumn5.HeaderText = "Tuoi";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			// 
			// dataGridViewTextBoxColumn6
			// 
			this.dataGridViewTextBoxColumn6.DataPropertyName = "GioiTinh";
			this.dataGridViewTextBoxColumn6.HeaderText = "GioiTinh";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			// 
			// txtfindnv
			// 
			this.txtfindnv.Location = new System.Drawing.Point(331, 41);
			this.txtfindnv.Name = "txtfindnv";
			this.txtfindnv.Size = new System.Drawing.Size(242, 20);
			this.txtfindnv.TabIndex = 1;
			this.txtfindnv.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(223, 44);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(102, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Tìm kiếm nhân viên:";
			// 
			// btnluu
			// 
			this.btnluu.Location = new System.Drawing.Point(1003, 311);
			this.btnluu.Name = "btnluu";
			this.btnluu.Size = new System.Drawing.Size(75, 23);
			this.btnluu.TabIndex = 30;
			this.btnluu.Text = "Lưu";
			this.btnluu.UseVisualStyleBackColor = true;
			this.btnluu.Click += new System.EventHandler(this.btnluu_Click);
			// 
			// btncl
			// 
			this.btncl.Location = new System.Drawing.Point(1084, 311);
			this.btncl.Name = "btncl";
			this.btncl.Size = new System.Drawing.Size(75, 23);
			this.btncl.TabIndex = 29;
			this.btncl.Text = "Cancel";
			this.btncl.UseVisualStyleBackColor = true;
			// 
			// btncra
			// 
			this.btncra.Location = new System.Drawing.Point(920, 311);
			this.btncra.Name = "btncra";
			this.btncra.Size = new System.Drawing.Size(75, 23);
			this.btncra.TabIndex = 28;
			this.btncra.Text = "Thêm";
			this.btncra.UseVisualStyleBackColor = true;
			this.btncra.Click += new System.EventHandler(this.btncra_Click);
			// 
			// txttuoi
			// 
			this.txttuoi.Enabled = false;
			this.txttuoi.Location = new System.Drawing.Point(920, 208);
			this.txttuoi.Name = "txttuoi";
			this.txttuoi.Size = new System.Drawing.Size(239, 20);
			this.txttuoi.TabIndex = 27;
			// 
			// txtsdt
			// 
			this.txtsdt.Enabled = false;
			this.txtsdt.Location = new System.Drawing.Point(920, 178);
			this.txtsdt.Name = "txtsdt";
			this.txtsdt.Size = new System.Drawing.Size(239, 20);
			this.txtsdt.TabIndex = 26;
			// 
			// txtdiachi
			// 
			this.txtdiachi.Enabled = false;
			this.txtdiachi.Location = new System.Drawing.Point(920, 149);
			this.txtdiachi.Name = "txtdiachi";
			this.txtdiachi.Size = new System.Drawing.Size(239, 20);
			this.txtdiachi.TabIndex = 25;
			// 
			// txttennv
			// 
			this.txttennv.Enabled = false;
			this.txttennv.Location = new System.Drawing.Point(920, 116);
			this.txttennv.Name = "txttennv";
			this.txttennv.Size = new System.Drawing.Size(239, 20);
			this.txttennv.TabIndex = 24;
			// 
			// txtmanv
			// 
			this.txtmanv.Enabled = false;
			this.txtmanv.Location = new System.Drawing.Point(920, 85);
			this.txtmanv.Name = "txtmanv";
			this.txtmanv.Size = new System.Drawing.Size(239, 20);
			this.txtmanv.TabIndex = 23;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(803, 244);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(47, 13);
			this.label6.TabIndex = 22;
			this.label6.Text = "Giới tính";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(804, 215);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(28, 13);
			this.label5.TabIndex = 21;
			this.label5.Text = "Tuổi";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(804, 185);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(29, 13);
			this.label4.TabIndex = 20;
			this.label4.Text = "SDT";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(803, 156);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(40, 13);
			this.label3.TabIndex = 19;
			this.label3.Text = "Địa chỉ";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(804, 119);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(76, 13);
			this.label2.TabIndex = 18;
			this.label2.Text = "Tên nhân viên";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(804, 88);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(72, 13);
			this.label7.TabIndex = 17;
			this.label7.Text = "Mã nhân viên";
			// 
			// cbBgioitinh
			// 
			this.cbBgioitinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbBgioitinh.Enabled = false;
			this.cbBgioitinh.FormattingEnabled = true;
			this.cbBgioitinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
			this.cbBgioitinh.Location = new System.Drawing.Point(920, 244);
			this.cbBgioitinh.Name = "cbBgioitinh";
			this.cbBgioitinh.Size = new System.Drawing.Size(121, 21);
			this.cbBgioitinh.TabIndex = 31;
			// 
			// nhanvien
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1209, 450);
			this.Controls.Add(this.cbBgioitinh);
			this.Controls.Add(this.btnluu);
			this.Controls.Add(this.btncl);
			this.Controls.Add(this.btncra);
			this.Controls.Add(this.txttuoi);
			this.Controls.Add(this.txtsdt);
			this.Controls.Add(this.txtdiachi);
			this.Controls.Add(this.txttennv);
			this.Controls.Add(this.txtmanv);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtfindnv);
			this.Controls.Add(this.panel1);
			this.Name = "nhanvien";
			this.Text = "nhanvien";
			this.Load += new System.EventHandler(this.nhanvien_Load);
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienBindingSource)).EndInit();
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.tblNhanVienDataGridView)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private QuanlykhohangDataSet quanlykhohangDataSet;
		private System.Windows.Forms.BindingSource tblNhanVienBindingSource;
		private QuanlykhohangDataSetTableAdapters.tblNhanVienTableAdapter tblNhanVienTableAdapter;
		private QuanlykhohangDataSetTableAdapters.TableAdapterManager tableAdapterManager;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.DataGridView tblNhanVienDataGridView;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
		private System.Windows.Forms.TextBox txtfindnv;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnluu;
		private System.Windows.Forms.Button btncl;
		private System.Windows.Forms.Button btncra;
		private System.Windows.Forms.TextBox txttuoi;
		private System.Windows.Forms.TextBox txtsdt;
		private System.Windows.Forms.TextBox txtdiachi;
		private System.Windows.Forms.TextBox txttennv;
		private System.Windows.Forms.TextBox txtmanv;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.ComboBox cbBgioitinh;
	}
}