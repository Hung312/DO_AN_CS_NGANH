namespace QuanLyCuaHangMayTinh
{
    partial class frmNhapSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMayTinh;
        private Label lblSoLuongNhap;
        private ComboBox cb_MayTinh;
        private TextBox txtSoLuongNhap;
        private Button btnNhapKho;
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
            lblMayTinh = new Label();
            lblSoLuongNhap = new Label();
            cb_MayTinh = new ComboBox();
            txtSoLuongNhap = new TextBox();
            btnNhapKho = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(150, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(343, 32);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "BIỂU MẪU NHẬP SẢN PHẨM";
            // 
            // lblMayTinh
            // 
            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(40, 80);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Size = new Size(100, 19);
            lblMayTinh.TabIndex = 6;
            lblMayTinh.Text = "Chọn máy tính";
            // 
            // lblSoLuongNhap
            // 
            lblSoLuongNhap.AutoSize = true;
            lblSoLuongNhap.Font = new Font("Segoe UI", 10F);
            lblSoLuongNhap.Location = new Point(40, 120);
            lblSoLuongNhap.Name = "lblSoLuongNhap";
            lblSoLuongNhap.Size = new Size(134, 19);
            lblSoLuongNhap.TabIndex = 4;
            lblSoLuongNhap.Text = "Số lượng nhập thêm";
            // 
            // cb_MayTinh
            // 
            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(185, 77);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(260, 25);
            cb_MayTinh.TabIndex = 5;
            // 
            // txtSoLuongNhap
            // 
            txtSoLuongNhap.Font = new Font("Segoe UI", 10F);
            txtSoLuongNhap.Location = new Point(185, 117);
            txtSoLuongNhap.Name = "txtSoLuongNhap";
            txtSoLuongNhap.Size = new Size(140, 25);
            txtSoLuongNhap.TabIndex = 3;
            txtSoLuongNhap.Text = "1";
            // 
            // btnNhapKho
            // 
            btnNhapKho.Font = new Font("Segoe UI", 9.5F);
            btnNhapKho.Location = new Point(475, 75);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Size = new Size(125, 32);
            btnNhapKho.TabIndex = 2;
            btnNhapKho.Text = "Nhập vào kho";
            btnNhapKho.Click += btnNhapKho_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(475, 115);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(125, 32);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(40, 175);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(560, 250);
            gridView.TabIndex = 0;
            // 
            // frmNhapSanPham
            // 
            ClientSize = new Size(640, 450);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnNhapKho);
            Controls.Add(txtSoLuongNhap);
            Controls.Add(lblSoLuongNhap);
            Controls.Add(cb_MayTinh);
            Controls.Add(lblMayTinh);
            Controls.Add(lblTitle);
            Name = "frmNhapSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập sản phẩm";
            Load += frmNhapSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
