using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.BLL
{
    public class NhaCungCapBLL
    {
        NhaCungCapDAL dal = new NhaCungCapDAL();

        public DataTable LayDanhSachNCC()
        {
            return dal.LayDanhSachNCC();
        }

        public bool ThemNCC(string maNCC, string tenNCC, string sdt, string diaChi)
        {
            return dal.ThemNCC(maNCC, tenNCC, sdt, diaChi);
        }

        public bool SuaNCC(string maNCC, string tenNCC, string sdt, string diaChi)
        {
            return dal.SuaNCC(maNCC, tenNCC, sdt, diaChi);
        }

        public bool XoaNCC(string maNCC)
        {
            return dal.XoaNCC(maNCC);
        }

        public DataTable TimKiemNCC(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return LayDanhSachNCC();
            return dal.TimKiemNCC(keyword);
        }
    }
}
