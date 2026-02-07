namespace duanmauquanlybangiay
{
    partial class ManHinhChinhFrom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            taToolStripMenuItem = new ToolStripMenuItem();
            nhanVienTaiKhoanToolStripMenuItem = new ToolStripMenuItem();
            doiMatKhauToolStripMenuItem = new ToolStripMenuItem();
            danhMucToolStripMenuItem = new ToolStripMenuItem();
            loaiSanPhamToolStripMenuItem = new ToolStripMenuItem();
            sanPhamToolStripMenuItem = new ToolStripMenuItem();
            phieubanhang = new ToolStripMenuItem();
            thốngKêToolStripMenuItem = new ToolStripMenuItem();
            thốngKêDoanhThuTheoNhânViênToolStripMenuItem = new ToolStripMenuItem();
            lịchSửBánHàngToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            dgvdsgiay = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            ten = new DataGridViewTextBoxColumn();
            gia_ban = new DataGridViewTextBoxColumn();
            so_luong = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            txttimkiem = new TextBox();
            btntimkiem = new Button();
            lbltimkiemgiaytheoten = new Label();
            btnthem = new Button();
            btndangxuat = new Button();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdsgiay).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { taToolStripMenuItem, danhMucToolStripMenuItem, phieubanhang, thốngKêToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1356, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // taToolStripMenuItem
            // 
            taToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nhanVienTaiKhoanToolStripMenuItem, doiMatKhauToolStripMenuItem });
            taToolStripMenuItem.Name = "taToolStripMenuItem";
            taToolStripMenuItem.Size = new Size(103, 29);
            taToolStripMenuItem.Text = "Tai Khoan";
            // 
            // nhanVienTaiKhoanToolStripMenuItem
            // 
            nhanVienTaiKhoanToolStripMenuItem.Name = "nhanVienTaiKhoanToolStripMenuItem";
            nhanVienTaiKhoanToolStripMenuItem.Size = new Size(277, 34);
            nhanVienTaiKhoanToolStripMenuItem.Text = "Nhan Vien-Tai Khoan";
            nhanVienTaiKhoanToolStripMenuItem.Click += nhanVienTaiKhoanToolStripMenuItem_Click;
            // 
            // doiMatKhauToolStripMenuItem
            // 
            doiMatKhauToolStripMenuItem.Name = "doiMatKhauToolStripMenuItem";
            doiMatKhauToolStripMenuItem.Size = new Size(277, 34);
            doiMatKhauToolStripMenuItem.Text = "Doi Mat Khau";
            doiMatKhauToolStripMenuItem.Click += doiMatKhauToolStripMenuItem_Click;
            // 
            // danhMucToolStripMenuItem
            // 
            danhMucToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { loaiSanPhamToolStripMenuItem, sanPhamToolStripMenuItem });
            danhMucToolStripMenuItem.Name = "danhMucToolStripMenuItem";
            danhMucToolStripMenuItem.Size = new Size(109, 29);
            danhMucToolStripMenuItem.Text = "Danh Muc";
            // 
            // loaiSanPhamToolStripMenuItem
            // 
            loaiSanPhamToolStripMenuItem.Name = "loaiSanPhamToolStripMenuItem";
            loaiSanPhamToolStripMenuItem.Size = new Size(230, 34);
            loaiSanPhamToolStripMenuItem.Text = "Loai San Pham";
            loaiSanPhamToolStripMenuItem.Click += loaiSanPhamToolStripMenuItem_Click;
            // 
            // sanPhamToolStripMenuItem
            // 
            sanPhamToolStripMenuItem.Name = "sanPhamToolStripMenuItem";
            sanPhamToolStripMenuItem.Size = new Size(230, 34);
            sanPhamToolStripMenuItem.Text = "San Pham";
            sanPhamToolStripMenuItem.Click += sanPhamToolStripMenuItem_Click;
            // 
            // phieubanhang
            // 
            phieubanhang.Name = "phieubanhang";
            phieubanhang.Size = new Size(153, 29);
            phieubanhang.Text = "Phiếu Bán Hàng";
            phieubanhang.Click += thongKeToolStripMenuItem_Click;
            // 
            // thốngKêToolStripMenuItem
            // 
            thốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { thốngKêDoanhThuTheoNhânViênToolStripMenuItem, lịchSửBánHàngToolStripMenuItem });
            thốngKêToolStripMenuItem.Name = "thốngKêToolStripMenuItem";
            thốngKêToolStripMenuItem.Size = new Size(102, 29);
            thốngKêToolStripMenuItem.Text = "Thống kê";
            thốngKêToolStripMenuItem.Click += thốngKêToolStripMenuItem_Click;
            // 
            // thốngKêDoanhThuTheoNhânViênToolStripMenuItem
            // 
            thốngKêDoanhThuTheoNhânViênToolStripMenuItem.Name = "thốngKêDoanhThuTheoNhânViênToolStripMenuItem";
            thốngKêDoanhThuTheoNhânViênToolStripMenuItem.Size = new Size(397, 34);
            thốngKêDoanhThuTheoNhânViênToolStripMenuItem.Text = "Thống kê doanh thu theo nhân viên";
            thốngKêDoanhThuTheoNhânViênToolStripMenuItem.Click += thốngKêDoanhThuTheoNhânViênToolStripMenuItem_Click;
            // 
            // lịchSửBánHàngToolStripMenuItem
            // 
            lịchSửBánHàngToolStripMenuItem.Name = "lịchSửBánHàngToolStripMenuItem";
            lịchSửBánHàngToolStripMenuItem.Size = new Size(397, 34);
            lịchSửBánHàngToolStripMenuItem.Text = "lịch sử bán hàng ";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(dgvdsgiay);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(65, 77);
            panel1.Name = "panel1";
            panel1.Size = new Size(1199, 612);
            panel1.TabIndex = 1;
            // 
            // dgvdsgiay
            // 
            dgvdsgiay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvdsgiay.Columns.AddRange(new DataGridViewColumn[] { id, ten, gia_ban, so_luong });
            dgvdsgiay.Location = new Point(28, 192);
            dgvdsgiay.Name = "dgvdsgiay";
            dgvdsgiay.RowHeadersWidth = 62;
            dgvdsgiay.Size = new Size(1138, 393);
            dgvdsgiay.TabIndex = 4;
            // 
            // id
            // 
            id.HeaderText = "ma giay";
            id.MinimumWidth = 8;
            id.Name = "id";
            id.Width = 150;
            // 
            // ten
            // 
            ten.HeaderText = "ten giay";
            ten.MinimumWidth = 8;
            ten.Name = "ten";
            ten.Width = 150;
            // 
            // gia_ban
            // 
            gia_ban.HeaderText = "gia ban";
            gia_ban.MinimumWidth = 8;
            gia_ban.Name = "gia_ban";
            gia_ban.Width = 150;
            // 
            // so_luong
            // 
            so_luong.HeaderText = "sol luong";
            so_luong.MinimumWidth = 8;
            so_luong.Name = "so_luong";
            so_luong.Width = 150;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(txttimkiem);
            panel2.Controls.Add(btntimkiem);
            panel2.Controls.Add(lbltimkiemgiaytheoten);
            panel2.Location = new Point(131, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(936, 101);
            panel2.TabIndex = 3;
            // 
            // txttimkiem
            // 
            txttimkiem.Location = new Point(284, 34);
            txttimkiem.Name = "txttimkiem";
            txttimkiem.Size = new Size(430, 31);
            txttimkiem.TabIndex = 0;
            // 
            // btntimkiem
            // 
            btntimkiem.Location = new Point(772, 28);
            btntimkiem.Name = "btntimkiem";
            btntimkiem.Size = new Size(118, 37);
            btntimkiem.TabIndex = 2;
            btntimkiem.Text = "Tìm kiếm";
            btntimkiem.UseVisualStyleBackColor = true;
            btntimkiem.Click += btntimkiem_Click_1;
            // 
            // lbltimkiemgiaytheoten
            // 
            lbltimkiemgiaytheoten.AutoSize = true;
            lbltimkiemgiaytheoten.Location = new Point(23, 40);
            lbltimkiemgiaytheoten.Name = "lbltimkiemgiaytheoten";
            lbltimkiemgiaytheoten.Size = new Size(199, 25);
            lbltimkiemgiaytheoten.TabIndex = 1;
            lbltimkiemgiaytheoten.Text = "Tìm Kiếm Giày Theo Tên";
            // 
            // btnthem
            // 
            btnthem.Location = new Point(65, 719);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(112, 34);
            btnthem.TabIndex = 2;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnthem_Click;
            // 
            // btndangxuat
            // 
            btndangxuat.Location = new Point(1152, 719);
            btndangxuat.Name = "btndangxuat";
            btndangxuat.Size = new Size(112, 34);
            btndangxuat.TabIndex = 3;
            btndangxuat.Text = "Đăng xuất ";
            btndangxuat.UseVisualStyleBackColor = true;
            btndangxuat.Click += btndangxuat_Click;
            // 
            // ManHinhChinhFrom
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1356, 765);
            Controls.Add(btndangxuat);
            Controls.Add(btnthem);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "ManHinhChinhFrom";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần Mềm Quản Lý Bán Giày ";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvdsgiay).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem taToolStripMenuItem;
        private ToolStripMenuItem nhanVienTaiKhoanToolStripMenuItem;
        private ToolStripMenuItem doiMatKhauToolStripMenuItem;
        private ToolStripMenuItem danhMucToolStripMenuItem;
        private ToolStripMenuItem loaiSanPhamToolStripMenuItem;
        private ToolStripMenuItem sanPhamToolStripMenuItem;
        private ToolStripMenuItem phieubanhang;
        private Panel panel1;
        private TextBox txttimkiem;
        private Panel panel2;
        private Button btntimkiem;
        private Label lbltimkiemgiaytheoten;
        private DataGridView dgvdsgiay;
        private Button btnthem;
        private Button btndangxuat;
        private ToolStripMenuItem thốngKêToolStripMenuItem;
        private ToolStripMenuItem thốngKêDoanhThuTheoNhânViênToolStripMenuItem;
        private ToolStripMenuItem lịchSửBánHàngToolStripMenuItem;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn ten;
        private DataGridViewTextBoxColumn gia_ban;
        private DataGridViewTextBoxColumn so_luong;
    }
}