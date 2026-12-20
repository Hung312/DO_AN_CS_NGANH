using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;

namespace QuanLyCuaHangMayTinh
{
    public partial class frmBaoCao : FlatWindow
    {
        BaoCao bc = new BaoCao();
        DataTable currentTable = new DataTable();
        bool isQuarterlyReport = true;
        string currentPhamViText = "";
        string currentFilePrefix = "BaoCaoTheoQuy";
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
            IconHelper.SetButtonIcon(btnXuatPdf, "icon_action_save.png");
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
                isQuarterlyReport = true;
                currentFilePrefix = nam.HasValue ? ("BaoCaoTheoQuy_" + nam.Value) : "BaoCaoTheoQuy";
                currentPhamViText = nam.HasValue
                    ? ("Theo quý – Năm " + nam.Value)
                    : "Theo quý – Tất cả các năm";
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
                isQuarterlyReport = false;
                currentFilePrefix = "BaoCaoTheoNam";
                currentPhamViText = "Theo năm – Tổng hợp các năm";
                gridView.DataSource = currentTable;
                TinhTong(currentTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private static string GetNguoiTao()
        {
            string chucVu = string.IsNullOrWhiteSpace(UserSession.ChucVu) ? "Quản lý" : UserSession.ChucVu.Trim();
            string hoTen = string.IsNullOrWhiteSpace(UserSession.TenNV) ? "Người dùng hệ thống" : UserSession.TenNV.Trim();
            return chucVu + " " + hoTen;
        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            if (currentTable == null || currentTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để in!");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                string tempDocx = Path.Combine(
                    Path.GetTempPath(),
                    currentFilePrefix + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".docx");

                WordReportHelper.FillTemplateToWord(
                    tempDocx,
                    isQuarterlyReport,
                    currentPhamViText,
                    currentTable,
                    GetNguoiTao());

                Process.Start(new ProcessStartInfo(tempDocx) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở mẫu Word báo cáo: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnXuatPdf_Click(object sender, EventArgs e)
        {
            if (currentTable == null || currentTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để tải PDF!");
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = currentFilePrefix + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf",
                Title = "Tải báo cáo PDF"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                printRowIndex = 0;
                using PrintDocument fallbackPd = new PrintDocument();
                fallbackPd.DocumentName = "Báo cáo thống kê";
                fallbackPd.PrintPage += FallbackPd_PrintPage;

                WordReportHelper.ExportToPdf(
                    sfd.FileName,
                    isQuarterlyReport,
                    currentPhamViText,
                    currentTable,
                    GetNguoiTao(),
                    fallbackPd);

                if (MessageBox.Show("Tải file PDF thành công!\nBạn có muốn mở file PDF ngay không?",
                    "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FallbackPd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int width = e.MarginBounds.Width;
            int y = e.MarginBounds.Top;

            using Font fHeader = new Font("Times New Roman", 12F, FontStyle.Bold);
            using Font fTitle = new Font("Times New Roman", 16F, FontStyle.Bold);
            using Font fSub = new Font("Times New Roman", 11F, FontStyle.Italic);
            using Font fCol = new Font("Times New Roman", 11F, FontStyle.Bold);
            using Font fCell = new Font("Times New Roman", 11F);
            using Brush bDark = new SolidBrush(Color.Black);
            using Pen pen = new Pen(Color.Black, 0.8F);

            if (printRowIndex == 0)
            {
                g.DrawString("CỬA HÀNG BÁN MÁY TÍNH", fHeader, bDark, left, y);
                y += 30;
                string title = "BÁO CÁO THỐNG KÊ";
                SizeF titleSize = g.MeasureString(title, fTitle);
                g.DrawString(title, fTitle, bDark, left + (width - titleSize.Width) / 2f, y);
                y += 34;
                SizeF pvSize = g.MeasureString(currentPhamViText, fSub);
                g.DrawString(currentPhamViText, fSub, bDark, left + (width - pvSize.Width) / 2f, y);
                y += 28;
                g.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), fCell, bDark, left, y);
                y += 22;
                g.DrawString("Người tạo: " + GetNguoiTao(), fCell, bDark, left, y);
                y += 30;
            }

            int colCount = currentTable.Columns.Count;
            int colWidth = width / colCount;
            int rowHeight = 28;

            for (int c = 0; c < colCount; c++)
            {
                int x = left + c * colWidth;
                g.DrawRectangle(pen, x, y, colWidth, rowHeight);
                g.DrawString(currentTable.Columns[c].ColumnName, fCol, bDark, new RectangleF(x + 4, y + 4, colWidth - 8, rowHeight - 8));
            }
            y += rowHeight;

            while (printRowIndex < currentTable.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom - 60)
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
                    string val = colName == "TongDoanhThu" ? Convert.ToDouble(row[c]).ToString("N0") : row[c].ToString();
                    g.DrawString(val, fCell, bDark, new RectangleF(x + 4, y + 5, colWidth - 8, rowHeight - 8));
                }
                y += rowHeight;
                printRowIndex++;
            }

            y += 16;
            string tongStr = "Tổng doanh thu: " + currentTongDoanhThu.ToString("N0") + " VNĐ";
            SizeF tongSize = g.MeasureString(tongStr, fCol);
            g.DrawString(tongStr, fCol, bDark, right - tongSize.Width, y);
            e.HasMorePages = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
