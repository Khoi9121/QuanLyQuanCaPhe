using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class DoanhThu_DAL
    {
        private string connectionString = @"Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

        // Lấy dữ liệu theo ngày
        public DataTable GetDoanhThuTheoNgay(DateTime ngay)
        {
            string query = @"SELECT DoanhThu, ChiPhi, LoiNhuan
                             FROM DoanhThu
                             WHERE Ngay = @Ngay";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Ngay", ngay.Date);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy dữ liệu theo tháng
        public DataTable GetDoanhThuTheoThang(int month, int year)
        {
            string query = @"SELECT SUM(DoanhThu) AS DoanhThu, SUM(ChiPhi) AS ChiPhi, SUM(LoiNhuan) AS LoiNhuan
                             FROM DoanhThu
                             WHERE MONTH(Ngay) = @Month AND YEAR(Ngay) = @Year";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy dữ liệu theo năm
        public DataTable GetDoanhThuTheoNam(int year)
        {
            string query = @"SELECT SUM(DoanhThu) AS DoanhThu, SUM(ChiPhi) AS ChiPhi, SUM(LoiNhuan) AS LoiNhuan
                             FROM DoanhThu
                             WHERE YEAR(Ngay) = @Year";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Year", year);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
