namespace QuanLyCuaHangMayTinh
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuQuanTriDanhMuc;
        private ToolStripMenuItem mnuMayTinh;
        private ToolStripMenuItem mnuNhapSanPham;
        private ToolStripMenuItem mnuNhaCungCap;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuBanHang;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuDatHang;
        private ToolStripMenuItem mnuQuanLyDonHang;
        private ToolStripMenuItem mnuSauBanHang;
        private ToolStripMenuItem mnuBaoHanh;
        private ToolStripMenuItem mnuSuaChua;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKeQuyNam;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuanLyTaiKhoan;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private Label lblTitle;
        private Label lblSubTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuQuanTriDanhMuc = new ToolStripMenuItem();
            mnuMayTinh = new ToolStripMenuItem();
            mnuNhapSanPham = new ToolStripMenuItem();
            mnuNhaCungCap = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuBanHang = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuDatHang = new ToolStripMenuItem();
            mnuQuanLyDonHang = new ToolStripMenuItem();
            mnuSauBanHang = new ToolStripMenuItem();
            mnuBaoHanh = new ToolStripMenuItem();
            mnuSuaChua = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKeQuyNam = new ToolStripMenuItem();
            mnuHeThong = new ToolStripMenuItem();
            mnuQuanLyTaiKhoan = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTitle = new Label();
            lblSubTitle = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 10F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuQuanTriDanhMuc, mnuBanHang, mnuSauBanHang, mnuBaoCao, mnuHeThong });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(960, 27);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuQuanTriDanhMuc
            // 
            mnuQuanTriDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuMayTinh, mnuNhapSanPham, mnuNhaCungCap, mnuNhanVien });
            mnuQuanTriDanhMuc.Name = "mnuQuanTriDanhMuc";
            mnuQuanTriDanhMuc.Size = new Size(137, 23);
            mnuQuanTriDanhMuc.Text = "Quản trị danh mục";
            // 
            // mnuMayTinh
            // 
            mnuMayTinh.Name = "mnuMayTinh";
            mnuMayTinh.Size = new Size(252, 24);
            mnuMayTinh.Text = "Quản lý danh mục máy tính";
            mnuMayTinh.Click += mnuMayTinh_Click;
            // 
            // mnuNhapSanPham
            // 
            mnuNhapSanPham.Name = "mnuNhapSanPham";
            mnuNhapSanPham.Size = new Size(252, 24);
            mnuNhapSanPham.Text = "Biểu mẫu nhập sản phẩm";
            mnuNhapSanPham.Click += mnuNhapSanPham_Click;
            // 
            // mnuNhaCungCap
            // 
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.Size = new Size(252, 24);
            mnuNhaCungCap.Text = "Quản lý nhãn hiệu / NCC";
            mnuNhaCungCap.Click += mnuNhaCungCap_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(252, 24);
            mnuNhanVien.Text = "Quản lý nhân viên bán hàng";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuBanHang
            // 
            mnuBanHang.DropDownItems.AddRange(new ToolStripItem[] { mnuKhachHang, mnuDatHang, mnuQuanLyDonHang });
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.Size = new Size(170, 23);
            mnuBanHang.Text = "Bán hàng && Khách hàng";
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(269, 24);
            mnuKhachHang.Text = "Quản lý danh sách khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuDatHang
            // 
            mnuDatHang.Name = "mnuDatHang";
            mnuDatHang.Size = new Size(269, 24);
            mnuDatHang.Text = "Quản lý đặt hàng";
            mnuDatHang.Click += mnuDatHang_Click;
            // 
            // mnuQuanLyDonHang
            // 
            mnuQuanLyDonHang.Name = "mnuQuanLyDonHang";
            mnuQuanLyDonHang.Size = new Size(269, 24);
            mnuQuanLyDonHang.Text = "Thanh toán, giao hàng && CSKH";
            mnuQuanLyDonHang.Click += mnuQuanLyDonHang_Click;
            // 
            // mnuSauBanHang
            // 
            mnuSauBanHang.DropDownItems.AddRange(new ToolStripItem[] { mnuBaoHanh, mnuSuaChua });
            mnuSauBanHang.Name = "mnuSauBanHang";
            mnuSauBanHang.Size = new Size(154, 23);
            mnuSauBanHang.Text = "Dịch vụ sau bán hàng";
            // 
            // mnuBaoHanh
            // 
            mnuBaoHanh.Name = "mnuBaoHanh";
            mnuBaoHanh.Size = new Size(253, 24);
            mnuBaoHanh.Text = "Quản lý danh mục bảo hành";
            mnuBaoHanh.Click += mnuBaoHanh_Click;
            // 
            // mnuSuaChua
            // 
            mnuSuaChua.Name = "mnuSuaChua";
            mnuSuaChua.Size = new Size(253, 24);
            mnuSuaChua.Text = "Quản lý dịch vụ sửa chữa";
            mnuSuaChua.Click += mnuSuaChua_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeQuyNam });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(135, 23);
            mnuBaoCao.Text = "Kế toán && Báo cáo";
            // 
            // mnuThongKeQuyNam
            // 
            mnuThongKeQuyNam.Name = "mnuThongKeQuyNam";
            mnuThongKeQuyNam.Size = new Size(289, 24);
            mnuThongKeQuyNam.Text = "Báo cáo thống kê theo Quý / Năm";
            mnuThongKeQuyNam.Click += mnuThongKeQuyNam_Click;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyTaiKhoan, mnuDoiMatKhau, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(155, 23);
            mnuHeThong.Text = "Tài khoản && Hệ thống";
            // 
            // mnuQuanLyTaiKhoan
            // 
            mnuQuanLyTaiKhoan.Name = "mnuQuanLyTaiKhoan";
            mnuQuanLyTaiKhoan.Size = new Size(187, 24);
            mnuQuanLyTaiKhoan.Text = "Quản lý tài khoản";
            mnuQuanLyTaiKhoan.Click += mnuQuanLyTaiKhoan_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(187, 24);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(187, 24);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(187, 24);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 80, 0, 10);
            lblTitle.Size = new Size(960, 160);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ỨNG DỤNG QUẢN LÝ CỬA HÀNG BÁN MÁY TÍNH";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubTitle
            // 
            lblSubTitle.Dock = DockStyle.Top;
            lblSubTitle.Font = new Font("Segoe UI", 12F);
            lblSubTitle.Location = new Point(0, 187);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(960, 80);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Đồ án Cơ sở ngành - SV: Nguyễn Trường Hưng (MSSV: 110124070)\r\nVui lòng đăng nhập để sử dụng hệ thống";
            lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 560);
            Controls.Add(lblSubTitle);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng bán máy tính";
            WindowState = FormWindowState.Maximized;
            Shown += frmMain_Shown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
