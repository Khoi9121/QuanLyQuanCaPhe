using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal = new HoaDonDAL();

        public DataTable GetNhanVien() => dal.GetNhanVien();
        public DataTable GetKhachHang() => dal.GetKhachHang();
        public DataTable GetThucUong() => dal.GetThucUong();
        public string GenerateMaHD() => dal.GenerateMaHD();
        public void InsertHoaDon(string maHD, DateTime ngayLap, string maNV, string maKH, decimal tongTien, string hinhThuc)
            => dal.InsertHoaDon(maHD, ngayLap, maNV, maKH, tongTien, hinhThuc);
        public void InsertCTHoaDon(string maHD, string maTU, int soLuong, decimal donGia)
            => dal.InsertCTHoaDon(maHD, maTU, soLuong, donGia);
    }
}
