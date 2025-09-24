using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using quanLyQuanCafe.DAL;

namespace quanLyQuanCafe.BLL
{
    public class KhachHangBLL
    {
       

        private KhachHangDAL dal = new KhachHangDAL();

        public DataTable TimKiemKhachHang(string keyword)
        {
            return dal.TimKiemKhachHang(keyword?.Trim() ?? "");
        }

        // Sinh MaKH: MK + 3 chữ số
        public string SinhMaKH()
        {
            string maCu = dal.GetMaKHCuoicung();
            if (string.IsNullOrEmpty(maCu))
                return "MK001";
            // giả sử maCu dạng MK123
            int num = 0;
            if (maCu.Length >= 3 && int.TryParse(maCu.Substring(2), out num))
            {
                num++;
                return "MK" + num.ToString("D3");
            }
            else
            {
                // phòng trường hợp format lạ
                return "MK001";
            }
        }

        public bool ThemKhachHang(string maKH, string hoTen, string sdt, string diaChi, int diem)
        {
            if (string.IsNullOrWhiteSpace(maKH)) throw new ArgumentException("Mã khách hàng rỗng");
            if (string.IsNullOrWhiteSpace(hoTen)) throw new ArgumentException("Họ tên rỗng");
            if (string.IsNullOrWhiteSpace(sdt)) throw new ArgumentException("SĐT rỗng");
            if (!int.TryParse(diem.ToString(), out _)) diem = 0;
            return dal.ThemKhachHang(maKH, hoTen, sdt, diaChi, diem);
        }

        public bool SuaKhachHang(string maKH, string hoTen, string sdt, string diaChi, int diem)
        {
            if (string.IsNullOrWhiteSpace(maKH)) throw new ArgumentException("Mã khách hàng rỗng");
            return dal.SuaKhachHang(maKH, hoTen, sdt, diaChi, diem);
        }

        public bool XoaKhachHang(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH)) throw new ArgumentException("Mã khách hàng rỗng");
            return dal.XoaKhachHang(maKH);
        }
    }
}
