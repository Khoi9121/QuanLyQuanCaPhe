using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanLyQuanCafe.BLL
{
    public class DoanhThu_BLL
    {
        private DoanhThu_DAL dal = new DoanhThu_DAL();

        public DataTable LayDoanhThuTheoNgay(DateTime ngay)
        {
            return dal.GetDoanhThuTheoNgay(ngay);
        }

        public DataTable LayDoanhThuTheoThang(int month, int year)
        {
            return dal.GetDoanhThuTheoThang(month, year);
        }

        public DataTable LayDoanhThuTheoNam(int year)
        {
            return dal.GetDoanhThuTheoNam(year);
        }
    }
}
