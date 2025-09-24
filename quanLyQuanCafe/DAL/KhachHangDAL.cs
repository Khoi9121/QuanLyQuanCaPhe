using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class KhachHangDAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";
        public DataTable TimKiemKhachHang(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT MaKH, HoTen, SDT, DiaChi, DiemTichLuy
                               FROM KhachHang
                               WHERE HoTen LIKE @kw OR SDT LIKE @kw";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public string GetMaKHCuoicung()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT TOP 1 MaKH FROM KhachHang WHERE MaKH LIKE 'MK%' ORDER BY MaKH DESC";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    object r = cmd.ExecuteScalar();
                    return r == null ? null : r.ToString();
                }
            }
        }

        public bool ThemKhachHang(string maKH, string hoTen, string sdt, string diaChi, int diem)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO KhachHang (MaKH, HoTen, SDT, DiaChi, DiemTichLuy)
                               VALUES (@MaKH, @HoTen, @SDT, @DiaChi, @DiemTichLuy)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmd.Parameters.AddWithValue("@DiemTichLuy", diem);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaKhachHang(string maKH, string hoTen, string sdt, string diaChi, int diem)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE KhachHang
                               SET HoTen = @HoTen, SDT = @SDT, DiaChi = @DiaChi, DiemTichLuy = @DiemTichLuy
                               WHERE MaKH = @MaKH";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmd.Parameters.AddWithValue("@DiemTichLuy", diem);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaKhachHang(string maKH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
