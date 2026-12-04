using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmBaoHanh : FlatWindow
    {
        BaoHanh bh = new BaoHanh();
        MayTinh mt = new MayTinh();

        public frmBaoHanh()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnThem, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnXoa, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnSua, "icon_action_edit.png");
            IconHelper.SetButtonIcon(btnCapNhat, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void LoadGrid()
        {
            gridView.DataSource = bh.getDSBaoHanh();
        }

        private void frmBaoHanh_Load(object sender, EventArgs e)
        {
            cb_PhanLoai.SelectedIndex = 0;

            DataTable dtMT = mt.getDSMayTinh();
            cb_MayTinh.DataSource = dtMT;
            cb_MayTinh.ValueMember = dtMT.Columns[0].ColumnName;
            cb_MayTinh.DisplayMember = dtMT.Columns[1].ColumnName;

            LoadGrid();
            btnThem_Click(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaBH.ReadOnly = true;
            txtMaBH.Text = bh.taoMaMoi();
            dtpHanBH.Value = DateTime.Now.AddYears(1);
            cb_PhanLoai.SelectedIndex = 0;
            cb_PhanLoai.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaBH.Text.Trim();
                string han = dtpHanBH.Value.ToString("yyyy-MM-dd");
                string phanLoai = cb_PhanLoai.Text;
                string maMT = cb_MayTinh.SelectedValue.ToString().Trim();

                bh.addBaoHanh(ma, han, phanLoai, maMT);
                LoadGrid();
                MessageBox.Show("Đã thêm bảo hành mới!");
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
                string ma = txtMaBH.Text.Trim();
                string han = dtpHanBH.Value.ToString("yyyy-MM-dd");
                string phanLoai = cb_PhanLoai.Text;
                string maMT = cb_MayTinh.SelectedValue.ToString().Trim();

                bh.updateBaoHanh(ma, han, phanLoai, maMT);
                LoadGrid();
                MessageBox.Show("Đã cập nhật bảo hành!");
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
                string ma = txtMaBH.Text.Trim();
                if (ma == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bh.deleteBaoHanh(ma);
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
                txtMaBH.ReadOnly = true;
                txtMaBH.Text = gridView.Rows[e.RowIndex].Cells["MaBaoHanh"].Value.ToString();
                dtpHanBH.Value = Convert.ToDateTime(gridView.Rows[e.RowIndex].Cells["HanBaoHanh"].Value);
                cb_PhanLoai.Text = gridView.Rows[e.RowIndex].Cells["PhanLoai"].Value.ToString();
                cb_MayTinh.SelectedValue = gridView.Rows[e.RowIndex].Cells["MaMT"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
