using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmDoiMatKhau : FlatWindow
    {
        TaiKhoan tk = new TaiKhoan();

        public frmDoiMatKhau()
        {
            InitializeComponent();
            IconHelper.SetButtonIcon(btnCapNhat, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Text = UserSession.TenDangNhap;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string mkCu = txtMatKhauCu.Text;
                string mkMoi = txtMatKhauMoi.Text;
                string xacNhan = txtXacNhan.Text;

                if (mkCu == "" || mkMoi == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!");
                    return;
                }
                if (mkMoi != xacNhan)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp!");
                    return;
                }

                DataTable dt = tk.dangNhap(UserSession.TenDangNhap, mkCu);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!");
                    return;
                }

                tk.doiMatKhau(UserSession.TenDangNhap, mkMoi);
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
