using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.BLL
{
    public class QLTK_BLL
    {
        private QLTK_DAL dal = new QLTK_DAL();

        public DataTable LayDanhSachNhanVien()
        {
            return dal.LayDanhSachNhanVien();
        }

        public bool ThemNhanVien(string maNV, string hoTen, string gioiTinh, DateTime ngaySinh, string sdt, string diaChi, string chucVu, decimal luong, DateTime ngayVaoLam)
        {
            return dal.ThemNhanVien(maNV, hoTen, gioiTinh, ngaySinh, sdt, diaChi, chucVu, luong, ngayVaoLam);
        }

        public bool SuaNhanVien(string maNV, string hoTen, string gioiTinh, DateTime ngaySinh, string sdt, string diaChi, string chucVu, decimal luong, DateTime ngayVaoLam)
        {
            return dal.SuaNhanVien(maNV, hoTen, gioiTinh, ngaySinh, sdt, diaChi, chucVu, luong, ngayVaoLam);
        }

        public bool XoaNhanVien(string maNV)
        {
            return dal.XoaNhanVien(maNV);
        }

        public DataTable TimKiemNhanVien(string keyword)
        {
            return dal.TimKiemNhanVien(keyword);
        }
    }
}
