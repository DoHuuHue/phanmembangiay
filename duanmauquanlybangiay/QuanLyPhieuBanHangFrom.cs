using duanmauquanlybangiay.DAL;
using duanmauquanlybangiay.DAO;
using System.Data;
using System.Windows.Forms;

namespace duanmauquanlybangiay
{
    public partial class QuanLyPhieuBanHangFrom : Form
    {
        string maSP = "";
        string giaBan = "";
        string soLuong = "";
        public QuanLyPhieuBanHangFrom()
        {
            InitializeComponent();
            LoadComboBox();  // Đổ dữ liệu vào các ô chọn (Mã KH, Mã NV)
            LoadDgvHoaDon(); // Đổ dữ liệu vào bảng Hóa đơn
            LoadComboBoxHangHoa();
            txtmasanpham.Text = maSP;
            txtdongia.Text = giaBan;
            txtsoluong.Text = soLuong;

            // Xóa các cột cũ nếu lỡ tạo bằng tay trong Designer để tránh bị trùng
            dgvphieubanhang.Columns.Clear();


            // Tạo cột Mã phiếu
            DataGridViewTextBoxColumn colMaPhieu = new DataGridViewTextBoxColumn();
            colMaPhieu.Name = "id";
            colMaPhieu.DataPropertyName = "id";
            colMaPhieu.HeaderText = "Mã phiếu";
            colMaPhieu.Width = 100;

            // Tạo cột Nhân viên
            DataGridViewTextBoxColumn colNhanVien = new DataGridViewTextBoxColumn();
            colNhanVien.DataPropertyName = "manv";
            colNhanVien.HeaderText = "Nhân viên";
            colNhanVien.Width = 150;

            // Tạo cột Khách hàng
            DataGridViewTextBoxColumn colKhachHang = new DataGridViewTextBoxColumn();
            colKhachHang.DataPropertyName = "makh";
            colKhachHang.HeaderText = "Khách hàng";
            colKhachHang.Width = 150;

            // Tạo cột Ngày tạo
            DataGridViewTextBoxColumn colNgayTao = new DataGridViewTextBoxColumn();
            colNgayTao.DataPropertyName = "ngay_lap";
            colNgayTao.HeaderText = "Ngày tạo";
            colNgayTao.Width = 120;

            // Tạo cột Trạng thái
            DataGridViewTextBoxColumn colTrangThai = new DataGridViewTextBoxColumn();
            colTrangThai.DataPropertyName = "trang_thai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Width = 120;

            // Thêm tất cả cột vào DataGridView
            dgvphieubanhang.Columns.AddRange(new DataGridViewColumn[]
            {
        colMaPhieu, colNhanVien, colKhachHang, colNgayTao, colTrangThai
            });

            SelectAll();
            // Thêm dữ liệu mẫu
        }
        public void CapNhatThongTinSanPham(string maSP, string giaBan, string soLuong)
        {
            // Kiểm tra nếu Control chưa bị hủy
            if (!txtmasanpham.IsDisposed)
            {
                txtmasanpham.Text = maSP;
                txtdongia.Text = giaBan;
                txtsoluong.Text = soLuong;

                // Tự động chọn sản phẩm trong ComboBox nếu mã SP khớp với ValueMember
                if (cbbsanpham.DataSource != null)
                {
                    cbbsanpham.SelectedValue = maSP;
                }
            }
        }
        public QuanLyPhieuBanHangFrom(string ma, string ten, double gia) : this()
        {
            // ": this()" ở trên sẽ tự động chạy lại toàn bộ phần tạo cột ở Constructor cũ
            // Sau đó nó mới chạy code dưới này để điền thông tin giày:
            txtmasanpham.Text = ma;
            txtdongia.Text = gia.ToString();
            txtsoluong.Text = "1";
        }
        public void SelectAll()
        {
            // Lấy dữ liệu từ tầng DAL
            var data = PhieuBanHangDAL.SelectAll();
            dgvphieubanhang.DataSource = data;

            // Tùy chỉnh tiêu đề cột cho đẹp (khớp với ảnh giao diện)
            if (dgvphieubanhang.Columns.Contains("MaHoaDon"))
                dgvphieubanhang.Columns["MaHoaDon"].HeaderText = "Mã phiếu";
            if (dgvphieubanhang.Columns.Contains("NgayTao"))
                dgvphieubanhang.Columns["NgayTao"].HeaderText = "Ngày tạo";
        }
        // Load lại bảng hóa đơn chính
        public void LoadDgvHoaDon()
        {
            dgvphieubanhang.DataSource = null;

            // Bước 2: Lấy DataTable mới từ DAL
            DataTable data = PhieuBanHangDAL.SelectAll();

            // Bước 3: Gán lại nguồn dữ liệu mới
            dgvphieubanhang.DataSource = data;
        }

