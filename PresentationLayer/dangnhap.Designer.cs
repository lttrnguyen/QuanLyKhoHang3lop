namespace PresentationLayer
{
	partial class dangnhap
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.txtmk = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btndangnhap = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txttk = new System.Windows.Forms.TextBox();
			this.groupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.groupBox1.Controls.Add(this.panel1);
			this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.Location = new System.Drawing.Point(188, 108);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(425, 233);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Đăng nhập tài khoản";
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.txtmk);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.btndangnhap);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.txttk);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(3, 20);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(419, 210);
			this.panel1.TabIndex = 5;
			// 
			// txtmk
			// 
			this.txtmk.Location = new System.Drawing.Point(153, 95);
			this.txtmk.Name = "txtmk";
			this.txtmk.Size = new System.Drawing.Size(211, 24);
			this.txtmk.TabIndex = 3;
			this.txtmk.TextChanged += new System.EventHandler(this.txtmk_TextChanged);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(54, 98);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(82, 18);
			this.label2.TabIndex = 1;
			this.label2.Text = "Mật khẩu:";
			// 
			// btndangnhap
			// 
			this.btndangnhap.Location = new System.Drawing.Point(166, 155);
			this.btndangnhap.Name = "btndangnhap";
			this.btndangnhap.Size = new System.Drawing.Size(109, 32);
			this.btndangnhap.TabIndex = 4;
			this.btndangnhap.Text = "Đăng nhập";
			this.btndangnhap.UseVisualStyleBackColor = true;
			this.btndangnhap.Click += new System.EventHandler(this.btndangnhap_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(54, 65);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 18);
			this.label1.TabIndex = 0;
			this.label1.Text = "Tài khoản:";
			// 
			// txttk
			// 
			this.txttk.Location = new System.Drawing.Point(153, 62);
			this.txttk.Name = "txttk";
			this.txttk.Size = new System.Drawing.Size(211, 24);
			this.txttk.TabIndex = 2;
			// 
			// dangnhap
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.groupBox1);
			this.Name = "dangnhap";
			this.Text = "dangnhap";
			this.Load += new System.EventHandler(this.dangnhap_Load);
			this.groupBox1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Button btndangnhap;
		private System.Windows.Forms.TextBox txtmk;
		private System.Windows.Forms.TextBox txttk;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel panel1;
	}
}