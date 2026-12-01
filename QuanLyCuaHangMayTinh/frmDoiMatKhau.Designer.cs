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
            this.lblTitle = new Label();
            this.lblTenDangNhap = new Label();
            this.lblMatKhauCu = new Label();
            this.lblMatKhauMoi = new Label();
            this.lblXacNhan = new Label();
            this.txtTenDangNhap = new TextBox();
            this.txtMatKhauCu = new TextBox();
            this.txtMatKhauMoi = new TextBox();
            this.txtXacNhan = new TextBox();
            this.btnCapNhat = new Button();
            this.btnThoat = new Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(150, 18);
            this.lblTitle.Text = "ĐỔI MẬT KHẨU";

            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.lblTenDangNhap.Location = new Point(35, 72);
            this.lblTenDangNhap.Text = "Tên đăng nhập";

            this.txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.txtTenDangNhap.Location = new Point(175, 69);
            this.txtTenDangNhap.ReadOnly = true;
            this.txtTenDangNhap.Size = new Size(230, 25);

            this.lblMatKhauCu.AutoSize = true;
            this.lblMatKhauCu.Font = new Font("Segoe UI", 10F);
            this.lblMatKhauCu.Location = new Point(35, 110);
            this.lblMatKhauCu.Text = "Mật khẩu cũ";

            this.txtMatKhauCu.Font = new Font("Segoe UI", 10F);
            this.txtMatKhauCu.Location = new Point(175, 107);
            this.txtMatKhauCu.Size = new Size(230, 25);
            this.txtMatKhauCu.UseSystemPasswordChar = true;

            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Font = new Font("Segoe UI", 10F);
            this.lblMatKhauMoi.Location = new Point(35, 148);
            this.lblMatKhauMoi.Text = "Mật khẩu mới";

            this.txtMatKhauMoi.Font = new Font("Segoe UI", 10F);
            this.txtMatKhauMoi.Location = new Point(175, 145);
            this.txtMatKhauMoi.Size = new Size(230, 25);
            this.txtMatKhauMoi.UseSystemPasswordChar = true;

            this.lblXacNhan.AutoSize = true;
            this.lblXacNhan.Font = new Font("Segoe UI", 10F);
            this.lblXacNhan.Location = new Point(35, 186);
            this.lblXacNhan.Text = "Nhập lại MK mới";

            this.txtXacNhan.Font = new Font("Segoe UI", 10F);
            this.txtXacNhan.Location = new Point(175, 183);
            this.txtXacNhan.Size = new Size(230, 25);
            this.txtXacNhan.UseSystemPasswordChar = true;

            this.btnCapNhat.Font = new Font("Segoe UI", 9.5F);
            this.btnCapNhat.Location = new Point(175, 228);
            this.btnCapNhat.Size = new Size(110, 32);
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.Click += new EventHandler(this.btnCapNhat_Click);

            this.btnThoat.Font = new Font("Segoe UI", 9.5F);
            this.btnThoat.Location = new Point(295, 228);
            this.btnThoat.Size = new Size(110, 32);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new EventHandler(this.btnThoat_Click);

            this.ClientSize = new Size(450, 285);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.txtXacNhan);
            this.Controls.Add(this.lblXacNhan);
            this.Controls.Add(this.txtMatKhauMoi);
            this.Controls.Add(this.lblMatKhauMoi);
            this.Controls.Add(this.txtMatKhauCu);
            this.Controls.Add(this.lblMatKhauCu);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lblTenDangNhap);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoiMatKhau";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "frmDoiMatKhau";
            this.Load += new EventHandler(this.frmDoiMatKhau_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
