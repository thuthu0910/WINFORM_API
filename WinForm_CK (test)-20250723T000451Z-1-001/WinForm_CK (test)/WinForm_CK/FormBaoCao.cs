using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WinForm_CK.Models;
using Excel = Microsoft.Office.Interop.Excel;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;


namespace WinForm_CK
{
    public partial class FormBaoCao : Form
    {
        ApiService apiService;
        private List<UngVien> danhSachUngVien = new List<UngVien>();
        private List<ViTri> danhSachViTri = new List<ViTri>();
        private List<BaoCao> danhSachBaoCao = new List<BaoCao>();
        private bool sapXepTangDan = true;

        public FormBaoCao()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        private async void FormBaoCao_Load(object sender, EventArgs e)
        {
            await LoadData();
            InitializeComboBoxViTri();
            await TinhToanBaoCao();



        }

        private async Task LoadData()
        {
            try
            {
                // Lấy dữ liệu từ Firebase
                danhSachUngVien = await apiService.GetAllUngVien();
                danhSachViTri = await apiService.GetAllViTri();

                // Thiết lập DataGridView
                dgvBaoCao.AutoGenerateColumns = false;
                dgvBaoCao.ColumnHeadersHeight = 40;
                dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgvBaoCao.RowTemplate.Height = 40;

                // Tạo các cột cho DataGridView
                TaoCotDataGridView();

                DinhDangDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaoCotDataGridView()
        {
            dgvBaoCao.Columns.Clear();

            dgvBaoCao.Columns.Add("ViTri", "Vị trí");
            dgvBaoCao.Columns.Add("SoLuongTuyen", "Số lượng tuyển");
            dgvBaoCao.Columns.Add("SoUngVien", "Số ứng viên");
            dgvBaoCao.Columns.Add("DaTuyen", "Đã tuyển");
            dgvBaoCao.Columns.Add("BiLoai", "Bị loại");
            dgvBaoCao.Columns.Add("TyLeTuyenDu", "Tỷ lệ tuyển đủ");

            // Thiết lập độ rộng cột
            dgvBaoCao.Columns["ViTri"].Width = 200;
            dgvBaoCao.Columns["SoLuongTuyen"].Width = 120;
            dgvBaoCao.Columns["SoUngVien"].Width = 120;
            dgvBaoCao.Columns["DaTuyen"].Width = 100;
            dgvBaoCao.Columns["BiLoai"].Width = 100;
            dgvBaoCao.Columns["TyLeTuyenDu"].Width = 150;
        }

        private void InitializeComboBoxViTri()
        {
            cbViTri.Items.Clear();
            cbViTri.Items.Add("Tất cả");

            // Thêm các vị trí từ danh sách vị trí
            foreach (var viTri in danhSachViTri)
            {
                cbViTri.Items.Add(viTri.TenViTri);
            }

            cbViTri.SelectedIndex = 0; // Mặc định chọn "Tất cả"
            cbViTri.SelectedIndexChanged += CbViTri_SelectedIndexChanged;
        }

        private async void CbViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            await CapNhatBieuDoVaThongSo();
            await CapNhatDataGridView();
        }

        private async Task CapNhatBieuDoVaThongSo()
        {

            string viTriDuocChon = cbViTri.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(viTriDuocChon))
                return;

            if (viTriDuocChon == "Tất cả")
            {
                // Hiển thị thống kê tổng hợp
                int tongDaTuyen = danhSachUngVien.Count(uv => uv.TrangThai == "Đã tuyển");
                int tongSoLuongTuyen = danhSachViTri.Sum(vt => int.TryParse(vt.SoLuong, out int sl) ? sl : 0);

                // Cập nhật biểu đồ
                circleProgressBar.Maximum = tongSoLuongTuyen;
                circleProgressBar.Value = tongDaTuyen;

                // Cập nhật label thông số
                lbThongSo.Text = $"Số ứng viên đã tuyển: {tongDaTuyen}/{tongSoLuongTuyen}";
            }
            else
            {
                // Hiển thị thống kê cho vị trí cụ thể
                var ungVienTheoViTri = danhSachUngVien.Where(uv => uv.ViTri == viTriDuocChon).ToList();
                var viTri = danhSachViTri.FirstOrDefault(vt => vt.TenViTri == viTriDuocChon);

                int soDaTuyen = ungVienTheoViTri.Count(uv => uv.TrangThai == "Đã tuyển");
                int soLuongTuyen = viTri != null ? (int.TryParse(viTri.SoLuong, out int sl) ? sl : 0) : 0;

                // Cập nhật biểu đồ
                circleProgressBar.Maximum = soLuongTuyen > 0 ? soLuongTuyen : 1;
                circleProgressBar.Value = soDaTuyen;

                // Cập nhật label thông số
                lbThongSo.Text = $"Số ứng viên đã tuyển: {soDaTuyen}/{soLuongTuyen}";
            }
            lbThongSo.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
        }

