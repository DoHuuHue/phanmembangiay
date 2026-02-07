using duanmauquanlybangiay.DAO;
using duanmauquanlybangiay.Utils;
using System.Data;
using System.Collections.Generic;

namespace duanmauquanlybangiay.DAL
{
    public static class ChiTietPhieuBanHangDAL
    {
            public static DataTable SelectAll(string maHD)
        {
            // Mở kết nối trước khi truy vấn
            duanmauquanlybangiay.Utils.DbUtils.OpenConnection();

            // Lệnh SQL đã được sửa theo đúng ảnh bạn gửi:
            // Bảng SanPham có cột: id, ten, gia_ban, so_luong...
            string sql = @"SELECT ct.id_hanghoa, hh.ten, ct.so_luong, ct.don_gia 
               FROM ChiTietHoaDon ct
               INNER JOIN Hang_Hoa hh ON ct.id_hanghoa = hh.id
               WHERE ct.id_hoadon = @0";
            List<object> parameters = new List<object> { maHD };
            DataTable dt = duanmauquanlybangiay.Utils.DbUtils.ExecuteQueryTable(sql, parameters);

            // Đóng kết nối sau khi lấy xong dữ liệu
            duanmauquanlybangiay.Utils.DbUtils.CloseConnection();

            return dt;
        }
        

        public static void TaoMoi(ChiTietHoaDon ct)
        {
            DbUtils.OpenConnection();

            // 1. Thêm vào bảng chi tiết
            string sql = "INSERT INTO ChiTietHoaDon (id_hoadon, id_hanghoa, so_luong, don_gia) VALUES (@0, @1, @2, @3)";
            List<object> p = new List<object>
            {
                ct.MaHD ?? "",
                ct.MaGiay,
                ct.SoLuong,
                (decimal)ct.DonGia
            };

            DbUtils.ExecuteNonQuery(sql, p);


            // 2. Trừ kho (Dùng đúng tên cột 'id' của bảng Hang_Hoa bạn đang có)
            string sqlUpdateKho = "UPDATE Hang_Hoa SET so_luong = so_luong - @0 WHERE id = @1";
            DbUtils.ExecuteNonQuery(sqlUpdateKho, new List<object> { ct.SoLuong, ct.MaGiay });

            DbUtils.CloseConnection();
        }
        public static DataTable GetChiTiet(string maHD)
        {
            // Phải có INNER JOIN thì mới lấy được cột hh.ten
            string sql = @"SELECT ct.id_hanghoa, 
                          hh.ten, 
                          ct.so_luong, 
                          ct.don_gia 
                   FROM ChiTietHoaDon ct
                   INNER JOIN Hang_Hoa hh ON ct.id_hanghoa = hh.id
                   WHERE ct.id_hoadon = @0";

            List<object> parameters = new List<object> { maHD };
            return duanmauquanlybangiay.Utils.DbUtils.ExecuteQueryTable(sql, parameters);
        }
        public static void Sua(ChiTietHoaDon ct)
        {
            DbUtils.OpenConnection();
            // Cập nhật số lượng và đơn giá dựa trên Mã hóa đơn và Mã hàng hóa
            string sql = "UPDATE ChiTietHoaDon SET so_luong = @0, don_gia = @1 WHERE id_hoadon = @2 AND id_hanghoa = @3";
            List<object> p = new List<object> { ct.SoLuong, ct.DonGia, ct.MaHD, ct.MaGiay };

            DbUtils.ExecuteNonQuery(sql, p);
            DbUtils.CloseConnection();
        }
        public static void Xoa(string maHD, int maGiay)
        {
            DbUtils.OpenConnection();
            string sql = "DELETE FROM ChiTietHoaDon WHERE id_hoadon = @0 AND id_hanghoa = @1";
            List<object> p = new List<object> { maHD, maGiay };

            DbUtils.ExecuteNonQuery(sql, p);
            DbUtils.CloseConnection();
        }
    }
}