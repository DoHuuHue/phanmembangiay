using duanmauquanlybangiay.Utils;
using System.Collections.Generic;
using System.Data;

namespace duanmauquanlybangiay.DAL
{
    public class GiayDAL
    {
        public static DataTable TimKiemGiay(string tuKhoa)
        {
            try
            {
                DbUtils.OpenConnection();
                // Dùng 'ten' vì DB của bạn không có 'TenGiay'
                string sql = "SELECT id, ten, gia_ban, so_luong FROM Hang_Hoa WHERE ten LIKE @0";
                List<object> parameters = new List<object> { "%" + tuKhoa + "%" };
                return DbUtils.ExecuteQueryTable(sql, parameters);
            }
            finally
            {
                DbUtils.CloseConnection();
            }
        }
        public static DataTable LayDanhSachHangHoa()
        {
            DbUtils.OpenConnection();
            // Lấy thêm cột giá bán để dùng sau này
            string sql = "SELECT id, ten, gia_ban FROM Hang_Hoa";
            DataTable dt = DbUtils.ExecuteQueryTable(sql, null);
            DbUtils.CloseConnection();
            return dt;
        }
        // Lấy danh sách sản phẩm hiển thị lên DataGridView
        public static DataTable GetAllSanPham()
        {
            string sql = "SELECT id AS [Mã SP], ten AS [Tên Giày], gia_ban AS [Giá Bán] FROM Hang_Hoa";
            return DbUtils.ExecuteQueryTable(sql, null);
        }

        // Lấy danh sách CHI TIẾT để đổ vào DataGridView ở Tab 2
        public static DataTable GetBangChiTiet(string idSP)
        {// Phải có h.math, h.maloaigiay, h.masiez thì ComboBox mới fill được
            string sql = @"SELECT 
                        h.id, h.ten, h.gia_ban, h.math, h.maloaigiay, h.masiez,
                        h.ten AS [Tên Giày], 
                        th.ten AS [Thương Hiệu], 
                        l.ten AS [Loại Giày], 
                        s.size_giay AS [Kích Cỡ], 
                        h.gia_ban AS [Giá Bán]
                   FROM Hang_Hoa h
                   LEFT JOIN Thuong_Hieu th ON h.math = th.id
                   LEFT JOIN Loai_Giay l ON h.maloaigiay = l.id
                   LEFT JOIN Size_Giay s ON h.masiez = s.id
                   WHERE h.id = @0";

            return DbUtils.ExecuteQueryTable(sql, new List<object> { idSP });
        }
        public static void Them(string ten, double gia, int sl, string math, string maloai, string masiez)
        {
            // Truyền 6 tham số ứng với 6 cột (trừ id tự tăng)
            string sql = "INSERT INTO Hang_Hoa (ten, gia_ban, so_luong, math, maloaigiay, masiez) VALUES (@0, @1, @2, @3, @4, @5)";
            List<object> p = new List<object> { ten, gia, sl, math, maloai, masiez };
            DbUtils.ExecuteNonQuery(sql, p);
        }

        public static void Sua(string ma, string ten, string th, string loai, string size, double gia, int sl)
        {
            string sql = "UPDATE sanpham SET tengiay=@1, mathuonghieu=@2, maloai=@3, masize=@4, giaban=@5, soluong=@6 WHERE masp=@0";
            List<object> p = new List<object> { ma, ten, th, loai, size, gia, sl };
            DbUtils.ExecuteNonQuery(sql, p);
        }

        // Xóa sản phẩm
        public static void Xoa(string ma)
        {
            string sql = "DELETE FROM sanpham WHERE masp=@0";
            List<object> p = new List<object> { ma };
            DbUtils.ExecuteNonQuery(sql, p);
        }
    }
}