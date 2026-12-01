namespace QuanLyCuaHangMayTinh
{
    partial class frmKhachHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaKH;
        private Label lblHoTenKH;
        private Label lblSDT;
        private Label lblDiaChi;
        private TextBox txtMaKH;
        private TextBox txtHoTenKH;
        private TextBox txtSDT;
        private TextBox txtDiaChi;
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
            lblDiaChi = new Label();
            txtMaKH = new TextBox();
            txtHoTenKH = new TextBox();
            txtSDT = new TextBox();
            txtDiaChi = new TextBox();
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
            lblTitle.Location = new Point(190, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(252, 32);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "FORM KHÁCH HÀNG";
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Font = new Font("Segoe UI", 10F);
            lblMaKH.Location = new Point(35, 76);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(105, 19);
            lblMaKH.TabIndex = 13;
            lblMaKH.Text = "Mã Khách hàng";
            // 
            // lblHoTenKH
            // 
            lblHoTenKH.AutoSize = true;
            lblHoTenKH.Font = new Font("Segoe UI", 10F);
            lblHoTenKH.Location = new Point(35, 114);
            lblHoTenKH.Name = "lblHoTenKH";
            lblHoTenKH.Size = new Size(105, 19);
            lblHoTenKH.TabIndex = 11;
            lblHoTenKH.Text = "Tên khách hàng";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 10F);
            lblSDT.Location = new Point(35, 152);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(72, 19);
            lblSDT.TabIndex = 9;
            lblSDT.Text = "Điện thoại";
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 10F);
            lblDiaChi.Location = new Point(35, 190);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(50, 19);
            lblDiaChi.TabIndex = 7;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // txtMaKH
            // 
            txtMaKH.Font = new Font("Segoe UI", 10F);
            txtMaKH.Location = new Point(165, 73);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(250, 25);
            txtMaKH.TabIndex = 12;
            // 
            // txtHoTenKH
            // 
            txtHoTenKH.Font = new Font("Segoe UI", 10F);
            txtHoTenKH.Location = new Point(165, 111);
            txtHoTenKH.Name = "txtHoTenKH";
            txtHoTenKH.Size = new Size(250, 25);
            txtHoTenKH.TabIndex = 10;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(165, 149);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(250, 25);
            txtSDT.TabIndex = 8;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(165, 187);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(250, 25);
            txtDiaChi.TabIndex = 6;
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
            // frmKhachHang
            // 
            ClientSize = new Size(635, 480);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(btnLoadGrid);
            Controls.Add(txtDiaChi);
            Controls.Add(lblDiaChi);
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
