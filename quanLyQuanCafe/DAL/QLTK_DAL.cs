using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class QLTK_DAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

        // Lấy danh sách nhân viên
        public DataTable LayDanhSachNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, Luong, NgayVaoLam, MatKhau FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Thêm nhân viên
        public bool ThemNhanVien(string maNV, string hoTen, string gioiTinh, DateTime ngaySinh, string sdt, string diaChi, string chucVu, decimal luong, DateTime ngayVaoLam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, Luong, NgayVaoLam)
                               VALUES (@MaNV, @HoTen, @GioiTinh, @NgaySinh, @SDT, @DiaChi, @ChucVu, @Luong, @NgayVaoLam)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@ChucVu", chucVu);
                cmd.Parameters.AddWithValue("@Luong", luong);
                cmd.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Sửa nhân viên
        public bool SuaNhanVien(string maNV, string hoTen, string gioiTinh, DateTime ngaySinh, string sdt, string diaChi, string chucVu, decimal luong, DateTime ngayVaoLam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"UPDATE NhanVien
                               SET HoTen=@HoTen, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh, SDT=@SDT,
                                   DiaChi=@DiaChi, ChucVu=@ChucVu, Luong=@Luong, NgayVaoLam=@NgayVaoLam
                               WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@ChucVu", chucVu);
                cmd.Parameters.AddWithValue("@Luong", luong);
                cmd.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Xóa nhân viên
        public bool XoaNhanVien(string maNV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM NhanVien WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Tìm kiếm nhân viên theo tên hoặc SDT
        public DataTable TimKiemNhanVien(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, Luong, NgayVaoLam, MatKhau
                               FROM NhanVien
                               WHERE HoTen LIKE @kw OR SDT LIKE @kw";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
