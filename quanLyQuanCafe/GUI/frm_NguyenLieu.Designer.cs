namespace quanLyQuanCafe.GUI
{
    partial class frm_NguyenLieu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_SuaNL = new System.Windows.Forms.Button();
            this.btn_XoaNL = new System.Windows.Forms.Button();
            this.btn_ThemNL = new System.Windows.Forms.Button();
            this.txt_MaNL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TenNL = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_DonViTinh = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_SoLuongTon = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_GiaNhap = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgv_DanhSachNguyenLieu = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.txt_TimKiem = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DanhSachNguyenLieu)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Sienna;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(769, 72);
            this.panel1.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(211, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(279, 42);
            this.label6.TabIndex = 0;
            this.label6.Text = "NGUYÊN LIỆU";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_Clear);
            this.groupBox2.Controls.Add(this.btn_SuaNL);
            this.groupBox2.Controls.Add(this.btn_XoaNL);
            this.groupBox2.Controls.Add(this.btn_ThemNL);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Crimson;
            this.groupBox2.Location = new System.Drawing.Point(472, 88);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(209, 320);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "CHỨC NĂNG";
            // 
            // btn_Clear
            // 
            this.btn_Clear.Location = new System.Drawing.Point(45, 232);
            this.btn_Clear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(123, 48);
            this.btn_Clear.TabIndex = 3;
            this.btn_Clear.Text = "Làm mới";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // btn_SuaNL
            // 
            this.btn_SuaNL.Location = new System.Drawing.Point(45, 171);
            this.btn_SuaNL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_SuaNL.Name = "btn_SuaNL";
            this.btn_SuaNL.Size = new System.Drawing.Size(123, 46);
            this.btn_SuaNL.TabIndex = 2;
            this.btn_SuaNL.Text = "Sửa";
            this.btn_SuaNL.UseVisualStyleBackColor = true;
            this.btn_SuaNL.Click += new System.EventHandler(this.btn_SuaNL_Click);
            // 
            // btn_XoaNL
            // 
            this.btn_XoaNL.Location = new System.Drawing.Point(45, 105);
            this.btn_XoaNL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaNL.Name = "btn_XoaNL";
            this.btn_XoaNL.Size = new System.Drawing.Size(123, 45);
            this.btn_XoaNL.TabIndex = 1;
            this.btn_XoaNL.Text = "Xóa";
            this.btn_XoaNL.UseVisualStyleBackColor = true;
            this.btn_XoaNL.Click += new System.EventHandler(this.btn_XoaNL_Click);
            // 
            // btn_ThemNL
            // 
            this.btn_ThemNL.Location = new System.Drawing.Point(45, 43);
            this.btn_ThemNL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemNL.Name = "btn_ThemNL";
            this.btn_ThemNL.Size = new System.Drawing.Size(123, 45);
            this.btn_ThemNL.TabIndex = 0;
            this.btn_ThemNL.Text = "Thêm";
            this.btn_ThemNL.UseVisualStyleBackColor = true;
            this.btn_ThemNL.Click += new System.EventHandler(this.btn_ThemNL_Click);
            // 
            // txt_MaNL
            // 
            this.txt_MaNL.BorderRadius = 20;
            this.txt_MaNL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MaNL.DefaultText = "";
            this.txt_MaNL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_MaNL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_MaNL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MaNL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MaNL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MaNL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_MaNL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MaNL.Location = new System.Drawing.Point(70, 142);
            this.txt_MaNL.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_MaNL.Name = "txt_MaNL";
            this.txt_MaNL.PlaceholderText = "";
            this.txt_MaNL.SelectedText = "";
            this.txt_MaNL.Size = new System.Drawing.Size(266, 45);
            this.txt_MaNL.TabIndex = 16;
            // 
            // txt_TenNL
            // 
            this.txt_TenNL.BorderRadius = 20;
            this.txt_TenNL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TenNL.DefaultText = "";
            this.txt_TenNL.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TenNL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TenNL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TenNL.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TenNL.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TenNL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TenNL.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TenNL.Location = new System.Drawing.Point(70, 195);
            this.txt_TenNL.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_TenNL.Name = "txt_TenNL";
            this.txt_TenNL.PlaceholderText = "";
            this.txt_TenNL.SelectedText = "";
            this.txt_TenNL.Size = new System.Drawing.Size(266, 45);
            this.txt_TenNL.TabIndex = 17;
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
            this.txt_DonViTinh.Location = new System.Drawing.Point(70, 248);
            this.txt_DonViTinh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DonViTinh.Name = "txt_DonViTinh";
            this.txt_DonViTinh.PlaceholderText = "";
            this.txt_DonViTinh.SelectedText = "";
            this.txt_DonViTinh.Size = new System.Drawing.Size(266, 46);
            this.txt_DonViTinh.TabIndex = 18;
            // 
            // txt_SoLuongTon
            // 
            this.txt_SoLuongTon.BorderRadius = 20;
            this.txt_SoLuongTon.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SoLuongTon.DefaultText = "";
            this.txt_SoLuongTon.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_SoLuongTon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_SoLuongTon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SoLuongTon.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SoLuongTon.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SoLuongTon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_SoLuongTon.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SoLuongTon.Location = new System.Drawing.Point(70, 302);
            this.txt_SoLuongTon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_SoLuongTon.Name = "txt_SoLuongTon";
            this.txt_SoLuongTon.PlaceholderText = "";
            this.txt_SoLuongTon.SelectedText = "";
            this.txt_SoLuongTon.Size = new System.Drawing.Size(266, 48);
            this.txt_SoLuongTon.TabIndex = 19;
            // 
            // txt_GiaNhap
            // 
            this.txt_GiaNhap.BorderRadius = 20;
            this.txt_GiaNhap.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_GiaNhap.DefaultText = "";
            this.txt_GiaNhap.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_GiaNhap.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_GiaNhap.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_GiaNhap.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_GiaNhap.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_GiaNhap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_GiaNhap.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_GiaNhap.Location = new System.Drawing.Point(70, 358);
            this.txt_GiaNhap.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_GiaNhap.Name = "txt_GiaNhap";
            this.txt_GiaNhap.PlaceholderText = "";
            this.txt_GiaNhap.SelectedText = "";
            this.txt_GiaNhap.Size = new System.Drawing.Size(266, 50);
            this.txt_GiaNhap.TabIndex = 20;
            // 
            // dgv_DanhSachNguyenLieu
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgv_DanhSachNguyenLieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_DanhSachNguyenLieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_DanhSachNguyenLieu.ColumnHeadersHeight = 4;
            this.dgv_DanhSachNguyenLieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_DanhSachNguyenLieu.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_DanhSachNguyenLieu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_DanhSachNguyenLieu.Location = new System.Drawing.Point(70, 435);
            this.dgv_DanhSachNguyenLieu.Name = "dgv_DanhSachNguyenLieu";
            this.dgv_DanhSachNguyenLieu.RowHeadersVisible = false;
            this.dgv_DanhSachNguyenLieu.RowHeadersWidth = 51;
            this.dgv_DanhSachNguyenLieu.RowTemplate.Height = 24;
            this.dgv_DanhSachNguyenLieu.Size = new System.Drawing.Size(611, 283);
            this.dgv_DanhSachNguyenLieu.TabIndex = 21;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.HeaderStyle.Height = 4;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.ReadOnly = false;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.Height = 24;
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_DanhSachNguyenLieu.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_DanhSachNguyenLieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_DanhSachNguyenLieu_CellClick);
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem.Location = new System.Drawing.Point(70, 88);
            this.btn_TimKiem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(76, 45);
            this.btn_TimKiem.TabIndex = 4;
            this.btn_TimKiem.Text = "Tìm";
            this.btn_TimKiem.UseVisualStyleBackColor = true;
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // txt_TimKiem
            // 
            this.txt_TimKiem.BorderRadius = 20;
            this.txt_TimKiem.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TimKiem.DefaultText = "";
            this.txt_TimKiem.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TimKiem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TimKiem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TimKiem.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TimKiem.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TimKiem.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TimKiem.Location = new System.Drawing.Point(152, 88);
            this.txt_TimKiem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_TimKiem.Name = "txt_TimKiem";
            this.txt_TimKiem.PlaceholderText = "";
            this.txt_TimKiem.SelectedText = "";
            this.txt_TimKiem.Size = new System.Drawing.Size(190, 45);
            this.txt_TimKiem.TabIndex = 22;
            // 
            // frm_NguyenLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 730);
            this.Controls.Add(this.txt_TimKiem);
            this.Controls.Add(this.btn_TimKiem);
            this.Controls.Add(this.dgv_DanhSachNguyenLieu);
            this.Controls.Add(this.txt_GiaNhap);
            this.Controls.Add(this.txt_SoLuongTon);
            this.Controls.Add(this.txt_DonViTinh);
            this.Controls.Add(this.txt_TenNL);
            this.Controls.Add(this.txt_MaNL);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Name = "frm_NguyenLieu";
            this.Text = "frm_NguyenLieu";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DanhSachNguyenLieu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_SuaNL;
        private System.Windows.Forms.Button btn_XoaNL;
        private System.Windows.Forms.Button btn_ThemNL;
        private Guna.UI2.WinForms.Guna2TextBox txt_MaNL;
        private Guna.UI2.WinForms.Guna2TextBox txt_TenNL;
        private Guna.UI2.WinForms.Guna2TextBox txt_DonViTinh;
        private Guna.UI2.WinForms.Guna2TextBox txt_SoLuongTon;
        private Guna.UI2.WinForms.Guna2TextBox txt_GiaNhap;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_DanhSachNguyenLieu;
        private System.Windows.Forms.Button btn_TimKiem;
        private Guna.UI2.WinForms.Guna2TextBox txt_TimKiem;
    }
}