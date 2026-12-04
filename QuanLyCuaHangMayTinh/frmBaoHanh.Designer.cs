namespace QuanLyCuaHangMayTinh
{
    partial class frmBaoHanh
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaBH;
        private Label lblHanBH;
        private Label lblPhanLoai;
        private Label lblMayTinh;
        private TextBox txtMaBH;
        private DateTimePicker dtpHanBH;
        private ComboBox cb_PhanLoai;
        private ComboBox cb_MayTinh;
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
            lblMaBH = new Label();
            lblHanBH = new Label();
            lblPhanLoai = new Label();
            lblMayTinh = new Label();
            txtMaBH = new TextBox();
            dtpHanBH = new DateTimePicker();
            cb_PhanLoai = new ComboBox();
            cb_MayTinh = new ComboBox();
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
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(215, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 32);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "NHẬP THÔNG TIN BẢO HÀNH";
            // 
            // lblMaBH
            // 
            lblMaBH.AutoSize = true;
            lblMaBH.Font = new Font("Segoe UI", 10F);
            lblMaBH.Location = new Point(40, 76);
            lblMaBH.Name = "lblMaBH";
            lblMaBH.Size = new Size(91, 19);
            lblMaBH.TabIndex = 13;
            lblMaBH.Text = "Mã Bảo hành";
            // 
            // lblHanBH
            // 
            lblHanBH.AutoSize = true;
            lblHanBH.Font = new Font("Segoe UI", 10F);
            lblHanBH.Location = new Point(40, 116);
            lblHanBH.Name = "lblHanBH";
            lblHanBH.Size = new Size(96, 19);
            lblHanBH.TabIndex = 11;
            lblHanBH.Text = "Hạn Bảo hành";
            // 
            // lblPhanLoai
            // 
            lblPhanLoai.AutoSize = true;
            lblPhanLoai.Font = new Font("Segoe UI", 10F);
            lblPhanLoai.Location = new Point(410, 76);
            lblPhanLoai.Name = "lblPhanLoai";
            lblPhanLoai.Size = new Size(65, 19);
            lblPhanLoai.TabIndex = 9;
            lblPhanLoai.Text = "Phân loại";
            // 
            // lblMayTinh
            // 
            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(410, 116);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Size = new Size(64, 19);
            lblMayTinh.TabIndex = 7;
            lblMayTinh.Text = "Máy tính";
            // 
            // txtMaBH
            // 
            txtMaBH.Font = new Font("Segoe UI", 10F);
            txtMaBH.Location = new Point(145, 73);
            txtMaBH.Name = "txtMaBH";
            txtMaBH.Size = new Size(210, 25);
            txtMaBH.TabIndex = 12;
            // 
            // dtpHanBH
            // 
            dtpHanBH.Font = new Font("Segoe UI", 10F);
            dtpHanBH.Format = DateTimePickerFormat.Short;
            dtpHanBH.Location = new Point(145, 113);
            dtpHanBH.Name = "dtpHanBH";
            dtpHanBH.Size = new Size(210, 25);
            dtpHanBH.TabIndex = 10;
            // 
            // cb_PhanLoai
            // 
            cb_PhanLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_PhanLoai.Font = new Font("Segoe UI", 10F);
            cb_PhanLoai.Items.AddRange(new object[] { "Theo Hãng", "Theo Cửa hàng" });
            cb_PhanLoai.Location = new Point(505, 73);
            cb_PhanLoai.Name = "cb_PhanLoai";
            cb_PhanLoai.Size = new Size(235, 25);
            cb_PhanLoai.TabIndex = 8;
            // 
            // cb_MayTinh
            // 
            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(505, 113);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(235, 25);
            cb_MayTinh.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(110, 165);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(225, 165);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 32);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(340, 165);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 32);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(455, 165);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(115, 32);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(580, 165);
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
            gridView.Location = new Point(40, 215);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(700, 225);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmBaoHanh
            // 
            ClientSize = new Size(785, 465);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cb_MayTinh);
            Controls.Add(lblMayTinh);
            Controls.Add(cb_PhanLoai);
            Controls.Add(lblPhanLoai);
            Controls.Add(dtpHanBH);
            Controls.Add(lblHanBH);
            Controls.Add(txtMaBH);
            Controls.Add(lblMaBH);
            Controls.Add(lblTitle);
            Name = "frmBaoHanh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin bảo hành";
            Load += frmBaoHanh_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
