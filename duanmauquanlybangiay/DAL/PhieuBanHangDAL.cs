using duanmauquanlybangiay.DAO;
using duanmauquanlybangiay.Utils;
using System.Data;
using System.Collections.Generic;

namespace duanmauquanlybangiay.DAL
{
    public static class PhieuBanHangDAL
    {
        public static DataTable SelectAll()
        {
            DbUtils.OpenConnection();
            // Đổi từ hoa_don thành HoaDon
            DataTable tmp = DbUtils.ExecuteQueryTable("SELECT * FROM HoaDon", null);
            DbUtils.CloseConnection();
            return tmp;
        }

        public static void TaoMoi(HoaDon hoaDon)
        {
            DbUtils.OpenConnection();
            // Đổi tên bảng thành HoaDon (khớp SQL mới)
            string sql = "INSERT INTO HoaDon (id, manv, makh, ngay_lap, trang_thai) VALUES (@0, @1, @2, @3, @4)";
            List<object> parameters = new List<object>
            {
                hoaDon.MaHD,
                hoaDon.MaNV,
                hoaDon.MaKH,
                hoaDon.NgayLap,
                hoaDon.TrangThai ? 1 : 0
            };

            DbUtils.ExecuteNonQuery(sql, parameters);
            DbUtils.CloseConnection();
        }

        public static void CapNhat(HoaDon hoaDon)
        {
            DbUtils.OpenConnection();
            // Đổi cột ma_hoa_don -> id, ngay_tao -> ngay_lap
            string sql = "UPDATE HoaDon SET ngay_lap=@0, trang_thai=@1 WHERE id=@2";
            List<object> parameters = new List<object>
            {
                hoaDon.NgayLap,
                hoaDon.TrangThai ? 1 : 0,
                hoaDon.MaHD
            };

            DbUtils.ExecuteNonQuery(sql, parameters);
            DbUtils.CloseConnection();
        }

        public static void ThanhToan(string maHoaDon)
        {
            DbUtils.OpenConnection();
            // Đổi ma_hoa_don -> id
            string sql = "UPDATE HoaDon SET trang_thai=1 WHERE id=@0";
            DbUtils.ExecuteNonQuery(sql, new List<object> { maHoaDon });
            DbUtils.CloseConnection();
        }

        public static void Xoa(string maHoaDon)
        {
            DbUtils.OpenConnection();
            // 1. Xóa chi tiết trước (id_hoadon khớp SQL mới)
            DbUtils.ExecuteNonQuery("DELETE FROM ChiTietHoaDon WHERE id_hoadon=@0", new List<object> { maHoaDon });

            // 2. Xóa hóa đơn sau (id khớp SQL mới)
            DbUtils.ExecuteNonQuery("DELETE FROM HoaDon WHERE id=@0", new List<object> { maHoaDon });

            DbUtils.CloseConnection();
        }
    }
}