namespace QuanLyCuaHangMayTinh
{
    partial class frmDatHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaGD;
        private Label lblNgayTao;
        private Label lblTrangThai;
        private Label lblKhachHang;
        private Label lblNhanVien;
        private Label lblMayTinh;
        private Label lblSoLuongBan;
        private Label lblKhuyenMai;
        private Label lblTongTien;
        private Label lblGioHang;
        private Label lblDonHangDaTao;
        private TextBox txtMaGD;
        private DateTimePicker dtpNgayTao;
        private ComboBox cb_TrangThai;
        private ComboBox cb_KhachHang;
        private ComboBox cb_NhanVien;
        private ComboBox cb_MayTinh;
        private TextBox txtSoLuongBan;
        private TextBox txtKhuyenMai;
        private Button btnCapNhatKH;
        private Button btnCapNhatNV;
        private Button btnThemSP;
        private Button btnXoaSP;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private DataGridView gridView;
        private DataGridView gridDonHang;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaGD = new Label();
            lblNgayTao = new Label();
            lblTrangThai = new Label();
            lblKhachHang = new Label();
            lblNhanVien = new Label();
            lblMayTinh = new Label();
            lblSoLuongBan = new Label();
            lblKhuyenMai = new Label();
            lblTongTien = new Label();
            lblGioHang = new Label();
            lblDonHangDaTao = new Label();
            txtMaGD = new TextBox();
            dtpNgayTao = new DateTimePicker();
            cb_TrangThai = new ComboBox();
            cb_KhachHang = new ComboBox();
            cb_NhanVien = new ComboBox();
            cb_MayTinh = new ComboBox();
            txtSoLuongBan = new TextBox();
            txtKhuyenMai = new TextBox();
            btnCapNhatKH = new Button();
            btnCapNhatNV = new Button();
            btnThemSP = new Button();
            btnXoaSP = new Button();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            gridDonHang = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridDonHang).BeginInit();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(250, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ ĐẶT HÀNG & GIAO DỊCH";
            lblTitle.UseMnemonic = false;

            lblMaGD.AutoSize = true;
            lblMaGD.Font = new Font("Segoe UI", 10F);
            lblMaGD.Location = new Point(35, 62);
            lblMaGD.Text = "Mã Giao dịch";

            lblNgayTao.AutoSize = true;
            lblNgayTao.Font = new Font("Segoe UI", 10F);
            lblNgayTao.Location = new Point(35, 98);
            lblNgayTao.Text = "Ngày tạo";

            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.Location = new Point(35, 134);
            lblTrangThai.Text = "Trạng thái";

            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10F);
            lblKhachHang.Location = new Point(35, 170);
            lblKhachHang.Text = "Khách hàng";

            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.Location = new Point(455, 62);
            lblNhanVien.Text = "Nhân viên";

            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(455, 98);
            lblMayTinh.Text = "Máy tính";

            lblSoLuongBan.AutoSize = true;
            lblSoLuongBan.Font = new Font("Segoe UI", 10F);
            lblSoLuongBan.Location = new Point(455, 134);
            lblSoLuongBan.Text = "SL bán";

            lblKhuyenMai.AutoSize = true;
            lblKhuyenMai.Font = new Font("Segoe UI", 10F);
            lblKhuyenMai.Location = new Point(655, 134);
            lblKhuyenMai.Text = "Giảm (%)";

            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(660, 218);
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";

            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGioHang.Location = new Point(35, 255);
            lblGioHang.Text = "Chi tiết giỏ hàng:";

            lblDonHangDaTao.AutoSize = true;
            lblDonHangDaTao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDonHangDaTao.Location = new Point(35, 422);
            lblDonHangDaTao.Text = "Danh sách giao dịch đã lưu (chọn dòng để Sửa hoặc Xóa):";

            txtMaGD.Font = new Font("Segoe UI", 10F);
            txtMaGD.Location = new Point(140, 59);
            txtMaGD.Size = new Size(195, 25);

            dtpNgayTao.Font = new Font("Segoe UI", 10F);
            dtpNgayTao.Format = DateTimePickerFormat.Short;
            dtpNgayTao.Location = new Point(140, 95);
            dtpNgayTao.Size = new Size(195, 25);

            cb_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TrangThai.Font = new Font("Segoe UI", 10F);
            cb_TrangThai.Items.AddRange(new object[] { "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_TrangThai.Location = new Point(140, 131);
            cb_TrangThai.Size = new Size(195, 25);

            cb_KhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_KhachHang.Font = new Font("Segoe UI", 10F);
            cb_KhachHang.Location = new Point(140, 167);
            cb_KhachHang.Size = new Size(195, 25);

            cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_NhanVien.Font = new Font("Segoe UI", 10F);
            cb_NhanVien.Location = new Point(560, 59);
            cb_NhanVien.Size = new Size(195, 25);

            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(560, 95);
            cb_MayTinh.Size = new Size(294, 25);

            txtSoLuongBan.Font = new Font("Segoe UI", 10F);
            txtSoLuongBan.Location = new Point(560, 131);
            txtSoLuongBan.Size = new Size(80, 25);
            txtSoLuongBan.Text = "1";

            txtKhuyenMai.Font = new Font("Segoe UI", 10F);
            txtKhuyenMai.Location = new Point(725, 131);
            txtKhuyenMai.Size = new Size(129, 25);
            txtKhuyenMai.Text = "0";

            btnCapNhatKH.Font = new Font("Segoe UI", 9F);
            btnCapNhatKH.Location = new Point(342, 166);
            btnCapNhatKH.Size = new Size(100, 27);
            btnCapNhatKH.Text = "Cập nhật KH";
            btnCapNhatKH.Click += btnCapNhatKH_Click;

            btnCapNhatNV.Font = new Font("Segoe UI", 9F);
            btnCapNhatNV.Location = new Point(762, 58);
            btnCapNhatNV.Size = new Size(100, 27);
            btnCapNhatNV.Text = "Cập nhật NV";
            btnCapNhatNV.Click += btnCapNhatNV_Click;

            btnThemSP.Font = new Font("Segoe UI", 9.5F);
            btnThemSP.Location = new Point(560, 166);
            btnThemSP.Size = new Size(145, 30);
            btnThemSP.Text = "Thêm SP vào đơn";
            btnThemSP.Click += btnThemSP_Click;

            btnXoaSP.Font = new Font("Segoe UI", 9.5F);
            btnXoaSP.Location = new Point(714, 166);
            btnXoaSP.Size = new Size(145, 30);
            btnXoaSP.Text = "Xóa SP khỏi đơn";
            btnXoaSP.Click += btnXoaSP_Click;

            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(35, 212);
            btnThem.Size = new Size(105, 32);
            btnThem.Text = "Thêm mới";
            btnThem.Click += btnThem_Click;

            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(150, 212);
            btnCapNhat.Size = new Size(125, 32);
            btnCapNhat.Text = "Lưu đơn mới";
            btnCapNhat.Click += btnCapNhat_Click;

            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(285, 212);
            btnSua.Size = new Size(115, 32);
            btnSua.Text = "Sửa đơn";
            btnSua.Click += btnSua_Click;

            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(410, 212);
            btnXoa.Size = new Size(115, 32);
            btnXoa.Text = "Xóa đơn";
            btnXoa.Click += btnXoa_Click;

            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(535, 212);
            btnThoat.Size = new Size(105, 32);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;

            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 278);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(830, 135);

            gridDonHang.AllowUserToAddRows = false;
            gridDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDonHang.Location = new Point(35, 445);
            gridDonHang.Name = "gridDonHang";
            gridDonHang.ReadOnly = true;
            gridDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDonHang.Size = new Size(830, 165);
            gridDonHang.CellClick += gridDonHang_CellClick;

            ClientSize = new Size(900, 625);
            Controls.Add(gridDonHang);
            Controls.Add(lblDonHangDaTao);
            Controls.Add(lblGioHang);
            Controls.Add(gridView);
            Controls.Add(lblTongTien);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(btnXoaSP);
            Controls.Add(btnThemSP);
            Controls.Add(txtKhuyenMai);
            Controls.Add(lblKhuyenMai);
            Controls.Add(txtSoLuongBan);
            Controls.Add(lblSoLuongBan);
            Controls.Add(cb_MayTinh);
            Controls.Add(lblMayTinh);
            Controls.Add(btnCapNhatNV);
            Controls.Add(cb_NhanVien);
            Controls.Add(lblNhanVien);
            Controls.Add(btnCapNhatKH);
            Controls.Add(cb_KhachHang);
            Controls.Add(lblKhachHang);
            Controls.Add(cb_TrangThai);
            Controls.Add(lblTrangThai);
            Controls.Add(dtpNgayTao);
            Controls.Add(lblNgayTao);
            Controls.Add(txtMaGD);
            Controls.Add(lblMaGD);
            Controls.Add(lblTitle);
            Name = "frmDatHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đặt hàng";
            Load += frmDatHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridDonHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
