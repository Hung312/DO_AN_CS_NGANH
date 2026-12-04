namespace QuanLyCuaHangMayTinh
{
    partial class frmNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNCC;
        private Label lblTenNCC;
        private TextBox txtMaNCC;
        private TextBox txtTenNCC;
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
            lblMaNCC = new Label();
            lblTenNCC = new Label();
            txtMaNCC = new TextBox();
            txtTenNCC = new TextBox();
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
            lblTitle.Location = new Point(165, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 32);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "FORM NHÀ CUNG CẤP";
            // 
            // lblMaNCC
            // 
            lblMaNCC.AutoSize = true;
            lblMaNCC.Font = new Font("Segoe UI", 10F);
            lblMaNCC.Location = new Point(35, 76);
            lblMaNCC.Name = "lblMaNCC";
            lblMaNCC.Size = new Size(117, 19);
            lblMaNCC.TabIndex = 9;
            lblMaNCC.Text = "Mã Nhà cung cấp";
            // 
            // lblTenNCC
            // 
            lblTenNCC.AutoSize = true;
            lblTenNCC.Font = new Font("Segoe UI", 10F);
            lblTenNCC.Location = new Point(35, 116);
            lblTenNCC.Name = "lblTenNCC";
            lblTenNCC.Size = new Size(118, 19);
            lblTenNCC.TabIndex = 7;
            lblTenNCC.Text = "Tên Nhà cung cấp";
            // 
            // txtMaNCC
            // 
            txtMaNCC.Font = new Font("Segoe UI", 10F);
            txtMaNCC.Location = new Point(165, 73);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(250, 25);
            txtMaNCC.TabIndex = 8;
            // 
            // txtTenNCC
            // 
            txtTenNCC.Font = new Font("Segoe UI", 10F);
            txtTenNCC.Location = new Point(165, 113);
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(250, 25);
            txtTenNCC.TabIndex = 6;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Font = new Font("Segoe UI", 9.5F);
            btnLoadGrid.Location = new Point(455, 65);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(132, 30);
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
            gridView.Size = new Size(535, 185);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhaCungCap
            // 
            ClientSize = new Size(610, 465);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(btnLoadGrid);
            Controls.Add(txtTenNCC);
            Controls.Add(lblTenNCC);
            Controls.Add(txtMaNCC);
            Controls.Add(lblMaNCC);
            Controls.Add(lblTitle);
            Name = "frmNhaCungCap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin nhà cung cấp";
            Load += frmNhaCungCap_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
