using duanmauquanlybangiay.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAL
{
    internal class KhachHangDAL
    {
        public static DataTable LayDanhSach()
        {
            DbUtils.OpenConnection();
            // Lấy id để làm ValueMember và ten_kh để làm DisplayMember
            string sql = "SELECT id, ten_kh FROM khach_hang";
            DataTable dt = DbUtils.ExecuteQueryTable(sql, null);
            DbUtils.CloseConnection();
            return dt;
        }
    }
}
