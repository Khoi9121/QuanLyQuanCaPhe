using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanLyQuanCafe.DAL;
using quanLyQuanCafe.BLL;
using System.Globalization;

namespace quanLyQuanCafe.GUI
{
    public partial class frm_ThucUong: Form
    {
        private ThucUongBLL bll = new ThucUongBLL();
        private string selectedMaTU = null; // lưu mã TU khi click DataGridView

        public frm_ThucUong()
        {
            InitializeComponent();
        }

        private void frm_ThucUong_Load(object sender, EventArgs e)
        {
            LoadLoaiThucUong();
            LoadThucUong();
            txt_DonGia.KeyPress += txt_DonGia_KeyPress;
            txt_DonGia.TextChanged += txt_DonGia_TextChanged;
        }
        private void LoadLoaiThucUong()
        {
            cbo_LoaiThucUong.DataSource = bll.GetAllLoaiThucUong();
            cbo_LoaiThucUong.DisplayMember = "TenLoai";
            cbo_LoaiThucUong.ValueMember = "MaLoai";
        }

        private void LoadThucUong()
        {
            var dt = bll.GetAllThucUong(); // luôn lấy đủ MaTU, MaLoai
            dataGridView_ThucUong.DataSource = dt;

            if (dataGridView_ThucUong.Columns.Contains("MaTU"))
                dataGridView_ThucUong.Columns["MaTU"].Visible = false;

            if (dataGridView_ThucUong.Columns.Contains("MaLoai"))
                dataGridView_ThucUong.Columns["MaLoai"].Visible = false;
        }

        private void txt_DonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số và phím điều khiển
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txt_DonGia_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txt_DonGia.Text.Replace(",", ""), out decimal value))
            {
                txt_DonGia.Text = string.Format(CultureInfo.InvariantCulture, "{0:N0}", value);
                txt_DonGia.SelectionStart = txt_DonGia.Text.Length; // giữ con trỏ cuối
            }
        }

        private void btn_ThemTU_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                bool result = bll.InsertThucUong(
                    txt_TenThucUong.Text.Trim(),
                    cbo_LoaiThucUong.SelectedValue.ToString(),
                    decimal.Parse(txt_DonGia.Text.Replace(",", "")),
                    txt_DonViTinh.Text.Trim(),
                    txt_MoTa.Text.Trim()
                );

                if (result)
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadThucUong();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
        }

        private void btn_SuaTU_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaTU))
            {
                MessageBox.Show("Vui lòng chọn thức uống cần sửa!");
                return;
            }

            if (ValidateInput())
            {
                bool result = bll.UpdateThucUong(
                    selectedMaTU,
                    txt_TenThucUong.Text.Trim(),
                    cbo_LoaiThucUong.SelectedValue.ToString(),
                    decimal.Parse(txt_DonGia.Text.Replace(",", "")),
                    txt_DonViTinh.Text.Trim(),
                    txt_MoTa.Text.Trim()
                );

                if (result)
                {
                    MessageBox.Show("Sửa thành công!");
                    LoadThucUong();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
        }

        private void btn_XoaTU_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaTU))
            {
                MessageBox.Show("Vui lòng chọn thức uống cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool result = bll.DeleteThucUong(selectedMaTU);
                if (result)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadThucUong();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btn_ClearTU_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dataGridView_ThucUong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView_ThucUong.Rows[e.RowIndex].Cells["MaTU"].Value != null)
    {
        DataGridViewRow row = dataGridView_ThucUong.Rows[e.RowIndex];
        selectedMaTU = row.Cells["MaTU"].Value.ToString();
        cbo_LoaiThucUong.SelectedValue = row.Cells["MaLoai"].Value?.ToString();
        txt_TenThucUong.Text = row.Cells["TenTU"].Value?.ToString();

        // Xử lý DonGia cẩn thận
        var donGiaValue = row.Cells["DonGia"].Value;
        if (donGiaValue != null)
        {
            decimal donGiaDecimal;
            // Nếu giá trị đã là số (decimal hoặc double)
            if (donGiaValue is decimal)
            {
                donGiaDecimal = (decimal)donGiaValue;
            }
            else if (donGiaValue is double)
            {
                donGiaDecimal = Convert.ToDecimal((double)donGiaValue);
            }
            else
            {
                // Nếu là chuỗi, thử parse
                decimal.TryParse(donGiaValue.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out donGiaDecimal);
            }
            // Format theo kiểu số có dấu phẩy phân tách nghìn, không có phần thập phân
            txt_DonGia.Text = donGiaDecimal.ToString("N0", CultureInfo.InvariantCulture);
        }
        else
        {
            txt_DonGia.Text = "";
        }

        txt_DonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
        txt_MoTa.Text = row.Cells["MoTa"].Value?.ToString();
    }
        }
        private void ClearInputs()
        {
            txt_TenThucUong.Clear();
            txt_DonGia.Clear();
            txt_DonViTinh.Clear();
            txt_MoTa.Clear();
            cbo_LoaiThucUong.SelectedIndex = 0;
            selectedMaTU = null;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txt_TenThucUong.Text))
            {
                MessageBox.Show("Tên thức uống không được để trống!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txt_DonGia.Text))
            {
                MessageBox.Show("Đơn giá không được để trống!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txt_DonViTinh.Text))
            {
                MessageBox.Show("Đơn vị tính không được để trống!");
                return false;
            }
            return true;
        }
    }
}
