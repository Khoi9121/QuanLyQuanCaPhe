namespace quanLyQuanCafe.GUI
{
    partial class frm_ThucUong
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbo_LoaiThucUong = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_TenThucUong = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_DonGia = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_DonViTinh = new Guna.UI2.WinForms.Guna2TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_MoTa = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_ThemTU = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XoaTU = new Guna.UI2.WinForms.Guna2Button();
            this.btn_SuaTU = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ClearTU = new Guna.UI2.WinForms.Guna2Button();
            this.dataGridView_ThucUong = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ThucUong)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Sienna;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(771, 72);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(250, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "THỨC UỐNG";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Loại thức uống";
            // 
            // cbo_LoaiThucUong
            // 
            this.cbo_LoaiThucUong.BackColor = System.Drawing.Color.Transparent;
            this.cbo_LoaiThucUong.BorderRadius = 20;
            this.cbo_LoaiThucUong.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbo_LoaiThucUong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_LoaiThucUong.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_LoaiThucUong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_LoaiThucUong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbo_LoaiThucUong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbo_LoaiThucUong.ItemHeight = 30;
            this.cbo_LoaiThucUong.Location = new System.Drawing.Point(182, 84);
            this.cbo_LoaiThucUong.Name = "cbo_LoaiThucUong";
            this.cbo_LoaiThucUong.Size = new System.Drawing.Size(227, 36);
            this.cbo_LoaiThucUong.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tên thức uống";
            // 
            // txt_TenThucUong
            // 
            this.txt_TenThucUong.BorderRadius = 20;
            this.txt_TenThucUong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TenThucUong.DefaultText = "";
            this.txt_TenThucUong.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TenThucUong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TenThucUong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TenThucUong.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TenThucUong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TenThucUong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TenThucUong.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TenThucUong.Location = new System.Drawing.Point(182, 137);
            this.txt_TenThucUong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_TenThucUong.Name = "txt_TenThucUong";
            this.txt_TenThucUong.PlaceholderText = "";
            this.txt_TenThucUong.SelectedText = "";
            this.txt_TenThucUong.Size = new System.Drawing.Size(227, 36);
            this.txt_TenThucUong.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 25);
            this.label4.TabIndex = 5;
            this.label4.Text = "Đơn giá";
            // 
            // txt_DonGia
            // 
            this.txt_DonGia.BorderRadius = 20;
            this.txt_DonGia.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_DonGia.DefaultText = "";
            this.txt_DonGia.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_DonGia.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_DonGia.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_DonGia.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_DonGia.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_DonGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_DonGia.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_DonGia.Location = new System.Drawing.Point(182, 190);
            this.txt_DonGia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DonGia.Name = "txt_DonGia";
            this.txt_DonGia.PlaceholderText = "";
            this.txt_DonGia.SelectedText = "";
            this.txt_DonGia.Size = new System.Drawing.Size(227, 36);
            this.txt_DonGia.TabIndex = 6;
            this.txt_DonGia.TextChanged += new System.EventHandler(this.txt_DonGia_TextChanged);
            this.txt_DonGia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_DonGia_KeyPress);
            // 
            // txt_DonViTinh
            // 
            this.txt_DonViTinh.BorderRadius = 20;
            this.txt_DonViTinh.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_DonViTinh.DefaultText = "";
            this.txt_DonViTinh.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_DonViTinh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_DonViTinh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_DonViTinh.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_DonViTinh.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_DonViTinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_DonViTinh.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_DonViTinh.Location = new System.Drawing.Point(182, 242);
            this.txt_DonViTinh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DonViTinh.Name = "txt_DonViTinh";
            this.txt_DonViTinh.PlaceholderText = "";
            this.txt_DonViTinh.SelectedText = "";
            this.txt_DonViTinh.Size = new System.Drawing.Size(227, 36);
            this.txt_DonViTinh.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "Đơn vị tính";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 25);
            this.label6.TabIndex = 9;
            this.label6.Text = "Mô tả";
            // 
            // txt_MoTa
            // 
            this.txt_MoTa.BorderRadius = 20;
            this.txt_MoTa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MoTa.DefaultText = "";
            this.txt_MoTa.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_MoTa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_MoTa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_MoTa.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Location = new System.Drawing.Point(182, 294);
            this.txt_MoTa.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_MoTa.Name = "txt_MoTa";
            this.txt_MoTa.PlaceholderText = "";
            this.txt_MoTa.SelectedText = "";
            this.txt_MoTa.Size = new System.Drawing.Size(227, 36);
            this.txt_MoTa.TabIndex = 10;
            // 
            // btn_ThemTU
            // 
            this.btn_ThemTU.BorderRadius = 20;
            this.btn_ThemTU.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemTU.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemTU.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThemTU.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThemTU.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ThemTU.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemTU.ForeColor = System.Drawing.Color.White;
            this.btn_ThemTU.Location = new System.Drawing.Point(492, 85);
            this.btn_ThemTU.Name = "btn_ThemTU";
            this.btn_ThemTU.Size = new System.Drawing.Size(180, 45);
            this.btn_ThemTU.TabIndex = 11;
            this.btn_ThemTU.Text = "THÊM";
            this.btn_ThemTU.Click += new System.EventHandler(this.btn_ThemTU_Click);
            // 
            // btn_XoaTU
            // 
            this.btn_XoaTU.BorderRadius = 20;
            this.btn_XoaTU.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaTU.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaTU.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XoaTU.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XoaTU.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_XoaTU.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaTU.ForeColor = System.Drawing.Color.White;
            this.btn_XoaTU.Location = new System.Drawing.Point(492, 151);
            this.btn_XoaTU.Name = "btn_XoaTU";
            this.btn_XoaTU.Size = new System.Drawing.Size(180, 45);
            this.btn_XoaTU.TabIndex = 12;
            this.btn_XoaTU.Text = "XÓA";
            this.btn_XoaTU.Click += new System.EventHandler(this.btn_XoaTU_Click);
            // 
            // btn_SuaTU
            // 
            this.btn_SuaTU.BorderRadius = 20;
            this.btn_SuaTU.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaTU.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaTU.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_SuaTU.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_SuaTU.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_SuaTU.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SuaTU.ForeColor = System.Drawing.Color.White;
            this.btn_SuaTU.Location = new System.Drawing.Point(492, 219);
            this.btn_SuaTU.Name = "btn_SuaTU";
            this.btn_SuaTU.Size = new System.Drawing.Size(180, 45);
            this.btn_SuaTU.TabIndex = 13;
            this.btn_SuaTU.Text = "SỬA";
            this.btn_SuaTU.Click += new System.EventHandler(this.btn_SuaTU_Click);
            // 
            // btn_ClearTU
            // 
            this.btn_ClearTU.BorderRadius = 20;
            this.btn_ClearTU.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ClearTU.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ClearTU.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ClearTU.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ClearTU.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ClearTU.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ClearTU.ForeColor = System.Drawing.Color.White;
            this.btn_ClearTU.Location = new System.Drawing.Point(492, 291);
            this.btn_ClearTU.Name = "btn_ClearTU";
            this.btn_ClearTU.Size = new System.Drawing.Size(180, 45);
            this.btn_ClearTU.TabIndex = 14;
            this.btn_ClearTU.Text = "CLEAR";
            this.btn_ClearTU.Click += new System.EventHandler(this.btn_ClearTU_Click);
            // 
            // dataGridView_ThucUong
            // 
            this.dataGridView_ThucUong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_ThucUong.Location = new System.Drawing.Point(79, 383);
            this.dataGridView_ThucUong.Name = "dataGridView_ThucUong";
            this.dataGridView_ThucUong.RowHeadersWidth = 51;
            this.dataGridView_ThucUong.RowTemplate.Height = 24;
            this.dataGridView_ThucUong.Size = new System.Drawing.Size(581, 338);
            this.dataGridView_ThucUong.TabIndex = 15;
            this.dataGridView_ThucUong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_ThucUong_CellClick);
            // 
            // frm_ThucUong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(771, 719);
            this.Controls.Add(this.dataGridView_ThucUong);
            this.Controls.Add(this.btn_ClearTU);
            this.Controls.Add(this.btn_SuaTU);
            this.Controls.Add(this.btn_XoaTU);
            this.Controls.Add(this.btn_ThemTU);
            this.Controls.Add(this.txt_MoTa);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_DonViTinh);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_DonGia);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_TenThucUong);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbo_LoaiThucUong);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Name = "frm_ThucUong";
            this.Text = "frm_ThucUong";
            this.Load += new System.EventHandler(this.frm_ThucUong_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ThucUong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2ComboBox cbo_LoaiThucUong;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txt_TenThucUong;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox txt_DonGia;
        private Guna.UI2.WinForms.Guna2TextBox txt_DonViTinh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2TextBox txt_MoTa;
        private Guna.UI2.WinForms.Guna2Button btn_ThemTU;
        private Guna.UI2.WinForms.Guna2Button btn_XoaTU;
        private Guna.UI2.WinForms.Guna2Button btn_SuaTU;
        private Guna.UI2.WinForms.Guna2Button btn_ClearTU;
        private System.Windows.Forms.DataGridView dataGridView_ThucUong;
    }
}