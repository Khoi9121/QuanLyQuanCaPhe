using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanLyQuanCafe.GUI
{
    public partial class frm_Admin: Form
    {
        public frm_Admin()
        {
            InitializeComponent();
        }

        private void btn_DatHang_Click(object sender, EventArgs e)
        {
            frm_DH frm = new frm_DH();
            frm.ShowDialog();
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

        private void frm_Admin_Load(object sender, EventArgs e)
        {
            lab_NgayThangNam.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btn_QLTK_Click(object sender, EventArgs e)
        {
            frm_QLTK f = new frm_QLTK();
            f.ShowDialog();
            
        }

        private void btn_QuanLyNguyenLieu_Click(object sender, EventArgs e)
        {
            frm_NguyenLieu f = new frm_NguyenLieu();
            f.ShowDialog();
        }

        private void btn_QuanLyNhaCungCap_Click(object sender, EventArgs e)
        {
            frm_NhaCungCap frm = new frm_NhaCungCap();
            frm.ShowDialog();
        }

        private void btn_DoanhThu_Click(object sender, EventArgs e)
        {
            frm_DoanhThu  f = new frm_DoanhThu();
            f.ShowDialog();
        }

        private void btn_SaoLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Chọn thư mục lưu
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        string folderPath = fbd.SelectedPath;
                        string fileName = "saoluu_" + DateTime.Now.ToString("ddMMyyyy") + ".bak";
                        string fullPath = System.IO.Path.Combine(folderPath, fileName);

                        string connectionString = @"Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";
                        string databaseName = "QuanLyQuanCafe"; // đổi theo DB của bạn

                        string query = $@"BACKUP DATABASE [{databaseName}] 
                                  TO DISK = N'{fullPath}' 
                                  WITH INIT, NAME = N'{databaseName}-Full Database Backup'";

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }

                        MessageBox.Show("Sao lưu thành công:\n" + fullPath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_PhucHoiDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Backup files (*.bak)|*.bak";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = ofd.FileName;
                        string connectionString = @"Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";
                        string databaseName = "QuanLyQuanCafe"; // đổi theo DB của bạn

                        string query = $@"
                    ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE [{databaseName}] FROM DISK = N'{filePath}' WITH REPLACE;
                    ALTER DATABASE [{databaseName}] SET MULTI_USER;
                ";

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }

                        MessageBox.Show("Phục hồi thành công từ file:\n" + filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
