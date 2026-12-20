using System.Data;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace QuanLyCuaHangMayTinh
{
    public static class WordReportHelper
    {
        public static string DefaultTemplatePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "templates", "BaoCaoThongKe_Template.docx");

        public static void FillTemplateToWord(
            string outputPath,
            bool laBaoCaoQuy,
            string phamViText,
            DataTable table,
            string nguoiTao)
        {
            string templatePath = DefaultTemplatePath;
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Không tìm thấy file mẫu Word tại: " + templatePath);

            File.Copy(templatePath, outputPath, true);

            using var wordDoc = WordprocessingDocument.Open(outputPath, true);
            var mainPart = wordDoc.MainDocumentPart!;
            var body = mainPart.Document.Body!;

            DateTime now = DateTime.Now;
            var tokens = new Dictionary<string, string>
            {
                ["{{Ngay}}"] = now.ToString("dd"),
                ["{{Thang}}"] = now.ToString("MM"),
                ["{{Nam}}"] = now.ToString("yyyy"),
                ["{{PhamVi}}"] = phamViText,
                ["{{NgayIn}}"] = now.ToString("dd/MM/yyyy HH:mm:ss"),
                ["{{NguoiTao}}"] = nguoiTao
            };

            ReplaceTokensInElement(body, tokens);

            var tables = body.Elements<Table>().ToList();
            // tables[0] = Header, tables[1] = Subtitle, tables[2] = Theo quy, tables[3] = Theo nam
            if (tables.Count < 4)
                throw new InvalidOperationException("Cấu trúc file mẫu BaoCaoThongKe_Template.docx không hợp lệ.");

            Table tblQuy = tables[2];
            Table tblNam = tables[3];

            if (laBaoCaoQuy)
            {
                PopulateTableRows(tblQuy, table, laBaoCaoQuy: true);
                RemoveSectionByLabel(body, "Chi tiết doanh thu theo năm:", tblNam);
            }
            else
            {
                PopulateTableRows(tblNam, table, laBaoCaoQuy: false);
                RemoveSectionByLabel(body, "Chi tiết doanh thu theo quý:", tblQuy);
            }

            mainPart.Document.Save();
        }

        public static void ExportToPdf(
            string pdfPath,
            bool laBaoCaoQuy,
            string phamViText,
            DataTable table,
            string nguoiTao,
            PrintDocument fallbackPrintDoc)
        {
            string tempDocx = Path.Combine(Path.GetTempPath(), "BaoCao_" + Guid.NewGuid().ToString("N") + ".docx");
            try
            {
                FillTemplateToWord(tempDocx, laBaoCaoQuy, phamViText, table, nguoiTao);
                if (TryConvertWordToPdf(tempDocx, pdfPath))
                    return;
            }
            finally
            {
                try { if (File.Exists(tempDocx)) File.Delete(tempDocx); } catch { }
            }

            fallbackPrintDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            fallbackPrintDoc.PrinterSettings.PrintToFile = true;
            fallbackPrintDoc.PrinterSettings.PrintFileName = pdfPath;
            fallbackPrintDoc.PrintController = new StandardPrintController();
            fallbackPrintDoc.Print();
        }

        private static void ReplaceTokensInElement(OpenXmlElement root, Dictionary<string, string> tokens)
        {
            foreach (var textNode in root.Descendants<Text>())
            {
                string val = textNode.Text;
                if (string.IsNullOrEmpty(val)) continue;

                foreach (var kv in tokens)
                {
                    if (val.Contains(kv.Key))
                        val = val.Replace(kv.Key, kv.Value);
                }
                textNode.Text = val;
            }
        }

        private static void PopulateTableRows(Table wordTable, DataTable data, bool laBaoCaoQuy)
        {
            var rows = wordTable.Elements<TableRow>().ToList();
            if (rows.Count < 2) return;

            TableRow templateRow = rows[1];

            int tongGiaoDich = 0;
            int tongSoLuong = 0;
            double tongDoanhThu = 0;

            foreach (DataRow dr in data.Rows)
            {
                var newRow = (TableRow)templateRow.CloneNode(true);
                int soGD = Convert.ToInt32(dr["SoGiaoDich"]);
                int slBan = Convert.ToInt32(dr["TongSoLuongBan"]);
                double doanhThu = Convert.ToDouble(dr["TongDoanhThu"]);

                tongGiaoDich += soGD;
                tongSoLuong += slBan;
                tongDoanhThu += doanhThu;

                if (laBaoCaoQuy)
                {
                    SetRowCells(newRow, new[]
                    {
                        dr["Nam"].ToString()!,
                        dr["Quy"].ToString()!,
                        soGD.ToString("N0"),
                        slBan.ToString("N0"),
                        doanhThu.ToString("N0")
                    });
                }
                else
                {
                    SetRowCells(newRow, new[]
                    {
                        dr["Nam"].ToString()!,
                        soGD.ToString("N0"),
                        slBan.ToString("N0"),
                        doanhThu.ToString("N0")
                    });
                }

                wordTable.AppendChild(newRow);
            }

            // Append bold Total summary row
            var totalRow = (TableRow)templateRow.CloneNode(true);
            if (laBaoCaoQuy)
            {
                SetRowCells(totalRow, new[]
                {
                    "Tổng",
                    "-",
                    tongGiaoDich.ToString("N0"),
                    tongSoLuong.ToString("N0"),
                    tongDoanhThu.ToString("N0")
                }, makeBold: true);
            }
            else
            {
                SetRowCells(totalRow, new[]
                {
                    "Tổng",
                    tongGiaoDich.ToString("N0"),
                    tongSoLuong.ToString("N0"),
                    tongDoanhThu.ToString("N0")
                }, makeBold: true);
            }
            wordTable.AppendChild(totalRow);

            templateRow.Remove();
        }

        private static void SetRowCells(TableRow row, string[] values, bool makeBold = false)
        {
            var cells = row.Elements<TableCell>().ToList();
            for (int i = 0; i < cells.Count && i < values.Length; i++)
            {
                var p = cells[i].Elements<Paragraph>().FirstOrDefault();
                if (p == null) continue;

                var runs = p.Elements<Run>().ToList();
                Run run;
                if (runs.Count > 0)
                {
                    run = runs[0];
                    for (int r = runs.Count - 1; r >= 1; r--)
                        runs[r].Remove();
                }
                else
                {
                    run = p.AppendChild(new Run());
                }

                if (makeBold)
                {
                    var rPr = run.RunProperties ?? run.PrependChild(new RunProperties());
                    if (rPr.GetFirstChild<Bold>() == null) rPr.AppendChild(new Bold());
                    if (rPr.GetFirstChild<BoldComplexScript>() == null) rPr.AppendChild(new BoldComplexScript());
                }

                var t = run.GetFirstChild<Text>() ?? run.AppendChild(new Text());
                t.Space = SpaceProcessingModeValues.Preserve;
                t.Text = values[i];
            }
        }

        private static void RemoveSectionByLabel(Body body, string labelPrefix, Table tableToRemove)
        {
            var labelParagraph = body.Elements<Paragraph>()
                .FirstOrDefault(p => p.InnerText.Trim().StartsWith(labelPrefix, StringComparison.OrdinalIgnoreCase));
            labelParagraph?.Remove();
            tableToRemove.Remove();
        }

        private static bool TryConvertWordToPdf(string docxPath, string pdfPath)
        {
            Type wordType = Type.GetTypeFromProgID("Word.Application");
            if (wordType == null) return false;

            dynamic wordApp = null;
            dynamic doc = null;
            try
            {
                wordApp = Activator.CreateInstance(wordType);
                wordApp.Visible = false;
                wordApp.DisplayAlerts = 0;
                doc = wordApp.Documents.Open(docxPath, ReadOnly: true, Visible: false);
                doc.ExportAsFixedFormat(pdfPath, 17); // 17 = wdExportFormatPDF
                return File.Exists(pdfPath);
            }
            catch
            {
                return false;
            }
            finally
            {
                try { if (doc != null) doc.Close(false); } catch { }
                try { if (wordApp != null) wordApp.Quit(false); } catch { }
                if (doc != null) Marshal.ReleaseComObject(doc);
                if (wordApp != null) Marshal.ReleaseComObject(wordApp);
            }
        }
    }
}
