namespace QuanLyCuaHangMayTinh
{
    partial class frmKhachHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaKH;
        private Label lblHoTenKH;
        private Label lblSDT;
        private Label lblTinhTP;
        private Label lblPhuongHuyen;
        private Label lblDiaChiCuThe;
        private TextBox txtMaKH;
        private TextBox txtHoTenKH;
        private TextBox txtSDT;
        private ComboBox cb_TinhTP;
        private ComboBox cb_PhuongHuyen;
        private TextBox txtDiaChiCuThe;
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
            lblMaKH = new Label();
            lblHoTenKH = new Label();
            lblSDT = new Label();
            lblTinhTP = new Label();
            lblPhuongHuyen = new Label();
            lblDiaChiCuThe = new Label();
            txtMaKH = new TextBox();
            txtHoTenKH = new TextBox();
            txtSDT = new TextBox();
            cb_TinhTP = new ComboBox();
            cb_PhuongHuyen = new ComboBox();
            txtDiaChiCuThe = new TextBox();
            btnLoadGrid = new Button();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(230, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "FORM KHÁCH HÀNG";

            lblMaKH.AutoSize = true;
            lblMaKH.Font = new Font("Segoe UI", 10F);
            lblMaKH.Location = new Point(35, 72);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Text = "Mã Khách hàng";

            lblHoTenKH.AutoSize = true;
            lblHoTenKH.Font = new Font("Segoe UI", 10F);
            lblHoTenKH.Location = new Point(35, 108);
            lblHoTenKH.Name = "lblHoTenKH";
            lblHoTenKH.Text = "Tên khách hàng";

            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 10F);
            lblSDT.Location = new Point(35, 144);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "Điện thoại";

            lblTinhTP.AutoSize = true;
            lblTinhTP.Font = new Font("Segoe UI", 10F);
            lblTinhTP.Location = new Point(35, 180);
            lblTinhTP.Name = "lblTinhTP";
            lblTinhTP.Text = "Tỉnh / Thành phố";

            lblPhuongHuyen.AutoSize = true;
            lblPhuongHuyen.Font = new Font("Segoe UI", 10F);
            lblPhuongHuyen.Location = new Point(35, 216);
            lblPhuongHuyen.Name = "lblPhuongHuyen";
            lblPhuongHuyen.Text = "Phường / Huyện";

            lblDiaChiCuThe.AutoSize = true;
            lblDiaChiCuThe.Font = new Font("Segoe UI", 10F);
            lblDiaChiCuThe.Location = new Point(35, 252);
            lblDiaChiCuThe.Name = "lblDiaChiCuThe";
            lblDiaChiCuThe.Text = "Địa chỉ cụ thể";

            txtMaKH.Font = new Font("Segoe UI", 10F);
            txtMaKH.Location = new Point(175, 69);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(300, 25);

            txtHoTenKH.Font = new Font("Segoe UI", 10F);
            txtHoTenKH.Location = new Point(175, 105);
            txtHoTenKH.Name = "txtHoTenKH";
            txtHoTenKH.Size = new Size(300, 25);

            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(175, 141);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(300, 25);

            cb_TinhTP.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TinhTP.Font = new Font("Segoe UI", 10F);
            cb_TinhTP.Location = new Point(175, 177);
            cb_TinhTP.Name = "cb_TinhTP";
            cb_TinhTP.Size = new Size(300, 25);
            cb_TinhTP.SelectedIndexChanged += cb_TinhTP_SelectedIndexChanged;

            cb_PhuongHuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_PhuongHuyen.Font = new Font("Segoe UI", 10F);
            cb_PhuongHuyen.Location = new Point(175, 213);
            cb_PhuongHuyen.Name = "cb_PhuongHuyen";
            cb_PhuongHuyen.Size = new Size(300, 25);

            txtDiaChiCuThe.Font = new Font("Segoe UI", 10F);
            txtDiaChiCuThe.Location = new Point(175, 249);
            txtDiaChiCuThe.Name = "txtDiaChiCuThe";
            txtDiaChiCuThe.Size = new Size(300, 25);

            btnLoadGrid.Font = new Font("Segoe UI", 9.5F);
            btnLoadGrid.Location = new Point(515, 68);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(140, 32);
            btnLoadGrid.Text = "Load to Grid";
            btnLoadGrid.Click += btnLoadGrid_Click;

            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(515, 108);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(140, 32);
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;

            btnLuu.Font = new Font("Segoe UI", 9.5F);
            btnLuu.Location = new Point(515, 148);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(140, 32);
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;

            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(515, 188);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(140, 32);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;

            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(515, 228);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(140, 32);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;

            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 295);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(650, 215);
            gridView.CellClick += gridView_CellClick;

            ClientSize = new Size(720, 530);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(btnLoadGrid);
            Controls.Add(txtDiaChiCuThe);
            Controls.Add(lblDiaChiCuThe);
            Controls.Add(cb_PhuongHuyen);
            Controls.Add(lblPhuongHuyen);
            Controls.Add(cb_TinhTP);
            Controls.Add(lblTinhTP);
            Controls.Add(txtSDT);
            Controls.Add(lblSDT);
            Controls.Add(txtHoTenKH);
            Controls.Add(lblHoTenKH);
            Controls.Add(txtMaKH);
            Controls.Add(lblMaKH);
            Controls.Add(lblTitle);
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin Khách hàng";
            Load += frmKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
