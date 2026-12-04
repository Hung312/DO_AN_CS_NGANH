using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmDangNhap : FlatWindow
    {
        TaiKhoan tk = new TaiKhoan();

        public frmDangNhap()
        {
            InitializeComponent();
            IconHelper.SetButtonIcon(btnDangNhap, "icon_action_login.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtTenDangNhap.Text.Trim();
                string pass = txtMatKhau.Text;
                if (user == "" || pass == "")
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                DataTable dt = tk.dangNhap(user, pass);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                bool trangThai = Convert.ToBoolean(dt.Rows[0]["TrangThai"]);
                if (!trangThai)
                {
                    MessageBox.Show("Tài khoản này đang bị khóa. Vui lòng liên hệ Quản lý!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UserSession.TenDangNhap = dt.Rows[0]["TenDangNhap"].ToString();
                UserSession.MaNV = dt.Rows[0]["MaNV"].ToString();
                UserSession.TenNV = dt.Rows[0]["TenNV"].ToString();
                UserSession.ChucVu = dt.Rows[0]["ChucVu"].ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đăng nhập: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
