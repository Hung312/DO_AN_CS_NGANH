using System.Drawing;
using System.Drawing.Imaging;

namespace QuanLyCuaHangMayTinh
{
    /// <summary>
    /// Centralized 3-color Light Grey + Slate theme inspired by Audetas/KUI.
    /// </summary>
    public static class KUITheme
    {
        // Core 3-color schema (Light Grey + Slate)
        public static Color BackColor { get; private set; } = Color.FromArgb(242, 243, 245);   // #F2F3F5 Canvas
        public static Color ForeColor { get; private set; } = Color.FromArgb(227, 229, 232);   // #E3E5E8 Surface
        public static Color AccentColor { get; private set; } = Color.FromArgb(44, 48, 56);    // #2C3038 Slate Accent

        // Contrast & structural tokens derived from the 3-color schema
        public static Color FontColor { get; private set; } = Color.FromArgb(24, 26, 31);      // #181A1F Primary ink
        public static Color MutedFontColor { get; private set; } = Color.FromArgb(90, 96, 107);
        public static Color BorderColor { get; private set; } = Color.FromArgb(207, 211, 218); // #CFD3DA
        public static Color SurfaceHoverColor { get; private set; } = Color.FromArgb(213, 216, 222);
        public static Color AccentHoverColor { get; private set; } = Color.FromArgb(58, 63, 74);
        public static Color AccentTextColor { get; private set; } = Color.White;
        public static Color InputBackColor { get; private set; } = Color.White;

        public static string FontFamilyName { get; private set; } = "Segoe UI";
        public static float BodyFontSize { get; private set; } = 9.5f;
        public static float TitleFontSize { get; private set; } = 18f;

        private static readonly HashSet<string> PrimaryButtonNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "btnDangNhap",
            "btnCapNhat",
            "btnLuu",
            "btnNhapKho",
            "btnCapNhatTrangThai"
        };

        private static readonly Dictionary<string, string> VietnameseColumnHeaders = new(StringComparer.OrdinalIgnoreCase)
        {
            // Nhân viên & Tài khoản
            ["MaNV"] = "Mã NV",
            ["TenNV"] = "Tên NV",
            ["ChucVu"] = "Chức vụ",
            ["SDT"] = "Số điện thoại",
            ["TenDangNhap"] = "Tên đăng nhập",
            ["MatKhau"] = "Mật khẩu",
            ["TrangThai"] = "Trạng thái",

            // Máy tính & Nhà cung cấp
            ["MaMT"] = "Mã máy tính",
            ["TenMT"] = "Tên máy tính",
            ["DonGia"] = "Đơn giá",
            ["SoLuong"] = "Số lượng",
            ["MaNCC"] = "Mã NCC",
            ["TenNCC"] = "Tên nhà cung cấp",

            // Khách hàng & Địa chỉ
            ["MaKH"] = "Mã KH",
            ["HoTenKH"] = "Họ tên KH",
            ["DiaChiCuThe"] = "Địa chỉ cụ thể",
            ["TenPhuongHuyen"] = "Phường / Huyện",
            ["TenTinh"] = "Tỉnh / Thành phố",
            ["DiaChiDayDu"] = "Địa chỉ đầy đủ",
            ["MaPhuongHuyen"] = "Mã phường / huyện",
            ["MaTinh"] = "Mã tỉnh / thành phố",

            // Giao dịch & Chi tiết đơn hàng
            ["MaGiaoDich"] = "Mã giao dịch",
            ["NgayTao"] = "Ngày tạo",
            ["DonGiaBan"] = "Đơn giá bán",
            ["SoLuongBan"] = "Số lượng bán",
            ["KhuyenMai"] = "Khuyến mãi (%)",
            ["ThanhTien"] = "Thành tiền",

            // Bảo hành & Sửa chữa
            ["MaBaoHanh"] = "Mã bảo hành",
            ["HanBaoHanh"] = "Hạn bảo hành",
            ["PhanLoai"] = "Phân loại",
            ["MaSuaChua"] = "Mã sửa chữa",
            ["ThongTin"] = "Thông tin sửa chữa",
            ["ChiPhi"] = "Chi phí",
            ["NgaySua"] = "Ngày sửa",

            // Báo cáo thống kê
            ["Nam"] = "Năm",
            ["Quy"] = "Quý",
            ["SoGiaoDich"] = "Số giao dịch",
            ["TongSoLuongBan"] = "Tổng SL bán",
            ["TongDoanhThu"] = "Tổng doanh thu (VNĐ)"
        };

        public static void SetBackColor(Color c) => BackColor = c;
        public static void SetForeColor(Color c) => ForeColor = c;
        public static void SetAccentColor(Color c) => AccentColor = c;
        public static void SetFontColor(Color c) => FontColor = c;

        public static void SetFont(string fontName, float bodySize, float titleSize)
        {
            if (!string.IsNullOrWhiteSpace(fontName))
                FontFamilyName = fontName;
            BodyFontSize = bodySize;
            TitleFontSize = titleSize;
        }

        public static void Apply(Form form)
        {
            if (form == null) return;

            form.BackColor = BackColor;
            form.ForeColor = FontColor;

            foreach (Control control in form.Controls)
            {
                if (string.Equals(control.Tag as string, "KUI_SKIP", StringComparison.Ordinal))
                    continue;

                ApplyControl(control);
            }
        }

