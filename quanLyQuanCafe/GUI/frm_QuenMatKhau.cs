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
    public partial class frm_QuenMatKhau : Form
    {
        NhanVienBLL bll = new NhanVienBLL();
        public frm_QuenMatKhau()
        {
            InitializeComponent();
            // Placeholder text (chữ mờ)
            txt_TenNhanVien.PlaceholderText = "Nhập tên nhân viên";
            txt_SDT.PlaceholderText = "Nhập SĐT để xác thực";
            txt_MKMoi.PlaceholderText = "Nhập mật khẩu mới";
            txt_XacNhanMK.PlaceholderText = "Xác nhận mật khẩu mới";
        }

        private void btn_DoiMatKhau_Click(object sender, EventArgs e)
        {
            string hoTen = txt_TenNhanVien.Text.Trim();
            string sdt = txt_SDT.Text.Trim();
            string matKhauMoi = txt_MKMoi.Text.Trim();
            string xacNhan = txt_XacNhanMK.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) ||
                string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nv = bll.LayNhanVienTheoTen(hoTen);
            if (nv == null)
            {
                MessageBox.Show("Nhân viên không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (nv["SDT"].ToString() != sdt)
            {
                MessageBox.Show("SĐT không đúng để xác thực.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bll.DoiMatKhau(nv["MaNV"].ToString(), matKhauMoi, xacNhan);
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // đóng form sau khi đổi xong
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
