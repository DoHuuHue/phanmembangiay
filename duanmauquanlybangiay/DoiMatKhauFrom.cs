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
    public partial class DoiMatKhauFrom : Form
    {
        public DoiMatKhauFrom()
        {
            InitializeComponent();
        }

        private void txbusername_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btndoimatkhau_Click(object sender, EventArgs e)
        {
            string ma = txtmanv.Text.Trim();
            string mkCu = txtmakhaucu.Text.Trim();
            string mkMoi = txtmatkhaumoi.Text.Trim();
            string xacNhan = txtxacnhanmatkhau.Text.Trim();

            // 1. Kiểm tra trống
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // 2. Kiểm tra mật khẩu mới và xác nhận có khớp nhau không
            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!");
                return;
            }

            try
            {
                // 3. Kiểm tra mật khẩu cũ trong Database
                if (NhanVienDAL.KiemTraMatKhauCu(ma, mkCu))
                {
                    // 4. Thực hiện đổi
                    NhanVienDAL.DoiMatKhau(ma, mkMoi);
                    MessageBox.Show("Đổi mật khẩu thành công!");
                    this.Close(); // Đóng form sau khi xong
                }
                else
                {
                    MessageBox.Show("Mã nhân viên hoặc mật khẩu cũ không chính xác!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
