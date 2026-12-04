namespace QuanLyCuaHangMayTinh
{
    partial class frmSuaChua
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaSC;
        private Label lblThongTin;
        private Label lblChiPhi;
        private Label lblNgaySua;
        private Label lblMayTinh;
        private TextBox txtMaSC;
        private TextBox txtThongTin;
        private TextBox txtChiPhi;
        private DateTimePicker dtpNgaySua;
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
            lblMaSC = new Label();
            lblThongTin = new Label();
            lblChiPhi = new Label();
            lblNgaySua = new Label();
            lblMayTinh = new Label();
            txtMaSC = new TextBox();
            txtThongTin = new TextBox();
            txtChiPhi = new TextBox();
            dtpNgaySua = new DateTimePicker();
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
            lblTitle.Location = new Point(210, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(356, 32);
            lblTitle.TabIndex = 16;
            lblTitle.Text = "QUẢN LÝ DỊCH VỤ SỬA CHỮA";
            // 
            // lblMaSC
            // 
            lblMaSC.AutoSize = true;
            lblMaSC.Font = new Font("Segoe UI", 10F);
            lblMaSC.Location = new Point(40, 76);
            lblMaSC.Name = "lblMaSC";
            lblMaSC.Size = new Size(88, 19);
            lblMaSC.TabIndex = 15;
            lblMaSC.Text = "Mã Sửa chữa";
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 10F);
            lblThongTin.Location = new Point(40, 114);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(68, 19);
            lblThongTin.TabIndex = 13;
            lblThongTin.Text = "Thông tin";
            // 
            // lblChiPhi
            // 
            lblChiPhi.AutoSize = true;
            lblChiPhi.Font = new Font("Segoe UI", 10F);
            lblChiPhi.Location = new Point(40, 152);
            lblChiPhi.Name = "lblChiPhi";
            lblChiPhi.Size = new Size(52, 19);
            lblChiPhi.TabIndex = 11;
            lblChiPhi.Text = "Chi phí";
            // 
            // lblNgaySua
            // 
            lblNgaySua.AutoSize = true;
            lblNgaySua.Font = new Font("Segoe UI", 10F);
            lblNgaySua.Location = new Point(405, 76);
            lblNgaySua.Name = "lblNgaySua";
            lblNgaySua.Size = new Size(66, 19);
            lblNgaySua.TabIndex = 9;
            lblNgaySua.Text = "Ngày sửa";
            // 
            // lblMayTinh
            // 
            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(405, 114);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Size = new Size(64, 19);
            lblMayTinh.TabIndex = 7;
            lblMayTinh.Text = "Máy tính";
            // 
            // txtMaSC
            // 
            txtMaSC.Font = new Font("Segoe UI", 10F);
            txtMaSC.Location = new Point(145, 73);
            txtMaSC.Name = "txtMaSC";
            txtMaSC.Size = new Size(215, 25);
            txtMaSC.TabIndex = 14;
            // 
            // txtThongTin
            // 
            txtThongTin.Font = new Font("Segoe UI", 10F);
            txtThongTin.Location = new Point(145, 111);
            txtThongTin.Name = "txtThongTin";
            txtThongTin.Size = new Size(215, 25);
            txtThongTin.TabIndex = 12;
            // 
            // txtChiPhi
            // 
            txtChiPhi.Font = new Font("Segoe UI", 10F);
            txtChiPhi.Location = new Point(145, 149);
            txtChiPhi.Name = "txtChiPhi";
            txtChiPhi.Size = new Size(215, 25);
            txtChiPhi.TabIndex = 10;
            // 
            // dtpNgaySua
            // 
            dtpNgaySua.Font = new Font("Segoe UI", 10F);
            dtpNgaySua.Format = DateTimePickerFormat.Short;
            dtpNgaySua.Location = new Point(500, 73);
            dtpNgaySua.Name = "dtpNgaySua";
            dtpNgaySua.Size = new Size(235, 25);
            dtpNgaySua.TabIndex = 8;
            // 
            // cb_MayTinh
            // 
            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(500, 111);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(235, 25);
            cb_MayTinh.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F);
            btnThem.Location = new Point(110, 195);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 32);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(225, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 32);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(340, 195);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 32);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(455, 195);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(115, 32);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(580, 195);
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
            gridView.Location = new Point(40, 245);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(695, 225);
            gridView.TabIndex = 0;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmSuaChua
            // 
            ClientSize = new Size(780, 495);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cb_MayTinh);
            Controls.Add(lblMayTinh);
            Controls.Add(dtpNgaySua);
            Controls.Add(lblNgaySua);
            Controls.Add(txtChiPhi);
            Controls.Add(lblChiPhi);
            Controls.Add(txtThongTin);
            Controls.Add(lblThongTin);
            Controls.Add(txtMaSC);
            Controls.Add(lblMaSC);
            Controls.Add(lblTitle);
            Name = "frmSuaChua";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dịch vụ sửa chữa";
            Load += frmSuaChua_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
