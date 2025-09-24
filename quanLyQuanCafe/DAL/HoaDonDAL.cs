using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class HoaDonDAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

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

        public DataTable GetKhachHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaKH, HoTen FROM KhachHang";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetThucUong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaTU, TenTU, DonGia FROM ThucUong";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public string GenerateMaHD()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TOP 1 MaHD FROM HoaDon ORDER BY MaHD DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    string lastMaHD = result.ToString();
                    int number = int.Parse(lastMaHD.Substring(2)) + 1;
                    return "HD" + number.ToString("D4"); // Ví dụ: HD0001
                }
                return "HD0001";
            }
        }

        public void InsertHoaDon(string maHD, DateTime ngayLap, string maNV, string maKH, decimal tongTien, string hinhThuc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO HoaDon(MaHD, NgayLap, MaNV, MaKH, TongTien, HinhThucThanhToan) " +
                               "VALUES(@MaHD, @NgayLap, @MaNV, @MaKH, @TongTien, @HinhThuc)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@NgayLap", ngayLap);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@MaKH", (object)maKH ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                cmd.Parameters.AddWithValue("@HinhThuc", hinhThuc);
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertCTHoaDon(string maHD, string maTU, int soLuong, decimal donGia)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO CT_HoaDon(MaHD, MaTU, SoLuong, DonGia) " +
                               "VALUES(@MaHD, @MaTU, @SoLuong, @DonGia)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaTU", maTU);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@DonGia", donGia);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
