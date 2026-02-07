using duanmauquanlybangiay.DAL; // Phải thêm using này để gọi DAL
using duanmauquanlybangiay.Utils;
using System.Data;

namespace duanmauquanlybangiay.BLL
{
    internal class PhieuBanHangBLL
    {
        // HÀM QUAN TRỌNG NHẤT ĐỂ ĐẨY DỮ LIỆU LÊN BẢNG
        public static DataTable LayTatCaHoaDon()
        {
            // Gọi sang lớp DAL mà bạn đã viết trước đó
            return PhieuBanHangDAL.SelectAll();
        }

        // Hàm tính tổng tiền của bạn (giữ nguyên hoặc sửa lại gọi qua DAL)
        public static decimal TongHoaDon(string maHoaDon)
        {
            // Tạm thời để đây, nhưng đúng chuẩn thì logic SQL này nên nằm ở DAL
            DataTable tbData = DbUtils.ExecuteQueryTable(
     "SELECT SUM(don_gia * so_luong_xuat) AS tong_tien FROM Chi_Tiet_Hoa_Don WHERE ma_hd=@0",
     new List<object> { maHoaDon } // Truyền vào một List thay vì mảng
 );

            if (tbData.Rows.Count > 0 && tbData.Rows[0][0] != DBNull.Value)
                return Convert.ToDecimal(tbData.Rows[0][0]);
            return 0;
        }
    }
}