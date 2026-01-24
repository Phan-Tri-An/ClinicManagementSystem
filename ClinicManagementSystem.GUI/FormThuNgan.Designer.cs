namespace ClinicManagementClient.Forms
{
    partial class FormThuNgan
    {
        private System.ComponentModel.IContainer components = null;
        
        // Controls cho phần Tạo Hóa Đơn
        private System.Windows.Forms.GroupBox grpTaoHoaDon;
        private System.Windows.Forms.Label lblMaBenhNhan;
        private System.Windows.Forms.TextBox txtMaBenhNhan;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.NumericUpDown nudTongTien;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnTaoHoaDon;

        // Controls cho phần Thanh Toán
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Label lblMaHoaDon;
        private System.Windows.Forms.TextBox txtMaHoaDon;
        private System.Windows.Forms.Button btnThanhToan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpTaoHoaDon = new GroupBox();
            btnTaoHoaDon = new Button();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            nudTongTien = new NumericUpDown();
            lblTongTien = new Label();
            txtMaBenhNhan = new TextBox();
            lblMaBenhNhan = new Label();
            grpThanhToan = new GroupBox();
            btnThanhToan = new Button();
            txtMaHoaDon = new TextBox();
            lblMaHoaDon = new Label();
            dgvDanhSachCho = new DataGridView();
            label1 = new Label();
            btnLayDanhSachCho = new Button();
            txtMaPhieuKham = new TextBox();
            txtTenBenhNhan = new TextBox();
            label2 = new Label();
            label3 = new Label();
            grpTaoHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTongTien).BeginInit();
            grpThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachCho).BeginInit();
            SuspendLayout();
            // 
            // grpTaoHoaDon
            // 
            grpTaoHoaDon.Controls.Add(btnTaoHoaDon);
            grpTaoHoaDon.Controls.Add(txtGhiChu);
            grpTaoHoaDon.Controls.Add(lblGhiChu);
            grpTaoHoaDon.Controls.Add(nudTongTien);
            grpTaoHoaDon.Controls.Add(lblTongTien);
            grpTaoHoaDon.Controls.Add(txtMaBenhNhan);
            grpTaoHoaDon.Controls.Add(lblMaBenhNhan);
            grpTaoHoaDon.Location = new Point(20, 20);
            grpTaoHoaDon.Name = "grpTaoHoaDon";
            grpTaoHoaDon.Size = new Size(360, 300);
            grpTaoHoaDon.TabIndex = 0;
            grpTaoHoaDon.TabStop = false;
            grpTaoHoaDon.Text = "Tạo Hóa Đơn Mới";
            // 
            // btnTaoHoaDon
            // 
            btnTaoHoaDon.Location = new Point(144, 217);
            btnTaoHoaDon.Name = "btnTaoHoaDon";
            btnTaoHoaDon.Size = new Size(119, 34);
            btnTaoHoaDon.TabIndex = 0;
            btnTaoHoaDon.Text = "Tạo Hóa Đơn";
            btnTaoHoaDon.Click += btnTaoHoaDon_Click;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(144, 117);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(200, 80);
            txtGhiChu.TabIndex = 1;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(20, 120);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(63, 20);
            lblGhiChu.TabIndex = 2;
            lblGhiChu.Text = "Ghi Chú:";
            // 
            // nudTongTien
            // 
            nudTongTien.Location = new Point(144, 77);
            nudTongTien.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudTongTien.Name = "nudTongTien";
            nudTongTien.Size = new Size(200, 27);
            nudTongTien.TabIndex = 3;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(20, 80);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(123, 20);
            lblTongTien.TabIndex = 4;
            lblTongTien.Text = "Tổng Tiền (VNĐ):";
            // 
            // txtMaBenhNhan
            // 
            txtMaBenhNhan.Location = new Point(144, 37);
            txtMaBenhNhan.Name = "txtMaBenhNhan";
            txtMaBenhNhan.Size = new Size(200, 27);
            txtMaBenhNhan.TabIndex = 5;
            // 
            // lblMaBenhNhan
            // 
            lblMaBenhNhan.AutoSize = true;
            lblMaBenhNhan.Location = new Point(20, 40);
            lblMaBenhNhan.Name = "lblMaBenhNhan";
            lblMaBenhNhan.Size = new Size(109, 20);
            lblMaBenhNhan.TabIndex = 6;
            lblMaBenhNhan.Text = "Mã Bệnh Nhân:";
            // 
            // grpThanhToan
            // 
            grpThanhToan.Controls.Add(btnThanhToan);
            grpThanhToan.Controls.Add(txtMaHoaDon);
            grpThanhToan.Controls.Add(lblMaHoaDon);
            grpThanhToan.Location = new Point(400, 20);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Size = new Size(350, 150);
            grpThanhToan.TabIndex = 1;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = "Thanh Toán Hóa Đơn";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(130, 73);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(150, 34);
            btnThanhToan.TabIndex = 0;
            btnThanhToan.Text = "Xác Nhận Đã Thu Tiền";
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // txtMaHoaDon
            // 
            txtMaHoaDon.Location = new Point(130, 37);
            txtMaHoaDon.Name = "txtMaHoaDon";
            txtMaHoaDon.Size = new Size(200, 27);
            txtMaHoaDon.TabIndex = 1;
            // 
            // lblMaHoaDon
            // 
            lblMaHoaDon.AutoSize = true;
            lblMaHoaDon.Location = new Point(20, 40);
            lblMaHoaDon.Name = "lblMaHoaDon";
            lblMaHoaDon.Size = new Size(97, 20);
            lblMaHoaDon.TabIndex = 2;
            lblMaHoaDon.Text = "Mã Hóa Đơn:";
            // 
            // dgvDanhSachCho
            // 
            dgvDanhSachCho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachCho.Location = new Point(450, 222);
            dgvDanhSachCho.Name = "dgvDanhSachCho";
            dgvDanhSachCho.RowHeadersWidth = 51;
            dgvDanhSachCho.Size = new Size(575, 284);
            dgvDanhSachCho.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(450, 197);
            label1.Name = "label1";
            label1.Size = new Size(108, 20);
            label1.TabIndex = 7;
            label1.Text = "Danh sách chờ:";
            // 
            // btnLayDanhSachCho
            // 
            btnLayDanhSachCho.Location = new Point(906, 171);
            btnLayDanhSachCho.Name = "btnLayDanhSachCho";
            btnLayDanhSachCho.Size = new Size(119, 34);
            btnLayDanhSachCho.TabIndex = 7;
            btnLayDanhSachCho.Text = "Tạo Hóa Đơn";
            // 
            // txtMaPhieuKham
            // 
            txtMaPhieuKham.Location = new Point(149, 347);
            txtMaPhieuKham.Name = "txtMaPhieuKham";
            txtMaPhieuKham.Size = new Size(125, 27);
            txtMaPhieuKham.TabIndex = 8;
            // 
            // txtTenBenhNhan
            // 
            txtTenBenhNhan.Location = new Point(149, 399);
            txtTenBenhNhan.Name = "txtTenBenhNhan";
            txtTenBenhNhan.Size = new Size(125, 27);
            txtTenBenhNhan.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 323);
            label2.Name = "label2";
            label2.Size = new Size(107, 20);
            label2.TabIndex = 10;
            label2.Text = "MaPhieuKham:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 377);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 11;
            label3.Text = "Tên Bệnh Nhân:";
            // 
            // FormThuNgan
            // 
            ClientSize = new Size(1225, 518);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtTenBenhNhan);
            Controls.Add(txtMaPhieuKham);
            Controls.Add(btnLayDanhSachCho);
            Controls.Add(label1);
            Controls.Add(dgvDanhSachCho);
            Controls.Add(grpThanhToan);
            Controls.Add(grpTaoHoaDon);
            Name = "FormThuNgan";
            Text = "Thu Ngân - Hệ Thống Phòng Khám";
            grpTaoHoaDon.ResumeLayout(false);
            grpTaoHoaDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTongTien).EndInit();
            grpThanhToan.ResumeLayout(false);
            grpThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachCho).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvDanhSachCho;
        private Label label1;
        private Button btnLayDanhSachCho;
        private TextBox txtMaPhieuKham;
        private TextBox txtTenBenhNhan;
        private Label label2;
        private Label label3;
    }
}