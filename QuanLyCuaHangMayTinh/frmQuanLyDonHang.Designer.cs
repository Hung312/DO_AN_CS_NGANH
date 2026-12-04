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

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(210, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "THANH TOÁN, GIAO HÀNG & CHĂM SÓC SAU MUA";

            lblLoc.AutoSize = true;
            lblLoc.Font = new Font("Segoe UI", 10F);
            lblLoc.Location = new Point(35, 70);
            lblLoc.Text = "Lọc trạng thái";

            lblTrangThaiMoi.AutoSize = true;
            lblTrangThaiMoi.Font = new Font("Segoe UI", 10F);
            lblTrangThaiMoi.Location = new Point(320, 70);
            lblTrangThaiMoi.Text = "Cập nhật sang";

            lblChiTiet.AutoSize = true;
            lblChiTiet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChiTiet.Location = new Point(35, 325);
            lblChiTiet.Text = "Chi tiết sản phẩm trong giao dịch (Bao_Gom):";

            cb_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_LocTrangThai.Font = new Font("Segoe UI", 10F);
            cb_LocTrangThai.Items.AddRange(new object[] { "Tất cả", "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_LocTrangThai.Location = new Point(135, 67);
            cb_LocTrangThai.Size = new Size(165, 25);
            cb_LocTrangThai.SelectedIndexChanged += cb_LocTrangThai_SelectedIndexChanged;

            cb_TrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TrangThaiMoi.Font = new Font("Segoe UI", 10F);
            cb_TrangThaiMoi.Items.AddRange(new object[] { "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_TrangThaiMoi.Location = new Point(425, 67);
            cb_TrangThaiMoi.Size = new Size(165, 25);

            btnCapNhatTrangThai.Font = new Font("Segoe UI", 9.5F);
            btnCapNhatTrangThai.Location = new Point(600, 64);
            btnCapNhatTrangThai.Size = new Size(110, 32);
            btnCapNhatTrangThai.Text = "Cập nhật";
            btnCapNhatTrangThai.Click += btnCapNhatTrangThai_Click;

            btnSuaDon.Font = new Font("Segoe UI", 9.5F);
            btnSuaDon.Location = new Point(718, 64);
            btnSuaDon.Size = new Size(105, 32);
            btnSuaDon.Text = "Sửa đơn";
            btnSuaDon.Click += btnSuaDon_Click;

            btnXoaDon.Font = new Font("Segoe UI", 9.5F);
            btnXoaDon.Location = new Point(830, 64);
            btnXoaDon.Size = new Size(105, 32);
            btnXoaDon.Text = "Xóa đơn";
            btnXoaDon.Click += btnXoaDon_Click;

            btnTaiLai.Font = new Font("Segoe UI", 9.5F);
            btnTaiLai.Location = new Point(718, 102);
            btnTaiLai.Size = new Size(105, 30);
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.Click += btnTaiLai_Click;

            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(830, 102);
            btnThoat.Size = new Size(105, 30);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;

            gridDonHang.AllowUserToAddRows = false;
            gridDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDonHang.Location = new Point(35, 142);
            gridDonHang.Name = "gridDonHang";
            gridDonHang.ReadOnly = true;
            gridDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDonHang.Size = new Size(900, 172);
            gridDonHang.CellClick += gridDonHang_CellClick;

            gridChiTiet.AllowUserToAddRows = false;
            gridChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridChiTiet.Location = new Point(35, 350);
            gridChiTiet.Name = "gridChiTiet";
            gridChiTiet.ReadOnly = true;
            gridChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridChiTiet.Size = new Size(900, 155);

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
