namespace QuanLyCuaHangMayTinh
{
    public partial class frmQuanLyDonHang : FlatWindow
    {
        GiaoDich gd = new GiaoDich();
        string maGDChon = "";

        public frmQuanLyDonHang()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnCapNhatTrangThai, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnSuaDon, "icon_action_edit.png");
            IconHelper.SetButtonIcon(btnXoaDon, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnTaiLai, "icon_action_load.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void LoadDonHang()
        {
            gridDonHang.DataSource = gd.getDSGiaoDich(cb_LocTrangThai.Text);
        }

        private void frmQuanLyDonHang_Load(object sender, EventArgs e)
        {
            cb_LocTrangThai.SelectedIndex = 0;
            cb_TrangThaiMoi.SelectedIndex = 1;
            LoadDonHang();
        }

        private void cb_LocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void gridDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                maGDChon = gridDonHang.Rows[e.RowIndex].Cells["MaGiaoDich"].Value.ToString();
                cb_TrangThaiMoi.Text = gridDonHang.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();
                gridChiTiet.DataSource = gd.getChiTietGiaoDich(maGDChon);
            }
        }

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            try
            {
                if (maGDChon == "")
                {
                    MessageBox.Show("Vui lòng chọn một giao dịch!");
                    return;
                }
                gd.updateTrangThai(maGDChon, cb_TrangThaiMoi.Text);
                LoadDonHang();
                MessageBox.Show("Đã cập nhật trạng thái đơn " + maGDChon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSuaDon_Click(object sender, EventArgs e)
        {
            if (maGDChon == "")
            {
                MessageBox.Show("Vui lòng chọn một giao dịch để sửa!");
                return;
            }
            using (frmDatHang f = new frmDatHang(maGDChon))
            {
                f.ShowDialog();
            }
            LoadDonHang();
            if (!string.IsNullOrEmpty(maGDChon))
                gridChiTiet.DataSource = gd.getChiTietGiaoDich(maGDChon);
        }

        private void btnXoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (maGDChon == "")
                {
                    MessageBox.Show("Vui lòng chọn một giao dịch để xóa!");
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa giao dịch " + maGDChon + " (tồn kho sẽ được hoàn lại)?",
                    "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gd.deleteGiaoDich(maGDChon);
                    maGDChon = "";
                    gridChiTiet.DataSource = null;
                    LoadDonHang();
                    MessageBox.Show("Đã xóa đơn hàng thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