        private async Task CapNhatDataGridView()
        {
            string viTriDuocChon = cbViTri.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(viTriDuocChon))
                return;

            dgvBaoCao.Rows.Clear();
            danhSachBaoCao.Clear();

            // Tạo danh sách tạm để tránh lỗi collection modified
            var baoCaoTemp = new List<BaoCao>();

            if (viTriDuocChon == "Tất cả")
            {
                // Hiển thị tất cả vị trí
                foreach (var viTri in danhSachViTri)
                {
                    var baoCao = TinhToanBaoCaoChoViTri(viTri.TenViTri);
                    if (baoCao != null)
                    {
                        baoCaoTemp.Add(baoCao);
                        ThemDongVaoDataGridView(baoCao);
                    }
                }
            }
            else
            {
                // Hiển thị vị trí được chọn
                var baoCao = TinhToanBaoCaoChoViTri(viTriDuocChon);
                if (baoCao != null)
                {
                    baoCaoTemp.Add(baoCao);
                    ThemDongVaoDataGridView(baoCao);
                }
            }

            // Thêm vào danh sách chính sau khi hoàn thành
            danhSachBaoCao.AddRange(baoCaoTemp);

            // Lưu dữ liệu báo cáo vào Firebase
            await LuuBaoCaoVaoFirebase();
        }

        private BaoCao TinhToanBaoCaoChoViTri(string tenViTri)
        {
            var viTri = danhSachViTri.FirstOrDefault(vt => vt.TenViTri == tenViTri);
            if (viTri == null)
                return null;

            var ungVienTheoViTri = danhSachUngVien.Where(uv => uv.ViTri == tenViTri).ToList();

            int soLuongTuyen = int.TryParse(viTri.SoLuong, out int sl) ? sl : 0;
            int soUngVien = ungVienTheoViTri.Count;
            int daTuyen = ungVienTheoViTri.Count(uv => uv.TrangThai == "Đã tuyển");
            int biLoai = ungVienTheoViTri.Count(uv => uv.TrangThai == "Từ chối");

            // Tính tỷ lệ tuyển đủ
            string tyLeTuyenDu = soLuongTuyen > 0 ?
                $"{Math.Round((double)daTuyen / soLuongTuyen * 100, 1)}%" : "0%";

            return new BaoCao
            {
                ViTri = tenViTri,
                SoLuongTuyen = soLuongTuyen,
                SoUngVien = soUngVien,
                DaTuyen = daTuyen,
                BiLoai = biLoai,
                TyLeTuyenDu = tyLeTuyenDu
            };
        }

        private void ThemDongVaoDataGridView(BaoCao baoCao)
        {
            int rowIndex = dgvBaoCao.Rows.Add();
            DataGridViewRow row = dgvBaoCao.Rows[rowIndex];

            row.Cells["ViTri"].Value = baoCao.ViTri;
            row.Cells["SoLuongTuyen"].Value = baoCao.SoLuongTuyen;
            row.Cells["SoUngVien"].Value = baoCao.SoUngVien;
            row.Cells["DaTuyen"].Value = baoCao.DaTuyen;
            row.Cells["BiLoai"].Value = baoCao.BiLoai;
            row.Cells["TyLeTuyenDu"].Value = baoCao.TyLeTuyenDu;
        }

