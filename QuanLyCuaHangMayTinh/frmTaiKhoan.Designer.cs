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
            this.lblTitle = new Label();
            this.lblNhanVien = new Label();
            this.lblTenDangNhap = new Label();
            this.lblMatKhau = new Label();
            this.cb_NhanVien = new ComboBox();
            this.txtTenDangNhap = new TextBox();
            this.txtMatKhau = new TextBox();
            this.chkHoatDong = new CheckBox();
            this.btnLoadGrid = new Button();
            this.btnThem = new Button();
            this.btnLuu = new Button();
            this.btnXoa = new Button();
            this.btnThoat = new Button();
            this.gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Location = new Point(145, 18);
            this.lblTitle.Text = "QUẢN LÝ TÀI KHOẢN NHÂN VIÊN";

            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new Font("Segoe UI", 10F);
            this.lblNhanVien.Location = new Point(35, 76);
            this.lblNhanVien.Text = "Nhân viên";

            this.cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDown;
            this.cb_NhanVien.Font = new Font("Segoe UI", 10F);
            this.cb_NhanVien.Location = new Point(165, 73);
            this.cb_NhanVien.Size = new Size(255, 25);
            this.cb_NhanVien.SelectedIndexChanged += new EventHandler(this.cb_NhanVien_SelectedIndexChanged);
            this.cb_NhanVien.TextChanged += new EventHandler(this.cb_NhanVien_TextChanged);

            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.lblTenDangNhap.Location = new Point(35, 114);
            this.lblTenDangNhap.Text = "Tên đăng nhập";

            this.txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.txtTenDangNhap.Location = new Point(165, 111);
            this.txtTenDangNhap.Size = new Size(255, 25);

            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new Font("Segoe UI", 10F);
            this.lblMatKhau.Location = new Point(35, 152);
            this.lblMatKhau.Text = "Mật khẩu";

            this.txtMatKhau.Font = new Font("Segoe UI", 10F);
            this.txtMatKhau.Location = new Point(165, 149);
            this.txtMatKhau.Size = new Size(255, 25);

            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.Font = new Font("Segoe UI", 10F);
            this.chkHoatDong.Location = new Point(165, 187);
            this.chkHoatDong.Text = "Tài khoản đang hoạt động";

            this.btnLoadGrid.Font = new Font("Segoe UI", 9.5F);
            this.btnLoadGrid.Location = new Point(465, 65);
            this.btnLoadGrid.Size = new Size(135, 30);
            this.btnLoadGrid.Text = "Load to Grid";
            this.btnLoadGrid.Click += new EventHandler(this.btnLoadGrid_Click);

            this.btnThem.Font = new Font("Segoe UI", 9.5F);
            this.btnThem.Location = new Point(465, 101);
            this.btnThem.Size = new Size(125, 30);
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new EventHandler(this.btnThem_Click);

            this.btnLuu.Font = new Font("Segoe UI", 9.5F);
            this.btnLuu.Location = new Point(465, 137);
            this.btnLuu.Size = new Size(125, 30);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new EventHandler(this.btnLuu_Click);

            this.btnXoa.Font = new Font("Segoe UI", 9.5F);
            this.btnXoa.Location = new Point(465, 173);
            this.btnXoa.Size = new Size(125, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new EventHandler(this.btnXoa_Click);

            this.btnThoat.Font = new Font("Segoe UI", 9.5F);
            this.btnThoat.Location = new Point(465, 209);
            this.btnThoat.Size = new Size(125, 30);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new EventHandler(this.btnThoat_Click);

            this.gridView.AllowUserToAddRows = false;
            this.gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridView.Location = new Point(35, 255);
            this.gridView.Name = "gridView";
            this.gridView.ReadOnly = true;
            this.gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridView.Size = new Size(585, 205);
            this.gridView.CellClick += new DataGridViewCellEventHandler(this.gridView_CellClick);

            this.ClientSize = new Size(655, 485);
            this.Controls.Add(this.gridView);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnLoadGrid);
            this.Controls.Add(this.chkHoatDong);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lblTenDangNhap);
            this.Controls.Add(this.cb_NhanVien);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmTaiKhoan";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "frmTaiKhoan";
            this.Load += new EventHandler(this.frmTaiKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
