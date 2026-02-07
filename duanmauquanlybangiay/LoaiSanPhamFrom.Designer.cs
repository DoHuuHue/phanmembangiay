namespace duanmauquanlybangiay
{
    partial class LoaiSanPhamFrom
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
            btnsanpham = new Label();
            panel1 = new Panel();
            txtmaloai = new TextBox();
            lblmaloai = new Label();
            panel2 = new Panel();
            txttenloai = new TextBox();
            lbltenloai = new Label();
            panel3 = new Panel();
            rdohethang = new RadioButton();
            rdoconhang = new RadioButton();
            lbltrangthai = new Label();
            btnthem = new Button();
            btnsua = new Button();
            btnxoa = new Button();
            btnlammoi = new Button();
            dgvloaisanpham = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvloaisanpham).BeginInit();
            SuspendLayout();
            // 
            // btnsanpham
            // 
            btnsanpham.AutoSize = true;
            btnsanpham.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsanpham.Location = new Point(310, 21);
            btnsanpham.Name = "btnsanpham";
            btnsanpham.Size = new Size(245, 37);
            btnsanpham.TabIndex = 1;
            btnsanpham.Text = "Loại Sản Phẩm";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtmaloai);
            panel1.Controls.Add(lblmaloai);
            panel1.Location = new Point(97, 89);
            panel1.Name = "panel1";
            panel1.Size = new Size(675, 67);
            panel1.TabIndex = 2;
            // 
            // txtmaloai
            // 
            txtmaloai.Location = new Point(213, 18);
            txtmaloai.Name = "txtmaloai";
            txtmaloai.Size = new Size(402, 31);
            txtmaloai.TabIndex = 1;
            // 
            // lblmaloai
            // 
            lblmaloai.AutoSize = true;
            lblmaloai.Location = new Point(3, 18);
            lblmaloai.Name = "lblmaloai";
            lblmaloai.Size = new Size(70, 25);
            lblmaloai.TabIndex = 0;
            lblmaloai.Text = "Mã loại";
            // 
            // panel2
            // 
            panel2.Controls.Add(txttenloai);
            panel2.Controls.Add(lbltenloai);
            panel2.Location = new Point(97, 179);
            panel2.Name = "panel2";
            panel2.Size = new Size(675, 67);
            panel2.TabIndex = 2;
            // 
            // txttenloai
            // 
            txttenloai.Location = new Point(213, 18);
            txttenloai.Name = "txttenloai";
            txttenloai.Size = new Size(402, 31);
            txttenloai.TabIndex = 1;
            // 
            // lbltenloai
            // 
            lbltenloai.AutoSize = true;
            lbltenloai.Location = new Point(3, 18);
            lbltenloai.Name = "lbltenloai";
            lbltenloai.Size = new Size(71, 25);
            lbltenloai.TabIndex = 0;
            lbltenloai.Text = "Tên loại";
            // 
            // panel3
            // 
            panel3.Controls.Add(rdohethang);
            panel3.Controls.Add(rdoconhang);
            panel3.Controls.Add(lbltrangthai);
            panel3.Location = new Point(97, 268);
            panel3.Name = "panel3";
            panel3.Size = new Size(675, 67);
            panel3.TabIndex = 3;
            // 
            // rdohethang
            // 
            rdohethang.AutoSize = true;
            rdohethang.Location = new Point(427, 14);
            rdohethang.Name = "rdohethang";
            rdohethang.Size = new Size(110, 29);
            rdohethang.TabIndex = 2;
            rdohethang.TabStop = true;
            rdohethang.Text = "Hết hàng";
            rdohethang.UseVisualStyleBackColor = true;
            // 
            // rdoconhang
            // 
            rdoconhang.AutoSize = true;
            rdoconhang.Location = new Point(213, 14);
            rdoconhang.Name = "rdoconhang";
            rdoconhang.Size = new Size(119, 29);
            rdoconhang.TabIndex = 1;
            rdoconhang.TabStop = true;
            rdoconhang.Text = "Còn hàng ";
            rdoconhang.UseVisualStyleBackColor = true;
            // 
            // lbltrangthai
            // 
            lbltrangthai.AutoSize = true;
            lbltrangthai.Location = new Point(3, 18);
            lbltrangthai.Name = "lbltrangthai";
            lbltrangthai.Size = new Size(89, 25);
            lbltrangthai.TabIndex = 0;
            lbltrangthai.Text = "Trạng thái";
            // 
            // btnthem
            // 
            btnthem.Location = new Point(123, 406);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(112, 34);
            btnthem.TabIndex = 3;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnThem_Click;
            // 
            // btnsua
            // 
            btnsua.Location = new Point(292, 406);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(112, 34);
            btnsua.TabIndex = 4;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = true;
            btnsua.Click += btnSua_Click;
            // 
            // btnxoa
            // 
            btnxoa.Location = new Point(464, 406);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(112, 34);
            btnxoa.TabIndex = 5;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = true;
            btnxoa.Click += btnSua_Click;
            // 
            // btnlammoi
            // 
            btnlammoi.Location = new Point(633, 406);
            btnlammoi.Name = "btnlammoi";
            btnlammoi.Size = new Size(112, 34);
            btnlammoi.TabIndex = 6;
            btnlammoi.Text = "Làm mới";
            btnlammoi.UseVisualStyleBackColor = true;
            btnlammoi.Click += btnLamMoi_Click;
            // 
            // dgvloaisanpham
            // 
            dgvloaisanpham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvloaisanpham.Location = new Point(21, 469);
            dgvloaisanpham.Name = "dgvloaisanpham";
            dgvloaisanpham.RowHeadersWidth = 62;
            dgvloaisanpham.Size = new Size(857, 208);
            dgvloaisanpham.TabIndex = 7;
            dgvloaisanpham.CellClick += dgvloaisanpham_CellClick;
            // 
            // LoaiSanPhamFrom
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(906, 689);
            Controls.Add(dgvloaisanpham);
            Controls.Add(btnlammoi);
            Controls.Add(btnxoa);
            Controls.Add(btnsua);
            Controls.Add(btnthem);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnsanpham);
            Name = "LoaiSanPhamFrom";
            Text = "SanPhamFrom";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvloaisanpham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label btnsanpham;
        private Panel panel1;
        private TextBox txtmaloai;
        private Label lblmaloai;
        private Panel panel2;
        private TextBox txttenloai;
        private Label lbltenloai;
        private Panel panel3;
        private Label lbltrangthai;
        private RadioButton rdohethang;
        private RadioButton rdoconhang;
        private Button btnthem;
        private Button btnsua;
        private Button btnxoa;
        private Button btnlammoi;
        private DataGridView dgvloaisanpham;
    }
}