        public static void ApplyControl(Control control)
        {
            if (control == null) return;

            switch (control)
            {
                case MenuStrip menu:
                    StyleMenuStrip(menu);
                    break;
                case Button btn:
                    StyleButton(btn);
                    break;
                case TextBox txt:
                    StyleTextBox(txt);
                    break;
                case ComboBox cb:
                    StyleComboBox(cb);
                    break;
                case DateTimePicker dtp:
                    dtp.CalendarForeColor = FontColor;
                    dtp.CalendarMonthBackground = InputBackColor;
                    dtp.CalendarTitleBackColor = AccentColor;
                    dtp.CalendarTitleForeColor = AccentTextColor;
                    break;
                case DataGridView dgv:
                    StyleDataGridView(dgv);
                    break;
                case CheckBox chk:
                    chk.BackColor = Color.Transparent;
                    chk.ForeColor = FontColor;
                    chk.FlatStyle = FlatStyle.Flat;
                    break;
                case Label lbl:
                    StyleLabel(lbl);
                    break;
                case Panel pnl:
                    if (pnl.BackColor == SystemColors.Control || pnl.BackColor == Color.Empty)
                        pnl.BackColor = BackColor;
                    pnl.ForeColor = FontColor;
                    break;
            }

            foreach (Control child in control.Controls)
            {
                if (string.Equals(child.Tag as string, "KUI_SKIP", StringComparison.Ordinal))
                    continue;
                ApplyControl(child);
            }
        }

        private static void StyleLabel(Label lbl)
        {
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = lbl.Name.Equals("lblSubTitle", StringComparison.OrdinalIgnoreCase)
                ? MutedFontColor
                : FontColor;
        }

        private static void StyleButton(Button btn)
        {
            bool isPrimary = PrimaryButtonNames.Contains(btn.Name) ||
                             string.Equals(btn.Tag as string, "KUI_PRIMARY", StringComparison.Ordinal);

            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            if (isPrimary)
            {
                btn.BackColor = AccentColor;
                btn.ForeColor = AccentTextColor;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = AccentColor;
                btn.FlatAppearance.MouseOverBackColor = AccentHoverColor;
                btn.FlatAppearance.MouseDownBackColor = AccentColor;

                if (btn.Image != null && !string.Equals(btn.Tag as string, "KUI_ICON_TINTED", StringComparison.Ordinal))
                {
                    btn.Image = CreateLightTintedIcon(btn.Image, AccentTextColor);
                    btn.Tag = "KUI_ICON_TINTED";
                }
            }
            else
            {
                btn.BackColor = ForeColor;
                btn.ForeColor = FontColor;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = BorderColor;
                btn.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
                btn.FlatAppearance.MouseDownBackColor = BorderColor;
            }
        }

        private static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = txt.ReadOnly ? ForeColor : InputBackColor;
            txt.ForeColor = FontColor;
        }

        private static void StyleComboBox(ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = InputBackColor;
            cb.ForeColor = FontColor;
        }

        private static void StyleMenuStrip(MenuStrip menu)
        {
            menu.Renderer = new FlatMenuRenderer();
            menu.BackColor = ForeColor;
            menu.ForeColor = FontColor;
            menu.Padding = new Padding(6, 3, 6, 3);

            foreach (ToolStripItem item in menu.Items)
            {
                item.ForeColor = FontColor;
                item.Padding = new Padding(6, 3, 6, 3);
                if (item is ToolStripMenuItem menuItem)
                    ApplyDropDownColors(menuItem);
            }
        }

        private static void ApplyDropDownColors(ToolStripMenuItem parent)
        {
            parent.DropDown.BackColor = BackColor;
            parent.DropDown.ForeColor = FontColor;
            foreach (ToolStripItem child in parent.DropDownItems)
            {
                child.ForeColor = FontColor;
                child.BackColor = BackColor;
                if (child is ToolStripMenuItem sub)
                    ApplyDropDownColors(sub);
            }
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = InputBackColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = BorderColor;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ForeColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = FontColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ForeColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = FontColor;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(FontFamilyName, 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = InputBackColor;
            dgv.DefaultCellStyle.ForeColor = FontColor;
            dgv.DefaultCellStyle.SelectionBackColor = AccentColor;
            dgv.DefaultCellStyle.SelectionForeColor = AccentTextColor;
            dgv.DefaultCellStyle.Font = new Font(FontFamilyName, 9.5f, FontStyle.Regular);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = BackColor;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = FontColor;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = AccentColor;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = AccentTextColor;
            dgv.RowTemplate.Height = 28;

            dgv.DataBindingComplete -= DataGridView_DataBindingComplete;
            dgv.DataBindingComplete += DataGridView_DataBindingComplete;
            ApplyVietnameseColumnHeaders(dgv);
        }

        private static void DataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                ApplyVietnameseColumnHeaders(dgv);
            }
        }

        public static void ApplyVietnameseColumnHeaders(DataGridView dgv)
        {
            if (dgv == null) return;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string key = !string.IsNullOrEmpty(col.DataPropertyName) ? col.DataPropertyName : col.Name;
                if (!string.IsNullOrEmpty(key) && VietnameseColumnHeaders.TryGetValue(key, out string header))
                {
                    col.HeaderText = header;
                }
            }
        }

        private static Image CreateLightTintedIcon(Image source, Color tint)
        {
            var bmp = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
            using var srcBmp = new Bitmap(source);
            for (int x = 0; x < srcBmp.Width; x++)
            {
                for (int y = 0; y < srcBmp.Height; y++)
                {
                    Color px = srcBmp.GetPixel(x, y);
                    if (px.A > 0)
                        bmp.SetPixel(x, y, Color.FromArgb(px.A, tint.R, tint.G, tint.B));
                }
            }
            return bmp;
        }
    }
}
