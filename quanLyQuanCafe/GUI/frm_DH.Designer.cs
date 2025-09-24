namespace quanLyQuanCafe.GUI
{
    partial class frm_DH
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgv_ChiTietThucUong = new Guna.UI2.WinForms.Guna2DataGridView();
            this.cbo_NhanVien = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbo_HTTT = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbo_KhachHang = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtp_NgayLap = new System.Windows.Forms.DateTimePicker();
            this.cbo_ThucUong = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txt_DonGia = new Guna.UI2.WinForms.Guna2TextBox();
            this.num_SoLuong = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.txt_MaHD = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TongTien = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_ThemMon = new Guna.UI2.WinForms.Guna2Button();
            this.btn_LuuHoaDon = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XoaMon = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_InHoaDon = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ChiTietThucUong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_SoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(521, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĐẶT ĐỒ UỐNG";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Sienna;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1314, 71);
            this.panel1.TabIndex = 6;
            // 
            // dgv_ChiTietThucUong
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgv_ChiTietThucUong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_ChiTietThucUong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_ChiTietThucUong.ColumnHeadersHeight = 4;
            this.dgv_ChiTietThucUong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_ChiTietThucUong.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_ChiTietThucUong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_ChiTietThucUong.Location = new System.Drawing.Point(528, 96);
            this.dgv_ChiTietThucUong.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_ChiTietThucUong.Name = "dgv_ChiTietThucUong";
            this.dgv_ChiTietThucUong.RowHeadersVisible = false;
            this.dgv_ChiTietThucUong.RowHeadersWidth = 51;
            this.dgv_ChiTietThucUong.Size = new System.Drawing.Size(624, 419);
            this.dgv_ChiTietThucUong.TabIndex = 22;
            this.dgv_ChiTietThucUong.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_ChiTietThucUong.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_ChiTietThucUong.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_ChiTietThucUong.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_ChiTietThucUong.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_ChiTietThucUong.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_ChiTietThucUong.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_ChiTietThucUong.ThemeStyle.HeaderStyle.Height = 4;
            this.dgv_ChiTietThucUong.ThemeStyle.ReadOnly = false;
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.Height = 22;
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_ChiTietThucUong.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // cbo_NhanVien
            // 
            this.cbo_NhanVien.BackColor = System.Drawing.Color.Transparent;
            this.cbo_NhanVien.BorderRadius = 20;
            this.cbo_NhanVien.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbo_NhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_NhanVien.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_NhanVien.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_NhanVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbo_NhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbo_NhanVien.ItemHeight = 30;
            this.cbo_NhanVien.Location = new System.Drawing.Point(183, 143);
            this.cbo_NhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_NhanVien.Name = "cbo_NhanVien";
            this.cbo_NhanVien.Size = new System.Drawing.Size(260, 36);
            this.cbo_NhanVien.TabIndex = 25;
            this.cbo_NhanVien.SelectedIndexChanged += new System.EventHandler(this.cbo_NhanVien_SelectedIndexChanged);
            // 
            // cbo_HTTT
            // 
            this.cbo_HTTT.BackColor = System.Drawing.Color.Transparent;
            this.cbo_HTTT.BorderRadius = 20;
            this.cbo_HTTT.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbo_HTTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_HTTT.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_HTTT.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_HTTT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbo_HTTT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbo_HTTT.ItemHeight = 30;
            this.cbo_HTTT.Location = new System.Drawing.Point(891, 576);
            this.cbo_HTTT.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_HTTT.Name = "cbo_HTTT";
            this.cbo_HTTT.Size = new System.Drawing.Size(251, 36);
            this.cbo_HTTT.TabIndex = 26;
            // 
            // cbo_KhachHang
            // 
            this.cbo_KhachHang.BackColor = System.Drawing.Color.Transparent;
            this.cbo_KhachHang.BorderRadius = 20;
            this.cbo_KhachHang.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbo_KhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_KhachHang.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_KhachHang.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_KhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbo_KhachHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbo_KhachHang.ItemHeight = 30;
            this.cbo_KhachHang.Location = new System.Drawing.Point(191, 479);
            this.cbo_KhachHang.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_KhachHang.Name = "cbo_KhachHang";
            this.cbo_KhachHang.Size = new System.Drawing.Size(252, 36);
            this.cbo_KhachHang.TabIndex = 27;
            // 
            // dtp_NgayLap
            // 
            this.dtp_NgayLap.Location = new System.Drawing.Point(191, 424);
            this.dtp_NgayLap.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_NgayLap.Name = "dtp_NgayLap";
            this.dtp_NgayLap.Size = new System.Drawing.Size(252, 22);
            this.dtp_NgayLap.TabIndex = 28;
            // 
            // cbo_ThucUong
            // 
            this.cbo_ThucUong.BackColor = System.Drawing.Color.Transparent;
            this.cbo_ThucUong.BorderRadius = 20;
            this.cbo_ThucUong.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbo_ThucUong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_ThucUong.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_ThucUong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbo_ThucUong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbo_ThucUong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbo_ThucUong.ItemHeight = 30;
            this.cbo_ThucUong.Location = new System.Drawing.Point(182, 208);
            this.cbo_ThucUong.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_ThucUong.Name = "cbo_ThucUong";
            this.cbo_ThucUong.Size = new System.Drawing.Size(261, 36);
            this.cbo_ThucUong.TabIndex = 29;
            this.cbo_ThucUong.SelectedIndexChanged += new System.EventHandler(this.cbo_ThucUong_SelectedIndexChanged);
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
            this.txt_DonGia.Location = new System.Drawing.Point(183, 274);
            this.txt_DonGia.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_DonGia.Name = "txt_DonGia";
            this.txt_DonGia.PlaceholderText = "";
            this.txt_DonGia.SelectedText = "";
            this.txt_DonGia.Size = new System.Drawing.Size(260, 44);
            this.txt_DonGia.TabIndex = 30;
            // 
            // num_SoLuong
            // 
            this.num_SoLuong.BackColor = System.Drawing.Color.Transparent;
            this.num_SoLuong.BorderRadius = 20;
            this.num_SoLuong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.num_SoLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.num_SoLuong.Location = new System.Drawing.Point(183, 342);
            this.num_SoLuong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.num_SoLuong.Name = "num_SoLuong";
            this.num_SoLuong.Size = new System.Drawing.Size(260, 44);
            this.num_SoLuong.TabIndex = 31;
            // 
            // txt_MaHD
            // 
            this.txt_MaHD.BorderRadius = 20;
            this.txt_MaHD.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MaHD.DefaultText = "";
            this.txt_MaHD.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_MaHD.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_MaHD.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MaHD.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MaHD.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MaHD.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_MaHD.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MaHD.Location = new System.Drawing.Point(183, 77);
            this.txt_MaHD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MaHD.Name = "txt_MaHD";
            this.txt_MaHD.PlaceholderText = "";
            this.txt_MaHD.SelectedText = "";
            this.txt_MaHD.Size = new System.Drawing.Size(260, 43);
            this.txt_MaHD.TabIndex = 24;
            // 
            // txt_TongTien
            // 
            this.txt_TongTien.BorderRadius = 20;
            this.txt_TongTien.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TongTien.DefaultText = "";
            this.txt_TongTien.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TongTien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TongTien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongTien.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongTien.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongTien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TongTien.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongTien.Location = new System.Drawing.Point(183, 576);
            this.txt_TongTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_TongTien.Name = "txt_TongTien";
            this.txt_TongTien.PlaceholderText = "";
            this.txt_TongTien.SelectedText = "";
            this.txt_TongTien.Size = new System.Drawing.Size(323, 44);
            this.txt_TongTien.TabIndex = 32;
            // 
            // btn_ThemMon
            // 
            this.btn_ThemMon.BorderRadius = 20;
            this.btn_ThemMon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemMon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemMon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThemMon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThemMon.FillColor = System.Drawing.Color.White;
            this.btn_ThemMon.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemMon.ForeColor = System.Drawing.Color.Black;
            this.btn_ThemMon.Location = new System.Drawing.Point(937, 642);
            this.btn_ThemMon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemMon.Name = "btn_ThemMon";
            this.btn_ThemMon.Size = new System.Drawing.Size(180, 46);
            this.btn_ThemMon.TabIndex = 33;
            this.btn_ThemMon.Text = "Thêm món";
            this.btn_ThemMon.Click += new System.EventHandler(this.btn_ThemMon_Click);
            // 
            // btn_LuuHoaDon
            // 
            this.btn_LuuHoaDon.BorderRadius = 20;
            this.btn_LuuHoaDon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_LuuHoaDon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_LuuHoaDon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_LuuHoaDon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_LuuHoaDon.FillColor = System.Drawing.Color.White;
            this.btn_LuuHoaDon.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LuuHoaDon.ForeColor = System.Drawing.Color.Black;
            this.btn_LuuHoaDon.Location = new System.Drawing.Point(25, 642);
            this.btn_LuuHoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_LuuHoaDon.Name = "btn_LuuHoaDon";
            this.btn_LuuHoaDon.Size = new System.Drawing.Size(252, 46);
            this.btn_LuuHoaDon.TabIndex = 34;
            this.btn_LuuHoaDon.Text = "Lưu hóa đơn";
            this.btn_LuuHoaDon.Click += new System.EventHandler(this.btn_LuuHoaDon_Click);
            // 
            // btn_XoaMon
            // 
            this.btn_XoaMon.BorderRadius = 20;
            this.btn_XoaMon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaMon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaMon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XoaMon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XoaMon.FillColor = System.Drawing.Color.White;
            this.btn_XoaMon.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaMon.ForeColor = System.Drawing.Color.Black;
            this.btn_XoaMon.Location = new System.Drawing.Point(335, 642);
            this.btn_XoaMon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaMon.Name = "btn_XoaMon";
            this.btn_XoaMon.Size = new System.Drawing.Size(252, 46);
            this.btn_XoaMon.TabIndex = 35;
            this.btn_XoaMon.Text = "Xóa món";
            this.btn_XoaMon.Click += new System.EventHandler(this.btn_XoaMon_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.BorderRadius = 20;
            this.btn_Thoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Thoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Thoat.FillColor = System.Drawing.Color.White;
            this.btn_Thoat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Thoat.ForeColor = System.Drawing.Color.Black;
            this.btn_Thoat.Location = new System.Drawing.Point(642, 642);
            this.btn_Thoat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(252, 46);
            this.btn_Thoat.TabIndex = 36;
            this.btn_Thoat.Text = "Thoát";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 32);
            this.label2.TabIndex = 37;
            this.label2.Text = "Mã hóa đơn";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 417);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 32);
            this.label3.TabIndex = 38;
            this.label3.Text = "Ngày lập";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 479);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(162, 32);
            this.label4.TabIndex = 39;
            this.label4.Text = "Khách hàng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 151);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 32);
            this.label5.TabIndex = 40;
            this.label5.Text = "Nhân viên";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(609, 580);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(275, 32);
            this.label6.TabIndex = 41;
            this.label6.Text = "Hình thức thanh toán";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 208);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 32);
            this.label7.TabIndex = 42;
            this.label7.Text = "Thức uống";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 280);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 32);
            this.label8.TabIndex = 43;
            this.label8.Text = "Đơn giá";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 348);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 32);
            this.label9.TabIndex = 44;
            this.label9.Text = "Số lượng";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(19, 576);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(128, 32);
            this.label10.TabIndex = 45;
            this.label10.Text = "Tổng tiền";
            // 
            // btn_InHoaDon
            // 
            this.btn_InHoaDon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_InHoaDon.ForeColor = System.Drawing.Color.Red;
            this.btn_InHoaDon.Location = new System.Drawing.Point(1171, 479);
            this.btn_InHoaDon.Name = "btn_InHoaDon";
            this.btn_InHoaDon.Size = new System.Drawing.Size(131, 44);
            this.btn_InHoaDon.TabIndex = 46;
            this.btn_InHoaDon.Text = "In Hóa Đơn";
            this.btn_InHoaDon.UseVisualStyleBackColor = true;
            this.btn_InHoaDon.Click += new System.EventHandler(this.btn_InHoaDon_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // frm_DH
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1314, 720);
            this.Controls.Add(this.btn_InHoaDon);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_XoaMon);
            this.Controls.Add(this.btn_LuuHoaDon);
            this.Controls.Add(this.btn_ThemMon);
            this.Controls.Add(this.txt_TongTien);
            this.Controls.Add(this.num_SoLuong);
            this.Controls.Add(this.txt_DonGia);
            this.Controls.Add(this.cbo_ThucUong);
            this.Controls.Add(this.dtp_NgayLap);
            this.Controls.Add(this.cbo_KhachHang);
            this.Controls.Add(this.cbo_HTTT);
            this.Controls.Add(this.cbo_NhanVien);
            this.Controls.Add(this.txt_MaHD);
            this.Controls.Add(this.dgv_ChiTietThucUong);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_DH";
            this.Text = "frm_DH";
            this.Load += new System.EventHandler(this.frm_DH_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ChiTietThucUong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.num_SoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_ChiTietThucUong;
        private Guna.UI2.WinForms.Guna2ComboBox cbo_NhanVien;
        private Guna.UI2.WinForms.Guna2ComboBox cbo_HTTT;
        private Guna.UI2.WinForms.Guna2ComboBox cbo_KhachHang;
        private System.Windows.Forms.DateTimePicker dtp_NgayLap;
        private Guna.UI2.WinForms.Guna2ComboBox cbo_ThucUong;
        private Guna.UI2.WinForms.Guna2TextBox txt_DonGia;
        private Guna.UI2.WinForms.Guna2NumericUpDown num_SoLuong;
        private Guna.UI2.WinForms.Guna2TextBox txt_MaHD;
        private Guna.UI2.WinForms.Guna2TextBox txt_TongTien;
        private Guna.UI2.WinForms.Guna2Button btn_ThemMon;
        private Guna.UI2.WinForms.Guna2Button btn_LuuHoaDon;
        private Guna.UI2.WinForms.Guna2Button btn_XoaMon;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_InHoaDon;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}