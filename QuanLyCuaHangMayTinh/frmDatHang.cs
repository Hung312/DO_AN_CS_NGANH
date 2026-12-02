using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmDatHang : Form
    {
        GiaoDich gd = new GiaoDich();
        KhachHang kh = new KhachHang();
        NhanVien nv = new NhanVien();
        MayTinh mt = new MayTinh();
        DataTable dtMayTinh;
        DataTable dtGioHang = new DataTable();

        public frmDatHang()
        {
            InitializeComponent();
            dtGioHang.Columns.Add("MaMT", typeof(string));
            dtGioHang.Columns.Add("TenMT", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(float));
            dtGioHang.Columns.Add("SoLuongBan", typeof(int));
            dtGioHang.Columns.Add("KhuyenMai", typeof(float));
            dtGioHang.Columns.Add("ThanhTien", typeof(float));
        }

        private void LoadCombos()
        {
            DataTable dtKH = kh.getDSKhachHang();
            cb_KhachHang.DataSource = dtKH;
            cb_KhachHang.ValueMember = "MaKH";
            cb_KhachHang.DisplayMember = "HoTenKH";

            DataTable dtNV = nv.getDSNhanVien();
            cb_NhanVien.DataSource = dtNV;
            cb_NhanVien.ValueMember = "MaNV";
            cb_NhanVien.DisplayMember = "TenNV";
            if (UserSession.DaDangNhap)
                cb_NhanVien.SelectedValue = UserSession.MaNV;

            dtMayTinh = mt.getDSMayTinh();
            cb_MayTinh.DataSource = dtMayTinh;
            cb_MayTinh.ValueMember = "MaMT";
            cb_MayTinh.DisplayMember = "TenMT";
        }

        private void frmDatHang_Load(object sender, EventArgs e)
        {
            LoadCombos();
            cb_TrangThai.SelectedIndex = 0;
            gridView.DataSource = dtGioHang;
            btnThem_Click(sender, e);
            bool laQuanLy = UserSession.ChucVu.Contains("Quản lý") || UserSession.ChucVu.Contains("Chủ cửa hàng");
            btnCapNhatNV.Enabled = laQuanLy;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaGD.ReadOnly = true;
            txtMaGD.Text = gd.taoMaMoi();
            dtpNgayTao.Value = DateTime.Now;
            cb_TrangThai.SelectedIndex = 0;
            txtSoLuongBan.Text = "1";
            txtKhuyenMai.Text = "0";
            dtGioHang.Rows.Clear();
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            float tong = 0;
            foreach (DataRow row in dtGioHang.Rows)
                tong += Convert.ToSingle(row["ThanhTien"]);
            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            try
            {
                string maMT = cb_MayTinh.SelectedValue.ToString();
                int slBan = int.Parse(txtSoLuongBan.Text.Trim());
                float khuyenMai = float.Parse(txtKhuyenMai.Text.Trim());

                if (slBan <= 0 || khuyenMai < 0 || khuyenMai > 100)
                {
                    MessageBox.Show("Số lượng phải > 0 và khuyến mãi từ 0 - 100%!");
                    return;
                }

                DataRow[] found = dtMayTinh.Select(string.Format("MaMT = '{0}'", maMT));
                if (found.Length == 0) return;

                int tonKho = Convert.ToInt32(found[0]["SoLuong"]);
                float donGia = Convert.ToSingle(found[0]["DonGia"]);
                string tenMT = found[0]["TenMT"].ToString();

                DataRow existingRow = null;
                foreach (DataRow row in dtGioHang.Rows)
                {
                    if (row["MaMT"].ToString() == maMT)
                    {
                        existingRow = row;
                        break;
                    }
                }

                if (existingRow != null)
                {
                    int slHienTai = Convert.ToInt32(existingRow["SoLuongBan"]);
                    int tongSoLuong = slHienTai + slBan;
                    if (tongSoLuong > tonKho)
                    {
                        MessageBox.Show("Không đủ tồn kho! Hiện còn: " + tonKho + " (trong đơn đã có: " + slHienTai + ")");
                        return;
                    }

                    existingRow["SoLuongBan"] = tongSoLuong;
                    existingRow["KhuyenMai"] = khuyenMai;
                    existingRow["ThanhTien"] = donGia * tongSoLuong * (1f - khuyenMai / 100f);
                }
                else
                {
                    if (slBan > tonKho)
                    {
                        MessageBox.Show("Không đủ tồn kho! Hiện còn: " + tonKho);
                        return;
                    }

                    float thanhTien = donGia * slBan * (1f - khuyenMai / 100f);
                    dtGioHang.Rows.Add(maMT, tenMT, donGia, slBan, khuyenMai, thanhTien);
                }

                CapNhatTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (gridView.CurrentRow != null && gridView.CurrentRow.Index >= 0)
            {
                dtGioHang.Rows.RemoveAt(gridView.CurrentRow.Index);
                CapNhatTongTien();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtGioHang.Rows.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm ít nhất 1 sản phẩm vào đơn hàng!");
                    return;
                }

                string maGD = txtMaGD.Text.Trim();
                string ngayTao = dtpNgayTao.Value.ToString("yyyy-MM-dd");
                string trangThai = cb_TrangThai.Text;
                string maKH = cb_KhachHang.SelectedValue.ToString();
                string maNV = cb_NhanVien.SelectedValue.ToString();

                float tongTien = 0;
                foreach (DataRow row in dtGioHang.Rows)
                    tongTien += Convert.ToSingle(row["ThanhTien"]);

                gd.addGiaoDich(maGD, ngayTao, trangThai, tongTien, maKH, maNV);

                foreach (DataRow row in dtGioHang.Rows)
                {
                    string maMT = row["MaMT"].ToString();
                    int slBan = Convert.ToInt32(row["SoLuongBan"]);
                    float km = Convert.ToSingle(row["KhuyenMai"]);
                    gd.addChiTietGiaoDich(maGD, maMT, slBan, km);
                }

                MessageBox.Show("Đã tạo giao dịch " + maGD + " thành công!");
                LoadCombos();
                btnThem_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnCapNhatKH_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.ShowDialog();
            LoadCombos();
        }

        private void btnCapNhatNV_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.ShowDialog();
            LoadCombos();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
