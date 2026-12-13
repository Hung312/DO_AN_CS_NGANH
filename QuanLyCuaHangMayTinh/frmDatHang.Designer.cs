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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(250, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(412, 32);
            lblTitle.TabIndex = 30;
            lblTitle.Text = "QUẢN LÝ ĐẶT HÀNG & GIAO DỊCH";
            lblTitle.UseMnemonic = false;
            // 
            // lblMaGD
            // 
            lblMaGD.AutoSize = true;
            lblMaGD.Font = new Font("Segoe UI", 10F);
            lblMaGD.Location = new Point(35, 62);
            lblMaGD.Name = "lblMaGD";
            lblMaGD.Size = new Size(90, 19);
            lblMaGD.TabIndex = 29;
            lblMaGD.Text = "Mã Giao dịch";
            // 
            // lblNgayTao
            // 
            lblNgayTao.AutoSize = true;
            lblNgayTao.Font = new Font("Segoe UI", 10F);
            lblNgayTao.Location = new Point(35, 98);
            lblNgayTao.Name = "lblNgayTao";
            lblNgayTao.Size = new Size(65, 19);
            lblNgayTao.TabIndex = 27;
            lblNgayTao.Text = "Ngày tạo";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.Location = new Point(35, 134);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(70, 19);
            lblTrangThai.TabIndex = 25;
            lblTrangThai.Text = "Trạng thái";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10F);
            lblKhachHang.Location = new Point(35, 170);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(81, 19);
            lblKhachHang.TabIndex = 23;
            lblKhachHang.Text = "Khách hàng";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.Location = new Point(455, 62);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(71, 19);
            lblNhanVien.TabIndex = 20;
            lblNhanVien.Text = "Nhân viên";
            // 
            // lblMayTinh
            // 
            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(455, 98);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Size = new Size(64, 19);
            lblMayTinh.TabIndex = 17;
            lblMayTinh.Text = "Máy tính";
            // 
            // lblSoLuongBan
            // 
            lblSoLuongBan.AutoSize = true;
            lblSoLuongBan.Font = new Font("Segoe UI", 10F);
            lblSoLuongBan.Location = new Point(455, 134);
            lblSoLuongBan.Name = "lblSoLuongBan";
            lblSoLuongBan.Size = new Size(50, 19);
            lblSoLuongBan.TabIndex = 15;
            lblSoLuongBan.Text = "SL bán";
            // 
            // lblKhuyenMai
            // 
            lblKhuyenMai.AutoSize = true;
            lblKhuyenMai.Font = new Font("Segoe UI", 10F);
            lblKhuyenMai.Location = new Point(655, 134);
            lblKhuyenMai.Name = "lblKhuyenMai";
            lblKhuyenMai.Size = new Size(64, 19);
            lblKhuyenMai.TabIndex = 13;
            lblKhuyenMai.Text = "Giảm (%)";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(660, 218);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(130, 20);
            lblTongTien.TabIndex = 4;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            // 
            // lblGioHang
            // 
            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGioHang.Location = new Point(35, 255);
            lblGioHang.Name = "lblGioHang";
            lblGioHang.Size = new Size(116, 17);
            lblGioHang.TabIndex = 2;
            lblGioHang.Text = "Chi tiết giỏ hàng:";
            // 
            // lblDonHangDaTao
            // 
            lblDonHangDaTao.AutoSize = true;
            lblDonHangDaTao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDonHangDaTao.Location = new Point(35, 422);
            lblDonHangDaTao.Name = "lblDonHangDaTao";
            lblDonHangDaTao.Size = new Size(368, 17);
            lblDonHangDaTao.TabIndex = 1;
            lblDonHangDaTao.Text = "Danh sách giao dịch đã lưu (chọn dòng để Sửa hoặc Xóa):";
            // 
            // txtMaGD
            // 
            txtMaGD.Font = new Font("Segoe UI", 10F);
            txtMaGD.Location = new Point(140, 59);
            txtMaGD.Name = "txtMaGD";
            txtMaGD.Size = new Size(195, 25);
            txtMaGD.TabIndex = 28;
            // 
            // dtpNgayTao
            // 
            dtpNgayTao.Font = new Font("Segoe UI", 10F);
            dtpNgayTao.Format = DateTimePickerFormat.Short;
            dtpNgayTao.Location = new Point(140, 95);
            dtpNgayTao.Name = "dtpNgayTao";
            dtpNgayTao.Size = new Size(195, 25);
            dtpNgayTao.TabIndex = 26;
            // 
            // cb_TrangThai
            // 
            cb_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TrangThai.Font = new Font("Segoe UI", 10F);
            cb_TrangThai.Items.AddRange(new object[] { "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng", "Đã hoàn tất", "Chăm sóc sau mua", "Đã hủy" });
            cb_TrangThai.Location = new Point(140, 131);
            cb_TrangThai.Name = "cb_TrangThai";
            cb_TrangThai.Size = new Size(195, 25);
            cb_TrangThai.TabIndex = 24;
            // 
            // cb_KhachHang
            // 
            cb_KhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_KhachHang.Font = new Font("Segoe UI", 10F);
            cb_KhachHang.Location = new Point(140, 167);
            cb_KhachHang.Name = "cb_KhachHang";
            cb_KhachHang.Size = new Size(195, 25);
            cb_KhachHang.TabIndex = 22;
            // 
            // cb_NhanVien
            // 
            cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_NhanVien.Font = new Font("Segoe UI", 10F);
            cb_NhanVien.Location = new Point(560, 59);
            cb_NhanVien.Name = "cb_NhanVien";
            cb_NhanVien.Size = new Size(195, 25);
            cb_NhanVien.TabIndex = 19;
            // 
            // cb_MayTinh
            // 
            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(560, 95);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(294, 25);
            cb_MayTinh.TabIndex = 16;
            // 
            // txtSoLuongBan
            // 
            txtSoLuongBan.Font = new Font("Segoe UI", 10F);
            txtSoLuongBan.Location = new Point(560, 131);
            txtSoLuongBan.Name = "txtSoLuongBan";
            txtSoLuongBan.Size = new Size(80, 25);
            txtSoLuongBan.TabIndex = 14;
            txtSoLuongBan.Text = "1";
            // 
            // txtKhuyenMai
            // 
            txtKhuyenMai.Font = new Font("Segoe UI", 10F);
            txtKhuyenMai.Location = new Point(725, 131);
            txtKhuyenMai.Name = "txtKhuyenMai";
            txtKhuyenMai.Size = new Size(129, 25);
            txtKhuyenMai.TabIndex = 12;
            txtKhuyenMai.Text = "0";
            // 
            // btnCapNhatKH
            // 
            btnCapNhatKH.Font = new Font("Segoe UI", 9F);
            btnCapNhatKH.Location = new Point(342, 166);
            btnCapNhatKH.Name = "btnCapNhatKH";
            btnCapNhatKH.Size = new Size(100, 27);
            btnCapNhatKH.TabIndex = 21;
            btnCapNhatKH.Text = "Cập nhật KH";
            btnCapNhatKH.Click += btnCapNhatKH_Click;
            // 
            // btnCapNhatNV
            // 
            btnCapNhatNV.Font = new Font("Segoe UI", 9F);
            btnCapNhatNV.Location = new Point(762, 58);
            btnCapNhatNV.Name = "btnCapNhatNV";
            btnCapNhatNV.Size = new Size(100, 27);
            btnCapNhatNV.TabIndex = 18;
            btnCapNhatNV.Text = "Cập nhật NV";
            btnCapNhatNV.Click += btnCapNhatNV_Click;
            // 
            // btnThemSP
            // 
            btnThemSP.Font = new Font("Segoe UI", 9.5F);
            btnThemSP.Location = new Point(560, 166);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(145, 30);
            btnThemSP.TabIndex = 11;
            btnThemSP.Text = "Thêm SP vào đơn";
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Font = new Font("Segoe UI", 9.5F);
            btnXoaSP.Location = new Point(714, 166);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(145, 30);
            btnXoaSP.TabIndex = 10;
            btnXoaSP.Text = "Xóa SP khỏi đơn";
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(35, 212);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm mới";
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(150, 212);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(125, 32);
            btnCapNhat.TabIndex = 8;
            btnCapNhat.Text = "Lưu đơn mới";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(285, 212);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 32);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa đơn";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(410, 212);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 32);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa đơn";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(535, 212);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(105, 32);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 278);
            gridView.Name = "gridView";
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(830, 135);
            gridView.TabIndex = 3;
            // 
            // gridDonHang
            // 
            gridDonHang.AllowUserToAddRows = false;
            gridDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDonHang.Location = new Point(35, 445);
            gridDonHang.Name = "gridDonHang";
            gridDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDonHang.Size = new Size(830, 165);
            gridDonHang.TabIndex = 0;
            gridDonHang.CellClick += gridDonHang_CellClick;
            // 
            // frmDatHang
            // 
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
