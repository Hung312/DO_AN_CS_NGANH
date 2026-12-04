namespace QuanLyCuaHangMayTinh
{
    public partial class frmMain : FlatWindow
    {
        private Button _btnQuickMayTinh;
        private Button _btnQuickDatHang;
        private Button _btnQuickDonHang;
        private Button _btnQuickBaoHanh;
        private Button _btnQuickSuaChua;
        private Button _btnQuickBaoCao;

        public frmMain()
        {
            InitializeComponent();
            ApplyMenuIcons();
            InitializeQuickAccessCards();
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

            SyncQuickActionPermissions();
        }

        private void InitializeQuickAccessCards()
        {
            var hostPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(24, 8, 24, 24)
            };

            var gridContainer = new Panel
            {
                Size = new Size(720, 210),
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent
            };

            var lblSection = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Text = "TRUY CẬP NHANH",
                Font = new Font(KUITheme.FontFamilyName, 9f, FontStyle.Bold),
                ForeColor = KUITheme.MutedFontColor,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };
            for (int c = 0; c < 3; c++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            for (int r = 0; r < 2; r++)
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            _btnQuickMayTinh = CreateQuickCard("Quản lý máy tính", "Danh mục & tồn kho", "icon_func_laptop.png", mnuMayTinh_Click);
            _btnQuickDatHang = CreateQuickCard("Đặt hàng", "Tạo đơn hàng mới", "icon_func_order.png", mnuDatHang_Click);
            _btnQuickDonHang = CreateQuickCard("Thanh toán & Giao hàng", "Xử lý đơn & CSKH", "icon_func_payment.png", mnuQuanLyDonHang_Click);
            _btnQuickBaoHanh = CreateQuickCard("Bảo hành", "Tra cứu & quản lý", "icon_func_warranty.png", mnuBaoHanh_Click);
            _btnQuickSuaChua = CreateQuickCard("Sửa chữa", "Tiếp nhận & kỹ thuật", "icon_func_repair.png", mnuSuaChua_Click);
            _btnQuickBaoCao = CreateQuickCard("Báo cáo Quý / Năm", "Thống kê doanh thu", "icon_func_statistics.png", mnuThongKeQuyNam_Click);

            grid.Controls.Add(_btnQuickMayTinh, 0, 0);
            grid.Controls.Add(_btnQuickDatHang, 1, 0);
            grid.Controls.Add(_btnQuickDonHang, 2, 0);
            grid.Controls.Add(_btnQuickBaoHanh, 0, 1);
            grid.Controls.Add(_btnQuickSuaChua, 1, 1);
            grid.Controls.Add(_btnQuickBaoCao, 2, 1);

            gridContainer.Controls.Add(grid);
            gridContainer.Controls.Add(lblSection);

            void CenterGrid()
            {
                gridContainer.Location = new Point(
                    Math.Max(0, (hostPanel.ClientSize.Width - gridContainer.Width) / 2),
                    Math.Max(0, (hostPanel.ClientSize.Height - gridContainer.Height) / 3));
            }
            hostPanel.Resize += (_, _) => CenterGrid();
            CenterGrid();

            hostPanel.Controls.Add(gridContainer);
            Controls.Add(hostPanel);
            hostPanel.BringToFront();

            SetQuickActionsEnabled(false);
        }

        private static Button CreateQuickCard(string title, string subtitle, string iconFile, EventHandler onClick)
        {
            var btn = new Button
            {
                Tag = "KUI_SKIP",
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                FlatStyle = FlatStyle.Flat,
                BackColor = KUITheme.ForeColor,
                ForeColor = KUITheme.FontColor,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Font = new Font(KUITheme.FontFamilyName, 9.5f, FontStyle.Bold),
                Text = $"{title}\r\n{subtitle}",
                TextAlign = ContentAlignment.MiddleLeft,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(14, 6, 10, 6)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = KUITheme.BorderColor;
            btn.FlatAppearance.MouseOverBackColor = KUITheme.SurfaceHoverColor;
            btn.FlatAppearance.MouseDownBackColor = KUITheme.BorderColor;

            var icon = IconHelper.LoadIcon(iconFile, 24);
            if (icon != null)
            {
                btn.Image = icon;
            }

            btn.Click += onClick;
            return btn;
        }

        private void SyncQuickActionPermissions()
        {
            if (_btnQuickMayTinh != null) _btnQuickMayTinh.Enabled = mnuMayTinh.Enabled;
            if (_btnQuickDatHang != null) _btnQuickDatHang.Enabled = mnuDatHang.Enabled;
            if (_btnQuickDonHang != null) _btnQuickDonHang.Enabled = mnuQuanLyDonHang.Enabled;
            if (_btnQuickBaoHanh != null) _btnQuickBaoHanh.Enabled = mnuBaoHanh.Enabled;
            if (_btnQuickSuaChua != null) _btnQuickSuaChua.Enabled = mnuSuaChua.Enabled;
            if (_btnQuickBaoCao != null) _btnQuickBaoCao.Enabled = mnuThongKeQuyNam.Enabled;
        }

        private void SetQuickActionsEnabled(bool enabled)
        {
            if (_btnQuickMayTinh != null) _btnQuickMayTinh.Enabled = enabled;
            if (_btnQuickDatHang != null) _btnQuickDatHang.Enabled = enabled;
            if (_btnQuickDonHang != null) _btnQuickDonHang.Enabled = enabled;
            if (_btnQuickBaoHanh != null) _btnQuickBaoHanh.Enabled = enabled;
            if (_btnQuickSuaChua != null) _btnQuickSuaChua.Enabled = enabled;
            if (_btnQuickBaoCao != null) _btnQuickBaoCao.Enabled = enabled;
        }

        private void OpenChildForm(Form child)
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm.GetType() == child.GetType() && !openForm.IsDisposed)
                {
                    child.Dispose();
                    if (openForm.WindowState == FormWindowState.Minimized)
                        openForm.WindowState = FormWindowState.Normal;
                    openForm.BringToFront();
                    openForm.Activate();
                    return;
                }
            }

            child.StartPosition = FormStartPosition.CenterScreen;
            child.ShowInTaskbar = true;
            child.Show();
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
            foreach (Form openForm in Application.OpenForms.Cast<Form>().ToList())
            {
                if (openForm != this && !openForm.IsDisposed)
                    openForm.Close();
            }

            UserSession.Clear();
            SetQuickActionsEnabled(false);
            lblSubTitle.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            HienThiDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Application.Exit();
    }
}
