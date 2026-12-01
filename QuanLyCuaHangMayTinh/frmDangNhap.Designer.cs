namespace QuanLyCuaHangMayTinh
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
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
            this.lblMatKhau = new Label();
            this.txtTenDangNhap = new TextBox();
            this.txtMatKhau = new TextBox();
            this.chkHienMatKhau = new CheckBox();
            this.btnDangNhap = new Button();
            this.btnThoat = new Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(105, 22);
            this.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.lblTenDangNhap.Location = new Point(35, 80);
            this.lblTenDangNhap.Text = "Tên đăng nhập";

            this.txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            this.txtTenDangNhap.Location = new Point(155, 77);
            this.txtTenDangNhap.Size = new Size(240, 25);

            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new Font("Segoe UI", 10F);
            this.lblMatKhau.Location = new Point(35, 120);
            this.lblMatKhau.Text = "Mật khẩu";

            this.txtMatKhau.Font = new Font("Segoe UI", 10F);
            this.txtMatKhau.Location = new Point(155, 117);
            this.txtMatKhau.Size = new Size(240, 25);
            this.txtMatKhau.UseSystemPasswordChar = true;

            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Font = new Font("Segoe UI", 9.5F);
            this.chkHienMatKhau.Location = new Point(155, 152);
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.CheckedChanged += new EventHandler(this.chkHienMatKhau_CheckedChanged);

            this.btnDangNhap.Font = new Font("Segoe UI", 10F);
            this.btnDangNhap.Location = new Point(155, 192);
            this.btnDangNhap.Size = new Size(115, 34);
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Click += new EventHandler(this.btnDangNhap_Click);

            this.btnThoat.DialogResult = DialogResult.Cancel;
            this.btnThoat.Font = new Font("Segoe UI", 10F);
            this.btnThoat.Location = new Point(280, 192);
            this.btnThoat.Size = new Size(115, 34);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new EventHandler(this.btnThoat_Click);

            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new Size(440, 255);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.chkHienMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lblTenDangNhap);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDangNhap";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "frmDangNhap";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
