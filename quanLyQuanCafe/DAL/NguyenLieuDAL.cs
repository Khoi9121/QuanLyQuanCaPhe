using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class NguyenLieuDAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

        public DataTable GetDanhSachNguyenLieu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM NguyenLieu";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemNguyenLieu(string maNL, string tenNL, string donVi, int soLuong, decimal giaNhap)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO NguyenLieu (MaNL, TenNL, DonViTinh, SoLuongTon, GiaNhap)
                               VALUES (@MaNL, @TenNL, @DonViTinh, @SoLuongTon, @GiaNhap)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNL", maNL);
                cmd.Parameters.AddWithValue("@TenNL", tenNL);
                cmd.Parameters.AddWithValue("@DonViTinh", donVi);
                cmd.Parameters.AddWithValue("@SoLuongTon", soLuong);
                cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaNguyenLieu(string maNL, string tenNL, string donVi, int soLuong, decimal giaNhap)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"UPDATE NguyenLieu
                               SET TenNL=@TenNL, DonViTinh=@DonViTinh, SoLuongTon=@SoLuongTon, GiaNhap=@GiaNhap
                               WHERE MaNL=@MaNL";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNL", maNL);
                cmd.Parameters.AddWithValue("@TenNL", tenNL);
                cmd.Parameters.AddWithValue("@DonViTinh", donVi);
                cmd.Parameters.AddWithValue("@SoLuongTon", soLuong);
                cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaNguyenLieu(string maNL)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM NguyenLieu WHERE MaNL=@MaNL";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNL", maNL);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable TimKiemNguyenLieu(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT * FROM NguyenLieu
                       WHERE MaNL LIKE @kw OR TenNL LIKE @kw";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

    }
}
