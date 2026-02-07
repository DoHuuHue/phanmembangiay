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
    public partial class NhanVienFrom : Form
    {
        public NhanVienFrom()
        {
            InitializeComponent();
      
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                // ... (các bước kiểm tra dữ liệu đầu vào) ...

                string ma = txtmanhanvien.Text.Trim();
                string ten = txttennhanvien.Text.Trim();
                string email = txtemail.Text.Trim();
                string mk = txtmatkhau.Text.Trim();
                int vaiTro = rdbquanly.Checked ? 1 : 0;

                // 1. Gọi hàm Thêm vào Database
                NhanVienDAL.Them(ma, ten, email, mk, vaiTro);

                MessageBox.Show("Thêm nhân viên thành công!");

                // 2. QUAN TRỌNG: Gọi hàm này để bảng cập nhật dữ liệu mới ngay lập tức
                LoadData();

                // 3. (Tùy chọn) Xóa trắng các ô nhập để nhập người tiếp theo
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void LoadData()
        {
            try
            {
                // Làm sạch DataGridView trước khi đổ dữ liệu mới
                dgvnhanvien.DataSource = null;
                dgvnhanvien.Columns.Clear();

                // Cho phép tự động tạo cột dựa theo câu lệnh SQL AS ở trên
                dgvnhanvien.AutoGenerateColumns = true;

                DataTable dt = NhanVienDAL.GetAllNhanVien();
                dgvnhanvien.DataSource = dt;

                // Chỉnh độ rộng các cột cho đẹp
                dgvnhanvien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 2. Gọi hàm khi Form vừa mở lên
        private void NhanVienFrom_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void ResetForm()
        {
            // Xóa sạch nội dung trong các TextBox
            txtmanhanvien.Clear();
            txtmanhanvien.Clear();
            txtemail.Clear();
            txtmatkhau.Clear();
            txtxacnhanmatkhau.Clear();

            // Đặt lại lựa chọn mặc định cho Vai trò
            rdbnhanvien.Checked = true;

            // Mở khóa ô Mã nhân viên (nếu trước đó bị khóa khi click vào bảng)
            txtmanhanvien.Enabled = true;

            // Đưa con trỏ chuột về ô đầu tiên để người dùng nhập tiếp
            txtmanhanvien.Focus();
        }

        private void dgvnhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào dòng hợp lệ (không phải tiêu đề)
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại đang được chọn
                DataGridViewRow row = dgvnhanvien.Rows[e.RowIndex];

                // Đổ dữ liệu vào các ô tương ứng (Sử dụng tên cột Alias đã đặt ở DAL)
                txtmanhanvien.Text = row.Cells["Mã NV"].Value.ToString();
                txtmanhanvien.Text = row.Cells["Họ Tên"].Value.ToString();
                txtmatkhau.Text = row.Cells["Mật Khẩu"].Value.ToString();
                txtxacnhanmatkhau.Text = row.Cells["Mật Khẩu"].Value.ToString();
                txtemail.Text = row.Cells["Email"].Value.ToString();

                // Xử lý RadioButton cho Vai trò
                // Lưu ý: SQL trả về 1 (Quản lý) hoặc 0 (Nhân viên)
                string vaitro = row.Cells["Vai Trò"].Value.ToString();
                if (vaitro == "1")
                {
                    rdbquanly.Checked = true;
                }
                else
                {
                    rdbnhanvien.Checked = true;
                }
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ giao diện
                string ma = txtmanhanvien.Text.Trim();
                string ten = txtmanhanvien.Text.Trim();
                string email = txtemail.Text.Trim();
                string mk = txtmatkhau.Text.Trim();
                int vaiTro = rdbquanly.Checked ? 1 : 0;

                // 2. Kiểm tra dữ liệu cơ bản
                if (string.IsNullOrEmpty(ma))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                    return;
                }

                // 3. Gọi DAL để thực hiện sửa
                NhanVienDAL.Sua(ma, ten, email, mk, vaiTro);

                MessageBox.Show("Cập nhật thông tin thành công!");

                // 4. Load lại bảng và làm mới form
                LoadData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string ma = txtmanhanvien.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn nhân viên muốn xóa!");
                return;
            }

            // Hỏi xác nhận trước khi xóa
            DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên {ma} không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    NhanVienDAL.Xoa(ma);
                    MessageBox.Show("Đã xóa nhân viên thành công!");

                    LoadData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }
    }
}
