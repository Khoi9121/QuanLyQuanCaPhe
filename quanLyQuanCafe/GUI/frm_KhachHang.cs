using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanLyQuanCafe.BLL;

namespace quanLyQuanCafe.GUI
{
    public partial class frm_KhachHang: Form
    {
        private KhachHangBLL bll = new KhachHangBLL();
        private DataTable dt = new DataTable();
        public frm_KhachHang()
        {
            InitializeComponent();
        }

        

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = sender as GroupBox;
            e.Graphics.Clear(this.BackColor);

            // Vẽ border
            using (Pen p = new Pen(Color.Red, 2)) // Màu đỏ, dày 2px
            {
                // Tính chiều rộng text để chừa khoảng trống border
                SizeF textSize = e.Graphics.MeasureString(box.Text, box.Font);

                // Vẽ border
                e.Graphics.DrawRectangle(
                    p,
                    new Rectangle(
                        box.ClientRectangle.X,
                        box.ClientRectangle.Y + (int)(textSize.Height / 2),
                        box.ClientRectangle.Width - 1,
                        box.ClientRectangle.Height - (int)(textSize.Height / 2) - 1
                    )
                );
            }

            // Vẽ lại text
            TextRenderer.DrawText(e.Graphics, box.Text, box.Font, new Point(10, 0), box.ForeColor);
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = bll.TimKiemKhachHang(txt_TimKiem.Text);
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txt_MaKH.Text = r["MaKH"].ToString();
                    txt_HoTen.Text = r["HoTen"].ToString();
                    txt_SDT.Text = r["SDT"].ToString();
                    txt_DiaChi.Text = r["DiaChi"].ToString();
                    txt_DiemTichLuy.Text = r["DiemTichLuy"].ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_ThemKH_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn thêm khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (bll.ThemKhachHang(txt_MaKH.Text, txt_HoTen.Text, txt_SDT.Text, txt_DiaChi.Text, int.Parse(txt_DiemTichLuy.Text)))
                    {
                        MessageBox.Show("Thêm thành công!");
                        txt_MaKH.Text = bll.SinhMaKH();
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_SuaKH_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (bll.SuaKhachHang(txt_MaKH.Text, txt_HoTen.Text, txt_SDT.Text, txt_DiaChi.Text, int.Parse(txt_DiemTichLuy.Text)))
                    {
                        MessageBox.Show("Sửa thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Sửa thất bại!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_XoaKH_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (bll.XoaKhachHang(txt_MaKH.Text))
                        MessageBox.Show("Xóa thành công!");
                    else
                        MessageBox.Show("Xóa thất bại!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void frm_KhachHang_Load(object sender, EventArgs e)
        {
            // load mã mới lên textbox khi mở form
            txt_MaKH.Text = bll.SinhMaKH();
           
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_DiaChi.Clear();
            txt_DiemTichLuy.Clear();
            txt_HoTen.Clear();
            txt_MaKH.Clear();
            txt_SDT.Clear();
            txt_TimKiem.Clear();
        }
    }
}
