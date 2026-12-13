namespace QuanLyCuaHangMayTinh
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblNhanVien;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private ComboBox cb_NhanVien;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private CheckBox chkHoatDong;
        private Button btnLoadGrid;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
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
            lblNhanVien = new Label();
            lblTenDangNhap = new Label();
            lblMatKhau = new Label();
            cb_NhanVien = new ComboBox();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            chkHoatDong = new CheckBox();
            btnLoadGrid = new Button();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(145, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(401, 32);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "QUẢN LÝ TÀI KHOẢN NHÂN VIÊN";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.Location = new Point(35, 76);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(71, 19);
            lblNhanVien.TabIndex = 12;
            lblNhanVien.Text = "Nhân viên";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 10F);
            lblTenDangNhap.Location = new Point(35, 114);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(100, 19);
            lblTenDangNhap.TabIndex = 10;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 10F);
            lblMatKhau.Location = new Point(35, 152);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(68, 19);
            lblMatKhau.TabIndex = 8;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // cb_NhanVien
            // 
            cb_NhanVien.Font = new Font("Segoe UI", 10F);
            cb_NhanVien.Location = new Point(165, 73);
            cb_NhanVien.Name = "cb_NhanVien";
            cb_NhanVien.Size = new Size(255, 25);
            cb_NhanVien.TabIndex = 11;
            cb_NhanVien.SelectedIndexChanged += cb_NhanVien_SelectedIndexChanged;
            cb_NhanVien.TextChanged += cb_NhanVien_TextChanged;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Location = new Point(165, 111);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(255, 25);
            txtTenDangNhap.TabIndex = 9;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(165, 149);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(255, 25);
            txtMatKhau.TabIndex = 7;
            // 
            // chkHoatDong
            // 
            chkHoatDong.AutoSize = true;
            chkHoatDong.Checked = true;
            chkHoatDong.CheckState = CheckState.Checked;
            chkHoatDong.Font = new Font("Segoe UI", 10F);
            chkHoatDong.Location = new Point(165, 187);
            chkHoatDong.Name = "chkHoatDong";
            chkHoatDong.Size = new Size(188, 23);
            chkHoatDong.TabIndex = 6;
            chkHoatDong.Text = "Tài khoản đang hoạt động";
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Font = new Font("Segoe UI", 9.5F);
            btnLoadGrid.Location = new Point(465, 65);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(135, 30);
            btnLoadGrid.TabIndex = 5;
            btnLoadGrid.Text = "Load to Grid";
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(465, 101);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(125, 30);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 9.5F);
            btnLuu.Location = new Point(465, 137);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(125, 30);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(465, 173);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(125, 30);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(465, 209);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(125, 30);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 255);
            gridView.Name = "gridView";
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(585, 205);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmTaiKhoan
            // 
            ClientSize = new Size(655, 485);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(btnLoadGrid);
            Controls.Add(chkHoatDong);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(cb_NhanVien);
            Controls.Add(lblNhanVien);
            Controls.Add(lblTitle);
            Name = "frmTaiKhoan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý tài khoản";
            Load += frmTaiKhoan_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
