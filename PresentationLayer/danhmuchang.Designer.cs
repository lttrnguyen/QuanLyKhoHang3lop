namespace PresentationLayer
{
	partial class danhmuchang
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
			this.dgvDanhMuc = new System.Windows.Forms.DataGridView();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtmadm = new System.Windows.Forms.TextBox();
			this.txttendm = new System.Windows.Forms.TextBox();
			this.btncr = new System.Windows.Forms.Button();
			this.btsav = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvDanhMuc)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvDanhMuc
			// 
			this.dgvDanhMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDanhMuc.Location = new System.Drawing.Point(72, 12);
			this.dgvDanhMuc.Name = "dgvDanhMuc";
			this.dgvDanhMuc.Size = new System.Drawing.Size(360, 314);
			this.dgvDanhMuc.TabIndex = 0;
			this.dgvDanhMuc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhMuc_CellClick_1);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.btsav);
			this.groupBox1.Controls.Add(this.btncr);
			this.groupBox1.Controls.Add(this.txttendm);
			this.groupBox1.Controls.Add(this.txtmadm);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Location = new System.Drawing.Point(455, 52);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(258, 193);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(6, 39);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(75, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã danh mục:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(6, 77);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(79, 13);
			this.label2.TabIndex = 1;
			this.label2.Text = "Tên danh mục:";
			// 
			// txtmadm
			// 
			this.txtmadm.Location = new System.Drawing.Point(91, 36);
			this.txtmadm.Name = "txtmadm";
			this.txtmadm.Size = new System.Drawing.Size(100, 20);
			this.txtmadm.TabIndex = 2;
			// 
			// txttendm
			// 
			this.txttendm.Location = new System.Drawing.Point(91, 74);
			this.txttendm.Name = "txttendm";
			this.txttendm.Size = new System.Drawing.Size(100, 20);
			this.txttendm.TabIndex = 3;
			// 
			// btncr
			// 
			this.btncr.Location = new System.Drawing.Point(25, 123);
			this.btncr.Name = "btncr";
			this.btncr.Size = new System.Drawing.Size(75, 23);
			this.btncr.TabIndex = 4;
			this.btncr.Text = "Thêm";
			this.btncr.UseVisualStyleBackColor = true;
			this.btncr.Click += new System.EventHandler(this.btncr_Click);
			// 
			// btsav
			// 
			this.btsav.Location = new System.Drawing.Point(130, 123);
			this.btsav.Name = "btsav";
			this.btsav.Size = new System.Drawing.Size(75, 23);
			this.btsav.TabIndex = 5;
			this.btsav.Text = "Lưu";
			this.btsav.UseVisualStyleBackColor = true;
			this.btsav.Click += new System.EventHandler(this.btsav_Click);
			// 
			// danhmuchang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(754, 450);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.dgvDanhMuc);
			this.Name = "danhmuchang";
			this.Text = "danhmuchang";
			this.Load += new System.EventHandler(this.danhmuchang_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvDanhMuc)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvDanhMuc;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Button btsav;
		private System.Windows.Forms.Button btncr;
		private System.Windows.Forms.TextBox txttendm;
		private System.Windows.Forms.TextBox txtmadm;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}