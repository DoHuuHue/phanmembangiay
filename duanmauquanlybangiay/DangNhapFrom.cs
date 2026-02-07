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
    public partial class DangNhapFrom : Form
    {
        public DangNhapFrom()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
           
            // Hiển thị hộp thoại xác nhận
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                                              "Xác nhận thoát",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                Application.Exit(); // Thoát toàn bộ ứng dụng
            }
        }
        

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng tài khoản
            if (string.IsNullOrWhiteSpace(txttendangnhap.Text))
            {
                MessageBox.Show("Vui lòng không để trống Tài khoản!");
                txttendangnhap.Focus();
                return;
            }

            // 2. Kiểm tra rỗng mật khẩu
            if (string.IsNullOrWhiteSpace(txtmatkhau.Text))
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu!");
                txtmatkhau.Focus();
                return;
            }

            // 3. Lấy dữ liệu chuẩn từ 2 ô khác nhau
            string tk = txttendangnhap.Text.Trim();
            string mk = txtmatkhau.Text.Trim(); // Đã sửa từ txttendangnhap thành txtmatkhau

            // 4. Kiểm tra trong Database
            if (NhanVienDAL.KiemTraDangNhap(tk, mk))
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                // Mở Form chính (Đảm bảo bạn đã tạo Form có tên là frmMain)
                ManHinhChinhFrom mainForm = new ManHinhChinhFrom();
                mainForm.Show();

                // Ẩn form đăng nhập
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi");
                txtmatkhau.Focus();
                txtmatkhau.SelectAll(); // Bôi đen mật khẩu sai để người dùng nhập lại nhanh
            }
        }
        // 1. Hàm xử lý sự kiện đóng Form
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát hoàn toàn ứng dụng?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.No)
            {
                e.Cancel = true; // Chặn không cho thoát
            }
            else
            {
                // Nếu chọn Yes, thoát toàn bộ chương trình (tránh chạy ngầm)
                Environment.Exit(0);
            }
        }
    }
}