        // Load ComboBox khi mở Form (Sửa lại tên cột id cho khớp SQL mới)
        public void LoadComboBox()
        {
            try
            {
                // QUAN TRỌNG: Phải mở kết nối trước khi thực hiện bất kỳ lệnh SELECT nào
                duanmauquanlybangiay.Utils.DbUtils.OpenConnection();

                // 1. Nạp Khách hàng
                var dtKhach = duanmauquanlybangiay.Utils.DbUtils.ExecuteQueryTable("SELECT makh FROM KhachHang", null);
                cbbmakh.DataSource = dtKhach;
                cbbmakh.DisplayMember = "makh";
                cbbmakh.ValueMember = "makh";

                // 2. Nạp Nhân viên
                var dtNV = duanmauquanlybangiay.Utils.DbUtils.ExecuteQueryTable("SELECT manv FROM NhanVien", null);
                cbbmanhanvien.DataSource = dtNV;
                cbbmanhanvien.DisplayMember = "manv";
                cbbmanhanvien.ValueMember = "manv";

                // Sau khi nạp xong thì đóng kết nối cho an toàn
                duanmauquanlybangiay.Utils.DbUtils.CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp ComboBox: " + ex.Message);
            }
        }

        private void dgvDsHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvphieubanhang.CurrentRow == null || dgvphieubanhang.CurrentRow.Index < 0) return;

