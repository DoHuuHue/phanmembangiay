using duanmauquanlybangiay.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace duanmauquanlybangiay
{
    public partial class LoaiSanPhamFrom : Form
    {
        public LoaiSanPhamFrom()
        {
            InitializeComponent();
            LoadData();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtmaloai.Clear();
            txttenloai.Clear();
            rdoconhang.Checked = true;
            txtmaloai.Focus();
        }
        private void LoadData()
        {
            // Gọi hàm lấy toàn bộ danh sách từ DAL
            DataTable dt = LoaiGiayDAL.SelectAll();
            // Đổ dữ liệu vào bảng
            dgvloaisanpham.DataSource = dt;
        }
        // 2. Chức năng THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtmaloai.Text.Trim();
                string ten = txttenloai.Text.Trim();
                // Lấy đúng giá trị trạng thái để đồng bộ với SQL
                string tt = rdoconhang.Checked ? "con hang" : "het hang";

                // Gọi tầng DAL thực thi lệnh INSERT
                LoaiGiayDAL.TaoMoi(ma, ten, tt);

                MessageBox.Show("Thêm thành công!");
                // Cập nhật lại bảng ngay lập tức
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 3. Chức năng SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string trangThai = rdoconhang.Checked ? "Còn hàng" : "Hết hàng";
                // Viết lệnh Update dựa trên txtmaloai.Text
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
            LoadData();
        }

        // 4. Chức năng XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa loại này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Thực hiện lệnh Delete WHERE MaLoai = txtmaloai.Text
                MessageBox.Show("Đã xóa loại sản phẩm!");
                btnLamMoi_Click(sender, e);
            }
        }

        private void dgvloaisanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvloaisanpham.Rows[e.RowIndex];

                // Fill dữ liệu lên TextBox dựa trên tên cột trong SQL
                txtmaloai.Text = row.Cells["id"].Value?.ToString();
                txttenloai.Text = row.Cells["ten"].Value?.ToString();

                // Xử lý RadioButton dựa trên giá trị cột trang_thai
                string trangThai = row.Cells["trang_thai"].Value?.ToString();
                if (trangThai == "con hang")
                {
                    rdoconhang.Checked = true;
                }
                else
                {
                    rdohethang.Checked = true;
                }
            }
        }
    }

}