        private async Task LuuBaoCaoVaoFirebase()
        {
            try
            {
                if (danhSachBaoCao == null || !danhSachBaoCao.Any())
                {
                    // Nếu danh sách báo cáo trống, tạo lại dữ liệu báo cáo
                    await TaoLaiBaoCao();
                }

                // Tạo một bản copy của danh sách để tránh lỗi collection modified
                var baoCaoList = danhSachBaoCao.ToList();
                int soLuongDaLuu = 0;

                // Lưu từng báo cáo vào Firebase
                foreach (var baoCao in baoCaoList)
                {
                    try
                    {
                        // Tạo ID mới cho báo cáo nếu chưa có
                        if (string.IsNullOrEmpty(baoCao.Id))
                        {
                            baoCao.Id = Guid.NewGuid().ToString();
                        }

                        await apiService.AddBaoCao(baoCao);
                        soLuongDaLuu++;
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi cho từng báo cáo cụ thể nhưng vẫn tiếp tục
                        Console.WriteLine($"Lỗi khi lưu báo cáo cho vị trí {baoCao.ViTri}: {ex.Message}");
                    }
                }

                if (soLuongDaLuu > 0)
                {
                    Console.WriteLine($"Đã lưu thành công {soLuongDaLuu}/{baoCaoList.Count} báo cáo vào Firebase");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lưu báo cáo vào Firebase: {ex.Message}");
            }
        }

        // Phương thức phụ trợ để tạo lại danh sách báo cáo nếu cần
        private async Task TaoLaiBaoCao()
        {
            try
            {
                danhSachBaoCao.Clear();

                string viTriDuocChon = cbViTri.SelectedItem?.ToString();

                if (viTriDuocChon == "Tất cả" || string.IsNullOrEmpty(viTriDuocChon))
                {
                    // Tạo báo cáo cho tất cả vị trí
                    foreach (var viTri in danhSachViTri)
                    {
                        var baoCao = TinhToanBaoCaoChoViTri(viTri.TenViTri);
                        if (baoCao != null)
                        {
                            // Đảm bảo có ID cho báo cáo
                            if (string.IsNullOrEmpty(baoCao.Id))
                            {
                                baoCao.Id = Guid.NewGuid().ToString();
                            }
                            danhSachBaoCao.Add(baoCao);
                        }
                    }
                }
                else
                {
                    // Tạo báo cáo cho vị trí được chọn
                    var baoCao = TinhToanBaoCaoChoViTri(viTriDuocChon);
                    if (baoCao != null)
                    {
                        // Đảm bảo có ID cho báo cáo
                        if (string.IsNullOrEmpty(baoCao.Id))
                        {
                            baoCao.Id = Guid.NewGuid().ToString();
                        }
                        danhSachBaoCao.Add(baoCao);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tạo lại danh sách báo cáo: {ex.Message}");
            }
        }

        private async Task TinhToanBaoCao()
        {
            await CapNhatBieuDoVaThongSo();
            await CapNhatDataGridView();
            dgvBaoCao.ClearSelection(); // Tắt chọn dòng đầu tiên
        }

        private void DinhDangDataGridView()
        {
            dgvBaoCao.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 12, FontStyle.Bold);
            dgvBaoCao.RowTemplate.Height = 40;

            // Padding cho header và dữ liệu
            dgvBaoCao.ColumnHeadersDefaultCellStyle.Padding = new Padding(15, 0, 0, 0);
            var padding = new Padding(19, 0, 0, 0);

            foreach (DataGridViewColumn col in dgvBaoCao.Columns)
            {
                col.DefaultCellStyle.Padding = padding;
            }

            // Căn trái cho cột
            if (dgvBaoCao.Columns["ViTri"] != null)
                dgvBaoCao.Columns["ViTri"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (dgvBaoCao.Columns["SoLuongTuyen"] != null)
                dgvBaoCao.Columns["SoLuongTuyen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (dgvBaoCao.Columns["SoUngVien"] != null)
                dgvBaoCao.Columns["SoUngVien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (dgvBaoCao.Columns["DaTuyen"] != null)
                dgvBaoCao.Columns["DaTuyen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (dgvBaoCao.Columns["BiLoai"] != null)
                dgvBaoCao.Columns["BiLoai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (dgvBaoCao.Columns["TyLeTuyenDu"] != null)
                dgvBaoCao.Columns["TyLeTuyenDu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            // Đăng ký sự kiện để tô màu cho các cột số liệu
            dgvBaoCao.CellFormatting += DgvBaoCao_CellFormatting;
        }

        private void DgvBaoCao_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dgvBaoCao.Columns[e.ColumnIndex].Name;

                switch (columnName)
                {
                    case "DaTuyen":
                        e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 141, 76); // Xanh lá đậm
                        //e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        break;
                    case "BiLoai":
                        e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(211, 47, 47); // Đỏ
                        //e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        break;
                    case "TyLeTuyenDu":
                        e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 105, 217); // Xanh dương
                        //e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        break;
                }
            }
        }

        // Phương thức public để refresh dữ liệu từ form khác
        public async Task RefreshData()
        {
            await LoadData();
            await TinhToanBaoCao();
        }
        private void XuatWord_OpenXml(DataGridView dgv)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Word File|*.docx",
                FileName = "BaoCao.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (WordprocessingDocument doc = WordprocessingDocument.Create(sfd.FileName, WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                // Tiêu đề to + in đậm + căn giữa
                Paragraph title = new Paragraph(new Run(new Text("BÁO CÁO TUYỂN DỤNG")));
                title.ParagraphProperties = new ParagraphProperties(
                    new Justification() { Val = JustificationValues.Center },
                    new SpacingBetweenLines() { After = "200" });

                RunProperties titleRunProps = new RunProperties(
                    new Bold(),
                    new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "36" } // 18pt
                );
                title.GetFirstChild<Run>().PrependChild(titleRunProps);
                body.Append(title);

                // Tạo bảng
                Table table = new Table();

                // Border
                TableProperties props = new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = BorderValues.Single, Size = 4 },
                        new BottomBorder { Val = BorderValues.Single, Size = 4 },
                        new LeftBorder { Val = BorderValues.Single, Size = 4 },
                        new RightBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                    ));
                table.AppendChild(props);

