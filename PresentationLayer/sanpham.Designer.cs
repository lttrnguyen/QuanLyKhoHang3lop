namespace PresentationLayer
{
	partial class sanpham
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
			this.panel1 = new System.Windows.Forms.Panel();
			this.tblSanPhamDataGridView = new System.Windows.Forms.DataGridView();
			this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.tblSanPhamBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.quanlykhohangDataSet = new PresentationLayer.QuanlykhohangDataSet();
			this.tblSanPhamTableAdapter = new PresentationLayer.QuanlykhohangDataSetTableAdapters.tblSanPhamTableAdapter();
			this.tableAdapterManager = new PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager();
			this.label1 = new System.Windows.Forms.Label();
			this.txttimkiemsp = new System.Windows.Forms.TextBox();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.tblSanPhamDataGridView)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblSanPhamBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.tblSanPhamDataGridView);
			this.panel1.Location = new System.Drawing.Point(192, 85);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(445, 367);
			this.panel1.TabIndex = 0;
			// 
			// tblSanPhamDataGridView
			// 
			this.tblSanPhamDataGridView.AutoGenerateColumns = false;
			this.tblSanPhamDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.tblSanPhamDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn5});
			this.tblSanPhamDataGridView.DataSource = this.tblSanPhamBindingSource;
			this.tblSanPhamDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tblSanPhamDataGridView.Location = new System.Drawing.Point(0, 0);
			this.tblSanPhamDataGridView.Name = "tblSanPhamDataGridView";
			this.tblSanPhamDataGridView.Size = new System.Drawing.Size(445, 367);
			this.tblSanPhamDataGridView.TabIndex = 0;
			// 
			// dataGridViewTextBoxColumn1
			// 
			this.dataGridViewTextBoxColumn1.DataPropertyName = "MaSanPham";
			this.dataGridViewTextBoxColumn1.HeaderText = "MaSanPham";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			// 
			// dataGridViewTextBoxColumn2
			// 
			this.dataGridViewTextBoxColumn2.DataPropertyName = "TenSanPham";
			this.dataGridViewTextBoxColumn2.HeaderText = "TenSanPham";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			// 
			// dataGridViewTextBoxColumn3
			// 
			this.dataGridViewTextBoxColumn3.DataPropertyName = "MoTa";
			this.dataGridViewTextBoxColumn3.HeaderText = "MoTa";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			// 
			// dataGridViewTextBoxColumn5
			// 
			this.dataGridViewTextBoxColumn5.DataPropertyName = "MaDanhMuc";
			this.dataGridViewTextBoxColumn5.HeaderText = "MaDanhMuc";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			// 
			// tblSanPhamBindingSource
			// 
			this.tblSanPhamBindingSource.DataMember = "tblSanPham";
			this.tblSanPhamBindingSource.DataSource = this.quanlykhohangDataSet;
			// 
			// quanlykhohangDataSet
			// 
			this.quanlykhohangDataSet.DataSetName = "QuanlykhohangDataSet";
			this.quanlykhohangDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// tblSanPhamTableAdapter
			// 
			this.tblSanPhamTableAdapter.ClearBeforeFill = true;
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
			this.tableAdapterManager.tblNhanVienTableAdapter = null;
			this.tableAdapterManager.tblNhapHangTableAdapter = null;
			this.tableAdapterManager.tblSanPhamTableAdapter = this.tblSanPhamTableAdapter;
			this.tableAdapterManager.tblXuatHangTableAdapter = null;
			this.tableAdapterManager.UpdateOrder = PresentationLayer.QuanlykhohangDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(198, 52);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(101, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Tìm kiếm sản phẩm:";
			// 
			// txttimkiemsp
			// 
			this.txttimkiemsp.Location = new System.Drawing.Point(305, 49);
			this.txttimkiemsp.Name = "txttimkiemsp";
			this.txttimkiemsp.Size = new System.Drawing.Size(299, 20);
			this.txttimkiemsp.TabIndex = 3;
			this.txttimkiemsp.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// sanpham
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 476);
			this.Controls.Add(this.txttimkiemsp);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.panel1);
			this.Name = "sanpham";
			this.Text = "sanpham";
			this.Load += new System.EventHandler(this.sanpham_Load);
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.tblSanPhamDataGridView)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblSanPhamBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.quanlykhohangDataSet)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private QuanlykhohangDataSet quanlykhohangDataSet;
		private System.Windows.Forms.BindingSource tblSanPhamBindingSource;
		private QuanlykhohangDataSetTableAdapters.tblSanPhamTableAdapter tblSanPhamTableAdapter;
		private QuanlykhohangDataSetTableAdapters.TableAdapterManager tableAdapterManager;
		private System.Windows.Forms.DataGridView tblSanPhamDataGridView;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
	
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txttimkiemsp;
	}
}