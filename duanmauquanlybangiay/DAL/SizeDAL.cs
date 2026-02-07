using duanmauquanlybangiay.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAL
{
    internal class SizeDAL
    {
        public static DataTable GetAll()
        {
            // Dùng đúng 'masiez' như trong ảnh image_1c2640.png của bạn
            string sql = "SELECT id, size_giay FROM Size_Giay";
            return DbUtils.ExecuteQueryTable(sql, null);
        }
    }
}
