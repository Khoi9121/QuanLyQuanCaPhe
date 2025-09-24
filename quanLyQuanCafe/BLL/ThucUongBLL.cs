using quanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using quanLyQuanCafe.DAL;

namespace quanLyQuanCafe.BLL
{
    public class ThucUongBLL
    {
        private ThucUongDAL dal = new ThucUongDAL();

        public DataTable GetAllLoaiThucUong()
        {
            return dal.GetAllLoaiThucUong();
        }

        public DataTable GetAllThucUong()
        {
            return dal.GetAllThucUong();
        }

        public DataTable GetThucUongByFullInfo()
        {
            return dal.GetThucUongByFullInfo();
        }

        public bool InsertThucUong(string tenTU, string maLoai, decimal donGia, string donViTinh, string moTa)
        {
            return dal.InsertThucUong(tenTU, maLoai, donGia, donViTinh, moTa);
        }

        public bool UpdateThucUong(string maTU, string tenTU, string maLoai, decimal donGia, string donViTinh, string moTa)
        {
            return dal.UpdateThucUong(maTU, tenTU, maLoai, donGia, donViTinh, moTa);
        }

        public bool DeleteThucUong(string maTU)
        {
            return dal.DeleteThucUong(maTU);
        }
    }
}
