using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmKhachHang : FlatWindow
    {
        KhachHang kh = new KhachHang();
        bool isAdding = false;
        bool isLoadingTinh = false;

        public frmKhachHang()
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

        private void LoadTinhThanhPho()
        {
            isLoadingTinh = true;
            DataTable dtTinh = kh.getDSTinhThanhPho();
            cb_TinhTP.DataSource = dtTinh;
            cb_TinhTP.ValueMember = "MaTinh";
            cb_TinhTP.DisplayMember = "TenTinh";
            isLoadingTinh = false;

            if (cb_TinhTP.SelectedValue != null)
            {
                LoadPhuongHuyen(cb_TinhTP.SelectedValue.ToString());
            }
        }

        private void LoadPhuongHuyen(string maTinh)
        {
            DataTable dtPH = kh.getDSPhuongHuyen(maTinh);
            cb_PhuongHuyen.DataSource = dtPH;
            cb_PhuongHuyen.ValueMember = "MaPhuongHuyen";
            cb_PhuongHuyen.DisplayMember = "TenPhuongHuyen";
        }

        private void LoadGrid()
        {
            DataTable dt = kh.getDSKhachHang();
            gridView.DataSource = dt;
            if (gridView.Columns.Contains("MaPhuongHuyen"))
                gridView.Columns["MaPhuongHuyen"].Visible = false;
            if (gridView.Columns.Contains("MaTinh"))
                gridView.Columns["MaTinh"].Visible = false;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadTinhThanhPho();
            LoadGrid();
            btnThem_Click(sender, e);
        }

        private void cb_TinhTP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingTinh || cb_TinhTP.SelectedValue == null)
                return;
            if (cb_TinhTP.SelectedValue is DataRowView)
                return;
            LoadPhuongHuyen(cb_TinhTP.SelectedValue.ToString());
        }

        private void btnLoadGrid_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txtMaKH.ReadOnly = true;
            txtMaKH.Text = kh.taoMaMoi();
            txtHoTenKH.Text = "";
            txtSDT.Text = "";
            txtDiaChiCuThe.Text = "";
            if (cb_TinhTP.Items.Count > 0)
                cb_TinhTP.SelectedIndex = 0;
            txtHoTenKH.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaKH.Text.Trim();
                string ten = txtHoTenKH.Text.Trim();
                string sdt = txtSDT.Text.Trim();
                string dcCuThe = txtDiaChiCuThe.Text.Trim();
                string maPH = cb_PhuongHuyen.SelectedValue?.ToString() ?? "";

                if (ma == "" || ten == "" || sdt == "" || dcCuThe == "" || maPH == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng và địa chỉ!");
                    return;
                }

                if (isAdding)
                    kh.addKhachHang(ma, ten, sdt, dcCuThe, maPH);
                else
                    kh.updateKhachHang(ma, ten, sdt, dcCuThe, maPH);

                LoadGrid();
                MessageBox.Show("Đã lưu dữ liệu thành công!");
                btnThem_Click(sender, e);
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
                string ma = txtMaKH.Text.Trim();
                if (ma == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    kh.deleteKhachHang(ma);
                    LoadGrid();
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
                txtMaKH.ReadOnly = true;
                txtMaKH.Text = gridView.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                txtHoTenKH.Text = gridView.Rows[e.RowIndex].Cells["HoTenKH"].Value.ToString();
                txtSDT.Text = gridView.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                txtDiaChiCuThe.Text = gridView.Rows[e.RowIndex].Cells["DiaChiCuThe"].Value.ToString();

                string maTinh = gridView.Rows[e.RowIndex].Cells["MaTinh"].Value.ToString();
                string maPH = gridView.Rows[e.RowIndex].Cells["MaPhuongHuyen"].Value.ToString();
                cb_TinhTP.SelectedValue = maTinh;
                LoadPhuongHuyen(maTinh);
                cb_PhuongHuyen.SelectedValue = maPH;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
