using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanLyQuanCafe.DAL
{
    public class NhapHangDAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

        // Lấy danh sách nhà cung cấp
        public DataTable GetNhaCungCap()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNCC, TenNCC, SDT, DiaChi FROM NhaCungCap";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy danh sách nhân viên
        public DataTable GetNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNV, HoTen FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy danh sách nguyên liệu
        public DataTable GetNguyenLieu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNL, TenNL, DonViTinh, GiaNhap FROM NguyenLieu";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy thông tin 1 nguyên liệu
        public DataRow GetNguyenLieuByID(string maNL)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNL, TenNL, DonViTinh, GiaNhap FROM NguyenLieu WHERE MaNL = @MaNL";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNL", maNL);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        // Thêm phiếu nhập + chi tiết
        public bool InsertPhieuNhap(string maPN, DateTime ngayNhap, string maNV, string maNCC, decimal tongTien, DataTable chiTiet)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Thêm phiếu nhập
                    string sqlPN = "INSERT INTO PhieuNhap(MaPN, NgayNhap, MaNV, MaNCC, TongTien) VALUES(@MaPN, @NgayNhap, @MaNV, @MaNCC, @TongTien)";
                    SqlCommand cmdPN = new SqlCommand(sqlPN, conn, tran);
                    cmdPN.Parameters.AddWithValue("@MaPN", maPN);
                    cmdPN.Parameters.AddWithValue("@NgayNhap", ngayNhap);
                    cmdPN.Parameters.AddWithValue("@MaNV", maNV);
                    cmdPN.Parameters.AddWithValue("@MaNCC", maNCC);
                    cmdPN.Parameters.AddWithValue("@TongTien", tongTien);
                    cmdPN.ExecuteNonQuery();

                    // Thêm chi tiết phiếu nhập + cập nhật tồn kho
                    foreach (DataRow row in chiTiet.Rows)
                    {
                        string sqlCT = "INSERT INTO CT_PhieuNhap(MaPN, MaNL, SoLuong, DonGia) VALUES(@MaPN, @MaNL, @SoLuong, @DonGia)";
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran);
                        cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                        cmdCT.Parameters.AddWithValue("@MaNL", row["MaNL"]);
                        cmdCT.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(row["SoLuong"]));
                        cmdCT.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(row["DonGia"]));
                        cmdCT.ExecuteNonQuery();

                        string sqlUpdate = "UPDATE NguyenLieu SET SoLuongTon = SoLuongTon + @SL WHERE MaNL = @MaNL";
                        SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                        cmdUpdate.Parameters.AddWithValue("@SL", Convert.ToInt32(row["SoLuong"]));
                        cmdUpdate.Parameters.AddWithValue("@MaNL", row["MaNL"]);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi SQL: " + ex.Message); // 👈 hiện nguyên nhân thật
                    return false;
                }
            }
        }
    }
}
