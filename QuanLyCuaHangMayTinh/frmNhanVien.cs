using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmNhanVien : FlatWindow
    {
        NhanVien nv = new NhanVien();
        bool isAdding = false;

        public frmNhanVien()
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

        private void LoadGrid()
        {
            DataTable dt = nv.getDSNhanVien();
            gridView.DataSource = dt;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            cb_ChucVu.SelectedIndex = 1;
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
            txtMaNV.ReadOnly = true;
            txtMaNV.Text = nv.taoMaMoi();
            txtTenNV.Text = "";
            txtSDT.Text = "";
            cb_ChucVu.SelectedIndex = 1;
            txtTenNV.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNV.Text.Trim();
                string ten = txtTenNV.Text.Trim();
                string cv = cb_ChucVu.Text;
                string sdt = txtSDT.Text.Trim();
                if (ma == "" || ten == "" || sdt == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                    return;
                }

                if (isAdding)
                    nv.addNhanVien(ma, ten, cv, sdt);
                else
                    nv.updateNhanVien(ma, ten, cv, sdt);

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
                string ma = txtMaNV.Text.Trim();
                if (ma == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    nv.deleteNhanVien(ma);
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
                txtMaNV.ReadOnly = true;
                txtMaNV.Text = gridView.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                txtTenNV.Text = gridView.Rows[e.RowIndex].Cells["TenNV"].Value.ToString();
                cb_ChucVu.Text = gridView.Rows[e.RowIndex].Cells["ChucVu"].Value.ToString();
                txtSDT.Text = gridView.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
