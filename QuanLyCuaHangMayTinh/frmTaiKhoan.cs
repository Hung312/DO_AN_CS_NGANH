using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmTaiKhoan : Form
    {
        TaiKhoan tk = new TaiKhoan();
        NhanVien nv = new NhanVien();
        bool isAdding = false;
        bool isLoadingCombo = false;

        public frmTaiKhoan()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnLoadGrid, "icon_action_load.png");
            IconHelper.SetButtonIcon(btnThem, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnLuu, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnXoa, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void LoadData()
        {
            isLoadingCombo = true;
            DataTable dtNV = nv.getDSNhanVien();
            cb_NhanVien.DataSource = dtNV;
            cb_NhanVien.ValueMember = "MaNV";
            cb_NhanVien.DisplayMember = "TenNV";
            isLoadingCombo = false;

            gridView.DataSource = tk.getDSTaiKhoan();
        }

        private void AutoFillTenDangNhap()
        {
            if (!isAdding || isLoadingCombo || cb_NhanVien.SelectedItem is not DataRowView row)
                return;

            string maNV = row["MaNV"].ToString();
            string tenNV = row["TenNV"].ToString();
            string chucVu = row["ChucVu"].ToString();
            txtTenDangNhap.Text = TaiKhoan.TaoTenDangNhap(tenNV, maNV, chucVu);
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();
            btnThem_Click(sender, e);
        }

        private void cb_NhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoFillTenDangNhap();
        }

        private void btnLoadGrid_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txtTenDangNhap.ReadOnly = false;
            txtMatKhau.Text = "";
            chkHoatDong.Checked = true;
            AutoFillTenDangNhap();
            txtMatKhau.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtTenDangNhap.Text.Trim();
                string pass = txtMatKhau.Text;
                string maNV = cb_NhanVien.SelectedValue.ToString();
                bool hoatDong = chkHoatDong.Checked;

                if (user == "" || pass == "")
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                if (cb_NhanVien.SelectedItem is DataRowView row)
                {
                    string chucVu = row["ChucVu"].ToString();
                    bool laQuanLy = chucVu.Contains("Quản lý") || chucVu.Contains("Chủ cửa hàng");
                    if (!laQuanLy && !user.EndsWith("@" + maNV, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(string.Format(
                            "Tài khoản nhân viên bán hàng/kỹ thuật phải có định dạng <tên>@{0}!", maNV));
                        return;
                    }
                }

                if (isAdding || !txtTenDangNhap.ReadOnly)
                    tk.addTaiKhoan(user, pass, hoatDong, maNV);
                else
                    tk.updateTaiKhoan(user, pass, hoatDong, maNV);

                isAdding = false;
                LoadData();
                MessageBox.Show("Đã lưu tài khoản thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtTenDangNhap.Text.Trim();
                if (user == "") return;
                if (user == UserSession.TenDangNhap)
                {
                    MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!");
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản " + user + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    tk.deleteTaiKhoan(user);
                    LoadData();
                    btnThem_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void gridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                isAdding = false;
                txtTenDangNhap.ReadOnly = true;
                txtTenDangNhap.Text = gridView.Rows[e.RowIndex].Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = gridView.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
                chkHoatDong.Checked = Convert.ToBoolean(gridView.Rows[e.RowIndex].Cells["TrangThai"].Value);
                cb_NhanVien.SelectedValue = gridView.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
