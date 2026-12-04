using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmBaoCao : FlatWindow
    {
        BaoCao bc = new BaoCao();
        DataTable currentTable = new DataTable();
        string currentReportTitle = "BÁO CÁO THỐNG KÊ DOANH THU";
        string currentFilterText = "";
        double currentTongDoanhThu = 0;
        int printRowIndex = 0;

        public frmBaoCao()
        {
            InitializeComponent();
            ApplyIcons();
        }

        private void ApplyIcons()
        {
            IconHelper.SetButtonIcon(btnBaoCaoQuy, "icon_func_statistics.png");
            IconHelper.SetButtonIcon(btnBaoCaoNam, "icon_func_statistics.png");
            IconHelper.SetButtonIcon(btnInBaoCao, "icon_action_print.png");
            IconHelper.SetButtonIcon(btnThoat, "icon_action_exit.png");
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
            currentTongDoanhThu = tong;
            lblTong.Text = "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
        }

        private void btnBaoCaoQuy_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = chkTatCaNam.Checked ? null : int.Parse(txtNam.Text.Trim());
                currentTable = bc.getBaoCaoTheoQuy(nam);
                currentReportTitle = "BÁO CÁO THỐNG KÊ DOANH THU THEO QUÝ";
                currentFilterText = nam.HasValue ? ("Năm thống kê: " + nam.Value) : "Phạm vi: Tất cả các năm";
                gridView.DataSource = currentTable;
                TinhTong(currentTable);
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
                currentTable = bc.getBaoCaoTheoNam();
                currentReportTitle = "BÁO CÁO THỐNG KÊ DOANH THU THEO NĂM";
                currentFilterText = "Phạm vi: Tổng hợp theo từng năm";
                gridView.DataSource = currentTable;
                TinhTong(currentTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            if (currentTable == null || currentTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để in!");
                return;
            }

            printRowIndex = 0;
            using PrintDocument pd = new PrintDocument();
            pd.DocumentName = currentReportTitle;
            pd.PrintPage += Pd_PrintPage;

            using PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int width = e.MarginBounds.Width;
            int y = e.MarginBounds.Top;

            using Font fHeader = new Font("Segoe UI", 11F, FontStyle.Bold);
            using Font fTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Font fSub = new Font("Segoe UI", 10F, FontStyle.Italic);
            using Font fCol = new Font("Segoe UI", 10F, FontStyle.Bold);
            using Font fCell = new Font("Segoe UI", 10F);
            using Brush bDark = new SolidBrush(Color.Black);
            using Brush bGray = new SolidBrush(Color.FromArgb(240, 244, 248));
            using Pen pen = new Pen(Color.Gray, 1F);

            if (printRowIndex == 0)
            {
                g.DrawString("CỬA HÀNG BÁN MÁY TÍNH", fHeader, bDark, left, y);
                y += 26;

                SizeF titleSize = g.MeasureString(currentReportTitle, fTitle);
                g.DrawString(currentReportTitle, fTitle, bDark, left + (width - titleSize.Width) / 2f, y);
                y += 34;

                g.DrawString(currentFilterText, fSub, bDark, left, y);
                string ngayIn = "Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                SizeF dateSize = g.MeasureString(ngayIn, fSub);
                g.DrawString(ngayIn, fSub, bDark, right - dateSize.Width, y);
                y += 28;
            }

            int colCount = currentTable.Columns.Count;
            int colWidth = width / colCount;
            int rowHeight = 28;

            // Table header
            g.FillRectangle(bGray, left, y, width, rowHeight);
            g.DrawRectangle(pen, left, y, width, rowHeight);
            for (int c = 0; c < colCount; c++)
            {
                int x = left + c * colWidth;
                g.DrawRectangle(pen, x, y, colWidth, rowHeight);
                string header = GetFriendlyHeader(currentTable.Columns[c].ColumnName);
                RectangleF rect = new RectangleF(x + 4, y + 4, colWidth - 8, rowHeight - 8);
                g.DrawString(header, fCol, bDark, rect);
            }
            y += rowHeight;

            // Table rows
            while (printRowIndex < currentTable.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom - 70)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataRow row = currentTable.Rows[printRowIndex];
                for (int c = 0; c < colCount; c++)
                {
                    int x = left + c * colWidth;
                    g.DrawRectangle(pen, x, y, colWidth, rowHeight);
                    string colName = currentTable.Columns[c].ColumnName;
                    string val = FormatCellValue(colName, row[c]);
                    RectangleF rect = new RectangleF(x + 4, y + 5, colWidth - 8, rowHeight - 8);
                    StringFormat sf = new StringFormat
                    {
                        Alignment = (colName == "TongDoanhThu" || colName == "TongSoLuongBan" || colName == "SoGiaoDich")
                            ? StringAlignment.Far
                            : StringAlignment.Near
                    };
                    g.DrawString(val, fCell, bDark, rect, sf);
                }

                y += rowHeight;
                printRowIndex++;
            }

            y += 16;
            string tongStr = "Tổng doanh thu: " + currentTongDoanhThu.ToString("N0") + " VNĐ";
            SizeF tongSize = g.MeasureString(tongStr, fCol);
            g.DrawString(tongStr, fCol, bDark, right - tongSize.Width, y);
            y += 30;

            string nguoiLap = "Người lập báo cáo: " + (string.IsNullOrEmpty(UserSession.TenNV) ? "Quản lý" : UserSession.TenNV);
            SizeF nlSize = g.MeasureString(nguoiLap, fCell);
            g.DrawString(nguoiLap, fCell, bDark, right - nlSize.Width, y);

            e.HasMorePages = false;
        }

        private static string GetFriendlyHeader(string colName)
        {
            return colName switch
            {
                "Nam" => "Năm",
                "Quy" => "Quý",
                "SoGiaoDich" => "Số giao dịch",
                "TongSoLuongBan" => "Tổng SL bán",
                "TongDoanhThu" => "Tổng doanh thu (VNĐ)",
                _ => colName
            };
        }

        private static string FormatCellValue(string colName, object val)
        {
            if (val == null || val == DBNull.Value) return "";
            if (colName == "TongDoanhThu")
                return Convert.ToDouble(val).ToString("N0");
            return val.ToString();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
