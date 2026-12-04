namespace QuanLyCuaHangMayTinh
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            ApplyMenuIcons();
        }

        private void ApplyMenuIcons()
        {
            IconHelper.SetMenuIcon(mnuQuanTriDanhMuc, "icon_menu_catalog.png");
            IconHelper.SetMenuIcon(mnuMayTinh, "icon_func_laptop.png");
            IconHelper.SetMenuIcon(mnuNhapSanPham, "icon_func_import.png");
            IconHelper.SetMenuIcon(mnuNhaCungCap, "icon_func_brand.png");
            IconHelper.SetMenuIcon(mnuNhanVien, "icon_func_staff.png");

            IconHelper.SetMenuIcon(mnuBanHang, "icon_menu_sales.png");
            IconHelper.SetMenuIcon(mnuKhachHang, "icon_func_customer.png");
            IconHelper.SetMenuIcon(mnuDatHang, "icon_func_order.png");
            IconHelper.SetMenuIcon(mnuQuanLyDonHang, "icon_func_payment.png");

            IconHelper.SetMenuIcon(mnuSauBanHang, "icon_menu_service.png");
            IconHelper.SetMenuIcon(mnuBaoHanh, "icon_func_warranty.png");
            IconHelper.SetMenuIcon(mnuSuaChua, "icon_func_repair.png");

            IconHelper.SetMenuIcon(mnuBaoCao, "icon_menu_report.png");
            IconHelper.SetMenuIcon(mnuThongKeQuyNam, "icon_func_statistics.png");

            IconHelper.SetMenuIcon(mnuHeThong, "icon_menu_system.png");
            IconHelper.SetMenuIcon(mnuQuanLyTaiKhoan, "icon_func_account.png");
            IconHelper.SetMenuIcon(mnuDoiMatKhau, "icon_func_password.png");
            IconHelper.SetMenuIcon(mnuDangXuat, "icon_func_logout.png");
            IconHelper.SetMenuIcon(mnuThoat, "icon_func_exit.png");
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            if (!UserSession.DaDangNhap)
            {
                HienThiDangNhap();
            }
        }

        private void HienThiDangNhap()
        {
            using (frmDangNhap f = new frmDangNhap())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    PhanQuyenTheoChucVu();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void PhanQuyenTheoChucVu()
        {
            lblSubTitle.Text = string.Format(
                "Xin chào: {0} (Mã NV: {1}) - Chức vụ: {2}\r\nChọn chức năng trên thanh Menu để bắt đầu thao tác",
                UserSession.TenNV, UserSession.MaNV, UserSession.ChucVu);

            bool laQuanLy = UserSession.ChucVu.Contains("Quản lý") || UserSession.ChucVu.Contains("Chủ cửa hàng");
            bool laBanHang = UserSession.ChucVu.Contains("bán hàng");
            bool laKyThuat = UserSession.ChucVu.Contains("kỹ thuật");

            // 1. Quan tri danh muc
            mnuQuanTriDanhMuc.Enabled = laQuanLy || laBanHang;
            mnuMayTinh.Enabled = laQuanLy || laBanHang;
            mnuNhapSanPham.Enabled = laQuanLy || laBanHang;
            mnuNhaCungCap.Enabled = laQuanLy;
            mnuNhanVien.Enabled = laQuanLy;

            // 2. Ban hang & Khach hang
            mnuBanHang.Enabled = laQuanLy || laBanHang;
            mnuKhachHang.Enabled = laQuanLy || laBanHang;
            mnuDatHang.Enabled = laQuanLy || laBanHang;
            mnuQuanLyDonHang.Enabled = laQuanLy || laBanHang;

            // 3. Dich vu sau ban hang
            mnuSauBanHang.Enabled = laQuanLy || laBanHang || laKyThuat;
            mnuBaoHanh.Enabled = laQuanLy || laBanHang || laKyThuat;
            mnuSuaChua.Enabled = laQuanLy || laKyThuat;

            // 4. Ke toan & Bao cao
            mnuBaoCao.Enabled = laQuanLy;
            mnuThongKeQuyNam.Enabled = laQuanLy;

            // 5. Tai khoan & He thong
            mnuQuanLyTaiKhoan.Enabled = laQuanLy;
            mnuDoiMatKhau.Enabled = true;
            mnuDangXuat.Enabled = true;
        }

        private void OpenChildForm(Form child)
        {
            child.StartPosition = FormStartPosition.CenterScreen;
            child.ShowDialog();
        }

        private void mnuMayTinh_Click(object sender, EventArgs e) => OpenChildForm(new frmMayTinh());
        private void mnuNhapSanPham_Click(object sender, EventArgs e) => OpenChildForm(new frmNhapSanPham());
        private void mnuNhaCungCap_Click(object sender, EventArgs e) => OpenChildForm(new frmNhaCungCap());
        private void mnuNhanVien_Click(object sender, EventArgs e) => OpenChildForm(new frmNhanVien());
        private void mnuKhachHang_Click(object sender, EventArgs e) => OpenChildForm(new frmKhachHang());
        private void mnuDatHang_Click(object sender, EventArgs e) => OpenChildForm(new frmDatHang());
        private void mnuQuanLyDonHang_Click(object sender, EventArgs e) => OpenChildForm(new frmQuanLyDonHang());
        private void mnuBaoHanh_Click(object sender, EventArgs e) => OpenChildForm(new frmBaoHanh());
        private void mnuSuaChua_Click(object sender, EventArgs e) => OpenChildForm(new frmSuaChua());
        private void mnuThongKeQuyNam_Click(object sender, EventArgs e) => OpenChildForm(new frmBaoCao());
        private void mnuQuanLyTaiKhoan_Click(object sender, EventArgs e) => OpenChildForm(new frmTaiKhoan());
        private void mnuDoiMatKhau_Click(object sender, EventArgs e) => OpenChildForm(new frmDoiMatKhau());

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            lblSubTitle.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            HienThiDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Application.Exit();
    }
}
