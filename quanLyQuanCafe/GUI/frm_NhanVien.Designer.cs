namespace quanLyQuanCafe.GUI
{
    partial class frm_NhanVien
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lab_NgayThangNam = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_NhapHang = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ThucUong = new Guna.UI2.WinForms.Guna2Button();
            this.btn_KhachHang = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DatHang = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DangXuat = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Sienna;
            this.panel1.Controls.Add(this.lab_NgayThangNam);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1924, 73);
            this.panel1.TabIndex = 1;
            // 
            // lab_NgayThangNam
            // 
            this.lab_NgayThangNam.AutoSize = true;
            this.lab_NgayThangNam.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_NgayThangNam.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lab_NgayThangNam.Location = new System.Drawing.Point(1688, 22);
            this.lab_NgayThangNam.Name = "lab_NgayThangNam";
            this.lab_NgayThangNam.Size = new System.Drawing.Size(224, 31);
            this.lab_NgayThangNam.TabIndex = 1;
            this.lab_NgayThangNam.Text = "Ngày Tháng  Năm";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(6, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(322, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "GIANGNAM COFFEE";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.panel2.Controls.Add(this.btn_NhapHang);
            this.panel2.Controls.Add(this.btn_ThucUong);
            this.panel2.Controls.Add(this.btn_KhachHang);
            this.panel2.Controls.Add(this.btn_DatHang);
            this.panel2.Controls.Add(this.btn_DangXuat);
            this.panel2.Location = new System.Drawing.Point(0, 73);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(254, 900);
            this.panel2.TabIndex = 2;
            // 
            // btn_NhapHang
            // 
            this.btn_NhapHang.BorderRadius = 20;
            this.btn_NhapHang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_NhapHang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_NhapHang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_NhapHang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_NhapHang.FillColor = System.Drawing.Color.White;
            this.btn_NhapHang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_NhapHang.ForeColor = System.Drawing.Color.Black;
            this.btn_NhapHang.Location = new System.Drawing.Point(-4, 191);
            this.btn_NhapHang.Name = "btn_NhapHang";
            this.btn_NhapHang.Size = new System.Drawing.Size(263, 45);
            this.btn_NhapHang.TabIndex = 4;
            this.btn_NhapHang.Text = "Nhập hàng";
            this.btn_NhapHang.Click += new System.EventHandler(this.btn_NhapHang_Click);
            // 
            // btn_ThucUong
            // 
            this.btn_ThucUong.BorderRadius = 20;
            this.btn_ThucUong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThucUong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThucUong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThucUong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThucUong.FillColor = System.Drawing.Color.White;
            this.btn_ThucUong.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThucUong.ForeColor = System.Drawing.Color.Black;
            this.btn_ThucUong.Location = new System.Drawing.Point(-4, 140);
            this.btn_ThucUong.Name = "btn_ThucUong";
            this.btn_ThucUong.Size = new System.Drawing.Size(263, 45);
            this.btn_ThucUong.TabIndex = 3;
            this.btn_ThucUong.Text = "Thức uống ";
            this.btn_ThucUong.Click += new System.EventHandler(this.btn_ThucUong_Click);
            // 
            // btn_KhachHang
            // 
            this.btn_KhachHang.BorderRadius = 20;
            this.btn_KhachHang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_KhachHang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_KhachHang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_KhachHang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_KhachHang.FillColor = System.Drawing.Color.White;
            this.btn_KhachHang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_KhachHang.ForeColor = System.Drawing.Color.Black;
            this.btn_KhachHang.Location = new System.Drawing.Point(-3, 89);
            this.btn_KhachHang.Name = "btn_KhachHang";
            this.btn_KhachHang.Size = new System.Drawing.Size(263, 45);
            this.btn_KhachHang.TabIndex = 2;
            this.btn_KhachHang.Text = "Khách hàng";
            this.btn_KhachHang.Click += new System.EventHandler(this.btn_KhachHang_Click);
            // 
            // btn_DatHang
            // 
            this.btn_DatHang.BorderRadius = 20;
            this.btn_DatHang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DatHang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DatHang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DatHang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DatHang.FillColor = System.Drawing.Color.White;
            this.btn_DatHang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DatHang.ForeColor = System.Drawing.Color.Black;
            this.btn_DatHang.Location = new System.Drawing.Point(-3, 38);
            this.btn_DatHang.Name = "btn_DatHang";
            this.btn_DatHang.Size = new System.Drawing.Size(263, 45);
            this.btn_DatHang.TabIndex = 1;
            this.btn_DatHang.Text = "Đặt hàng";
            this.btn_DatHang.Click += new System.EventHandler(this.btn_DatHang_Click);
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.Location = new System.Drawing.Point(-9, 836);
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.Size = new System.Drawing.Size(269, 61);
            this.btn_DangXuat.TabIndex = 0;
            this.btn_DangXuat.Text = "ĐĂNG XUẤT";
            this.btn_DangXuat.UseVisualStyleBackColor = true;
            this.btn_DangXuat.Click += new System.EventHandler(this.btn_DangXuat_Click);
            // 
            // frm_NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 964);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frm_NhanVien";
            this.Text = "frm_NhanVien";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_NhanVien_FormClosing);
            this.Load += new System.EventHandler(this.frm_NhanVien_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lab_NgayThangNam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_DangXuat;
        private Guna.UI2.WinForms.Guna2Button btn_DatHang;
        private Guna.UI2.WinForms.Guna2Button btn_KhachHang;
        private Guna.UI2.WinForms.Guna2Button btn_ThucUong;
        private Guna.UI2.WinForms.Guna2Button btn_NhapHang;
    }
}