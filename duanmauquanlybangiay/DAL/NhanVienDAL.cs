using duanmauquanlybangiay.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAL
{
    internal class NhanVienDAL
    {
        public static DataTable LayDanhSach()
        {
            DbUtils.OpenConnection();
            // Lấy id để làm ValueMember và ten_nv để làm DisplayMember
            string sql = "SELECT id, ten_nv FROM nhan_vien";
            DataTable dt = DbUtils.ExecuteQueryTable(sql, null);
            DbUtils.CloseConnection();
            return dt;
        }
        public static bool KiemTraDangNhap(string user, string pass)
        {
            DbUtils.OpenConnection();
            // Giả sử bảng NhanVien có cột ten_dang_nhap và mat_khau
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE tennv = @0 AND matkhau = @1";
            List<object> p = new List<object> { user, pass };

            // ExecuteScalar trả về giá trị ở ô đầu tiên trong kết quả
            int count = Convert.ToInt32(DbUtils.ExecuteScalar(sql, p));
            DbUtils.CloseConnection();

            return count > 0;
        }
        // Hàm Thêm Nhân Viên
        public static void Them(string ma, string ten, string email, string mk, int vaiTro)
        {
            string sql = "INSERT INTO nhanvien (manv, tennv, email, matkhau, vaitro) VALUES (@0, @1, @2, @3, @4)";
            List<object> p = new List<object> { ma, ten, email, mk, vaiTro };
            DbUtils.ExecuteNonQuery(sql, p);
        }

        // Hàm Sửa Nhân Viên
        public static void Sua(string ma, string ten, string email, string mk, int vaiTro)
        {
            string sql = "UPDATE nhanvien SET tennv = @1, email = @2, matkhau = @3, vaitro = @4 WHERE manv = @0";
            List<object> p = new List<object> { ma, ten, email, mk, vaiTro };
            DbUtils.ExecuteNonQuery(sql, p);
        }

        // Hàm Xóa Nhân Viên
        public static void Xoa(string ma)
        {
            string sql = "DELETE FROM nhanvien WHERE manv = @0";
            List<object> p = new List<object> { ma };
            DbUtils.ExecuteNonQuery(sql, p);
        }
        public static DataTable GetAllNhanVien()
        {
            string sql = "SELECT manv AS [Mã NV], tennv AS [Họ Tên], matkhau AS [Mật Khẩu], email AS [Email], vaitro AS [Vai Trò] FROM nhanvien";
            return DbUtils.ExecuteQueryTable(sql, null);
        }
        public static bool KiemTraMatKhauCu(string ma, string mkCu)
        {
            string sql = "SELECT COUNT(*) FROM nhanvien WHERE manv = @0 AND matkhau = @1";
            List<object> p = new List<object> { ma, mkCu };
            object result = DbUtils.ExecuteScalar(sql, p); // Đảm bảo ExecuteScalar đã có Open/Close connection
            return Convert.ToInt32(result) > 0;
        }

        // Cập nhật mật khẩu mới
        public static void DoiMatKhau(string ma, string mkMoi)
        {
            string sql = "UPDATE nhanvien SET matkhau = @1 WHERE manv = @0";
            List<object> p = new List<object> { ma, mkMoi };
            DbUtils.ExecuteNonQuery(sql, p);
        }
    }
}
