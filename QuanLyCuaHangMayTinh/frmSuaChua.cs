using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmSuaChua : FlatWindow
    {
        SuaChua sc = new SuaChua();
        MayTinh mt = new MayTinh();

        public frmSuaChua()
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
            gridView.DataSource = sc.getDSSuaChua();
        }

        private void frmSuaChua_Load(object sender, EventArgs e)
        {
            DataTable dtMT = mt.getDSMayTinh();
            cb_MayTinh.DataSource = dtMT;
            cb_MayTinh.ValueMember = dtMT.Columns[0].ColumnName;
            cb_MayTinh.DisplayMember = dtMT.Columns[1].ColumnName;

            LoadGrid();
            btnThem_Click(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaSC.ReadOnly = true;
            txtMaSC.Text = sc.taoMaMoi();
            txtThongTin.Text = "";
            txtChiPhi.Text = "0";
            dtpNgaySua.Value = DateTime.Now;
            txtThongTin.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaSC.Text.Trim();
                string tt = txtThongTin.Text.Trim();
                float cp = float.Parse(txtChiPhi.Text.Trim());
                string ngay = dtpNgaySua.Value.ToString("yyyy-MM-dd");
                string maMT = cb_MayTinh.SelectedValue.ToString().Trim();

                sc.addSuaChua(ma, tt, cp, ngay, maMT);
                LoadGrid();
                MessageBox.Show("Đã thêm phiếu sửa chữa!");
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
                string ma = txtMaSC.Text.Trim();
                string tt = txtThongTin.Text.Trim();
                float cp = float.Parse(txtChiPhi.Text.Trim());
                string ngay = dtpNgaySua.Value.ToString("yyyy-MM-dd");
                string maMT = cb_MayTinh.SelectedValue.ToString().Trim();

                sc.updateSuaChua(ma, tt, cp, ngay, maMT);
                LoadGrid();
                MessageBox.Show("Đã cập nhật phiếu sửa chữa!");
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
                string ma = txtMaSC.Text.Trim();
                if (ma == "") return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    sc.deleteSuaChua(ma);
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
                txtMaSC.ReadOnly = true;
                txtMaSC.Text = gridView.Rows[e.RowIndex].Cells["MaSuaChua"].Value.ToString();
                txtThongTin.Text = gridView.Rows[e.RowIndex].Cells["ThongTin"].Value.ToString();
                txtChiPhi.Text = gridView.Rows[e.RowIndex].Cells["ChiPhi"].Value.ToString();
                dtpNgaySua.Value = Convert.ToDateTime(gridView.Rows[e.RowIndex].Cells["NgaySua"].Value);
                cb_MayTinh.SelectedValue = gridView.Rows[e.RowIndex].Cells["MaMT"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
