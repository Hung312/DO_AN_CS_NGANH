using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmTaiKhoan : FlatWindow
    {
        TaiKhoan tk = new TaiKhoan();
        NhanVien nv = new NhanVien();
        bool isAdding = false;
        bool isLoadingCombo = false;
        bool isProgrammaticUsernameUpdate = false;
        bool userEditedUsername = false;
        string pendingNewMaNV = "";

        public frmTaiKhoan()
        {
            InitializeComponent();
            ApplyIcons();
            txtTenDangNhap.TextChanged += txtTenDangNhap_TextChanged;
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

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {
            if (isAdding && !isProgrammaticUsernameUpdate)
                userEditedUsername = true;
        }

        private void AutoFillTenDangNhap()
        {
            if (!isAdding || isLoadingCombo || userEditedUsername)
                return;

            string typedName = cb_NhanVien.Text.Trim();
            string generated = "";

            if (cb_NhanVien.SelectedItem is DataRowView row &&
                string.Equals(row["TenNV"]?.ToString()?.Trim(), typedName, StringComparison.OrdinalIgnoreCase))
            {
                string maNV = row["MaNV"].ToString();
                string tenNV = row["TenNV"].ToString();
                string chucVu = row["ChucVu"].ToString();
                generated = TaiKhoan.TaoTenDangNhap(tenNV, maNV, chucVu);
            }
            else if (!string.IsNullOrWhiteSpace(typedName))
            {
                if (string.IsNullOrWhiteSpace(pendingNewMaNV))
                    pendingNewMaNV = nv.taoMaMoi();
                generated = TaiKhoan.TaoTenDangNhap(typedName, pendingNewMaNV, "Nhân viên bán hàng");
            }

            isProgrammaticUsernameUpdate = true;
            txtTenDangNhap.Text = generated;
            isProgrammaticUsernameUpdate = false;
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

        private void cb_NhanVien_TextChanged(object sender, EventArgs e)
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
            userEditedUsername = false;
            pendingNewMaNV = nv.taoMaMoi();

            isLoadingCombo = true;
            cb_NhanVien.SelectedIndex = -1;
            cb_NhanVien.Text = "";
            isLoadingCombo = false;

            txtTenDangNhap.ReadOnly = false;
            txtTenDangNhap.BackColor = KUITheme.InputBackColor;
            isProgrammaticUsernameUpdate = true;
            txtTenDangNhap.Text = "";
            isProgrammaticUsernameUpdate = false;

            txtMatKhau.Text = "";
            chkHoatDong.Checked = true;
            cb_NhanVien.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string typedName = cb_NhanVien.Text.Trim();
                string user = txtTenDangNhap.Text.Trim();
                string pass = txtMatKhau.Text;
                bool hoatDong = chkHoatDong.Checked;

                if (typedName == "")
                {
                    MessageBox.Show("Vui lòng chọn hoặc nhập tên nhân viên!");
                    cb_NhanVien.Focus();
                    return;
                }

                if (user == "" || pass == "")
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                string maNV = "";
                string chucVu = "Nhân viên bán hàng";
                bool isNewEmployee = false;

                if (cb_NhanVien.SelectedItem is DataRowView selectedRow &&
                    string.Equals(selectedRow["TenNV"]?.ToString()?.Trim(), typedName, StringComparison.OrdinalIgnoreCase))
                {
                    maNV = selectedRow["MaNV"].ToString();
                    chucVu = selectedRow["ChucVu"].ToString();
                }
                else if (cb_NhanVien.DataSource is DataTable dtNV)
                {
                    DataRow existing = dtNV.Rows.Cast<DataRow>().FirstOrDefault(r =>
                        string.Equals(r["TenNV"]?.ToString()?.Trim(), typedName, StringComparison.OrdinalIgnoreCase));
                    if (existing != null)
                    {
                        maNV = existing["MaNV"].ToString();
                        chucVu = existing["ChucVu"].ToString();
                    }
                    else
                    {
                        maNV = string.IsNullOrWhiteSpace(pendingNewMaNV) ? nv.taoMaMoi() : pendingNewMaNV;
                        isNewEmployee = true;
                    }
                }

                bool laQuanLy = chucVu.Contains("Quản lý") || chucVu.Contains("Chủ cửa hàng");
                if (!laQuanLy && !user.EndsWith("@" + maNV, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(string.Format(
                        "Tài khoản nhân viên bán hàng/kỹ thuật phải có định dạng <tên>@{0}!", maNV));
                    return;
                }

                if (isAdding || !txtTenDangNhap.ReadOnly)
                {
                    if (isNewEmployee)
                        nv.addNhanVien(maNV, typedName, chucVu, "");
                    tk.addTaiKhoan(user, pass, hoatDong, maNV);
                }
                else
                {
                    tk.updateTaiKhoan(user, pass, hoatDong, maNV);
                }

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
                txtTenDangNhap.BackColor = KUITheme.ForeColor;
                isProgrammaticUsernameUpdate = true;
                txtTenDangNhap.Text = gridView.Rows[e.RowIndex].Cells["TenDangNhap"].Value.ToString();
                isProgrammaticUsernameUpdate = false;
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
