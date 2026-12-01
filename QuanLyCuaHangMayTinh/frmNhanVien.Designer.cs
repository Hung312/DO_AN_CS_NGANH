namespace QuanLyCuaHangMayTinh
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNV;
        private Label lblTenNV;
        private Label lblChucVu;
        private Label lblSDT;
        private TextBox txtMaNV;
        private TextBox txtTenNV;
        private ComboBox cb_ChucVu;
        private TextBox txtSDT;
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
            lblMaNV = new Label();
            lblTenNV = new Label();
            lblChucVu = new Label();
            lblSDT = new Label();
            txtMaNV = new TextBox();
            txtTenNV = new TextBox();
            cb_ChucVu = new ComboBox();
            txtSDT = new TextBox();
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
            lblTitle.Location = new Point(195, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 32);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "FORM NHÂN VIÊN";
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Font = new Font("Segoe UI", 10F);
            lblMaNV.Location = new Point(35, 76);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(95, 19);
            lblMaNV.TabIndex = 13;
            lblMaNV.Text = "Mã Nhân viên";
            // 
            // lblTenNV
            // 
            lblTenNV.AutoSize = true;
            lblTenNV.Font = new Font("Segoe UI", 10F);
            lblTenNV.Location = new Point(35, 114);
            lblTenNV.Name = "lblTenNV";
            lblTenNV.Size = new Size(96, 19);
            lblTenNV.TabIndex = 11;
            lblTenNV.Text = "Tên Nhân viên";
            // 
            // lblChucVu
            // 
            lblChucVu.AutoSize = true;
            lblChucVu.Font = new Font("Segoe UI", 10F);
            lblChucVu.Location = new Point(35, 152);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Size = new Size(59, 19);
            lblChucVu.TabIndex = 9;
            lblChucVu.Text = "Chức vụ";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 10F);
            lblSDT.Location = new Point(35, 190);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(72, 19);
            lblSDT.TabIndex = 7;
            lblSDT.Text = "Điện thoại";
            // 
            // txtMaNV
            // 
            txtMaNV.Font = new Font("Segoe UI", 10F);
            txtMaNV.Location = new Point(165, 73);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(250, 25);
            txtMaNV.TabIndex = 12;
            // 
            // txtTenNV
            // 
            txtTenNV.Font = new Font("Segoe UI", 10F);
            txtTenNV.Location = new Point(165, 111);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(250, 25);
            txtTenNV.TabIndex = 10;
            // 
            // cb_ChucVu
            // 
            cb_ChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_ChucVu.Font = new Font("Segoe UI", 10F);
            cb_ChucVu.Items.AddRange(new object[] { "Quản lý", "Nhân viên bán hàng", "Nhân viên kỹ thuật" });
            cb_ChucVu.Location = new Point(165, 149);
            cb_ChucVu.Name = "cb_ChucVu";
            cb_ChucVu.Size = new Size(250, 25);
            cb_ChucVu.TabIndex = 8;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(165, 187);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(250, 25);
            txtSDT.TabIndex = 6;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Font = new Font("Segoe UI", 9.5F);
            btnLoadGrid.Location = new Point(455, 65);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(115, 30);
            btnLoadGrid.TabIndex = 5;
            btnLoadGrid.Text = "Load to Grid";
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(455, 101);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(115, 30);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 9.5F);
            btnLuu.Location = new Point(455, 137);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(115, 30);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(455, 173);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 30);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(455, 209);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(115, 30);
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
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(565, 200);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhanVien
            // 
            ClientSize = new Size(635, 480);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(btnLoadGrid);
            Controls.Add(txtSDT);
            Controls.Add(lblSDT);
            Controls.Add(cb_ChucVu);
            Controls.Add(lblChucVu);
            Controls.Add(txtTenNV);
            Controls.Add(lblTenNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblMaNV);
            Controls.Add(lblTitle);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin Nhân viên";
            Load += frmNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
