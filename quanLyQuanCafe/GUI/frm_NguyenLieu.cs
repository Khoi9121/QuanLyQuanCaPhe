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
    public partial class frm_NguyenLieu : Form
    {
        NguyenLieuBLL bll = new NguyenLieuBLL();
        public frm_NguyenLieu()
        {
            InitializeComponent();
            LoadDanhSach();
            txt_TenNL.PlaceholderText = "Nhập tên nguyên liệu";
            txt_MaNL.PlaceholderText = "Nhập mã nguyên liệu";
            txt_DonViTinh.PlaceholderText = "Nhập đơn vị tính";
            txt_SoLuongTon.PlaceholderText = "Nhập số lượng tồn";
            txt_GiaNhap.PlaceholderText = "Nhập giá";
        }
        private void LoadDanhSach()
        {
            dgv_DanhSachNguyenLieu.DataSource = bll.LayDanhSachNguyenLieu();
        }

        private void btn_ThemNL_Click(object sender, EventArgs e)
        {
            try
            {
                bll.ThemNguyenLieu(txt_MaNL.Text, txt_TenNL.Text, txt_DonViTinh.Text,
                                   int.Parse(txt_SoLuongTon.Text), decimal.Parse(txt_GiaNhap.Text));
                MessageBox.Show("Thêm thành công!");
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_SuaNL_Click(object sender, EventArgs e)
        {
            try
            {
                bll.SuaNguyenLieu(txt_MaNL.Text, txt_TenNL.Text, txt_DonViTinh.Text,
                                  int.Parse(txt_SoLuongTon.Text), decimal.Parse(txt_GiaNhap.Text));
                MessageBox.Show("Sửa thành công!");
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_XoaNL_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bll.XoaNguyenLieu(txt_MaNL.Text);
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSach();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dgv_DanhSachNguyenLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_DanhSachNguyenLieu.Rows[e.RowIndex];
                txt_MaNL.Text = row.Cells["MaNL"].Value.ToString();
                txt_TenNL.Text = row.Cells["TenNL"].Value.ToString();
                txt_DonViTinh.Text = row.Cells["DonViTinh"].Value.ToString();
                txt_SoLuongTon.Text = row.Cells["SoLuongTon"].Value.ToString();
                txt_GiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaNL.Clear();
            txt_TenNL.Clear();
            txt_DonViTinh.Clear();
            txt_SoLuongTon.Clear();
            txt_GiaNhap.Clear();
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_TimKiem.Text.Trim();
            dgv_DanhSachNguyenLieu.DataSource = bll.TimKiemNguyenLieu(tuKhoa);
        }
    }
}
