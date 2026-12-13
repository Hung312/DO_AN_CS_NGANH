namespace QuanLyCuaHangMayTinh
{
    partial class frmDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblTenDangNhap;
        private Label lblMatKhauCu;
        private Label lblMatKhauMoi;
        private Label lblXacNhan;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhan;
        private Button btnCapNhat;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTenDangNhap = new Label();
            lblMatKhauCu = new Label();
            lblMatKhauMoi = new Label();
            lblXacNhan = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhan = new TextBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(150, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(176, 30);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "ĐỔI MẬT KHẨU";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 10F);
            lblTenDangNhap.Location = new Point(35, 72);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(100, 19);
            lblTenDangNhap.TabIndex = 9;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblMatKhauCu
            // 
            lblMatKhauCu.AutoSize = true;
            lblMatKhauCu.Font = new Font("Segoe UI", 10F);
            lblMatKhauCu.Location = new Point(35, 110);
            lblMatKhauCu.Name = "lblMatKhauCu";
            lblMatKhauCu.Size = new Size(86, 19);
            lblMatKhauCu.TabIndex = 7;
            lblMatKhauCu.Text = "Mật khẩu cũ";
            // 
            // lblMatKhauMoi
            // 
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Font = new Font("Segoe UI", 10F);
            lblMatKhauMoi.Location = new Point(35, 148);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Size = new Size(95, 19);
            lblMatKhauMoi.TabIndex = 5;
            lblMatKhauMoi.Text = "Mật khẩu mới";
            // 
            // lblXacNhan
            // 
            lblXacNhan.AutoSize = true;
            lblXacNhan.Font = new Font("Segoe UI", 10F);
            lblXacNhan.Location = new Point(35, 186);
            lblXacNhan.Name = "lblXacNhan";
            lblXacNhan.Size = new Size(111, 19);
            lblXacNhan.TabIndex = 3;
            lblXacNhan.Text = "Nhập lại MK mới";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Location = new Point(175, 69);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.Size = new Size(230, 25);
            txtTenDangNhap.TabIndex = 8;
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Font = new Font("Segoe UI", 10F);
            txtMatKhauCu.Location = new Point(175, 107);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(230, 25);
            txtMatKhauCu.TabIndex = 6;
            txtMatKhauCu.UseSystemPasswordChar = true;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Font = new Font("Segoe UI", 10F);
            txtMatKhauMoi.Location = new Point(175, 145);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(230, 25);
            txtMatKhauMoi.TabIndex = 4;
            txtMatKhauMoi.UseSystemPasswordChar = true;
            // 
            // txtXacNhan
            // 
            txtXacNhan.Font = new Font("Segoe UI", 10F);
            txtXacNhan.Location = new Point(175, 183);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.Size = new Size(230, 25);
            txtXacNhan.TabIndex = 2;
            txtXacNhan.UseSystemPasswordChar = true;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            btnCapNhat.Location = new Point(175, 228);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(110, 32);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9.5F);
            btnThoat.Location = new Point(295, 228);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(110, 32);
            btnThoat.TabIndex = 0;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDoiMatKhau
            // 
            ClientSize = new Size(450, 285);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(txtXacNhan);
            Controls.Add(lblXacNhan);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(lblMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(lblMatKhauCu);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDoiMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi mật khẩu";
            Load += frmDoiMatKhau_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
