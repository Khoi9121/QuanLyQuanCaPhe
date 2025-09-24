using quanLyQuanCafe.BLL;
using quanLyQuanCafe.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanLyQuanCafe
{
    public partial class frm_DangNhap: Form
    {
        NhanVienBLL bll = new NhanVienBLL();
        public frm_DangNhap()
        {
            InitializeComponent();
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            string hoTen = txt_TenNhanVien.Text.Trim();
            string matKhau = txt_MatKhau.Text.Trim(); // mật khẩu là SDT

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            string ketQua = bll.KiemTraDangNhap(hoTen, matKhau);

            if (ketQua == "Sai thông tin đăng nhập")
            {
                MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ketQua == "Admin")
            {
                frm_Admin frm = new frm_Admin();
                frm.Show();
                this.Hide();
            }
            else if (ketQua == "Nhân viên")
            {
                frm_NhanVien frm = new frm_NhanVien();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Chức vụ không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lbl_QuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_QuenMatKhau frm = new frm_QuenMatKhau();
            frm.Show();
            this.Hide();
        }
    }
}