                // Header - căn giữa, in đậm, font 12pt, độ rộng cột = 3000 (đơn vị twip ~ 2 inches)
                TableRow headerRow = new TableRow();
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    var p = new Paragraph(new Run(new Text(col.HeaderText ?? "")));
                    p.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });

                    var runProps = new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" });
                    p.GetFirstChild<Run>().PrependChild(runProps);

                    TableCell cell = new TableCell(p);
                    cell.TableCellProperties = new TableCellProperties(
                        new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "3000" }, // ~5.3 cm
                        new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                    );
                    headerRow.Append(cell);
                }
                table.Append(headerRow);

                // Dữ liệu
                foreach (DataGridViewRow dgvRow in dgv.Rows)
                {
                    if (dgvRow.IsNewRow) continue;

                    TableRow tr = new TableRow();
                    foreach (DataGridViewCell dgvCell in dgvRow.Cells)
                    {
                        string text = dgvCell.Value?.ToString() ?? "";
                        var p = new Paragraph(new Run(new Text(text)));
                        p.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });

                        RunProperties runProps = new RunProperties(
                            new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "22" } // 11pt
                        );
                        p.GetFirstChild<Run>().PrependChild(runProps);

                        TableCell cell = new TableCell(p);
                        cell.TableCellProperties = new TableCellProperties(
                            new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "3000" },
                            new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                        );
                        tr.Append(cell);
                    }
                    table.Append(tr);
                }

                body.Append(table);
            }

            MessageBox.Show("Xuất Word thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XuatPDF(DataGridView dgv)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = "BaoCao.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            PdfDocument document = new PdfDocument();
            document.Info.Title = "Báo cáo tuyển dụng";

            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XTextFormatter tf = new XTextFormatter(gfx);

            // Font
            XFont titleFont = new XFont("Segoe UI", 16, XFontStyle.Bold);
            XFont headerFont = new XFont("Segoe UI", 10, XFontStyle.Bold);
            XFont cellFont = new XFont("Segoe UI", 10, XFontStyle.Regular);

            double margin = 40;
            double y = margin + 20;
            double tableWidth = page.Width - 2 * margin;
            double[] colWidths = new double[dgv.Columns.Count];
            double defaultColWidth = tableWidth / dgv.Columns.Count;

            for (int i = 0; i < colWidths.Length; i++)
                colWidths[i] = defaultColWidth;

            // Tiêu đề căn giữa
            gfx.DrawString("BÁO CÁO TUYỂN DỤNG", titleFont, XBrushes.Black,
                new XRect(margin, margin, tableWidth, 30), XStringFormats.TopCenter);
            y += 40;

            double rowHeight = 24;

            // Header
            double x = margin;
            for (int c = 0; c < dgv.Columns.Count; c++)
            {
                var rect = new XRect(x, y, colWidths[c], rowHeight);
                gfx.DrawRectangle(XPens.Black, rect);
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(dgv.Columns[c].HeaderText, headerFont, XBrushes.Black, rect, XStringFormats.TopLeft);
                x += colWidths[c];
            }
            y += rowHeight;

            // Rows
            for (int r = 0; r < dgv.Rows.Count; r++)
            {
                if (dgv.Rows[r].IsNewRow) continue;

                x = margin;
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    string value = dgv.Rows[r].Cells[c].Value?.ToString() ?? "";
                    var rect = new XRect(x, y, colWidths[c], rowHeight * 2);

                    // Nền dòng xen kẽ
                    if (r % 2 == 1)
                        gfx.DrawRectangle(new XSolidBrush(XColors.LightGray), rect); // dòng lẻ: nền xám nhạt
                    else
                        gfx.DrawRectangle(XBrushes.White, rect); // dòng chẵn: nền trắng

                    gfx.DrawRectangle(XPens.Black, rect); // viền ô
                    tf.Alignment = XParagraphAlignment.Center;
                    tf.DrawString(value, cellFont, XBrushes.Black, rect, XStringFormats.TopLeft);

                    x += colWidths[c];
                }

                y += rowHeight * 2;

                // Tạo trang mới nếu hết chỗ
                if (y > page.Height - margin - rowHeight * 2)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    tf = new XTextFormatter(gfx);
                    y = margin;
                }
            }

            document.Save(sfd.FileName);
            MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XuatExcel(DataGridView dgv)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "BaoCao.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                var workbook = excelApp.Workbooks.Add(Type.Missing);
                var worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                worksheet.Name = "BaoCao";

                // Header in đậm
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    var cell = (Microsoft.Office.Interop.Excel.Range)worksheet.Cells[1, i + 1];
                    cell.Value = dgv.Columns[i].HeaderText;
                    cell.Font.Bold = true;
                    cell.Font.Size = 12;
                    cell.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                }

                // Data
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (dgv.Rows[i].IsNewRow) continue;
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgv.Rows[i].Cells[j].Value?.ToString() ?? "";
                    }
                }

                // AutoFit cột
                worksheet.Columns.AutoFit();

                workbook.SaveAs(sfd.FileName);
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra định dạng được chọn
                if (cbChonDinhDang.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn định dạng xuất báo cáo.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị loading
                btnXuatBaoCao.Enabled = false;
                btnXuatBaoCao.Text = "Đang xuất...";

                string dinhDang = cbChonDinhDang.SelectedItem.ToString();
                bool xuatFileThanhCong = false;

                // Xuất file theo định dạng được chọn
                switch (dinhDang)
                {
                    case "Word":
                        XuatWord_OpenXml(dgvBaoCao);
                        xuatFileThanhCong = true;
                        break;
                    case "Excel":
                        XuatExcel(dgvBaoCao);
                        xuatFileThanhCong = true;
                        break;
                    case "PDF":
                        XuatPDF(dgvBaoCao);
                        xuatFileThanhCong = true;
                        break;
                    default:
                        MessageBox.Show("Định dạng không được hỗ trợ.", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                // Nếu xuất file thành công, tiến hành lưu vào Firebase
                if (xuatFileThanhCong)
                {
                    await LuuBaoCaoVaoFirebase();

                    MessageBox.Show($"Xuất báo cáo {dinhDang} và lưu vào hệ thống thành công!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xuất báo cáo: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Khôi phục trạng thái button
                btnXuatBaoCao.Enabled = true;
                btnXuatBaoCao.Text = "Xuất báo cáo";
            }
        }

        private void gunaChart_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}