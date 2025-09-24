using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using quanLyQuanCafe.DAL;

namespace quanLyQuanCafe.BLL
{
    public class NhanVienBLL
    {
        NhanVienDAL dal = new NhanVienDAL();

        public string KiemTraDangNhap(string hoTen, string matkhau)
        {
            DataTable dt = dal.DangNhap(hoTen, matkhau);
            if (dt.Rows.Count == 0)
                return "Sai thông tin đăng nhập";

            string chucVu = dt.Rows[0]["ChucVu"].ToString();
            return chucVu;
        }

        public DataRow LayNhanVienTheoTen(string hoTen)
        {
            return dal.LayNhanVienTheoTen(hoTen);
        }

        public void DoiMatKhau(string maNV, string matKhauMoi, string xacNhanMK)
        {
            if (matKhauMoi != xacNhanMK)
                throw new Exception("Mật khẩu xác nhận không trùng khớp.");

            if (!dal.DoiMatKhau(maNV, matKhauMoi))
                throw new Exception("Đổi mật khẩu thất bại.");
        }
    }
}
