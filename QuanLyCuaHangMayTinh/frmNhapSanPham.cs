using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmNhapSanPham : FlatWindow
    {
        MayTinh mt = new MayTinh();
        DataTable dtMayTinh;
        bool isLoading = false;

        public frmNhapSanPham()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnNhapKho, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnSua, "icon_action_edit.png");
            IconHelper.SetButtonIcon(btnXoa, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
        }

        private void LoadData()
        {
            isLoading = true;
            string currentSelected = cb_MayTinh.SelectedValue?.ToString();
            dtMayTinh = mt.getDSMayTinh();
            gridView.DataSource = dtMayTinh;

            cb_MayTinh.DataSource = dtMayTinh.Copy();
            cb_MayTinh.ValueMember = "MaMT";
            cb_MayTinh.DisplayMember = "TenMT";

            if (!string.IsNullOrEmpty(currentSelected))
                cb_MayTinh.SelectedValue = currentSelected;
            isLoading = false;

            CapNhatNhanTonKho();
        }

        private void CapNhatNhanTonKho()
        {
            if (isLoading || cb_MayTinh.SelectedItem is not DataRowView row)
                return;
            lblTonKho.Text = "Tồn kho hiện tại: " + row["SoLuong"];
        }

        private void frmNhapSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cb_MayTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNhanTonKho();
        }

        private void gridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maMT = gridView.Rows[e.RowIndex].Cells["MaMT"].Value.ToString();
                cb_MayTinh.SelectedValue = maMT;
                txtSoLuongNhap.Text = gridView.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString();
                CapNhatNhanTonKho();
            }
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                string maMT = cb_MayTinh.SelectedValue.ToString();
                int sl = int.Parse(txtSoLuongNhap.Text.Trim());
                if (sl <= 0)
                {
                    MessageBox.Show("Số lượng nhập thêm phải lớn hơn 0!");
                    return;
                }
                mt.nhapSoLuong(maMT, sl);
                LoadData();
                MessageBox.Show("Đã nhập thêm vào kho thành công!");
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
                string maMT = cb_MayTinh.SelectedValue.ToString();
                int slMoi = int.Parse(txtSoLuongNhap.Text.Trim());
                if (slMoi < 0)
                {
                    MessageBox.Show("Số lượng tồn kho không được âm!");
                    return;
                }
                mt.capNhatSoLuong(maMT, slMoi);
                LoadData();
                MessageBox.Show("Đã cập nhật số lượng tồn kho thành công!");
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
                string maMT = cb_MayTinh.SelectedValue.ToString();
                int slGiam = int.Parse(txtSoLuongNhap.Text.Trim());
                if (slGiam <= 0)
                {
                    MessageBox.Show("Số lượng cần xóa bớt phải lớn hơn 0!");
                    return;
                }
                if (MessageBox.Show(
                    string.Format("Bạn có chắc muốn giảm {0} sản phẩm khỏi tồn kho của {1}?", slGiam, cb_MayTinh.Text),
                    "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    mt.giamSoLuong(maMT, slGiam);
                    LoadData();
                    MessageBox.Show("Đã giảm số lượng tồn kho thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
