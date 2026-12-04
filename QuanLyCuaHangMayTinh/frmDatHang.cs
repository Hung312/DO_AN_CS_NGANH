using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmDatHang : FlatWindow
    {
        GiaoDich gd = new GiaoDich();
        KhachHang kh = new KhachHang();
        NhanVien nv = new NhanVien();
        MayTinh mt = new MayTinh();
        DataTable dtMayTinh;
        DataTable dtGioHang = new DataTable();
        Dictionary<string, int> oldOrderQuantities = new Dictionary<string, int>();
        bool isEditingOrder = false;
        string initialOrderId = null;

        public frmDatHang(string maGDToEdit = null)
        {
            InitializeComponent();
            initialOrderId = maGDToEdit;
            ApplyIcons();

            dtGioHang.Columns.Add("MaMT", typeof(string));
            dtGioHang.Columns.Add("TenMT", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(float));
            dtGioHang.Columns.Add("SoLuongBan", typeof(int));
            dtGioHang.Columns.Add("KhuyenMai", typeof(float));
            dtGioHang.Columns.Add("ThanhTien", typeof(float));
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnThemSP, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnXoaSP, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnThem, "icon_action_add.png");
            IconHelper.SetButtonIcon(btnCapNhat, "icon_action_save.png");
            IconHelper.SetButtonIcon(btnSua, "icon_action_edit.png");
            IconHelper.SetButtonIcon(btnXoa, "icon_action_delete.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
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

        private void LoadDonHangGrid()
        {
            gridDonHang.DataSource = gd.getDSGiaoDich();
        }

        private void UpdateModeButtons()
        {
            btnCapNhat.Enabled = !isEditingOrder;
            btnSua.Enabled = isEditingOrder;
            btnXoa.Enabled = isEditingOrder;
        }

        private void frmDatHang_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadDonHangGrid();
            cb_TrangThai.SelectedIndex = 0;
            gridView.DataSource = dtGioHang;
            bool laQuanLy = UserSession.ChucVu.Contains("Quản lý") || UserSession.ChucVu.Contains("Chủ cửa hàng");
            btnCapNhatNV.Enabled = laQuanLy;

            if (!string.IsNullOrEmpty(initialOrderId))
                LoadOrderForEditing(initialOrderId);
            else
                btnThem_Click(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isEditingOrder = false;
            oldOrderQuantities.Clear();
            txtMaGD.ReadOnly = true;
            txtMaGD.Text = gd.taoMaMoi();
            dtpNgayTao.Value = DateTime.Now;
            cb_TrangThai.SelectedIndex = 0;
            txtSoLuongBan.Text = "1";
            txtKhuyenMai.Text = "0";
            dtGioHang.Rows.Clear();
            CapNhatTongTien();
            UpdateModeButtons();
        }

        private void LoadOrderForEditing(string maGD)
        {
            DataTable dtOrder = gd.getGiaoDichById(maGD);
            if (dtOrder.Rows.Count == 0) return;

            DataRow order = dtOrder.Rows[0];
            isEditingOrder = true;
            txtMaGD.ReadOnly = true;
            txtMaGD.Text = order["MaGiaoDich"].ToString();
            dtpNgayTao.Value = Convert.ToDateTime(order["NgayTao"]);
            cb_TrangThai.Text = order["TrangThai"].ToString();
            cb_KhachHang.SelectedValue = order["MaKH"].ToString();
            cb_NhanVien.SelectedValue = order["MaNV"].ToString();

            dtGioHang.Rows.Clear();
            oldOrderQuantities.Clear();
            DataTable dtDetails = gd.getChiTietGiaoDich(maGD);
            foreach (DataRow row in dtDetails.Rows)
            {
                string maMT = row["MaMT"].ToString();
                string tenMT = row["TenMT"].ToString();
                float donGia = Convert.ToSingle(row["DonGia"]);
                int slBan = Convert.ToInt32(row["SoLuongBan"]);
                float km = Convert.ToSingle(row["KhuyenMai"]);
                float thanhTien = Convert.ToSingle(row["ThanhTien"]);

                dtGioHang.Rows.Add(maMT, tenMT, donGia, slBan, km, thanhTien);
                oldOrderQuantities[maMT] = slBan;
            }

            CapNhatTongTien();
            UpdateModeButtons();
        }

        private void CapNhatTongTien()
        {
            float tong = 0;
            foreach (DataRow row in dtGioHang.Rows)
                tong += Convert.ToSingle(row["ThanhTien"]);
            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        private float TinhTongTien()
        {
            float tongTien = 0;
            foreach (DataRow row in dtGioHang.Rows)
                tongTien += Convert.ToSingle(row["ThanhTien"]);
            return tongTien;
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
                if (isEditingOrder && oldOrderQuantities.TryGetValue(maMT, out int oldQty))
                    tonKho += oldQty;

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
                        MessageBox.Show("Không đủ tồn kho! Khả dụng: " + tonKho + " (trong đơn đã có: " + slHienTai + ")");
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
                        MessageBox.Show("Không đủ tồn kho! Khả dụng: " + tonKho);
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
                float tongTien = TinhTongTien();

                gd.addGiaoDichVaChiTiet(maGD, ngayTao, trangThai, tongTien, maKH, maNV, dtGioHang);

                MessageBox.Show("Đã tạo giao dịch " + maGD + " thành công!");
                LoadCombos();
                LoadDonHangGrid();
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
                if (!isEditingOrder)
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng từ danh sách bên dưới để sửa!");
                    return;
                }
                if (dtGioHang.Rows.Count == 0)
                {
                    MessageBox.Show("Đơn hàng phải có ít nhất 1 sản phẩm!");
                    return;
                }

                string maGD = txtMaGD.Text.Trim();
                string ngayTao = dtpNgayTao.Value.ToString("yyyy-MM-dd");
                string trangThai = cb_TrangThai.Text;
                string maKH = cb_KhachHang.SelectedValue.ToString();
                string maNV = cb_NhanVien.SelectedValue.ToString();
                float tongTien = TinhTongTien();

                gd.updateGiaoDich(maGD, ngayTao, trangThai, tongTien, maKH, maNV, dtGioHang);

                MessageBox.Show("Đã cập nhật giao dịch " + maGD + " thành công!");
                LoadCombos();
                LoadDonHangGrid();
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
                if (!isEditingOrder)
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng từ danh sách bên dưới để xóa!");
                    return;
                }

                string maGD = txtMaGD.Text.Trim();
                if (MessageBox.Show("Bạn có chắc muốn xóa giao dịch " + maGD + " (tồn kho sẽ được hoàn lại)?",
                    "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gd.deleteGiaoDich(maGD);
                    MessageBox.Show("Đã xóa giao dịch " + maGD + "!");
                    LoadCombos();
                    LoadDonHangGrid();
                    btnThem_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void gridDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maGD = gridDonHang.Rows[e.RowIndex].Cells["MaGiaoDich"].Value.ToString();
                LoadOrderForEditing(maGD);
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
