namespace quanLyQuanCafe.GUI
{
    partial class frm_DoanhThu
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.Cbo_ChonNgayThangNam = new System.Windows.Forms.ComboBox();
            this.dtp_NgayThangNam = new System.Windows.Forms.DateTimePicker();
            this.chart_DoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btn_Refresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart_DoanhThu)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chọn :Ngày/Tháng/Năm";
            // 
            // Cbo_ChonNgayThangNam
            // 
            this.Cbo_ChonNgayThangNam.FormattingEnabled = true;
            this.Cbo_ChonNgayThangNam.Location = new System.Drawing.Point(210, 26);
            this.Cbo_ChonNgayThangNam.Name = "Cbo_ChonNgayThangNam";
            this.Cbo_ChonNgayThangNam.Size = new System.Drawing.Size(200, 24);
            this.Cbo_ChonNgayThangNam.TabIndex = 1;
            this.Cbo_ChonNgayThangNam.SelectedIndexChanged += new System.EventHandler(this.Cbo_ChonNgayThangNam_SelectedIndexChanged);
            // 
            // dtp_NgayThangNam
            // 
            this.dtp_NgayThangNam.Location = new System.Drawing.Point(210, 66);
            this.dtp_NgayThangNam.Name = "dtp_NgayThangNam";
            this.dtp_NgayThangNam.Size = new System.Drawing.Size(200, 22);
            this.dtp_NgayThangNam.TabIndex = 2;
            // 
            // chart_DoanhThu
            // 
            chartArea2.Name = "ChartArea1";
            this.chart_DoanhThu.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart_DoanhThu.Legends.Add(legend2);
            this.chart_DoanhThu.Location = new System.Drawing.Point(12, 126);
            this.chart_DoanhThu.Name = "chart_DoanhThu";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart_DoanhThu.Series.Add(series2);
            this.chart_DoanhThu.Size = new System.Drawing.Size(580, 264);
            this.chart_DoanhThu.TabIndex = 3;
            this.chart_DoanhThu.Text = "chart1";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Location = new System.Drawing.Point(75, 476);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(132, 51);
            this.btn_Refresh.TabIndex = 4;
            this.btn_Refresh.Text = "Refresh ";
            this.btn_Refresh.UseVisualStyleBackColor = true;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_DoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 592);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.chart_DoanhThu);
            this.Controls.Add(this.dtp_NgayThangNam);
            this.Controls.Add(this.Cbo_ChonNgayThangNam);
            this.Controls.Add(this.label1);
            this.Name = "frm_DoanhThu";
            this.Text = "frm_DoanhThu";
            ((System.ComponentModel.ISupportInitialize)(this.chart_DoanhThu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox Cbo_ChonNgayThangNam;
        private System.Windows.Forms.DateTimePicker dtp_NgayThangNam;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_DoanhThu;
        private System.Windows.Forms.Button btn_Refresh;
    }
}