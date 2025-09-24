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
    public partial class frm_QLTK : Form
    {
        private QLTK_BLL bll = new QLTK_BLL();
        public frm_QLTK()
        {
            InitializeComponent();
        }

        private void frm_QLTK_Load(object sender, EventArgs e)
        {
            LoadDSNhanVien();
            cbo_ChucVu.Items.Add("Admin");
            cbo_ChucVu.Items.Add("Nhân viên");
        }

        private void LoadDSNhanVien()
        {
            dgv_DSNhanVien.DataSource = bll.LayDanhSachNhanVien();
        }

        private void btn_ThemNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MaNV.Text) || string.IsNullOrEmpty(txt_HoTen.Text)) return;

            bool kq = bll.ThemNhanVien(
                txt_MaNV.Text,
                txt_HoTen.Text,
                txt_GioiTinh.Text,
                dtp_NgaySinh.Value,
                txt_SDT.Text,
                txt_DiaChi.Text,
                cbo_ChucVu.Text,
                decimal.TryParse(txt_Luong.Text, out decimal luong) ? luong : 0,
                dtp_NgayVaoLam.Value
            );

            if (kq)
            {
                MessageBox.Show("Thêm nhân viên thành công");
                LoadDSNhanVien();
            }
            else
                MessageBox.Show("Thêm thất bại");
        }

        private void btn_SuaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MaNV.Text)) return;

            bool kq = bll.SuaNhanVien(
                txt_MaNV.Text,
                txt_HoTen.Text,
                txt_GioiTinh.Text,
                dtp_NgaySinh.Value,
                txt_SDT.Text,
                txt_DiaChi.Text,
                cbo_ChucVu.Text,
                decimal.TryParse(txt_Luong.Text, out decimal luong) ? luong : 0,
                dtp_NgayVaoLam.Value
            );

            if (kq)
            {
                MessageBox.Show("Sửa nhân viên thành công");
                LoadDSNhanVien();
            }
            else
                MessageBox.Show("Sửa thất bại");
        }

        private void btn_XoaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MaNV.Text)) return;

            bool kq = bll.XoaNhanVien(txt_MaNV.Text);

            if (kq)
            {
                MessageBox.Show("Xóa nhân viên thành công");
                LoadDSNhanVien();
            }
            else
                MessageBox.Show("Xóa thất bại");
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            dgv_DSNhanVien.DataSource = bll.TimKiemNhanVien(txt_TimKiem.Text.Trim());
        }

        private void dgv_DSNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_DSNhanVien.Rows[e.RowIndex];
                txt_MaNV.Text = row.Cells["MaNV"].Value.ToString();
                txt_HoTen.Text = row.Cells["HoTen"].Value.ToString();
                txt_GioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                dtp_NgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                txt_SDT.Text = row.Cells["SDT"].Value.ToString();
                txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                cbo_ChucVu.Text = row.Cells["ChucVu"].Value.ToString();
                txt_Luong.Text = row.Cells["Luong"].Value.ToString();
                dtp_NgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaNV.Clear();
            txt_HoTen.Clear();
            txt_GioiTinh.Clear();
            txt_SDT.Clear();
            txt_DiaChi.Clear();
            cbo_ChucVu.SelectedIndex = -1;
            txt_Luong.Clear();
            dtp_NgaySinh.Value = DateTime.Now;
            dtp_NgayVaoLam.Value = DateTime.Now;
        }
    }
}
