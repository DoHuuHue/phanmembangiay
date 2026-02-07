using duanmauquanlybangiay.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAL
{
    internal class ThuongHieuDAL
    {
        public static DataTable GetAll()
        {
            // Chú ý: math và tenthuonghieu phải khớp 100% với tên cột trong SQL của bạn
            string sql = "SELECT id, ten FROM Thuong_Hieu";
            return DbUtils.ExecuteQueryTable(sql, null);
        }
    }
}
