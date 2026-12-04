using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmMayTinh : FlatWindow
    {
        MayTinh ds = new MayTinh();
        NhaCungCap ncc = new NhaCungCap();

        public frmMayTinh()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnTim, "icon_action_search.png");
            IconHelper.SetButtonIcon(btnThem, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnXoa, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnSua, "icon_action_edit.png");
            IconHelper.SetButtonIcon(btnCapNhat, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void LoadComboBoxNCC()
        {
            DataTable dtNCC = ncc.getDSNhaCungCap();
            this.cb_NhaCungCap.DataSource = dtNCC;
            this.cb_NhaCungCap.ValueMember = dtNCC.Columns[0].ColumnName;
            this.cb_NhaCungCap.DisplayMember = dtNCC.Columns[1].ColumnName;
        }

        private void LoadGrid()
        {
            DataTable dt = ds.getDSMayTinh();
            this.gridView.DataSource = dt;
        }

        private void frmMayTinh_Load(object sender, EventArgs e)
        {
            LoadGrid();
            LoadComboBoxNCC();
            bool laQuanLy = UserSession.ChucVu.Contains("Quản lý") || UserSession.ChucVu.Contains("Chủ cửa hàng");
            btnCapNhatNCC.Enabled = laQuanLy;
            btnThem_Click(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            this.txtMaMT.ReadOnly = true;
            this.txtMaMT.Text = ds.taoMaMoi();
            this.txtTenMT.Text = "";
            this.txtDonGia.Text = "0";
            this.txtSoLuong.Text = "0";
            if (this.cb_NhaCungCap.Items.Count > 0)
                this.cb_NhaCungCap.SelectedIndex = 0;
            this.txtTenMT.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string maMT = this.txtMaMT.Text.Trim();
                string tenMT = this.txtTenMT.Text.Trim();
                float donGia = float.Parse(this.txtDonGia.Text.Trim());
                int solg = int.Parse(this.txtSoLuong.Text.Trim());
                string maNCC = this.cb_NhaCungCap.SelectedValue.ToString().Trim();

                ds.addMayTinh(maMT, tenMT, donGia, solg, maNCC);
                LoadGrid();
                MessageBox.Show("Đã thêm máy tính mới!");
                btnThem_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maMT = this.txtMaMT.Text.Trim();
                string tenMT = this.txtTenMT.Text.Trim();
                float donGia = float.Parse(this.txtDonGia.Text.Trim());
                int solg = int.Parse(this.txtSoLuong.Text.Trim());
                string maNCC = this.cb_NhaCungCap.SelectedValue.ToString().Trim();

                ds.updateMayTinh(maMT, tenMT, donGia, solg, maNCC);
                LoadGrid();
                MessageBox.Show("Đã cập nhật thông tin máy tính!");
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
                string maMT = this.txtMaMT.Text.Trim();
                if (maMT == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + maMT + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ds.deleteMayTinh(maMT);
                    LoadGrid();
                    btnThem_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string kw = txtTimKiem.Text.Trim();
            if (kw == "")
                LoadGrid();
            else
                this.gridView.DataSource = ds.timKiemMayTinh(kw);
        }

        private void btnCapNhatNCC_Click(object sender, EventArgs e)
        {
            frmNhaCungCap f = new frmNhaCungCap();
            f.ShowDialog();
            LoadComboBoxNCC();
        }

        private void gridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.txtMaMT.ReadOnly = true;
                this.txtMaMT.Text = gridView.Rows[e.RowIndex].Cells["MaMT"].Value.ToString();
                this.txtTenMT.Text = gridView.Rows[e.RowIndex].Cells["TenMT"].Value.ToString();
                this.txtDonGia.Text = gridView.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
                this.txtSoLuong.Text = gridView.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString();
                this.cb_NhaCungCap.SelectedValue = gridView.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
