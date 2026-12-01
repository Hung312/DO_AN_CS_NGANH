using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmTaiKhoan : Form
    {
        TaiKhoan tk = new TaiKhoan();
        NhanVien nv = new NhanVien();
        bool isAdding = false;

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            DataTable dtNV = nv.getDSNhanVien();
            cb_NhanVien.DataSource = dtNV;
            cb_NhanVien.ValueMember = "MaNV";
            cb_NhanVien.DisplayMember = "TenNV";

            gridView.DataSource = tk.getDSTaiKhoan();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLoadGrid_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txtTenDangNhap.ReadOnly = false;
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            chkHoatDong.Checked = true;
            txtTenDangNhap.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtTenDangNhap.Text.Trim();
                string pass = txtMatKhau.Text;
                string maNV = cb_NhanVien.SelectedValue.ToString();
                bool hoatDong = chkHoatDong.Checked;

                if (user == "" || pass == "")
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                if (isAdding || !txtTenDangNhap.ReadOnly)
                    tk.addTaiKhoan(user, pass, hoatDong, maNV);
                else
                    tk.updateTaiKhoan(user, pass, hoatDong, maNV);

                isAdding = false;
                LoadData();
                MessageBox.Show("Đã lưu tài khoản thành công!");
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
                string user = txtTenDangNhap.Text.Trim();
                if (user == "") return;
                if (user == UserSession.TenDangNhap)
                {
                    MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!");
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản " + user + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    tk.deleteTaiKhoan(user);
                    LoadData();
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
                txtTenDangNhap.ReadOnly = true;
                txtTenDangNhap.Text = gridView.Rows[e.RowIndex].Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = gridView.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
                chkHoatDong.Checked = Convert.ToBoolean(gridView.Rows[e.RowIndex].Cells["TrangThai"].Value);
                cb_NhanVien.SelectedValue = gridView.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