            try
            {
                DataRowView row = (DataRowView)dgvphieubanhang.CurrentRow.DataBoundItem;

                if (row != null)
                {
                    // 1. Hiện Mã Phiếu
                    txtmaphieu.Text = row["id"].ToString();

                    // 2. Hiện Ngày Lập (Dùng đúng tên cột ngay_lap)
                    if (row["ngay_lap"] != DBNull.Value)
                        dtpngaytao.Value = Convert.ToDateTime(row["ngay_lap"]);

                    // 3. Hiện Mã Nhân Viên và Mã Khách Hàng 
                    // Nếu bạn dùng ComboBox mà chưa nạp danh sách, hãy đổi thành dùng Text:
                    cbbmanhanvien.Text = row["manv"].ToString();
                    cbbmakh.Text = row["makh"].ToString();

                    // 4. Hiện Trạng Thái (SQL của bạn là trang_thai kiểu int)
                    int trangThai = Convert.ToInt32(row["trang_thai"]);
                    if (trangThai == 1)
                        rdodathanhtoan.Checked = true;
                    else
                        rdochoxacnhan.Checked = true;

                    // 5. Hiện Chi tiết hóa đơn (Nếu đã có DAL chi tiết)
                    string maHD = dgvphieubanhang.CurrentRow.Cells["id"].Value.ToString();
                    dgvDsChiTietHoaDon.DataSource = ChiTietPhieuBanHangDAL.SelectAll(maHD);
                    DataTable dtChiTiet = ChiTietPhieuBanHangDAL.SelectAll(maHD);
                    dgvDsChiTietHoaDon.DataSource = dtChiTiet;

                    if (dtChiTiet != null && dtChiTiet.Rows.Count > 0)
                    {
                        DataRow firstRow = dtChiTiet.Rows[0];

                        // 1. Điền Mã hàng hóa (dùng đúng tên cột id_hanghoa)
                        txtmasanpham.Text = firstRow["id_hanghoa"]?.ToString() ?? "";

                        // 2. Điền Tên sản phẩm (Cột 'ten' trong SQL DAL của bạn)
                        // Nếu bạn dùng ComboBox cho sản phẩm:
                        cbbsanpham.Text = firstRow["ten"]?.ToString() ?? "";
                        // Hoặc nếu bạn đã nạp DataSource cho ComboBox:
                        // cbbsanpham.SelectedValue = firstRow["id_hanghoa"];

                        // 3. Điền Số lượng và Đơn giá
                        txtsoluong.Text = firstRow["so_luong"]?.ToString() ?? "";
                        txtdongia.Text = firstRow["don_gia"]?.ToString() ?? "";
                    }
                    LoadDgvcChiTiet(maHD);
                }
            }
            catch (Exception ex)
            {
                // Xóa dòng này nếu bạn không muốn hiện thông báo lỗi mỗi khi click
                Console.WriteLine("Lỗi: " + ex.Message);
            }
        }
        private void LoadDgvcChiTiet(string maHD)
        {
            DataTable dt = ChiTietPhieuBanHangDAL.SelectAll(maHD);
            dgvDsChiTietHoaDon.DataSource = dt;

            // ÉP CỘT HIỂN THỊ DỮ LIỆU (Giả sử cột Tên là cột thứ 2, chỉ số là 1)
            // Thay "ten_hanghoa" bằng tên cột chính xác trong SQL của bạn
            dgvDsChiTietHoaDon.Columns["coldmasanpham"].DataPropertyName = "ten";
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Gọi hàm nạp dữ liệu ngay khi mở ứng dụng
            LoadComboBoxHangHoa();

            // Bạn có thể gọi thêm các hàm khác ở đây
            // LoadComboBoxNhanVien();
            // LoadComboBoxKhachHang();
        }

        // --- ĐÂY LÀ HÀM BẠN VIẾT RIÊNG ---
        private void LoadComboBoxHangHoa()
        {
            try
            {
                // 1. Lấy dữ liệu từ DAL
                DataTable dt = GiayDAL.LayDanhSachHangHoa();

                // 2. Gán vào ComboBox (Sản phẩm)
                cbbsanpham.DataSource = dt;
                cbbsanpham.DisplayMember = "ten";
                cbbsanpham.ValueMember = "id";

                // 3. Mặc định không chọn hàng nào
                cbbsanpham.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách sản phẩm: " + ex.Message);
            }
        }
        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void dtpngaytao_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblmathe_Click(object sender, EventArgs e)
        {

        }

        private void btnthemphieu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn Nhân viên và Khách hàng chưa
                if (string.IsNullOrEmpty(cbbmanhanvien.Text) || string.IsNullOrEmpty(cbbmakh.Text))
                {
                    MessageBox.Show("Vui lòng chọn Nhân viên và Khách hàng!");
                    return;
                }

                HoaDon hd = new HoaDon
                {
                    MaHD = txtmaphieu.Text.Trim(),
                    MaNV = cbbmanhanvien.Text, // Lấy chữ đang hiển thị ở ô chọn
                    MaKH = cbbmakh.Text,        // Lấy chữ đang hiển thị ở ô chọn
                    NgayLap = dtpngaytao.Value,
                    TrangThai = false
                };

                PhieuBanHangDAL.TaoMoi(hd);
                LoadDgvHoaDon();
                MessageBox.Show("Khởi tạo phiếu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            SelectAll();
        }

        private void btnthanhtoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmaphieu.Text)) return;
            PhieuBanHangDAL.ThanhToan(txtmaphieu.Text);
            SelectAll(); // Load lại bảng để thấy trạng thái đổi thành "Đã thanh toán"
            MessageBox.Show("Thanh toán thành công!");
        }

        private void btnsuaphieu_Click(object sender, EventArgs e)
        {

            try
            {
                if (string.IsNullOrEmpty(txtmaphieu.Text)) return;

                HoaDon hd = new HoaDon
                {
                    MaHD = txtmaphieu.Text,
                    NgayLap = dtpngaytao.Value,
                    TrangThai = rdodathanhtoan.Checked
                };

                // 1. Thực hiện sửa trong Database
                PhieuBanHangDAL.CapNhat(hd);

                // 2. QUAN TRỌNG: Gọi hàm này để load lại bảng hiển thị
                LoadDgvHoaDon();

                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void btnxoaphieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmaphieu.Text)) return;
            PhieuBanHangDAL.Xoa(txtmaphieu.Text);
            SelectAll(); // Load lại bảng để thấy dòng đó biến mất
            MessageBox.Show("Đã xóa hóa đơn!");
        }

        private void btnthemchitiet_Click(object sender, EventArgs e)
        {
            try
            {
                // BƯỚC 1: Kiểm tra dữ liệu đầu vào (Quan trọng)
                if (string.IsNullOrWhiteSpace(txtmaphieu.Text))
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn trước khi thêm sản phẩm!");
                    return;
                }

                // BƯỚC 2: Gán dữ liệu vào đối tượng (Phải làm TRƯỚC khi gọi hàm lưu)
                ChiTietHoaDon ct = new ChiTietHoaDon();
                ct.MaHD = txtmaphieu.Text; // Lấy mã hóa đơn (ví dụ: HD02)
                ct.MaGiay = int.Parse(txtmasanpham.Text); // Lấy mã sản phẩm
                ct.SoLuong = int.Parse(txtsoluong.Text); // Lấy số lượng
                ct.DonGia = decimal.Parse(txtdongia.Text); // Lấy đơn giá

                // BƯỚC 3: Gọi hàm lưu vào Database (Chỉ gọi 1 lần duy nhất)
                ChiTietPhieuBanHangDAL.TaoMoi(ct);

                // BƯỚC 4: Cập nhật lại giao diện
                // Nạp lại bảng chi tiết
                dgvDsChiTietHoaDon.DataSource = ChiTietPhieuBanHangDAL.SelectAll(txtmaphieu.Text);

                MessageBox.Show("Thêm sản phẩm vào hóa đơn thành công!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho Mã sản phẩm, Số lượng và Đơn giá!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu chi tiết: " + ex.Message);
            }
        }


        private void btnthemphieu_Click_1(object sender, EventArgs e)
        {
            try
            {
                HoaDon hd = new HoaDon
                {
                    MaHD = txtmaphieu.Text.Trim(),
                    MaNV = cbbmanhanvien.SelectedValue?.ToString(),
                    MaKH = cbbmakh.SelectedValue?.ToString(),
                    NgayLap = dtpngaytao.Value,
                    TrangThai = false // Mặc định là 'Chờ xác nhận'
                };

                PhieuBanHangDAL.TaoMoi(hd);
                LoadDgvHoaDon(); // Hàm nạp lại bảng danh sách phiếu ở dưới
                MessageBox.Show("Khởi tạo phiếu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo phiếu: " + ex.Message);
            }
        }

        private void dgvDsChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại đang được chọn
                DataGridViewRow row = dgvDsChiTietHoaDon.Rows[e.RowIndex];

                // Fill dữ liệu dựa trên tên cột (Name) bạn đã đặt
                // Lưu ý: Tên trong ngoặc ["..."] phải khớp với thuộc tính .Name của cột
                txtmasanpham.Text = row.Cells["id_hanghoa"].Value?.ToString();

                // Với ComboBox hoặc TextBox hiển thị tên sản phẩm
                cbbsanpham.Text = row.Cells["ten"].Value?.ToString();

                txtsoluong.Text = row.Cells["so_luong"].Value?.ToString();
                txtdongia.Text = row.Cells["don_gia"].Value?.ToString();
            }
        }

        private void dgvphieubanhang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Kiểm tra nếu click vào hàng hợp lệ
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại của Hóa đơn
                DataGridViewRow rowHD = dgvphieubanhang.Rows[e.RowIndex];
                string maHD = rowHD.Cells["id"].Value.ToString(); // 'id' là cột Mã hóa đơn

                // 2. Nạp dữ liệu vào bảng Chi tiết (dgvDsChiTietHoaDon)
                // Hàm SelectAll này bạn đã sửa ở các bước trước để JOIN lấy cột 'ten'
                DataTable dtChiTiet = ChiTietPhieuBanHangDAL.SelectAll(maHD);
                dgvDsChiTietHoaDon.DataSource = dtChiTiet;

                // 3. Nếu có dữ liệu chi tiết, tự động fill dòng đầu tiên lên TextBox
                if (dtChiTiet.Rows.Count > 0)
                {
                    // Lấy dòng đầu tiên trong bảng chi tiết vừa nạp
                    DataRow firstRow = dtChiTiet.Rows[0];

                    txtmasanpham.Text = firstRow["id_hanghoa"].ToString();
                    cbbsanpham.Text = firstRow["ten"].ToString(); // Cột 'ten' từ bảng Hang_Hoa
                    txtsoluong.Text = firstRow["so_luong"].ToString();
                    txtdongia.Text = firstRow["don_gia"].ToString();

                    // Hiển thị mã hóa đơn lên ô nhập liệu chung
                    txtmaphieu.Text = maHD;
                }
                else
                {
                    // Nếu hóa đơn trống, xóa trắng các TextBox chi tiết
                    ClearChiTietTextBoxes();
                    MessageBox.Show("Hóa đơn này chưa có sản phẩm chi tiết.");
                }
            }
            tabQuanLy.SelectedIndex = 1;
        }

        // Hàm phụ để xóa trắng TextBox
        private void ClearChiTietTextBoxes()
        {
            txtmasanpham.Clear();
            cbbsanpham.SelectedIndex = -1; txtsoluong.Clear();
            txtdongia.Clear();
        }

        private void dgvDsChiTietHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsuachitiet_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtmaphieu.Text) || string.IsNullOrEmpty(txtmasanpham.Text))
                {
                    MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                    return;
                }

                ChiTietHoaDon ct = new ChiTietHoaDon();
                ct.MaHD = txtmaphieu.Text.Trim();
                ct.MaGiay = int.Parse(txtmasanpham.Text.Trim());
                ct.SoLuong = int.Parse(txtsoluong.Text);
                ct.DonGia = decimal.Parse(txtdongia.Text);

                // Gọi hàm sửa (Hàm này giờ sẽ báo lỗi nếu không tìm thấy dòng trong SQL)
                ChiTietPhieuBanHangDAL.Sua(ct);

                // Load lại ngay lập tức
                dgvDsChiTietHoaDon.DataSource = ChiTietPhieuBanHangDAL.SelectAll(txtmaphieu.Text);

                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                // Nó sẽ hiện thông báo cụ thể tại sao không sửa được ở đây
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnxoachitiet_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtmaphieu.Text) || string.IsNullOrEmpty(txtmasanpham.Text))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa trong bảng chi tiết!");
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string maHD = txtmaphieu.Text;
                    int maGiay = int.Parse(txtmasanpham.Text);

                    ChiTietPhieuBanHangDAL.Xoa(maHD, maGiay);

                    // Load lại bảng chi tiết
                    dgvDsChiTietHoaDon.DataSource = ChiTietPhieuBanHangDAL.SelectAll(maHD);
                    MessageBox.Show("Xóa sản phẩm thành công!");

                    // Xóa trắng các ô nhập liệu sau khi xóa
                    txtmasanpham.Clear();
                    txtsoluong.Clear();
                    txtdongia.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void cbbsanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra nếu có dữ liệu và người dùng đang tương tác
            if (cbbsanpham.SelectedIndex != -1 && cbbsanpham.SelectedValue != null)
            {
                try
                {
                    // Lấy dòng dữ liệu đang được chọn trong ComboBox
                    DataRowView row = (DataRowView)cbbsanpham.SelectedItem;

                    if (row != null)
                    {
                        // 1. Nhảy Mã sản phẩm (Cột 'id' trong SQL)
                        txtmasanpham.Text = row["id"].ToString();

                        // 2. Nhảy Đơn giá (Cột 'gia_ban' trong SQL)
                        txtdongia.Text = row["gia_ban"].ToString();

                        // 3. Mặc định để số lượng là 1 khi mới chọn sản phẩm
                        txtsoluong.Text = "1";
                    }
                }
                catch (Exception ex)
                {
                    // Tránh báo lỗi khi ComboBox đang khởi tạo dữ liệu
                    Console.WriteLine(ex.Message);
                }
            }
        }
        // Tạo hàm Public để Form khác có thể gọi và truyền dữ liệu vào

       
    }
}

