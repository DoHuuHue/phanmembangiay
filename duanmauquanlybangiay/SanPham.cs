using duanmauquanlybangiay.DAL;
using duanmauquanlybangiay.Utils;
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
    public partial class SanPham : Form
    {
        public SanPham()
        {
            InitializeComponent();

        }
        private void SanPham_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBox();
        }
        private void LoadData()
        {
            try
            {
                dgvsanpham.DataSource = null;
                dgvsanpham.Columns.Clear();
                dgvsanpham.DataSource = GiayDAL.GetAllSanPham();
                dgvsanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvsanpham.Columns.Contains("id")) dgvsanpham.Columns["id"].Visible = false;
                if (dgvsanpham.Columns.Contains("math")) dgvsanpham.Columns["math"].Visible = false;
                if (dgvsanpham.Columns.Contains("maloaigiay")) dgvsanpham.Columns["maloaigiay"].Visible = false;
                if (dgvsanpham.Columns.Contains("masiez")) dgvsanpham.Columns["masiez"].Visible = false;

                // Ẩn các cột tên gốc để tránh bị trùng với cột bí danh tiếng Việt
                if (dgvsanpham.Columns.Contains("ten")) dgvsanpham.Columns["ten"].Visible = false;
                if (dgvsanpham.Columns.Contains("gia_ban")) dgvsanpham.Columns["gia_ban"].Visible = false;
                if (dgvsanpham.Columns.Contains("so_luong")) dgvsanpham.Columns["so_luong"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải bảng: " + ex.Message); }
        }
        private void LoadComboBox()
        {
            try
            {
                // 1. Nạp Thương hiệu (Shondo, Ananas, RieNevan)
                cbbmathuonghieu.DataSource = ThuongHieuDAL.GetAll();
                cbbmathuonghieu.DisplayMember = "ten";
                cbbmathuonghieu.ValueMember = "id";

                // 2. Nạp Loại giày (giay da, giay the thao...)
                cbbmaloaigiay.DataSource = LoaiGiayDAL.GetAll();
                cbbmaloaigiay.DisplayMember = "ten";
                cbbmaloaigiay.ValueMember = "id";

                // 3. Nạp Size (Size 40 - đỏ, Size 39 - đen...)
                cbbmasize.DataSource = SizeDAL.GetAll();
                cbbmasize.DisplayMember = "size_giay";
                cbbmasize.ValueMember = "id";

                // Xóa lựa chọn mặc định để bắt buộc người dùng phải click chọn
                cbbmathuonghieu.SelectedIndex = -1;
                cbbmaloaigiay.SelectedIndex = -1;
                cbbmasize.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message);
            }
        }
        public void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra trống ComboBox (Tránh lỗi NullReferenceException)
                if (cbbmathuonghieu.SelectedValue == null ||
                    cbbmaloaigiay.SelectedValue == null ||
                    cbbmasize.SelectedValue == null) // Thêm kiểm tra ComboBox Size
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Thương hiệu, Loại giày và Size!");
                    return;
                }

                // 2. Kiểm tra trống TextBox (Tránh lỗi định dạng số)
                if (string.IsNullOrEmpty(txttengiay.Text) || string.IsNullOrEmpty(txtgiaban.Text))
                {
                    MessageBox.Show("Tên giày và giá bán không được để trống!");
                    return;
                }

                // 3. Lấy dữ liệu
                string ten = txttengiay.Text.Trim();
                double gia = double.Parse(txtgiaban.Text);
                int sl = int.Parse(txtsoluong.Text);

                string math = cbbmathuonghieu.SelectedValue.ToString();
                string maloai = cbbmaloaigiay.SelectedValue.ToString();
                string masiez = cbbmasize.SelectedValue.ToString(); // ĐÃ SỬA Ở ĐÂY

                // 4. Gọi DAL để lưu vào bảng Hang_Hoa
                GiayDAL.Them(ten, gia, sl, math, maloai, masiez);

                MessageBox.Show("Thêm thành công!");

                // 5. Cập nhật lại DataGridView ở Tab 1
                LoadData();

                // (Tùy chọn) Xóa sạch ô nhập để nhập đôi tiếp theo
                // ClearInput(); 
            }
            catch (FormatException)
            {
                MessageBox.Show("Giá bán và số lượng phải là số!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void lbltengiay_Click(object sender, EventArgs e)
        {

        }

        private void dgvsanpham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Lấy ID từ cột 0
                    string idSP = dgvsanpham.Rows[e.RowIndex].Cells[0].Value.ToString();

                    // Lấy bảng JOIN từ DAL
                    DataTable dtChiTiet = GiayDAL.GetBangChiTiet(idSP);

                    dgvchitietsanpham.DataSource = null;
                    dgvchitietsanpham.DataSource = dtChiTiet;
                    dgvchitietsanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Chuyển sang Tab 2
                    tabsanpham.SelectedIndex = 1;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi chi tiết: " + ex.Message); }
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã có ID sản phẩm chưa (có thể lấy từ một biến tạm hoặc từ DataGridView)
                if (dgvsanpham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần sửa từ danh sách!");
                    return;
                }

                string id = dgvsanpham.CurrentRow.Cells[0].Value.ToString(); // Lấy ID từ dòng đang chọn
                string ten = txttengiay.Text;
                string math = cbbmathuonghieu.SelectedValue?.ToString();
                string maloai = cbbmaloaigiay.SelectedValue?.ToString();
                string masize = cbbmasize.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(ten) || math == null || masize == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                decimal gia = decimal.Parse(txtgiaban.Text);

                // Chú ý: Sử dụng đúng tên cột size_giay đã xác định trong DB
                string sql = "UPDATE Hang_Hoa SET ten = @0, math = @1, maloaigiay = @2, masiez = @3, gia_ban = @4 WHERE id = @5";
                List<object> p = new List<object> { ten, math, maloai, masize, gia, id };

                DbUtils.ExecuteNonQuery(sql, p);
                MessageBox.Show("Cập nhật sản phẩm thành công!");
                LoadData(); // Nạp lại bảng để thấy thay đổi
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void dgvsanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // Kiểm tra để tránh click vào tiêu đề cột
            if (e.RowIndex >= 0)
            {
                try
                {
                    // 1. Lấy dòng hiện tại
                    DataGridViewRow row = dgvsanpham.Rows[e.RowIndex];

                    // 2. Lấy ID sản phẩm (thường ở cột đầu tiên - Cells[0])
                    string idSP = row.Cells[0].Value.ToString();

                    // 3. Gọi hàm DAL để lấy đầy đủ các cột math, maloaigiay, masiez
                    DataTable dt = GiayDAL.GetBangChiTiet(idSP);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        // 4. Đổ dữ liệu vào các TextBox

                        txttengiay.Text = dr["ten"].ToString();
                        txtgiaban.Text = dr["gia_ban"].ToString();

                        // 5. Đổ dữ liệu vào ComboBox dựa trên ID khóa ngoại
                        // Nếu dữ liệu trong SQL vẫn là NULL, các dòng này sẽ không có tác dụng
                        if (dr["math"] != DBNull.Value)
                            cbbmathuonghieu.SelectedValue = dr["math"];

                        if (dr["maloaigiay"] != DBNull.Value)
                            cbbmaloaigiay.SelectedValue = dr["maloaigiay"];

                        if (dr["masiez"] != DBNull.Value)
                            cbbmasize.SelectedValue = dr["masiez"];
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chọn sản phẩm: " + ex.Message);
                }
            }
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvsanpham.CurrentRow == null) return;

                // 1. Lấy dữ liệu
                string maSP = dgvsanpham.CurrentRow.Cells[0].Value?.ToString() ?? "";
                string giaBan = dgvsanpham.CurrentRow.Cells[2].Value?.ToString() ?? "0";
                string soLuong = txtsoluong.Text;

                // 2. Khởi tạo Form
                QuanLyPhieuBanHangFrom frmHD = new QuanLyPhieuBanHangFrom();

                // 3. Hiển thị Form trước để các Control (TextBox) được tạo ra hoàn toàn
                frmHD.Show();

                // 4. TRUYỀN DỮ LIỆU SANG
                frmHD.CapNhatThongTinSanPham(maSP, giaBan, soLuong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truyền dữ liệu: " + ex.Message);
            }
        }
    }
}

