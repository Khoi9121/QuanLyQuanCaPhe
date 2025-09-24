using quanLyQuanCafe.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//------------------------//
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
namespace quanLyQuanCafe.GUI
{
    public partial class frm_DH : Form
    {
        HoaDonBLL bll = new HoaDonBLL();
        public frm_DH()
        {
            InitializeComponent();
        }

        private void frm_DH_Load(object sender, EventArgs e)
        {
            txt_MaHD.Text = bll.GenerateMaHD();

            // Load nhân viên
            cbo_NhanVien.DataSource = bll.GetNhanVien();
            cbo_NhanVien.DisplayMember = "HoTen";
            cbo_NhanVien.ValueMember = "MaNV";

            // Load khách hàng
            cbo_KhachHang.DataSource = bll.GetKhachHang();
            cbo_KhachHang.DisplayMember = "HoTen";
            cbo_KhachHang.ValueMember = "MaKH";

            // Load thức uống
            cbo_ThucUong.DataSource = bll.GetThucUong();
            cbo_ThucUong.DisplayMember = "TenTU";
            cbo_ThucUong.ValueMember = "MaTU";

            // Load hình thức thanh toán
            cbo_HTTT.Items.Clear();
            cbo_HTTT.Items.Add("Tiền mặt");
            cbo_HTTT.Items.Add("Chuyển khoản");
            cbo_HTTT.Items.Add("Thẻ");
            cbo_HTTT.SelectedIndex = 0;

            // Tạo cột cho DataGridView
            if (dgv_ChiTietThucUong.Columns.Count == 0)
            {
                dgv_ChiTietThucUong.Columns.Add("MaTU", "Mã Thức Uống");
                dgv_ChiTietThucUong.Columns.Add("TenTU", "Tên Thức Uống");
                dgv_ChiTietThucUong.Columns.Add("SoLuong", "Số lượng");
                dgv_ChiTietThucUong.Columns.Add("DonGia", "Đơn giá");
                dgv_ChiTietThucUong.Columns.Add("ThanhTien", "Thành tiền");
            }
        }

        private void cbo_ThucUong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_ThucUong.SelectedItem is DataRowView row)
            {
                txt_DonGia.Text = row["DonGia"].ToString();
            }
        }

        private void btn_ThemMon_Click(object sender, EventArgs e)
        {
            if (cbo_ThucUong.SelectedValue == null) return;

            string maTU = cbo_ThucUong.SelectedValue.ToString();
            string tenTU = cbo_ThucUong.Text;
            int soLuong = (int)num_SoLuong.Value;
            decimal donGia = decimal.Parse(txt_DonGia.Text);
            decimal thanhTien = soLuong * donGia;

            dgv_ChiTietThucUong.Rows.Add(maTU, tenTU, soLuong, donGia, thanhTien);
            TinhTongTien();
        }

        private void btn_XoaMon_Click(object sender, EventArgs e)
        {
            if (dgv_ChiTietThucUong.SelectedRows.Count > 0)
            {
                dgv_ChiTietThucUong.Rows.RemoveAt(dgv_ChiTietThucUong.SelectedRows[0].Index);
                TinhTongTien();
            }
        }
        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgv_ChiTietThucUong.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                    tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            }
            txt_TongTien.Text = tong.ToString("N0");
        }

        private void btn_LuuHoaDon_Click(object sender, EventArgs e)
        {
            string maHD = txt_MaHD.Text;
            DateTime ngayLap = DateTime.Now;
            string maNV = cbo_NhanVien.SelectedValue.ToString();
            string maKH = cbo_KhachHang.SelectedValue?.ToString();
            decimal tongTien = decimal.Parse(txt_TongTien.Text);
            string hinhThuc = cbo_HTTT.Text;

            bll.InsertHoaDon(maHD, ngayLap, maNV, maKH, tongTien, hinhThuc);

            foreach (DataGridViewRow row in dgv_ChiTietThucUong.Rows)
            {
                if (row.IsNewRow) continue; // bỏ dòng trống cuối
                bll.InsertCTHoaDon(maHD,
                                   row.Cells["MaTU"].Value.ToString(),
                                   Convert.ToInt32(row.Cells["SoLuong"].Value),
                                   Convert.ToDecimal(row.Cells["DonGia"].Value));
            }

            MessageBox.Show("Lưu hóa đơn thành công!");
            txt_MaHD.Text = bll.GenerateMaHD();
            dgv_ChiTietThucUong.Rows.Clear();
            txt_TongTien.Clear();
        }

        private void cbo_NhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ko có gì

        }
        //-------------------------------------------------------------------------------------------//
        private PrintDocument printDocument = new PrintDocument();
        private string maHDPrint;
        private string nhanVienPrint;
        private string khachHangPrint;
        private string hinhThucPrint;
        private decimal tongTienPrint;
        private DataGridViewRowCollection chiTietPrint;
        private void btn_InHoaDon_Click(object sender, EventArgs e)
        {
            // Lưu dữ liệu cần in
            maHDPrint = txt_MaHD.Text;
            nhanVienPrint = cbo_NhanVien.Text;
            khachHangPrint = cbo_KhachHang.Text;
            hinhThucPrint = cbo_HTTT.Text;
            tongTienPrint = decimal.Parse(txt_TongTien.Text);
            chiTietPrint = dgv_ChiTietThucUong.Rows;

            printDocument.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument;
            preview.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 12, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 12);
            float y = 50;

            e.Graphics.DrawString("HÓA ĐƠN BÁN HÀNG", fontTitle, Brushes.Black, new PointF(250, y));
            y += 40;

            e.Graphics.DrawString($"Mã HD: {maHDPrint}", fontNormal, Brushes.Black, 50, y);
            y += 25;
            e.Graphics.DrawString($"Nhân viên: {nhanVienPrint}", fontNormal, Brushes.Black, 50, y);
            y += 25;
            e.Graphics.DrawString($"Khách hàng: {khachHangPrint}", fontNormal, Brushes.Black, 50, y);
            y += 25;
            e.Graphics.DrawString($"Hình thức thanh toán: {hinhThucPrint}", fontNormal, Brushes.Black, 50, y);
            y += 40;

            e.Graphics.DrawString("Tên món", fontHeader, Brushes.Black, 50, y);
            e.Graphics.DrawString("SL", fontHeader, Brushes.Black, 300, y);
            e.Graphics.DrawString("Đơn giá", fontHeader, Brushes.Black, 350, y);
            e.Graphics.DrawString("Thành tiền", fontHeader, Brushes.Black, 450, y);
            y += 25;

            foreach (DataGridViewRow row in chiTietPrint)
            {
                if (row.IsNewRow) continue;
                e.Graphics.DrawString(row.Cells["TenTU"].Value.ToString(), fontNormal, Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["SoLuong"].Value.ToString(), fontNormal, Brushes.Black, 300, y);
                e.Graphics.DrawString(((decimal)row.Cells["DonGia"].Value).ToString("N0"), fontNormal, Brushes.Black, 350, y);
                e.Graphics.DrawString(((decimal)row.Cells["ThanhTien"].Value).ToString("N0"), fontNormal, Brushes.Black, 450, y);
                y += 25;
            }

            y += 20;
            e.Graphics.DrawString($"TỔNG CỘNG: {tongTienPrint:N0} VND", fontHeader, Brushes.Black, 350, y);
        }

        //-------------------------------------------------------------------------------------------//

    }
}
