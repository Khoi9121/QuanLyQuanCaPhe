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
    public partial class frm_NhaCungCap : Form
    {
        NhaCungCapBLL bll = new NhaCungCapBLL();
        public frm_NhaCungCap()
        {
            InitializeComponent();
            HienThiDS();
            txt_MaNhaCungCap.PlaceholderText = "Nhập Mã nhà cung cấp";
            txt_TenNhaCungCap.PlaceholderText = "Nhập tên nhà cung cấp";
            txt_SDT.PlaceholderText = "Nhập số điện thoại";
            txt_DiaChi.PlaceholderText = "Nhập địa chỉ";
        }
        private void HienThiDS()
        {
            dgv_DSNhaCungCap.DataSource = bll.LayDanhSachNCC();
        }

        private void btn_ThemNCC_Click(object sender, EventArgs e)
        {
            if (bll.ThemNCC(txt_MaNhaCungCap.Text, txt_TenNhaCungCap.Text, txt_SDT.Text, txt_DiaChi.Text))
            {
                MessageBox.Show("Thêm thành công");
                HienThiDS();
            }
        }

        private void btn_SuaNCC_Click(object sender, EventArgs e)
        {
            if (bll.SuaNCC(txt_MaNhaCungCap.Text, txt_TenNhaCungCap.Text, txt_SDT.Text, txt_DiaChi.Text))
            {
                MessageBox.Show("Sửa thành công");
                HienThiDS();
            }
        }

        private void btn_XoaNCC_Click(object sender, EventArgs e)
        {
            if (bll.XoaNCC(txt_MaNhaCungCap.Text))
            {
                MessageBox.Show("Xóa thành công");
                HienThiDS();
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaNhaCungCap.Clear();
            txt_TenNhaCungCap.Clear();
            txt_SDT.Clear();
            txt_DiaChi.Clear();
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            dgv_DSNhaCungCap.DataSource = bll.TimKiemNCC(txt_TimKiem.Text.Trim());
        }

        private void dgv_DSNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_DSNhaCungCap.Rows[e.RowIndex];
                txt_MaNhaCungCap.Text = row.Cells["MaNCC"].Value.ToString();
                txt_TenNhaCungCap.Text = row.Cells["TenNCC"].Value.ToString();
                txt_SDT.Text = row.Cells["SDT"].Value.ToString();
                txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            }
        }
    }
}
