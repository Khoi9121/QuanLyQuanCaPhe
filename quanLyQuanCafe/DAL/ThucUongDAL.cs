using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.DAL
{
    public class ThucUongDAL
    {
        private string connectionString = "Server=MSI;Database=QuanLyQuanCafe;User Id=sa;Password=123;";

        // Lấy tất cả loại thức uống (đổ vào combobox)
        public DataTable GetAllLoaiThucUong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaLoai, TenLoai FROM LoaiThucUong";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Lấy danh sách thức uống (hiển thị lên DataGridView)
        public DataTable GetAllThucUong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaTU, TenTU, DonGia, DonViTinh, MoTa, MaLoai FROM ThucUong";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Lấy thức uống chỉ hiển thị thông tin cần thiết
        public DataTable GetThucUongByFullInfo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT TenTU, DonGia, DonViTinh, MoTa FROM ThucUong";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Hàm sinh mã MaTU mới dạng TU001, TU002, ...
        private string GenerateNewMaTU()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT TOP 1 MaTU FROM ThucUong ORDER BY MaTU DESC";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string lastMaTU = result.ToString(); // VD: TU005
                        int number = 0;
                        if (lastMaTU.Length > 2 && int.TryParse(lastMaTU.Substring(2), out number))
                        {
                            number += 1;
                        }
                        else
                        {
                            number = 1;
                        }
                        return "TU" + number.ToString("D3"); // VD: TU006
                    }
                    else
                    {
                        return "TU001";
                    }
                }
            }
        }

        // Thêm thức uống mới, có sinh mã MaTU
        public bool InsertThucUong(string tenTU, string maLoai, decimal donGia, string donViTinh, string moTa)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string newMaTU = GenerateNewMaTU();

                string sql = @"INSERT INTO ThucUong (MaTU, TenTU, MaLoai, DonGia, DonViTinh, MoTa)
                               VALUES (@MaTU, @TenTU, @MaLoai, @DonGia, @DonViTinh, @MoTa)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTU", newMaTU);
                    cmd.Parameters.AddWithValue("@TenTU", tenTU);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue("@DonViTinh", donViTinh);
                    cmd.Parameters.AddWithValue("@MoTa", moTa);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Sửa thức uống
        public bool UpdateThucUong(string maTU, string tenTU, string maLoai, decimal donGia, string donViTinh, string moTa)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE ThucUong 
                               SET TenTU = @TenTU, MaLoai = @MaLoai, DonGia = @DonGia, DonViTinh = @DonViTinh, MoTa = @MoTa
                               WHERE MaTU = @MaTU";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTU", maTU);
                    cmd.Parameters.AddWithValue("@TenTU", tenTU);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue("@DonViTinh", donViTinh);
                    cmd.Parameters.AddWithValue("@MoTa", moTa);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Xóa thức uống
        public bool DeleteThucUong(string maTU)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM ThucUong WHERE MaTU = @MaTU";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTU", maTU);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
