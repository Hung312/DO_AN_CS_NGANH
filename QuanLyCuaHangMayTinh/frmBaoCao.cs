using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmBaoCao : Form
    {
        BaoCao bc = new BaoCao();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            btnBaoCaoQuy_Click(sender, e);
        }

        private void chkTatCaNam_CheckedChanged(object sender, EventArgs e)
        {
            txtNam.Enabled = !chkTatCaNam.Checked;
        }

        private void TinhTong(DataTable dt)
        {
            double tong = 0;
            foreach (DataRow row in dt.Rows)
                tong += Convert.ToDouble(row["TongDoanhThu"]);
            lblTong.Text = "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
        }

        private void btnBaoCaoQuy_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = chkTatCaNam.Checked ? null : int.Parse(txtNam.Text.Trim());
                DataTable dt = bc.getBaoCaoTheoQuy(nam);
                gridView.DataSource = dt;
                TinhTong(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnBaoCaoNam_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = bc.getBaoCaoTheoNam();
                gridView.DataSource = dt;
                TinhTong(dt);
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
