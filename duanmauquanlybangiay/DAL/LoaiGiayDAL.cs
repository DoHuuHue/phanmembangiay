using duanmauquanlybangiay.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAL
{
    internal class LoaiGiayDAL
    {
        public static DataTable SelectAll()
        {
            // Lưu ý: trang_thai (có gạch dưới) theo đúng ảnh SQL của bạn
            string sql = "SELECT id, ten, trang_thai FROM loai_giay";
            return DbUtils.ExecuteQueryTable(sql, null);
        }
        public static DataTable GetAll() // Đổi từ SelectAll thành GetAll
        {
            // Đảm bảo tên bảng là loai_san_pham như trong SQL của bạn
            string sql = "SELECT id, ten, trang_thai FROM loai_giay";
            return DbUtils.ExecuteQueryTable(sql, null);
        }
        public static void TaoMoi(string id, string ten, string trangThai)
        {
            // Tên tham số @id, @ten, @tt phải tương ứng với List
            string sql = "INSERT INTO LoaiSanPham (id, ten, trang_thai) VALUES (@id, @ten, @tt)";
            List<object> parameters = new List<object> { id, ten, trangThai };
            DbUtils.ExecuteNonQuery(sql, parameters);
        }

        // 3. Cập nhật
        public static void CapNhat(string id, string ten, string trangThai)
        {
            // WHERE id = @id: Phải dùng cột 'id' để xác định dòng cần sửa
            string sql = "UPDATE loai_san_pham SET ten = @ten, trang_thai = @tt WHERE id = @id";

            // THỨ TỰ TRONG LIST PHẢI KHỚP VỚI CÂU SQL: @ten (0), @tt (1), @id (2)
            List<object> parameters = new List<object> { ten, trangThai, id };


            DbUtils.ExecuteNonQuery(sql, parameters);
        }

        // 4. Xóa
        public static void Xoa(string id)
        {
            string sql = "DELETE FROM LoaiSanPham WHERE id = @id";
            List<object> parameters = new List<object> { id };
            DbUtils.ExecuteNonQuery(sql, parameters);
        }
    }
}
