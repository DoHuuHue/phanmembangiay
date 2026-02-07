namespace duanmauquanlybangiay
{
    partial class QuanLyPhieuBanHangFrom
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvphieubanhang = new DataGridView();
            tabQuanLy = new TabControl();
            tabPage1 = new TabPage();
            btnxoachitiet = new Button();
            btnthanhtoan = new Button();
            btnsuachitiet = new Button();
            btnthemchitiet = new Button();
            btnlammoi = new Button();
            btnxoaphieu = new Button();
            btnsuaphieu = new Button();
            btnthemphieu = new Button();
            gbchitietphieu = new GroupBox();
            cbbsanpham = new ComboBox();
            txtmasanpham = new TextBox();
            txtdongia = new TextBox();
            txtsoluong = new TextBox();
            lblmasanpham = new Label();
            lbldongia = new Label();
            lblsoluong = new Label();
            lblsanpham = new Label();
            gbthongtinphieu = new GroupBox();
            rdodathanhtoan = new RadioButton();
            rdochoxacnhan = new RadioButton();
            lbltrangthai = new Label();
            dtpngaytao = new DateTimePicker();
            lblngaytao = new Label();
            cbbmakh = new ComboBox();
            lblmakh = new Label();
            cbbmanhanvien = new ComboBox();
            label2 = new Label();
            txtmaphieu = new TextBox();
            lblmaphieu = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            dgvDsChiTietHoaDon = new DataGridView();
            coldmasanpham = new DataGridViewTextBoxColumn();
            coltensanpham = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuongXuat = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvphieubanhang).BeginInit();
            tabQuanLy.SuspendLayout();
            tabPage1.SuspendLayout();
            gbchitietphieu.SuspendLayout();
            gbthongtinphieu.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDsChiTietHoaDon).BeginInit();
            SuspendLayout();
            // 
            // dgvphieubanhang
            // 
            dgvphieubanhang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvphieubanhang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvphieubanhang.Location = new Point(15, 524);
            dgvphieubanhang.Name = "dgvphieubanhang";
            dgvphieubanhang.RowHeadersWidth = 62;
            dgvphieubanhang.Size = new Size(1173, 210);
            dgvphieubanhang.TabIndex = 1;
            dgvphieubanhang.CellContentClick += dataGridView1_CellContentClick;
            dgvphieubanhang.CellDoubleClick += dgvphieubanhang_CellDoubleClick;
            dgvphieubanhang.SelectionChanged += dgvDsHoaDon_SelectionChanged;
            // 
            // tabQuanLy
            // 
            tabQuanLy.Controls.Add(tabPage1);
            tabQuanLy.Controls.Add(tabPage2);
            tabQuanLy.Location = new Point(3, 1);
            tabQuanLy.Name = "tabQuanLy";
            tabQuanLy.SelectedIndex = 0;
            tabQuanLy.Size = new Size(1213, 778);
            tabQuanLy.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnxoachitiet);
            tabPage1.Controls.Add(btnthanhtoan);
            tabPage1.Controls.Add(btnsuachitiet);
            tabPage1.Controls.Add(btnthemchitiet);
            tabPage1.Controls.Add(btnlammoi);
            tabPage1.Controls.Add(btnxoaphieu);
            tabPage1.Controls.Add(btnsuaphieu);
            tabPage1.Controls.Add(btnthemphieu);
            tabPage1.Controls.Add(gbchitietphieu);
            tabPage1.Controls.Add(gbthongtinphieu);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(dgvphieubanhang);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1205, 740);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Phiếu bán hàng";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // btnxoachitiet
            // 
            btnxoachitiet.Location = new Point(1076, 461);
            btnxoachitiet.Name = "btnxoachitiet";
            btnxoachitiet.Size = new Size(112, 34);
            btnxoachitiet.TabIndex = 12;
            btnxoachitiet.Text = "Xóa";
            btnxoachitiet.UseVisualStyleBackColor = true;
            btnxoachitiet.Click += btnxoachitiet_Click;
            // 
            // btnthanhtoan
            // 
            btnthanhtoan.Location = new Point(654, 461);
            btnthanhtoan.Name = "btnthanhtoan";
            btnthanhtoan.Size = new Size(112, 34);
            btnthanhtoan.TabIndex = 11;
            btnthanhtoan.Text = "Thanh toán";
            btnthanhtoan.UseVisualStyleBackColor = true;
            btnthanhtoan.Click += btnthanhtoan_Click;
            // 
            // btnsuachitiet
            // 
            btnsuachitiet.Location = new Point(945, 461);
            btnsuachitiet.Name = "btnsuachitiet";
            btnsuachitiet.Size = new Size(112, 34);
            btnsuachitiet.TabIndex = 10;
            btnsuachitiet.Text = "Sửa";
            btnsuachitiet.UseVisualStyleBackColor = true;
            btnsuachitiet.Click += btnsuachitiet_Click;
            // 
            // btnthemchitiet
            // 
            btnthemchitiet.Location = new Point(815, 461);
            btnthemchitiet.Name = "btnthemchitiet";
            btnthemchitiet.Size = new Size(112, 34);
            btnthemchitiet.TabIndex = 9;
            btnthemchitiet.Text = "Thêm";
            btnthemchitiet.UseVisualStyleBackColor = true;
            btnthemchitiet.Click += btnthemchitiet_Click;
            // 
            // btnlammoi
            // 
            btnlammoi.Location = new Point(507, 461);
            btnlammoi.Name = "btnlammoi";
            btnlammoi.Size = new Size(112, 34);
            btnlammoi.TabIndex = 8;
            btnlammoi.Text = "Làm mới";
            btnlammoi.UseVisualStyleBackColor = true;
            btnlammoi.Click += btnlammoi_Click;
            // 
            // btnxoaphieu
            // 
            btnxoaphieu.Location = new Point(346, 461);
            btnxoaphieu.Name = "btnxoaphieu";
            btnxoaphieu.Size = new Size(112, 34);
            btnxoaphieu.TabIndex = 7;
            btnxoaphieu.Text = "Xóa";
            btnxoaphieu.UseVisualStyleBackColor = true;
            btnxoaphieu.Click += btnxoaphieu_Click;
            // 
            // btnsuaphieu
            // 
            btnsuaphieu.Location = new Point(180, 461);
            btnsuaphieu.Name = "btnsuaphieu";
            btnsuaphieu.Size = new Size(112, 34);
            btnsuaphieu.TabIndex = 6;
            btnsuaphieu.Text = "Sửa ";
            btnsuaphieu.UseVisualStyleBackColor = true;
            btnsuaphieu.Click += btnsuaphieu_Click;
            // 
            // btnthemphieu
            // 
            btnthemphieu.Location = new Point(36, 461);
            btnthemphieu.Name = "btnthemphieu";
            btnthemphieu.Size = new Size(112, 34);
            btnthemphieu.TabIndex = 5;
            btnthemphieu.Text = "Thêm phiếu ";
            btnthemphieu.UseVisualStyleBackColor = true;
            btnthemphieu.Click += btnthemphieu_Click_1;
            // 
            // gbchitietphieu
            // 
            gbchitietphieu.Controls.Add(cbbsanpham);
            gbchitietphieu.Controls.Add(txtmasanpham);
            gbchitietphieu.Controls.Add(txtdongia);
            gbchitietphieu.Controls.Add(txtsoluong);
            gbchitietphieu.Controls.Add(lblmasanpham);
            gbchitietphieu.Controls.Add(lbldongia);
            gbchitietphieu.Controls.Add(lblsoluong);
            gbchitietphieu.Controls.Add(lblsanpham);
            gbchitietphieu.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbchitietphieu.Location = new Point(815, 116);
            gbchitietphieu.Name = "gbchitietphieu";
            gbchitietphieu.Size = new Size(373, 322);
            gbchitietphieu.TabIndex = 4;
            gbchitietphieu.TabStop = false;
            gbchitietphieu.Text = "Chi tiết phiếu ";
            // 
            // cbbsanpham
            // 
            cbbsanpham.FormattingEnabled = true;
            cbbsanpham.Location = new Point(152, 132);
            cbbsanpham.Name = "cbbsanpham";
            cbbsanpham.Size = new Size(197, 32);
            cbbsanpham.TabIndex = 12;
            cbbsanpham.SelectedIndexChanged += cbbsanpham_SelectedIndexChanged;
            // 
            // txtmasanpham
            // 
            txtmasanpham.Location = new Point(152, 57);
            txtmasanpham.Name = "txtmasanpham";
            txtmasanpham.Size = new Size(197, 30);
            txtmasanpham.TabIndex = 11;
            // 
            // txtdongia
            // 
            txtdongia.Location = new Point(152, 261);
            txtdongia.Name = "txtdongia";
            txtdongia.Size = new Size(197, 30);
            txtdongia.TabIndex = 10;
            // 
            // txtsoluong
            // 
            txtsoluong.Location = new Point(152, 199);
            txtsoluong.Name = "txtsoluong";
            txtsoluong.Size = new Size(197, 30);
            txtsoluong.TabIndex = 9;
            // 
            // lblmasanpham
            // 
            lblmasanpham.AutoSize = true;
            lblmasanpham.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblmasanpham.Location = new Point(19, 62);
            lblmasanpham.Name = "lblmasanpham";
            lblmasanpham.Size = new Size(120, 21);
            lblmasanpham.TabIndex = 8;
            lblmasanpham.Text = "Ma san Pham";
            // 
            // lbldongia
            // 
            lbldongia.AutoSize = true;
            lbldongia.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbldongia.Location = new Point(19, 266);
            lbldongia.Name = "lbldongia";
            lbldongia.Size = new Size(78, 21);
            lbldongia.TabIndex = 7;
            lbldongia.Text = "Đơn Giá";
            // 
            // lblsoluong
            // 
            lblsoluong.AutoSize = true;
            lblsoluong.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblsoluong.Location = new Point(19, 208);
            lblsoluong.Name = "lblsoluong";
            lblsoluong.Size = new Size(85, 21);
            lblsoluong.TabIndex = 6;
            lblsoluong.Text = "Số lượng";
            // 
            // lblsanpham
            // 
            lblsanpham.AutoSize = true;
            lblsanpham.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblsanpham.Location = new Point(19, 137);
            lblsanpham.Name = "lblsanpham";
            lblsanpham.Size = new Size(91, 21);
            lblsanpham.TabIndex = 5;
            lblsanpham.Text = "Sản phẩm";
            // 
            // gbthongtinphieu
            // 
            gbthongtinphieu.Controls.Add(rdodathanhtoan);
            gbthongtinphieu.Controls.Add(rdochoxacnhan);
            gbthongtinphieu.Controls.Add(lbltrangthai);
            gbthongtinphieu.Controls.Add(dtpngaytao);
            gbthongtinphieu.Controls.Add(lblngaytao);
            gbthongtinphieu.Controls.Add(cbbmakh);
            gbthongtinphieu.Controls.Add(lblmakh);
            gbthongtinphieu.Controls.Add(cbbmanhanvien);
            gbthongtinphieu.Controls.Add(label2);
            gbthongtinphieu.Controls.Add(txtmaphieu);
            gbthongtinphieu.Controls.Add(lblmaphieu);
            gbthongtinphieu.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbthongtinphieu.Location = new Point(15, 116);
            gbthongtinphieu.Name = "gbthongtinphieu";
            gbthongtinphieu.Size = new Size(751, 322);
            gbthongtinphieu.TabIndex = 3;
            gbthongtinphieu.TabStop = false;
            gbthongtinphieu.Text = "Thông tin phiếu";
            gbthongtinphieu.Enter += groupBox1_Enter;
            // 
            // rdodathanhtoan
            // 
            rdodathanhtoan.AutoSize = true;
            rdodathanhtoan.Location = new Point(383, 223);
            rdodathanhtoan.Name = "rdodathanhtoan";
            rdodathanhtoan.Size = new Size(160, 25);
            rdodathanhtoan.TabIndex = 14;
            rdodathanhtoan.TabStop = true;
            rdodathanhtoan.Text = "Đã thanh toán ";
            rdodathanhtoan.UseVisualStyleBackColor = true;
            // 
            // rdochoxacnhan
            // 
            rdochoxacnhan.AutoSize = true;
            rdochoxacnhan.Location = new Point(165, 223);
            rdochoxacnhan.Name = "rdochoxacnhan";
            rdochoxacnhan.Size = new Size(156, 25);
            rdochoxacnhan.TabIndex = 13;
            rdochoxacnhan.TabStop = true;
            rdochoxacnhan.Text = "Chờ xác nhận";
            rdochoxacnhan.UseVisualStyleBackColor = true;
            rdochoxacnhan.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // lbltrangthai
            // 
            lbltrangthai.AutoSize = true;
            lbltrangthai.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbltrangthai.Location = new Point(21, 227);
            lbltrangthai.Name = "lbltrangthai";
            lbltrangthai.Size = new Size(91, 21);
            lbltrangthai.TabIndex = 12;
            lbltrangthai.Text = "Trạng thái";
            // 
            // dtpngaytao
            // 
            dtpngaytao.Location = new Point(534, 126);
            dtpngaytao.Name = "dtpngaytao";
            dtpngaytao.Size = new Size(197, 28);
            dtpngaytao.TabIndex = 11;
            dtpngaytao.ValueChanged += dtpngaytao_ValueChanged;
            // 
            // lblngaytao
            // 
            lblngaytao.AutoSize = true;
            lblngaytao.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblngaytao.Location = new Point(431, 132);
            lblngaytao.Name = "lblngaytao";
            lblngaytao.Size = new Size(82, 21);
            lblngaytao.TabIndex = 10;
            lblngaytao.Text = "Ngày tạo";
            // 
            // cbbmakh
            // 
            cbbmakh.FormattingEnabled = true;
            cbbmakh.Location = new Point(534, 54);
            cbbmakh.Name = "cbbmakh";
            cbbmakh.Size = new Size(197, 29);
            cbbmakh.TabIndex = 9;
            // 
            // lblmakh
            // 
            lblmakh.AutoSize = true;
            lblmakh.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblmakh.Location = new Point(431, 62);
            lblmakh.Name = "lblmakh";
            lblmakh.Size = new Size(65, 21);
            lblmakh.TabIndex = 8;
            lblmakh.Text = "Mã KH";
            lblmakh.Click += lblmathe_Click;
            // 
            // cbbmanhanvien
            // 
            cbbmanhanvien.FormattingEnabled = true;
            cbbmanhanvien.Location = new Point(165, 129);
            cbbmanhanvien.Name = "cbbmanhanvien";
            cbbmanhanvien.Size = new Size(197, 29);
            cbbmanhanvien.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 137);
            label2.Name = "label2";
            label2.Size = new Size(118, 21);
            label2.TabIndex = 6;
            label2.Text = "Mã nhân viên";
            // 
            // txtmaphieu
            // 
            txtmaphieu.Location = new Point(165, 55);
            txtmaphieu.Name = "txtmaphieu";
            txtmaphieu.Size = new Size(197, 28);
            txtmaphieu.TabIndex = 5;
            // 
            // lblmaphieu
            // 
            lblmaphieu.AutoSize = true;
            lblmaphieu.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblmaphieu.Location = new Point(21, 62);
            lblmaphieu.Name = "lblmaphieu";
            lblmaphieu.Size = new Size(84, 21);
            lblmaphieu.TabIndex = 4;
            lblmaphieu.Text = "Mã phiếu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(446, 39);
            label1.Name = "label1";
            label1.Size = new Size(252, 37);
            label1.TabIndex = 2;
            label1.Text = "Phiếu bán hàng";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvDsChiTietHoaDon);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1205, 740);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Chi tiết phiếu";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvDsChiTietHoaDon
            // 
            dgvDsChiTietHoaDon.AllowUserToAddRows = false;
            dgvDsChiTietHoaDon.AllowUserToDeleteRows = false;
            dgvDsChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDsChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDsChiTietHoaDon.Columns.AddRange(new DataGridViewColumn[] { coldmasanpham, coltensanpham, colDonGia, colSoLuongXuat });
            dgvDsChiTietHoaDon.Location = new Point(0, 4);
            dgvDsChiTietHoaDon.Margin = new Padding(4);
            dgvDsChiTietHoaDon.Name = "dgvDsChiTietHoaDon";
            dgvDsChiTietHoaDon.ReadOnly = true;
            dgvDsChiTietHoaDon.RowHeadersWidth = 51;
            dgvDsChiTietHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDsChiTietHoaDon.Size = new Size(1205, 504);
            dgvDsChiTietHoaDon.TabIndex = 4;
            dgvDsChiTietHoaDon.CellClick += dgvDsChiTietHoaDon_CellClick;
            dgvDsChiTietHoaDon.CellContentClick += dgvDsChiTietHoaDon_CellContentClick;
            // 
            // coldmasanpham
            // 
            coldmasanpham.DataPropertyName = "id";
            coldmasanpham.HeaderText = "ma san pham";
            coldmasanpham.MinimumWidth = 6;
            coldmasanpham.Name = "coldmasanpham";
            coldmasanpham.ReadOnly = true;
            // 
            // coltensanpham
            // 
            coltensanpham.DataPropertyName = "ten";
            coltensanpham.HeaderText = "ten san pham";
            coltensanpham.MinimumWidth = 6;
            coltensanpham.Name = "coltensanpham";
            coltensanpham.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "so_luong";
            colDonGia.HeaderText = "so luong";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoLuongXuat
            // 
            colSoLuongXuat.DataPropertyName = "don_gia";
            colSoLuongXuat.HeaderText = "don gia";
            colSoLuongXuat.MinimumWidth = 6;
            colSoLuongXuat.Name = "colSoLuongXuat";
            colSoLuongXuat.ReadOnly = true;
            // 
            // QuanLyPhieuBanHangFrom
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1244, 792);
            Controls.Add(tabQuanLy);
            Name = "QuanLyPhieuBanHangFrom";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvphieubanhang).EndInit();
            tabQuanLy.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            gbchitietphieu.ResumeLayout(false);
            gbchitietphieu.PerformLayout();
            gbthongtinphieu.ResumeLayout(false);
            gbthongtinphieu.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDsChiTietHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvphieubanhang;
        private TabControl tabQuanLy;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox gbthongtinphieu;
        private Label label1;
        private Label lblngaytao;
        private ComboBox cbbmakh;
        private Label lblmakh;
        private ComboBox cbbmanhanvien;
        private Label label2;
        private TextBox txtmaphieu;
        private Label lblmaphieu;
        private Label lbltrangthai;
        private DateTimePicker dtpngaytao;
        private RadioButton rdochoxacnhan;
        private GroupBox gbchitietphieu;
        private RadioButton rdodathanhtoan;
        private Label lblmasanpham;
        private Label lbldongia;
        private Label lblsoluong;
        private Label lblsanpham;
        private Button btnthanhtoan;
        private Button btnsuachitiet;
        private Button btnthemchitiet;
        private Button btnlammoi;
        private Button btnxoaphieu;
        private Button btnsuaphieu;
        private Button btnthemphieu;
        private Button btnxoachitiet;
        private DataGridView dgvDsChiTietHoaDon;
        private DataGridViewTextBoxColumn coldmasanpham;
        private DataGridViewTextBoxColumn coltensanpham;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuongXuat;
        public ComboBox cbbsanpham;
        public TextBox txtmasanpham;
        public TextBox txtdongia;
        public TextBox txtsoluong;
    }
}
