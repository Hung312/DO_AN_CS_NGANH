using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmNhapSanPham : Form
    {
        MayTinh mt = new MayTinh();

        public frmNhapSanPham()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            DataTable dt = mt.getDSMayTinh();
            gridView.DataSource = dt;

            cb_MayTinh.DataSource = dt.Copy();
            cb_MayTinh.ValueMember = "MaMT";
            cb_MayTinh.DisplayMember = "TenMT";
        }

        private void frmNhapSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                string maMT = cb_MayTinh.SelectedValue.ToString();
                int sl = int.Parse(txtSoLuongNhap.Text.Trim());
                if (sl <= 0)
                {
                    MessageBox.Show("Số lượng nhập phải lớn hơn 0!");
                    return;
                }
                mt.nhapSoLuong(maMT, sl);
                LoadData();
                MessageBox.Show("Đã nhập kho thành công!");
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
