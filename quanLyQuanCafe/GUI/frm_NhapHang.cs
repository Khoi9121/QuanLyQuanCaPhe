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

namespace quanLyQuanCafe.GUI
{
    public partial class frm_NhapHang: Form
    {
        private NhapHangBLL bll = new NhapHangBLL();
        private DataTable dtChiTiet = new DataTable();
        public frm_NhapHang()
        {
            InitializeComponent();
            dtChiTiet.Columns.Add("MaNL");
            dtChiTiet.Columns.Add("TenNL");
            dtChiTiet.Columns.Add("DonVi");
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
        }

        private void frm_NhapHang_Load(object sender, EventArgs e)
        {
            // Load combo NCC
            cbo_NCC.DataSource = bll.GetNhaCungCap();
            cbo_NCC.DisplayMember = "TenNCC";
            cbo_NCC.ValueMember = "MaNCC";

            // Load combo NV
            cbo_NhanVien.DataSource = bll.GetNhanVien();
            cbo_NhanVien.DisplayMember = "HoTen";
            cbo_NhanVien.ValueMember = "MaNV";

            // Load combo nguyên liệu
            cbo_NguyenLieu.DataSource = bll.GetNguyenLieu();
            cbo_NguyenLieu.DisplayMember = "TenNL";
            cbo_NguyenLieu.ValueMember = "MaNL";

            dataGridView1.DataSource = dtChiTiet;
        }

        private void cbo_NCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_NCC.SelectedValue != null)
            {
                DataRowView row = (DataRowView)cbo_NCC.SelectedItem;
                lbl_SDTNCC.Text = row["SDT"].ToString();
                lbl_DiaChi.Text = row["DiaChi"].ToString();
            }
        }

        private void cbo_NguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_NguyenLieu.SelectedValue != null)
            {
                var row = bll.GetNguyenLieuByID(cbo_NguyenLieu.SelectedValue.ToString());
                if (row != null)
                {
                    lbl_DonVi.Text = row["DonViTinh"].ToString();
                    lbl_DonGia.Text = row["GiaNhap"].ToString();
                }
            }
        }

        private void txt_SoLuong_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(lbl_DonGia.Text, out decimal gia) && int.TryParse(txt_SoLuong.Text, out int sl))
            {
                lb_ThanhTien.Text = (gia * sl).ToString("N0");
            }
        }

        private void btn_ThemCT_Click(object sender, EventArgs e)
        {
            if (cbo_NguyenLieu.SelectedValue == null || !int.TryParse(txt_SoLuong.Text, out int sl) || sl <= 0)
                return;

            string maNL = cbo_NguyenLieu.SelectedValue.ToString();
            string tenNL = cbo_NguyenLieu.Text;
            string donVi = lbl_DonVi.Text;
            decimal donGia = Convert.ToDecimal(lbl_DonGia.Text);
            decimal thanhTien = sl * donGia;

            var existing = dtChiTiet.AsEnumerable().FirstOrDefault(r => r.Field<string>("MaNL") == maNL);
            if (existing != null)
            {
                existing["SoLuong"] = existing.Field<int>("SoLuong") + sl;
                existing["ThanhTien"] = Convert.ToDecimal(existing["SoLuong"]) * donGia;
            }
            else
            {
                dtChiTiet.Rows.Add(maNL, tenNL, donVi, sl, donGia, thanhTien);
            }

            lbl_TongTien.Text = dtChiTiet.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien")).ToString("N0");
        }

        private void btn_XoaCT_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                lbl_TongTien.Text = dtChiTiet.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien")).ToString("N0");
            }
        }

        private void btn_LuuPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtChiTiet.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có dữ liệu để lưu!");
                    return;
                }

                string maPN = "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
                DateTime ngayNhap = dtp_NgayNhap.Value;
                string maNV = cbo_NhanVien.SelectedValue.ToString();
                string maNCC = cbo_NCC.SelectedValue.ToString();
                decimal tongTien = dtChiTiet.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien"));

                if (bll.ThemPhieuNhap(maPN, ngayNhap, maNV, maNCC, tongTien, dtChiTiet))
                {
                    MessageBox.Show("Lưu phiếu nhập thành công!");
                    dtChiTiet.Clear();
                    lbl_TongTien.Text = "0";
                }
                else
                {
                    MessageBox.Show("Lưu phiếu nhập thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi GUI: " + ex.Message);
            }
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            dtChiTiet.Clear();
            lbl_TongTien.Text = "0";
        }
    }
}
