using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.DAO
{
    namespace duanmauquanlybangiay.DAO
    {
        internal class Giay
        {
            public int Id { get; set; } // Map với cột 'id'
            public string? Ten { get; set; } // Thêm dấu ? để hết lỗi cảnh báo
            public decimal GiaBan { get; set; }
            public int SoLuong { get; set; }
            public int MaTH { get; set; }
            public int MaLoaiGiay { get; set; }
            public int MaSize { get; set; } // DB của bạn là 'masiez'
        }
    }
}