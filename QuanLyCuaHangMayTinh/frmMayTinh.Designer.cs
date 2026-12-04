namespace QuanLyCuaHangMayTinh
{
    partial class frmMayTinh
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaMT;
        private Label lblTenMT;
        private Label lblDonGia;
        private Label lblSoLuong;
        private Label lblNCC;
        private Label lblTimKiem;
        private TextBox txtMaMT;
        private TextBox txtTenMT;
        private TextBox txtDonGia;
        private TextBox txtSoLuong;
        private ComboBox cb_NhaCungCap;
        private Button btnCapNhatNCC;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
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
            lblMaMT = new Label();
            lblTenMT = new Label();
            lblDonGia = new Label();
            lblSoLuong = new Label();
            lblNCC = new Label();
            lblTimKiem = new Label();
            txtMaMT = new TextBox();
            txtTenMT = new TextBox();
            txtDonGia = new TextBox();
            txtSoLuong = new TextBox();
            cb_NhaCungCap = new ComboBox();
            btnCapNhatNCC = new Button();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnCapNhat = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(245, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(392, 37);
            lblTitle.TabIndex = 20;
            lblTitle.Text = "NHẬP THÔNG TIN MÁY TÍNH";
            // 
            // lblMaMT
            // 
            lblMaMT.AutoSize = true;
            lblMaMT.Font = new Font("Segoe UI", 10F);
            lblMaMT.Location = new Point(40, 76);
            lblMaMT.Name = "lblMaMT";
            lblMaMT.Size = new Size(88, 19);
            lblMaMT.TabIndex = 19;
            lblMaMT.Text = "Mã Máy tính";
            // 
            // lblTenMT
            // 
            lblTenMT.AutoSize = true;
            lblTenMT.Font = new Font("Segoe UI", 10F);
            lblTenMT.Location = new Point(40, 114);
            lblTenMT.Name = "lblTenMT";
            lblTenMT.Size = new Size(89, 19);
            lblTenMT.TabIndex = 17;
            lblTenMT.Text = "Tên Máy tính";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F);
            lblDonGia.Location = new Point(40, 152);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(57, 19);
            lblDonGia.TabIndex = 15;
            lblDonGia.Text = "Đơn giá";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(405, 76);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(63, 19);
            lblSoLuong.TabIndex = 13;
            lblSoLuong.Text = "Số lượng";
            // 
            // lblNCC
            // 
            lblNCC.AutoSize = true;
            lblNCC.Font = new Font("Segoe UI", 10F);
            lblNCC.Location = new Point(405, 114);
            lblNCC.Name = "lblNCC";
            lblNCC.Size = new Size(93, 19);
            lblNCC.TabIndex = 11;
            lblNCC.Text = "Nhà cung cấp";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 10F);
            lblTimKiem.Location = new Point(405, 152);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(53, 19);
            lblTimKiem.TabIndex = 8;
            lblTimKiem.Text = "Tra cứu";
            // 
            // txtMaMT
            // 
            txtMaMT.Font = new Font("Segoe UI", 10F);
            txtMaMT.Location = new Point(145, 73);
            txtMaMT.Name = "txtMaMT";
            txtMaMT.Size = new Size(210, 25);
            txtMaMT.TabIndex = 18;
            // 
            // txtTenMT
            // 
            txtTenMT.Font = new Font("Segoe UI", 10F);
            txtTenMT.Location = new Point(145, 111);
            txtTenMT.Name = "txtTenMT";
            txtTenMT.Size = new Size(210, 25);
            txtTenMT.TabIndex = 16;
            // 
            // txtDonGia
            // 
            txtDonGia.Font = new Font("Segoe UI", 10F);
            txtDonGia.Location = new Point(145, 149);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(210, 25);
            txtDonGia.TabIndex = 14;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Location = new Point(515, 73);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(185, 25);
            txtSoLuong.TabIndex = 12;
            // 
            // cb_NhaCungCap
            // 
            cb_NhaCungCap.Font = new Font("Segoe UI", 10F);
            cb_NhaCungCap.FormattingEnabled = true;
            cb_NhaCungCap.Location = new Point(515, 111);
            cb_NhaCungCap.Name = "cb_NhaCungCap";
            cb_NhaCungCap.Size = new Size(185, 25);
            cb_NhaCungCap.TabIndex = 10;
            // 
            // btnCapNhatNCC
            // 
            btnCapNhatNCC.Font = new Font("Segoe UI", 9.5F);
            btnCapNhatNCC.Location = new Point(712, 110);
            btnCapNhatNCC.Name = "btnCapNhatNCC";
            btnCapNhatNCC.Size = new Size(125, 27);
            btnCapNhatNCC.TabIndex = 9;
            btnCapNhatNCC.Text = "Cập nhật NCC";
            btnCapNhatNCC.Click += btnCapNhatNCC_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(515, 149);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(185, 25);
            txtTimKiem.TabIndex = 7;
            // 
            // btnTim
            // 
            btnTim.Font = new Font("Segoe UI", 9.5F);
            btnTim.Location = new Point(712, 148);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(125, 27);
            btnTim.TabIndex = 6;
            btnTim.Text = "Tìm kiếm";
            btnTim.Click += btnTim_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(145, 200);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(260, 200);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 32);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(375, 200);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 32);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(490, 200);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(115, 32);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(615, 200);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(105, 32);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(40, 250);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(797, 235);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmMayTinh
            // 
            ClientSize = new Size(880, 510);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(btnTim);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(btnCapNhatNCC);
            Controls.Add(cb_NhaCungCap);
            Controls.Add(lblNCC);
            Controls.Add(txtSoLuong);
            Controls.Add(lblSoLuong);
            Controls.Add(txtDonGia);
            Controls.Add(lblDonGia);
            Controls.Add(txtTenMT);
            Controls.Add(lblTenMT);
            Controls.Add(txtMaMT);
            Controls.Add(lblMaMT);
            Controls.Add(lblTitle);
            Name = "frmMayTinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin máy tính";
            Load += frmMayTinh_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
