namespace QuanLyCuaHangMayTinh
{
    partial class frmNhapSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMayTinh;
        private Label lblSoLuongNhap;
        private Label lblTonKho;
        private ComboBox cb_MayTinh;
        private TextBox txtSoLuongNhap;
        private Button btnNhapKho;
        private Button btnSua;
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
            lblMayTinh = new Label();
            lblSoLuongNhap = new Label();
            lblTonKho = new Label();
            cb_MayTinh = new ComboBox();
            txtSoLuongNhap = new TextBox();
            btnNhapKho = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(165, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BIỂU MẪU NHẬP SẢN PHẨM";

            lblMayTinh.AutoSize = true;
            lblMayTinh.Font = new Font("Segoe UI", 10F);
            lblMayTinh.Location = new Point(35, 78);
            lblMayTinh.Name = "lblMayTinh";
            lblMayTinh.Text = "Chọn máy tính";

            lblSoLuongNhap.AutoSize = true;
            lblSoLuongNhap.Font = new Font("Segoe UI", 10F);
            lblSoLuongNhap.Location = new Point(35, 118);
            lblSoLuongNhap.Name = "lblSoLuongNhap";
            lblSoLuongNhap.Text = "Số lượng nhập / sửa";

            lblTonKho.AutoSize = true;
            lblTonKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTonKho.Location = new Point(185, 152);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Text = "Tồn kho hiện tại: 0";

            cb_MayTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MayTinh.Font = new Font("Segoe UI", 10F);
            cb_MayTinh.Location = new Point(185, 75);
            cb_MayTinh.Name = "cb_MayTinh";
            cb_MayTinh.Size = new Size(275, 25);
            cb_MayTinh.SelectedIndexChanged += cb_MayTinh_SelectedIndexChanged;

            txtSoLuongNhap.Font = new Font("Segoe UI", 10F);
            txtSoLuongNhap.Location = new Point(185, 115);
            txtSoLuongNhap.Name = "txtSoLuongNhap";
            txtSoLuongNhap.Size = new Size(140, 25);
            txtSoLuongNhap.Text = "1";

            btnNhapKho.Font = new Font("Segoe UI", 9.5F);
            btnNhapKho.Location = new Point(485, 72);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Size = new Size(155, 32);
            btnNhapKho.Text = "Nhập thêm (+SL)";
            btnNhapKho.Click += btnNhapKho_Click;

            btnSua.Font = new Font("Segoe UI", 9.5F);
            btnSua.Location = new Point(485, 110);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(155, 32);
            btnSua.Text = "Sửa SL tồn";
            btnSua.Click += btnSua_Click;

            btnXoa.Font = new Font("Segoe UI", 9.5F);
            btnXoa.Location = new Point(485, 148);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(155, 32);
            btnXoa.Text = "Xóa bớt (-SL)";
            btnXoa.Click += btnXoa_Click;

            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(485, 186);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(155, 32);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;

            gridView.AllowUserToAddRows = false;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView.Location = new Point(35, 232);
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(605, 215);
            gridView.CellClick += gridView_CellClick;

            ClientSize = new Size(675, 470);
            Controls.Add(gridView);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnNhapKho);
            Controls.Add(lblTonKho);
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
