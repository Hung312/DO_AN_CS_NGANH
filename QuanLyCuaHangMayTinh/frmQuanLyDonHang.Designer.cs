namespace QuanLyCuaHangMayTinh
{
    partial class frmQuanLyDonHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblLoc;
        private Label lblTrangThaiMoi;
        private Label lblChiTiet;
        private ComboBox cb_LocTrangThai;
        private ComboBox cb_TrangThaiMoi;
        private Button btnCapNhatTrangThai;
        private Button btnSuaDon;
        private Button btnXoaDon;
        private Button btnTaiLai;
        private Button btnThoat;
        private DataGridView gridDonHang;
        private DataGridView gridChiTiet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblLoc = new Label();
            lblTrangThaiMoi = new Label();
            lblChiTiet = new Label();
            cb_LocTrangThai = new ComboBox();
            cb_TrangThaiMoi = new ComboBox();
            btnCapNhatTrangThai = new Button();
            btnSuaDon = new Button();
            btnXoaDon = new Button();
            btnTaiLai = new Button();
            btnThoat = new Button();
            gridDonHang = new DataGridView();
            gridChiTiet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridDonHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(210, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(583, 32);
            lblTitle.TabIndex = 12;
            lblTitle.Text = "THANH TOÁN, GIAO HÀNG & CHĂM SÓC SAU MUA";
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Font = new Font("Segoe UI", 10F);
            lblLoc.Location = new Point(35, 70);
            lblLoc.Name = "lblLoc";
            lblLoc.Size = new Size(94, 19);
            lblLoc.TabIndex = 11;
            lblLoc.Text = "Lọc trạng thái";
            // 
            // lblTrangThaiMoi
            // 
            lblTrangThaiMoi.AutoSize = true;
            lblTrangThaiMoi.Font = new Font("Segoe UI", 10F);
            lblTrangThaiMoi.Location = new Point(320, 70);
            lblTrangThaiMoi.Name = "lblTrangThaiMoi";
            lblTrangThaiMoi.Size = new Size(98, 19);
            lblTrangThaiMoi.TabIndex = 9;
            lblTrangThaiMoi.Text = "Cập nhật sang";
            // 
            // lblChiTiet
            // 
            lblChiTiet.AutoSize = true;
            lblChiTiet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChiTiet.Location = new Point(35, 325);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(313, 19);
            lblChiTiet.TabIndex = 1;
            lblChiTiet.Text = "Chi tiết sản phẩm trong giao dịch (Bao_Gom):";
            // 
            // cb_LocTrangThai
            // 
            cb_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_LocTrangThai.Font = new Font("Segoe UI", 10F);
            cb_LocTrangThai.Items.AddRange(new object[] { "Tất cả", "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_LocTrangThai.Location = new Point(135, 67);
            cb_LocTrangThai.Name = "cb_LocTrangThai";
            cb_LocTrangThai.Size = new Size(165, 25);
            cb_LocTrangThai.TabIndex = 10;
            cb_LocTrangThai.SelectedIndexChanged += cb_LocTrangThai_SelectedIndexChanged;
            // 
            // cb_TrangThaiMoi
            // 
            cb_TrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TrangThaiMoi.Font = new Font("Segoe UI", 10F);
            cb_TrangThaiMoi.Items.AddRange(new object[] { "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_TrangThaiMoi.Location = new Point(425, 67);
            cb_TrangThaiMoi.Name = "cb_TrangThaiMoi";
            cb_TrangThaiMoi.Size = new Size(165, 25);
            cb_TrangThaiMoi.TabIndex = 8;
            // 
            // btnCapNhatTrangThai
            // 
            btnCapNhatTrangThai.Font = new Font("Segoe UI", 9.5F);
            btnCapNhatTrangThai.Location = new Point(600, 64);
            btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            btnCapNhatTrangThai.Size = new Size(110, 32);
            btnCapNhatTrangThai.TabIndex = 7;
            btnCapNhatTrangThai.Text = "Cập nhật";
            btnCapNhatTrangThai.Click += btnCapNhatTrangThai_Click;
            // 
            // btnSuaDon
            // 
            btnSuaDon.Font = new Font("Segoe UI", 9.5F);
            btnSuaDon.Location = new Point(718, 64);
            btnSuaDon.Name = "btnSuaDon";
            btnSuaDon.Size = new Size(105, 32);
            btnSuaDon.TabIndex = 6;
            btnSuaDon.Text = "Sửa đơn";
            btnSuaDon.Click += btnSuaDon_Click;
            // 
            // btnXoaDon
            // 
            btnXoaDon.Font = new Font("Segoe UI", 9.5F);
            btnXoaDon.Location = new Point(830, 64);
            btnXoaDon.Name = "btnXoaDon";
            btnXoaDon.Size = new Size(105, 32);
            btnXoaDon.TabIndex = 5;
            btnXoaDon.Text = "Xóa đơn";
            btnXoaDon.Click += btnXoaDon_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new Font("Segoe UI", 9.5F);
            btnTaiLai.Location = new Point(718, 102);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(105, 30);
            btnTaiLai.TabIndex = 4;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(830, 102);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(105, 30);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridDonHang
            // 
            gridDonHang.AllowUserToAddRows = false;
            gridDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDonHang.Location = new Point(35, 142);
            gridDonHang.Name = "gridDonHang";
            gridDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDonHang.Size = new Size(900, 172);
            gridDonHang.TabIndex = 2;
            gridDonHang.CellClick += gridDonHang_CellClick;
            // 
            // gridChiTiet
            // 
            gridChiTiet.AllowUserToAddRows = false;
            gridChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridChiTiet.Location = new Point(35, 350);
            gridChiTiet.Name = "gridChiTiet";
            gridChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridChiTiet.Size = new Size(900, 155);
            gridChiTiet.TabIndex = 0;
            // 
            // frmQuanLyDonHang
            // 
            ClientSize = new Size(970, 525);
            Controls.Add(gridChiTiet);
            Controls.Add(lblChiTiet);
            Controls.Add(gridDonHang);
            Controls.Add(btnThoat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnXoaDon);
            Controls.Add(btnSuaDon);
            Controls.Add(btnCapNhatTrangThai);
            Controls.Add(cb_TrangThaiMoi);
            Controls.Add(lblTrangThaiMoi);
            Controls.Add(cb_LocTrangThai);
            Controls.Add(lblLoc);
            Controls.Add(lblTitle);
            Name = "frmQuanLyDonHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đơn hàng";
            Load += frmQuanLyDonHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridDonHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
