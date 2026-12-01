using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmKhachHang : Form
    {
        KhachHang kh = new KhachHang();
        bool isAdding = false;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void LoadGrid()
        {
            DataTable dt = kh.getDSKhachHang();
            gridView.DataSource = dt;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadGrid();
            btnThem_Click(sender, e);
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
            txtDiaChi.Text = "";
            txtHoTenKH.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaKH.Text.Trim();
                string ten = txtHoTenKH.Text.Trim();
                string sdt = txtSDT.Text.Trim();
                string dc = txtDiaChi.Text.Trim();
                if (ma == "" || ten == "" || sdt == "" || dc == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }

                if (isAdding)
                    kh.addKhachHang(ma, ten, sdt, dc);
                else
                    kh.updateKhachHang(ma, ten, sdt, dc);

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
                txtDiaChi.Text = gridView.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
