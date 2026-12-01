namespace QuanLyCuaHangMayTinh
{
    public partial class frmQuanLyDonHang : Form
    {
        GiaoDich gd = new GiaoDich();
        string maGDChon = "";

        public frmQuanLyDonHang()
        {
            InitializeComponent();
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
