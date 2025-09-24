using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanLyQuanCafe.GUI;

namespace quanLyQuanCafe.GUI
{
    public partial class frm_NhanVien: Form
    {
        public frm_NhanVien()
        {
            InitializeComponent();
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            lab_NgayThangNam.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void frm_NhanVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true; // Hủy đóng form
            }
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc chắn muốn đăng xuất không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                this.Hide(); // Ẩn form hiện tại
                frm_DangNhap f = new frm_DangNhap();
                f.Show();
            }
        }

        private void btn_KhachHang_Click(object sender, EventArgs e)
        {
            frm_KhachHang f = new frm_KhachHang();
            //f.Show(); // hoặc f.ShowDialog() nếu muốn mở dạng hộp thoại
            f.ShowDialog();
        }

        private void btn_ThucUong_Click(object sender, EventArgs e)
        {
            frm_ThucUong f = new frm_ThucUong();
            f.ShowDialog();
        }

        private void btn_NhapHang_Click(object sender, EventArgs e)
        {
            frm_NhapHang f = new frm_NhapHang();
            f.ShowDialog();
        }

        private void btn_DatHang_Click(object sender, EventArgs e)
        {
            frm_DH  frm = new frm_DH();
            frm.ShowDialog();
        }
    }
}
