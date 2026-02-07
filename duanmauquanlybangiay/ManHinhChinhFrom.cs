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
    public partial class ManHinhChinhFrom : Form
    {
        public ManHinhChinhFrom()
        {
            InitializeComponent();
            SetupGrid();
        }
        private void SetupGrid()
        {
            dgvdsgiay.AutoGenerateColumns = false;
            dgvdsgiay.Columns.Clear();
            // DataPropertyName PHẢI khớp 100% với tên cột trong SQL
            dgvdsgiay.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "id", HeaderText = "Mã", Name = "id", Width = 50 });
            dgvdsgiay.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ten", HeaderText = "Tên Sản Phẩm", Name = "ten", Width = 200 });
            dgvdsgiay.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "gia_ban", HeaderText = "Giá", Name = "gia_ban" });
            dgvdsgiay.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "so_luong", HeaderText = "Kho", Name = "so_luong" });
        }

        private void quanLyPhieuBanHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyPhieuBanHangFrom frm = new QuanLyPhieuBanHangFrom();
            frm.ShowDialog();
        }

        private void thongKeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyPhieuBanHangFrom frm = new QuanLyPhieuBanHangFrom();
            frm.ShowDialog();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            if (dgvdsgiay.CurrentRow != null)
            {
                // Lấy dữ liệu an toàn (Xử lý lỗi Null bằng ??)
                string ma = dgvdsgiay.CurrentRow.Cells["id"].Value?.ToString() ?? "";
                string ten = dgvdsgiay.CurrentRow.Cells["ten"].Value?.ToString() ?? "";
                double gia = Convert.ToDouble(dgvdsgiay.CurrentRow.Cells["gia_ban"].Value ?? 0);

                // Mở Form Phiếu bán hàng (Đảm bảo bên kia đã có Constructor 3 tham số)
                QuanLyPhieuBanHangFrom frm = new QuanLyPhieuBanHangFrom(ma, ten, gia);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn giày trong danh sách!");
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            {
                dgvdsgiay.DataSource = GiayDAL.TimKiemGiay(txttimkiem.Text.Trim());
            }
        }

        private void btntimkiem_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy từ khóa từ TextBox (đảm bảo bạn đặt tên TextBox là txtTimKiem)
                string tuKhoa = txttimkiem.Text.Trim();

                // 2. Gọi tầng DAL để lấy dữ liệu (Sử dụng hàm TimKiemGiay đã sửa ở các bước trước)
                DataTable dt = duanmauquanlybangiay.DAL.GiayDAL.TimKiemGiay(tuKhoa);

                // 3. Hiển thị lên DataGridView
                if (dt != null)
                {
                    dgvdsgiay.DataSource = dt;

                    // Thông báo nếu không tìm thấy kết quả nào
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm nào phù hợp!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi Hệ Thống");
            }
        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            // 1. Hỏi xác nhận người dùng
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // 2. Khởi tạo lại Form Đăng nhập (Thay frmDangNhap bằng tên Form đăng nhập của bạn)
                DangNhapFrom loginForm = new DangNhapFrom();

                // 3. Hiển thị Form Đăng nhập
                loginForm.Show();

                // 4. Đóng Form hiện tại (Form chính)
                this.Close();
            }
        }

        private void nhanVienTaiKhoanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Khởi tạo Form Nhân Viên (Thay NhanVienForm bằng tên class Form của bạn)
            NhanVienFrom nv = new NhanVienFrom();

            // Hiển thị Form dưới dạng hội thoại (ép người dùng xử lý xong mới quay lại Main)
            nv.ShowDialog();

            // Hoặc nếu muốn mở nhiều cửa sổ cùng lúc thì dùng: nvForm.Show();
        }

        private void doiMatKhauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoiMatKhauFrom frm = new DoiMatKhauFrom();

            // 2. Hiển thị Form dưới dạng hội thoại (người dùng phải xong mới quay lại được Form chính)
            frm.ShowDialog();
        }

        private void sanPhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SanPham frm = new SanPham();
            frm.ShowDialog();
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void thốngKêDoanhThuTheoNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThongKeDoanhThuFrom frm = new ThongKeDoanhThuFrom();
            frm.ShowDialog();
        }

        private void loaiSanPhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaiSanPhamFrom frm = new LoaiSanPhamFrom();
            frm.ShowDialog();
        }
    }// 1. Khởi tạo đối tượng Form Đổi Mật Khẩu

}

