using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.BLL
{
    public class NguyenLieuBLL
    {
        private NguyenLieuDAL dal = new NguyenLieuDAL();

        public DataTable LayDanhSachNguyenLieu()
        {
            return dal.GetDanhSachNguyenLieu();
        }

        public bool ThemNguyenLieu(string maNL, string tenNL, string donVi, int soLuong, decimal giaNhap)
        {
            if (string.IsNullOrWhiteSpace(maNL) || string.IsNullOrWhiteSpace(tenNL))
                throw new ArgumentException("Mã và tên nguyên liệu không được để trống.");
            return dal.ThemNguyenLieu(maNL, tenNL, donVi, soLuong, giaNhap);
        }

        public bool SuaNguyenLieu(string maNL, string tenNL, string donVi, int soLuong, decimal giaNhap)
        {
            if (string.IsNullOrWhiteSpace(maNL))
                throw new ArgumentException("Mã nguyên liệu không được để trống.");
            return dal.SuaNguyenLieu(maNL, tenNL, donVi, soLuong, giaNhap);
        }

        public bool XoaNguyenLieu(string maNL)
        {
            if (string.IsNullOrWhiteSpace(maNL))
                throw new ArgumentException("Mã nguyên liệu không được để trống.");
            return dal.XoaNguyenLieu(maNL);
        }

        public DataTable TimKiemNguyenLieu(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return LayDanhSachNguyenLieu();
            return dal.TimKiemNguyenLieu(keyword);
        }

    }
}
