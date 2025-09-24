using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using quanLyQuanCafe.BLL;
using quanLyQuanCafe.DAL;
namespace quanLyQuanCafe.BLL
{
    public class NhapHangBLL
    {
        private NhapHangDAL dal = new NhapHangDAL();

        public DataTable GetNhaCungCap() => dal.GetNhaCungCap();
        public DataTable GetNhanVien() => dal.GetNhanVien();
        public DataTable GetNguyenLieu() => dal.GetNguyenLieu();
        public DataRow GetNguyenLieuByID(string maNL) => dal.GetNguyenLieuByID(maNL);

        public bool ThemPhieuNhap(string maPN, DateTime ngayNhap, string maNV, string maNCC, decimal tongTien, DataTable chiTiet)
        {
            return dal.InsertPhieuNhap(maPN, ngayNhap, maNV, maNCC, tongTien, chiTiet);
        }
    }
}
