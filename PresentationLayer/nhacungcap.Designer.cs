namespace PresentationLayer
{
	partial class nhacungcap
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
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.btnluu = new System.Windows.Forms.Button();
			this.btncl = new System.Windows.Forms.Button();
			this.btncra = new System.Windows.Forms.Button();
			this.txtemail = new System.Windows.Forms.TextBox();
			this.txtsdt = new System.Windows.Forms.TextBox();
			this.txtdiachi = new System.Windows.Forms.TextBox();
			this.txttenncc = new System.Windows.Forms.TextBox();
			this.txtmcc = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.txtfind = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 43);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(728, 328);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
		
			// 
			// btnluu
			// 
			this.btnluu.Location = new System.Drawing.Point(914, 269);
			this.btnluu.Name = "btnluu";
			this.btnluu.Size = new System.Drawing.Size(75, 23);
			this.btnluu.TabIndex = 45;
			this.btnluu.Text = "Lưu";
			this.btnluu.UseVisualStyleBackColor = true;
			this.btnluu.Click += new System.EventHandler(this.btnluu_Click);
			// 
			// btncl
			// 
			this.btncl.Location = new System.Drawing.Point(1023, 269);
			this.btncl.Name = "btncl";
			this.btncl.Size = new System.Drawing.Size(75, 23);
			this.btncl.TabIndex = 44;
			this.btncl.Text = "Cancel";
			this.btncl.UseVisualStyleBackColor = true;
			
			// 
			// btncra
			// 
			this.btncra.Location = new System.Drawing.Point(809, 269);
			this.btncra.Name = "btncra";
			this.btncra.Size = new System.Drawing.Size(75, 23);
			this.btncra.TabIndex = 43;
			this.btncra.Text = "Thêm";
			this.btncra.UseVisualStyleBackColor = true;
			this.btncra.Click += new System.EventHandler(this.btncra_Click);
			// 
			// txtemail
			// 
			this.txtemail.Enabled = false;
			this.txtemail.Location = new System.Drawing.Point(873, 166);
			this.txtemail.Name = "txtemail";
			this.txtemail.Size = new System.Drawing.Size(239, 20);
			this.txtemail.TabIndex = 42;
			
			// 
			// txtsdt
			// 
			this.txtsdt.Enabled = false;
			this.txtsdt.Location = new System.Drawing.Point(873, 136);
			this.txtsdt.Name = "txtsdt";
			this.txtsdt.Size = new System.Drawing.Size(239, 20);
			this.txtsdt.TabIndex = 41;
			
			// 
			// txtdiachi
			// 
			this.txtdiachi.Enabled = false;
			this.txtdiachi.Location = new System.Drawing.Point(873, 107);
			this.txtdiachi.Name = "txtdiachi";
			this.txtdiachi.Size = new System.Drawing.Size(239, 20);
			this.txtdiachi.TabIndex = 40;
		
			// 
			// txttenncc
			// 
			this.txttenncc.Enabled = false;
			this.txttenncc.Location = new System.Drawing.Point(873, 74);
			this.txttenncc.Name = "txttenncc";
			this.txttenncc.Size = new System.Drawing.Size(239, 20);
			this.txttenncc.TabIndex = 39;
			
			// 
			// txtmcc
			// 
			this.txtmcc.Enabled = false;
			this.txtmcc.Location = new System.Drawing.Point(873, 43);
			this.txtmcc.Name = "txtmcc";
			this.txtmcc.Size = new System.Drawing.Size(239, 20);
			this.txtmcc.TabIndex = 38;
	
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(757, 166);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(32, 13);
			this.label5.TabIndex = 36;
			this.label5.Text = "Email";
		
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(757, 136);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(29, 13);
			this.label4.TabIndex = 35;
			this.label4.Text = "SDT";
			
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(757, 107);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(40, 13);
			this.label3.TabIndex = 34;
			this.label3.Text = "Địa chỉ";
		
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(757, 77);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(95, 13);
			this.label2.TabIndex = 33;
			this.label2.Text = "Tên nhà cung cấp";
		
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(757, 46);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(91, 13);
			this.label7.TabIndex = 32;
			this.label7.Text = "Mã nhà cung cấp";
		
			// 
			// txtfind
			// 
			this.txtfind.Location = new System.Drawing.Point(260, 12);
			this.txtfind.Name = "txtfind";
			this.txtfind.Size = new System.Drawing.Size(280, 20);
			this.txtfind.TabIndex = 47;
			this.txtfind.TextChanged += new System.EventHandler(this.txtfind_TextChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(169, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 13);
			this.label1.TabIndex = 46;
			this.label1.Text = "Tìm kiếm:";
	
			// 
			// nhacungcap
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1128, 450);
			this.Controls.Add(this.txtfind);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnluu);
			this.Controls.Add(this.btncl);
			this.Controls.Add(this.btncra);
			this.Controls.Add(this.txtemail);
			this.Controls.Add(this.txtsdt);
			this.Controls.Add(this.txtdiachi);
			this.Controls.Add(this.txttenncc);
			this.Controls.Add(this.txtmcc);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.dataGridView1);
			this.Name = "nhacungcap";
			this.Text = "nhacungcap";
			this.Load += new System.EventHandler(this.nhacungcap_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Button btnluu;
		private System.Windows.Forms.Button btncl;
		private System.Windows.Forms.Button btncra;
		private System.Windows.Forms.TextBox txtemail;
		private System.Windows.Forms.TextBox txtsdt;
		private System.Windows.Forms.TextBox txtdiachi;
		private System.Windows.Forms.TextBox txttenncc;
		private System.Windows.Forms.TextBox txtmcc;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtfind;
		private System.Windows.Forms.Label label1;
	}
}