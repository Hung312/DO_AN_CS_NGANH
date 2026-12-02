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
        private Button btnThoat;
        private DataGridView gridView;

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
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(250, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(392, 32);
            lblTitle.TabIndex = 25;
            lblTitle.Text = "QUẢN LÝ ĐẶT HÀNG & GIAO DỊCH";
            lblTitle.UseMnemonic = false;
            // 
            // lblMaGD
            // 
            lblMaGD.AutoSize = true;
            lblMaGD.Font = new Font("Segoe UI", 10F);
            lblMaGD.Location = new Point(35, 68);
            lblMaGD.Name = "lblMaGD";
            lblMaGD.Size = new Size(90, 19);
            lblMaGD.TabIndex = 24;
            lblMaGD.Text = "Mã Giao dịch";
            // 
            // lblNgayTao
            // 
            lblNgayTao.AutoSize = true;
            lblNgayTao.Font = new Font("Segoe UI", 10F);
            lblNgayTao.Location = new Point(35, 104);
            lblNgayTao.Name = "lblNgayTao";
            lblNgayTao.Size = new Size(65, 19);
            lblNgayTao.TabIndex = 22;
            lblNgayTao.Text = "Ngày tạo";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.Location = new Point(35, 140);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(70, 19);
            lblTrangThai.TabIndex = 20;
            lblTrangThai.Text = "Trạng thái";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10F);
            lblKhachHang.Location = new Point(35, 176);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(81, 19);
            lblKhachHang.TabIndex = 18;
            lblKhachHang.Text = "Khách hàng";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.Location = new Point(455, 68);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(71, 19);
            lblNhanVien.TabIndex = 15;
            lblNhanVien.Text = "Nhân viên";
            // 
            // lblMayTinh
            // 
            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(455, 104);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Size = new Size(64, 19);
            lblMayTinh.TabIndex = 12;
            lblMayTinh.Text = "Máy tính";
            // 
            // lblSoLuongBan
            // 
            lblSoLuongBan.AutoSize = true;
            lblSoLuongBan.Font = new Font("Segoe UI", 10F);
            lblSoLuongBan.Location = new Point(455, 140);
            lblSoLuongBan.Name = "lblSoLuongBan";
            lblSoLuongBan.Size = new Size(50, 19);
            lblSoLuongBan.TabIndex = 10;
            lblSoLuongBan.Text = "SL bán";
            // 
            // lblKhuyenMai
            // 
            lblKhuyenMai.AutoSize = true;
            lblKhuyenMai.Font = new Font("Segoe UI", 10F);
            lblKhuyenMai.Location = new Point(655, 140);
            lblKhuyenMai.Name = "lblKhuyenMai";
            lblKhuyenMai.Size = new Size(64, 19);
            lblKhuyenMai.TabIndex = 8;
            lblKhuyenMai.Text = "Giảm (%)";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(625, 224);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(130, 20);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            // 
            // txtMaGD
            // 
            txtMaGD.Font = new Font("Segoe UI", 10F);
            txtMaGD.Location = new Point(140, 65);
            txtMaGD.Name = "txtMaGD";
            txtMaGD.Size = new Size(195, 25);
            txtMaGD.TabIndex = 23;
            // 
            // dtpNgayTao
            // 
            dtpNgayTao.Font = new Font("Segoe UI", 10F);
            dtpNgayTao.Format = DateTimePickerFormat.Short;
            dtpNgayTao.Location = new Point(140, 101);
            dtpNgayTao.Name = "dtpNgayTao";
            dtpNgayTao.Size = new Size(195, 25);
            dtpNgayTao.TabIndex = 21;
            // 
            // cb_TrangThai
            // 
            cb_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TrangThai.Font = new Font("Segoe UI", 10F);
            cb_TrangThai.Items.AddRange(new object[] { "Chờ thanh toán", "Đã thanh toán", "Đang giao hàng" });
            cb_TrangThai.Location = new Point(140, 137);
            cb_TrangThai.Name = "cb_TrangThai";
            cb_TrangThai.Size = new Size(195, 25);
            cb_TrangThai.TabIndex = 19;
            // 
            // cb_KhachHang
            // 
            cb_KhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_KhachHang.Font = new Font("Segoe UI", 10F);
            cb_KhachHang.Location = new Point(140, 173);
            cb_KhachHang.Name = "cb_KhachHang";
            cb_KhachHang.Size = new Size(195, 25);
            cb_KhachHang.TabIndex = 17;
            // 
            // cb_NhanVien
            // 
            cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_NhanVien.Font = new Font("Segoe UI", 10F);
            cb_NhanVien.Location = new Point(560, 65);
            cb_NhanVien.Name = "cb_NhanVien";
            cb_NhanVien.Size = new Size(195, 25);
            cb_NhanVien.TabIndex = 14;
            // 
            // cb_MayTinh
            // 
            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(560, 101);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(294, 25);
            cb_MayTinh.TabIndex = 11;
            // 
            // txtSoLuongBan
            // 
            txtSoLuongBan.Font = new Font("Segoe UI", 10F);
            txtSoLuongBan.Location = new Point(560, 137);
            txtSoLuongBan.Name = "txtSoLuongBan";
            txtSoLuongBan.Size = new Size(80, 25);
            txtSoLuongBan.TabIndex = 9;
            txtSoLuongBan.Text = "1";
            // 
            // txtKhuyenMai
            // 
            txtKhuyenMai.Font = new Font("Segoe UI", 10F);
            txtKhuyenMai.Location = new Point(725, 137);
            txtKhuyenMai.Name = "txtKhuyenMai";
            txtKhuyenMai.Size = new Size(129, 25);
            txtKhuyenMai.TabIndex = 7;
            txtKhuyenMai.Text = "0";
            // 
            // btnCapNhatKH
            // 
            btnCapNhatKH.Font = new Font("Segoe UI", 9F);
            btnCapNhatKH.Location = new Point(342, 172);
            btnCapNhatKH.Name = "btnCapNhatKH";
            btnCapNhatKH.Size = new Size(92, 27);
            btnCapNhatKH.TabIndex = 16;
            btnCapNhatKH.Text = "Cập nhật KH";
            btnCapNhatKH.Click += btnCapNhatKH_Click;
            // 
            // btnCapNhatNV
            // 
            btnCapNhatNV.Font = new Font("Segoe UI", 9F);
            btnCapNhatNV.Location = new Point(762, 64);
            btnCapNhatNV.Name = "btnCapNhatNV";
            btnCapNhatNV.Size = new Size(92, 27);
            btnCapNhatNV.TabIndex = 13;
            btnCapNhatNV.Text = "Cập nhật NV";
            btnCapNhatNV.Click += btnCapNhatNV_Click;
            // 
            // btnThemSP
            // 
            btnThemSP.Font = new Font("Segoe UI", 9.5F);
            btnThemSP.Location = new Point(560, 172);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(140, 29);
            btnThemSP.TabIndex = 6;
            btnThemSP.Text = "Thêm SP vào đơn";
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Font = new Font("Segoe UI", 9.5F);
            btnXoaSP.Location = new Point(714, 172);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(140, 29);
            btnXoaSP.TabIndex = 5;
            btnXoaSP.Text = "Xóa SP khỏi đơn";
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(220, 218);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(340, 218);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(135, 32);
            btnCapNhat.TabIndex = 3;
            btnCapNhat.Text = "Cập nhật (Lưu đơn)";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(490, 218);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(105, 32);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 265);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(819, 220);
            gridView.TabIndex = 0;
            // 
            // frmDatHang
            // 
            ClientSize = new Size(890, 510);
            Controls.Add(gridView);
            Controls.Add(lblTongTien);
            Controls.Add(btnThoat);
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
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
