using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmNhaCungCap : Form
    {
        NhaCungCap ncc = new NhaCungCap();
        bool isAdding = false;

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        private void LoadGrid()
        {
            DataTable dt = ncc.getDSNhaCungCap();
            gridView.DataSource = dt;
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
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
            txtMaNCC.ReadOnly = true;
            txtMaNCC.Text = ncc.taoMaMoi();
            txtTenNCC.Text = "";
            txtTenNCC.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNCC.Text.Trim();
                string ten = txtTenNCC.Text.Trim();
                if (ma == "" || ten == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Mã NCC và Tên NCC!");
                    return;
                }

                if (isAdding)
                    ncc.addNhaCungCap(ma, ten);
                else
                    ncc.updateNhaCungCap(ma, ten);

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
                string ma = txtMaNCC.Text.Trim();
                if (ma == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ncc.deleteNhaCungCap(ma);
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
                txtMaNCC.ReadOnly = true;
                txtMaNCC.Text = gridView.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                txtTenNCC.Text = gridView.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
