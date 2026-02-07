namespace duanmauquanlybangiay
{
    partial class SanPham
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
            lblsanpham = new Label();
            label1 = new Label();
            lbltengiay = new Label();
            lblmathuonghieu = new Label();
            lblmaloaigiay = new Label();
            lblmasize = new Label();
            lblgiaban = new Label();
            lblsoluong = new Label();
            txtmasanpham = new TextBox();
            txttengiay = new TextBox();
            cbbmathuonghieu = new ComboBox();
            cbbmaloaigiay = new ComboBox();
            cbbmasize = new ComboBox();
            txtgiaban = new TextBox();
            txtsoluong = new TextBox();
            btnthem = new Button();
            btnsua = new Button();
            btnxoa = new Button();
            btnlammoi = new Button();
            tabsanpham = new TabControl();
            tabPage1 = new TabPage();
            dgvsanpham = new DataGridView();
            tabPage2 = new TabPage();
            dgvchitietsanpham = new DataGridView();
            btnluu = new Button();
            tabsanpham.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvsanpham).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvchitietsanpham).BeginInit();
            SuspendLayout();
            // 
            // lblsanpham
            // 
            lblsanpham.AutoSize = true;
            lblsanpham.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsanpham.Location = new Point(552, 24);
            lblsanpham.Name = "lblsanpham";
            lblsanpham.Size = new Size(168, 37);
            lblsanpham.TabIndex = 0;
            lblsanpham.Text = "Sản phẩm";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 106);
            label1.Name = "label1";
            label1.Size = new Size(120, 25);
            label1.TabIndex = 1;
            label1.Text = "Mã sản phẩm";
            // 
            // lbltengiay
            // 
            lbltengiay.AutoSize = true;
            lbltengiay.Location = new Point(663, 106);
            lbltengiay.Name = "lbltengiay";
            lbltengiay.Size = new Size(76, 25);
            lbltengiay.TabIndex = 2;
            lbltengiay.Text = "Tên giày";
            lbltengiay.Click += lbltengiay_Click;
            // 
            // lblmathuonghieu
            // 
            lblmathuonghieu.AutoSize = true;
            lblmathuonghieu.Location = new Point(26, 177);
            lblmathuonghieu.Name = "lblmathuonghieu";
            lblmathuonghieu.Size = new Size(144, 25);
            lblmathuonghieu.TabIndex = 3;
            lblmathuonghieu.Text = "Mã thương hiệu ";
            // 
            // lblmaloaigiay
            // 
            lblmaloaigiay.AutoSize = true;
            lblmaloaigiay.Location = new Point(663, 177);
            lblmaloaigiay.Name = "lblmaloaigiay";
            lblmaloaigiay.Size = new Size(108, 25);
            lblmaloaigiay.TabIndex = 4;
            lblmaloaigiay.Text = "Mã loại giày";
            // 
            // lblmasize
            // 
            lblmasize.AutoSize = true;
            lblmasize.Location = new Point(26, 233);
            lblmasize.Name = "lblmasize";
            lblmasize.Size = new Size(71, 25);
            lblmasize.TabIndex = 5;
            lblmasize.Text = "Mã size";
            // 
            // lblgiaban
            // 
            lblgiaban.AutoSize = true;
            lblgiaban.Location = new Point(663, 233);
            lblgiaban.Name = "lblgiaban";
            lblgiaban.Size = new Size(72, 25);
            lblgiaban.TabIndex = 6;
            lblgiaban.Text = "Giá bán";
            // 
            // lblsoluong
            // 
            lblsoluong.AutoSize = true;
            lblsoluong.Location = new Point(26, 301);
            lblsoluong.Name = "lblsoluong";
            lblsoluong.Size = new Size(84, 25);
            lblsoluong.TabIndex = 7;
            lblsoluong.Text = "Số luọng";
            // 
            // txtmasanpham
            // 
            txtmasanpham.Location = new Point(230, 100);
            txtmasanpham.Name = "txtmasanpham";
            txtmasanpham.Size = new Size(273, 31);
            txtmasanpham.TabIndex = 8;
            // 
            // txttengiay
            // 
            txttengiay.Location = new Point(822, 100);
            txttengiay.Name = "txttengiay";
            txttengiay.Size = new Size(310, 31);
            txttengiay.TabIndex = 9;
            // 
            // cbbmathuonghieu
            // 
            cbbmathuonghieu.FormattingEnabled = true;
            cbbmathuonghieu.Location = new Point(230, 169);
            cbbmathuonghieu.Name = "cbbmathuonghieu";
            cbbmathuonghieu.Size = new Size(273, 33);
            cbbmathuonghieu.TabIndex = 10;
            // 
            // cbbmaloaigiay
            // 
            cbbmaloaigiay.FormattingEnabled = true;
            cbbmaloaigiay.Location = new Point(822, 169);
            cbbmaloaigiay.Name = "cbbmaloaigiay";
            cbbmaloaigiay.Size = new Size(310, 33);
            cbbmaloaigiay.TabIndex = 11;
            // 
            // cbbmasize
            // 
            cbbmasize.FormattingEnabled = true;
            cbbmasize.Location = new Point(230, 225);
            cbbmasize.Name = "cbbmasize";
            cbbmasize.Size = new Size(273, 33);
            cbbmasize.TabIndex = 12;
            // 
            // txtgiaban
            // 
            txtgiaban.Location = new Point(822, 227);
            txtgiaban.Name = "txtgiaban";
            txtgiaban.Size = new Size(310, 31);
            txtgiaban.TabIndex = 13;
            // 
            // txtsoluong
            // 
            txtsoluong.Location = new Point(230, 295);
            txtsoluong.Name = "txtsoluong";
            txtsoluong.Size = new Size(273, 31);
            txtsoluong.TabIndex = 14;
            // 
            // btnthem
            // 
            btnthem.Location = new Point(280, 384);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(112, 34);
            btnthem.TabIndex = 15;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnthem_Click;
            // 
            // btnsua
            // 
            btnsua.Location = new Point(506, 384);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(112, 34);
            btnsua.TabIndex = 16;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = true;
            btnsua.Click += btnsua_Click;
            // 
            // btnxoa
            // 
            btnxoa.Location = new Point(718, 384);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(112, 34);
            btnxoa.TabIndex = 17;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = true;
            // 
            // btnlammoi
            // 
            btnlammoi.Location = new Point(921, 384);
            btnlammoi.Name = "btnlammoi";
            btnlammoi.Size = new Size(112, 34);
            btnlammoi.TabIndex = 18;
            btnlammoi.Text = "Làm mới";
            btnlammoi.UseVisualStyleBackColor = true;
            // 
            // tabsanpham
            // 
            tabsanpham.Controls.Add(tabPage1);
            tabsanpham.Controls.Add(tabPage2);
            tabsanpham.Location = new Point(12, 9);
            tabsanpham.Name = "tabsanpham";
            tabsanpham.SelectedIndex = 0;
            tabsanpham.Size = new Size(1245, 791);
            tabsanpham.TabIndex = 20;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnluu);
            tabPage1.Controls.Add(dgvsanpham);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(btnlammoi);
            tabPage1.Controls.Add(lblsanpham);
            tabPage1.Controls.Add(btnxoa);
            tabPage1.Controls.Add(txtmasanpham);
            tabPage1.Controls.Add(btnsua);
            tabPage1.Controls.Add(lbltengiay);
            tabPage1.Controls.Add(btnthem);
            tabPage1.Controls.Add(txttengiay);
            tabPage1.Controls.Add(lblmathuonghieu);
            tabPage1.Controls.Add(cbbmathuonghieu);
            tabPage1.Controls.Add(txtsoluong);
            tabPage1.Controls.Add(lblmaloaigiay);
            tabPage1.Controls.Add(lblsoluong);
            tabPage1.Controls.Add(txtgiaban);
            tabPage1.Controls.Add(cbbmaloaigiay);
            tabPage1.Controls.Add(cbbmasize);
            tabPage1.Controls.Add(lblgiaban);
            tabPage1.Controls.Add(lblmasize);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1237, 753);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvsanpham
            // 
            dgvsanpham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvsanpham.Location = new Point(26, 441);
            dgvsanpham.Name = "dgvsanpham";
            dgvsanpham.RowHeadersWidth = 62;
            dgvsanpham.Size = new Size(1195, 241);
            dgvsanpham.TabIndex = 19;
            dgvsanpham.CellClick += dgvsanpham_CellClick;
            dgvsanpham.CellDoubleClick += dgvsanpham_CellDoubleClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvchitietsanpham);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1237, 753);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvchitietsanpham
            // 
            dgvchitietsanpham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvchitietsanpham.Location = new Point(3, 3);
            dgvchitietsanpham.Name = "dgvchitietsanpham";
            dgvchitietsanpham.RowHeadersWidth = 62;
            dgvchitietsanpham.Size = new Size(1231, 374);
            dgvchitietsanpham.TabIndex = 0;
            // 
            // btnluu
            // 
            btnluu.Location = new Point(26, 713);
            btnluu.Name = "btnluu";
            btnluu.Size = new Size(112, 34);
            btnluu.TabIndex = 20;
            btnluu.Text = "Luu";
            btnluu.UseVisualStyleBackColor = true;
            btnluu.Click += btnluu_Click;
            // 
            // SanPham
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 812);
            Controls.Add(tabsanpham);
            Name = "SanPham";
            Text = "Chọn ảnh";
            Load += SanPham_Load;
            tabsanpham.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvsanpham).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvchitietsanpham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblsanpham;
        private Label label1;
        private Label lbltengiay;
        private Label lblmathuonghieu;
        private Label lblmaloaigiay;
        private Label lblmasize;
        private Label lblgiaban;
        private Label lblsoluong;
        private TextBox txtmasanpham;
        private TextBox txttengiay;
        private ComboBox cbbmathuonghieu;
        private ComboBox cbbmaloaigiay;
        private ComboBox cbbmasize;
        private TextBox txtgiaban;
        private TextBox txtsoluong;
        private Button btnthem;
        private Button btnsua;
        private Button btnxoa;
        private Button btnlammoi;
        private TabControl tabsanpham;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvsanpham;
        private DataGridView dgvchitietsanpham;
        private Button btnluu;
    }
}