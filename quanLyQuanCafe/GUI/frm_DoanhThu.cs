using quanLyQuanCafe.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using quanLyQuanCafe.BLL;
namespace quanLyQuanCafe.GUI
{
    public partial class frm_DoanhThu: Form
    {
        private DoanhThu_BLL bll = new DoanhThu_BLL();
        public frm_DoanhThu()
        {
            InitializeComponent();
            // Thiết lập ComboBox
            Cbo_ChonNgayThangNam.Items.AddRange(new string[] { "Ngày", "Tháng", "Năm" });
            Cbo_ChonNgayThangNam.SelectedIndex = 0; // mặc định Ngày

            dtp_NgayThangNam.Format = DateTimePickerFormat.Custom;
            dtp_NgayThangNam.CustomFormat = "dd/MM/yyyy";
        }

        private void Cbo_ChonNgayThangNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Thay đổi format DateTimePicker tùy chọn
            switch (Cbo_ChonNgayThangNam.SelectedItem.ToString())
            {
                case "Ngày":
                    dtp_NgayThangNam.CustomFormat = "dd/MM/yyyy";
                    dtp_NgayThangNam.ShowUpDown = false;
                    break;
                case "Tháng":
                    dtp_NgayThangNam.CustomFormat = "MM/yyyy";
                    dtp_NgayThangNam.ShowUpDown = true;
                    break;
                case "Năm":
                    dtp_NgayThangNam.CustomFormat = "yyyy";
                    dtp_NgayThangNam.ShowUpDown = true;
                    break;
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            chart_DoanhThu.Series.Clear();

            DataTable dt = null;

            switch (Cbo_ChonNgayThangNam.SelectedItem.ToString())
            {
                case "Ngày":
                    dt = bll.LayDoanhThuTheoNgay(dtp_NgayThangNam.Value);
                    break;
                case "Tháng":
                    dt = bll.LayDoanhThuTheoThang(dtp_NgayThangNam.Value.Month, dtp_NgayThangNam.Value.Year);
                    break;
                case "Năm":
                    dt = bll.LayDoanhThuTheoNam(dtp_NgayThangNam.Value.Year);
                    break;
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!");
                return;
            }

            Series seriesDoanhThu = new Series("Doanh Thu");
            Series seriesChiPhi = new Series("Chi Phí");
            Series seriesLoiNhuan = new Series("Lợi Nhuận");

            seriesDoanhThu.ChartType = SeriesChartType.Column;
            seriesChiPhi.ChartType = SeriesChartType.Column;
            seriesLoiNhuan.ChartType = SeriesChartType.Column;

            decimal doanhThu = Convert.ToDecimal(dt.Rows[0]["DoanhThu"]);
            decimal chiPhi = Convert.ToDecimal(dt.Rows[0]["ChiPhi"]);
            decimal loiNhuan = Convert.ToDecimal(dt.Rows[0]["LoiNhuan"]);

            seriesDoanhThu.Points.AddXY("Doanh Thu", doanhThu);
            seriesChiPhi.Points.AddXY("Chi Phí", chiPhi);
            seriesLoiNhuan.Points.AddXY("Lợi Nhuận", loiNhuan);

            chart_DoanhThu.Series.Add(seriesDoanhThu);
            chart_DoanhThu.Series.Add(seriesChiPhi);
            chart_DoanhThu.Series.Add(seriesLoiNhuan);

            chart_DoanhThu.ChartAreas[0].AxisX.Title = "Loại";
            chart_DoanhThu.ChartAreas[0].AxisY.Title = "Số tiền";
        }
    }
}
