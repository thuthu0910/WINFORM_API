using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForm_CK.Models;
using Guna.Charts.WinForms;
using Guna.Charts.Interfaces;
using WinForm_CK;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinForm_CK
{
    public partial class TrangChu : Form
    {
        private ApiService apiService;
        private List<UngVien> listUngVien = new List<UngVien>();
        private List<ViTri> listViTri = new List<ViTri>();
        private Guna.UI2.WinForms.Guna2HtmlLabel[] labelViTri;
        private Guna.UI2.WinForms.Guna2ProgressBar[] progressBars;
        private System.Windows.Forms.ToolTip toolTip; // Thêm ToolTip
        private DateTime lastResizeTime = DateTime.MinValue;
        private const int RESIZE_DELAY = 50; // Delay 50ms để tránh resize liên tục
        private Timer resizeTimer;
        public TrangChu()
        {
            InitializeComponent();
            apiService = new ApiService();
            InitializeStatisticControls();
            InitializeToolTip();

            // Khởi tạo resize timer
            resizeTimer = new Timer();
            resizeTimer.Interval = RESIZE_DELAY;
            resizeTimer.Tick += ResizeTimer_Tick;

            // Chỉ đăng ký sự kiện Load và FormClosed, bỏ Resize
            this.Load += TrangChu_Load;
            this.FormClosed += TrangChu_FormClosed;

            // Đăng ký sự kiện resize với debounce
            this.Resize += TrangChu_Resize_Debounced;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Nếu có chart, dispose nó
                if (gunaChart != null)
                {
                    gunaChart.Dispose();
                    gunaChart = null;
                }

                components?.Dispose();
            }
            base.Dispose(disposing);
        }
        // Sự kiện resize với debounce để tránh gọi liên tục
        private void TrangChu_Resize_Debounced(object sender, EventArgs e)
        {
            lastResizeTime = DateTime.Now;

            if (!resizeTimer.Enabled)
            {
                resizeTimer.Start();
            }
        }

        private void ResizeTimer_Tick(object sender, EventArgs e)
        {
            // Chỉ thực hiện resize nếu đã ngừng resize được ít nhất RESIZE_DELAY ms
            if (DateTime.Now.Subtract(lastResizeTime).TotalMilliseconds >= RESIZE_DELAY)
            {
                resizeTimer.Stop();
                AdjustPanelSizes(); // Gọi logic resize thực sự
            }
        }

        // Khởi tạo ToolTip
        private void InitializeToolTip()
        {
            toolTip = new System.Windows.Forms.ToolTip();
            toolTip.AutoPopDelay = 5000; // Hiển thị trong 5 giây
            toolTip.InitialDelay = 500;  // Delay 0.5 giây trước khi hiển thị
            toolTip.ReshowDelay = 100;   // Delay khi hiển thị lại
            toolTip.ShowAlways = true;   // Luôn hiển thị tooltip
        }

        // Sự kiện khi form được load
        private async void TrangChu_Load(object sender, EventArgs e)
        {
            AdjustPanelSizes();
            await LoadStatistics();

            // Đăng ký sự kiện DataChanged từ FormMain
            if (this.TopLevelControl is FormMain mainForm)
            {
                mainForm.DataChanged += async (s, args) =>
                {
                    if (args.EntityType == "ViTri" || args.EntityType == "UngVien")
                    {
                        await RefreshStatistics(); // Làm mới thống kê khi có thay đổi
                    }
                };
            }
        }

        // Sự kiện khi form thay đổi kích thước
        private void TrangChu_Resize(object sender, EventArgs e)
        {
            AdjustPanelSizes();
        }

        // Hàm điều chỉnh kích thước các panel
        private void AdjustPanelSizes()
        {
            try
            {
                // Kiểm tra nếu panel không visible thì không cần resize
                if (!this.Visible || panelThontin.Width <= 0 || panelThontin.Height <= 0)
                    return;

                // Cache các giá trị để tránh tính toán lặp lại
                int leftMargin = 29;
                int rightMargin = 36;
                int topMargin = 28;
                int bottomMargin = 12;
                int spaceBetweenPanels = 46;

                int availableWidth = panelThontin.Width - leftMargin - rightMargin;
                int availableHeight = panelThontin.Height - topMargin - bottomMargin;

                // Kiểm tra kích thước hợp lệ
                if (availableWidth <= 0 || availableHeight <= 0)
                    return;

                double chartPanelRatio = 0.60;
                int chartPanelWidth = (int)((availableWidth - spaceBetweenPanels) * chartPanelRatio);
                int rightPanelWidth = availableWidth - spaceBetweenPanels - chartPanelWidth;

                // Đảm bảo kích thước tối thiểu
                int minChartWidth = 400;
                int minRightWidth = 200;

                if (chartPanelWidth < minChartWidth)
                {
                    chartPanelWidth = minChartWidth;
                    rightPanelWidth = availableWidth - spaceBetweenPanels - chartPanelWidth;
                    if (rightPanelWidth < minRightWidth)
                    {
                        rightPanelWidth = minRightWidth;
                    }
                }

                if (rightPanelWidth < minRightWidth)
                {
                    rightPanelWidth = minRightWidth;
                    chartPanelWidth = availableWidth - spaceBetweenPanels - rightPanelWidth;
                }

                // Suspend layout để tăng performance
                panelThontin.SuspendLayout();

                try
                {
                    // Cập nhật vị trí và kích thước
                    panelChart.SetBounds(leftMargin, topMargin, chartPanelWidth, availableHeight);

                    int rightPanelX = leftMargin + chartPanelWidth + spaceBetweenPanels;
                    panelPhai.SetBounds(rightPanelX, topMargin, rightPanelWidth, availableHeight);

                    // Điều chỉnh các panel con
                    AdjustInnerPanels();
                }
                finally
                {
                    panelThontin.ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi điều chỉnh kích thước panel: {ex.Message}");
            }
        }

        // Hàm điều chỉnh các panel con bên trong
        private void AdjustInnerPanels()
        {
            // Suspend layout để tăng performance
            panelChart.SuspendLayout();
            panelPhai.SuspendLayout();

            try
            {
                // Điều chỉnh panel con trong panelChart
                if (panelTrangThai != null && panelChart.Controls.Contains(panelTrangThai))
                {
                    panelTrangThai.Width = panelChart.Width;
                }

                if (panelChuaBieuDo != null && panelChart.Controls.Contains(panelChuaBieuDo))
                {
                    panelChuaBieuDo.Width = panelChart.Width;
                    panelChuaBieuDo.Height = panelChart.Height - (panelTrangThai?.Height ?? 0);
                }

                // Điều chỉnh panel con trong panelPhai
                if (panel != null && panelPhai.Controls.Contains(panel))
                {
                    panel.Width = panelPhai.Width;
                }

                if (panelTienDoTuyenDung != null && panelPhai.Controls.Contains(panelTienDoTuyenDung))
                {
                    panelTienDoTuyenDung.Width = panelPhai.Width;
                    panelTienDoTuyenDung.Height = panelPhai.Height - (panel?.Height ?? 0);

                    // Tối ưu hóa việc điều chỉnh progress bars
                    AdjustProgressBars();
                }
            }
            finally
            {
                panelChart.ResumeLayout(true);
                panelPhai.ResumeLayout(true);
            }
        }

        private void AdjustProgressBars()
        {
            if (panelTienDoTuyenDung == null || labelViTri == null || progressBars == null)
                return;

            int leftMargin = 19;
            int rightMargin = 19;
            int gapBetweenLabelAndBar = 10;
            int availableWidth = panelTienDoTuyenDung.Width - leftMargin - rightMargin;

            if (availableWidth <= 0) return;

            // Tìm chiều rộng label tối đa chỉ từ các label visible
            int maxLabelWidth = 0;
            using (Graphics g = panelTienDoTuyenDung.CreateGraphics())
            {
                foreach (var label in labelViTri)
                {
                    if (label != null && label.Visible && !string.IsNullOrEmpty(label.Text))
                    {
                        SizeF textSize = g.MeasureString(label.Text, label.Font);
                        maxLabelWidth = Math.Max(maxLabelWidth, (int)Math.Ceiling(textSize.Width));
                    }
                }
            }

            maxLabelWidth = Math.Min(maxLabelWidth, (int)(availableWidth * 0.4));

            // Cập nhật vị trí cho các controls
            panelTienDoTuyenDung.SuspendLayout();
            try
            {
                for (int i = 0; i < labelViTri.Length && i < progressBars.Length; i++)
                {
                    if (labelViTri[i] != null && labelViTri[i].Visible)
                    {
                        labelViTri[i].SetBounds(leftMargin, labelViTri[i].Location.Y, maxLabelWidth, labelViTri[i].Height);

                        int progressBarX = leftMargin + maxLabelWidth + gapBetweenLabelAndBar;
                        int progressBarWidth = availableWidth - maxLabelWidth - gapBetweenLabelAndBar;

                        if (progressBars[i] != null)
                        {
                            progressBars[i].SetBounds(progressBarX, progressBars[i].Location.Y, progressBarWidth, progressBars[i].Height);
                        }
                    }
                }
            }
            finally
            {
                panelTienDoTuyenDung.ResumeLayout(true);
            }
        }
        // Hàm tính toán kích thước tối ưu dựa trên nội dung
        private void OptimizePanelSizes()
        {
            int numberOfPositions = listViTri.Count;

            // Điều chỉnh chiều cao của panelPhai dựa trên số lượng vị trí
            if (numberOfPositions > 0 && numberOfPositions <= 7)
            {
                int itemHeight = 55; // Chiều cao mỗi item (label + progress bar + margin)
                int headerHeight = 38; // Chiều cao header
                int padding = 20; // Padding

                int calculatedHeight = headerHeight + (numberOfPositions * itemHeight) + padding;

                // Đảm bảo không vượt quá chiều cao available
                int maxHeight = panelThontin.Height - 40;
                if (calculatedHeight > maxHeight)
                {
                    calculatedHeight = maxHeight;
                }
            }
        }

        // Hàm để đặt lại layout về mặc định
        private void ResetToDefaultLayout()
        {
            panelChart.Location = new Point(29, 28);
            panelChart.Size = new Size(558, 423);

            panelPhai.Location = new Point(637, 28);
            panelPhai.Size = new Size(254, 423);
        }

        private void InitializeStatisticControls()
        {
            // Khởi tạo mảng label và progress bar
            labelViTri = new Guna.UI2.WinForms.Guna2HtmlLabel[] { lbVt1, lbVt2, lbVt3, lbVt4, lbVt5, lbVt6, lbVt7, lbVt8, lbVt9, lbVt10, lbVt11, lbVt12, lbVt13, lbVt14, lbVt15 };
            progressBars = new Guna.UI2.WinForms.Guna2ProgressBar[] { prbar1, prbar2, prbar3, prbar4, prbar5, prbar6, prbar7, prbar8, prbar9, prbar10, prbar11, prbar12, prbar13, prbar14, prbar15 };

            // Đăng ký sự kiện tooltip cho các progress bar
            RegisterProgressBarTooltipEvents();
        }

        // Đăng ký sự kiện tooltip cho các progress bar
        private void RegisterProgressBarTooltipEvents()
        {
            for (int i = 0; i < progressBars.Length; i++)
            {
                int index = i; // Capture index for closure
                progressBars[i].MouseEnter += (sender, e) => ProgressBar_MouseEnter(sender, e, index);
                progressBars[i].MouseLeave += ProgressBar_MouseLeave;
            }
        }

        // Sự kiện khi chuột di vào progress bar
        private void ProgressBar_MouseEnter(object sender, EventArgs e, int index)
        {
            if (sender is Guna.UI2.WinForms.Guna2ProgressBar progressBar && progressBar.Visible)
            {
                string tooltipText = $"Đã tuyển: {progressBar.Value}/{progressBar.Maximum}";

                // Tính phần trăm hoàn thành
                double percentage = progressBar.Maximum > 0 ? (double)progressBar.Value / progressBar.Maximum * 100 : 0;
                tooltipText += $" ({percentage:F1}%)";

                // Thêm thông tin vị trí nếu có
                if (index < labelViTri.Length && labelViTri[index].Visible)
                {
                    tooltipText = $"{labelViTri[index].Text}\n{tooltipText}";
                }

                toolTip.SetToolTip(progressBar, tooltipText);
            }
        }

        // Sự kiện khi chuột rời khỏi progress bar
        private void ProgressBar_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2ProgressBar progressBar)
            {
                toolTip.SetToolTip(progressBar, null); // Xóa tooltip
            }
        }

        private async Task LoadStatistics()
        {
            await UpdateStatistics();
        }

        private async Task UpdateStatistics()
        {
            try
            {
                // Tải dữ liệu từ api
                listUngVien = await apiService.GetAllUngVien();
                listViTri = await apiService.GetAllViTri();

                // Cập nhật thống kê cơ bản
                UpdateBasicStatistics();

                // Cập nhật biểu đồ
                UpdateChart();

                // Cập nhật danh sách vị trí và progress bar
                UpdatePositionList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thống kê: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateBasicStatistics()
        {
            // 1.1. Tổng số vị trí (tất cả vị trí trong FormViTri)
            int tongSoViTri = listViTri.Count;
            lbTongSoViTriDangTuyen.Text = tongSoViTri.ToString();

            // Tổng số ứng viên
            int tongSoUngVien = listUngVien.Count;
            lbTongSoUngVien.Text = tongSoUngVien.ToString();

            // 1.2. Tỷ lệ tuyển đủ
            int tongSoLuongYeuCau = 0;
            foreach (var viTri in listViTri)
            {
                if (int.TryParse(viTri.SoLuong, out int soLuong))
                {
                    tongSoLuongYeuCau += soLuong;
                }
            }

            // Đếm số ứng viên đã tuyển
            int soUngVienDaTuyen = listUngVien.Count(uv => uv.TrangThai == "Đã tuyển");

            if (tongSoLuongYeuCau > 0)
            {
                double tyLe = (double)soUngVienDaTuyen / tongSoLuongYeuCau * 100;
                lbTyLeTuyenDu.Text = $"{tyLe:F1}%";
            }
            else
            {
                lbTyLeTuyenDu.Text = "0%";
            }
        }

        private void UpdateChart()
        {
            try
            {
                int soUngVienDangCho = listUngVien.Count(uv => uv.TrangThai == "Đang chờ");
                int soUngVienDaTuyen = listUngVien.Count(uv => uv.TrangThai == "Đã tuyển");
                int soUngVienTuChoi = listUngVien.Count(uv => uv.TrangThai == "Từ chối");

                gunaChart.Datasets.Clear();

                var dataset = new GunaBarDataset();
                dataset.Label = "Trạng thái ứng viên";
                dataset.DataPoints.Add("Đang chờ", soUngVienDangCho);
                dataset.DataPoints.Add("Đã tuyển", soUngVienDaTuyen);
                dataset.DataPoints.Add("Từ chối", soUngVienTuChoi);

                dataset.FillColors.Add(Color.FromArgb(255, 245, 158, 11));  // Vàng
                dataset.FillColors.Add(ColorTranslator.FromHtml("#10B981")); // Xanh
                dataset.FillColors.Add(ColorTranslator.FromHtml("#e35a7c")); // Đỏ

                gunaChart.Datasets.Add(dataset);

                // Cấu hình trục Y để hiển thị số nguyên
                int maxValue = Math.Max(Math.Max(soUngVienDangCho, soUngVienDaTuyen), soUngVienTuChoi);

                gunaChart.YAxes.Ticks.BeginAtZero = true;
                gunaChart.YAxes.Ticks.Minimum = 0.0;
                gunaChart.YAxes.Ticks.HasMinimum = true;
                gunaChart.YAxes.Ticks.Display = true;

                // Tính Maximum tối ưu - version C# 7.3
                double calculatedMax;
                if (maxValue == 0)
                {
                    calculatedMax = 5.0;
                }
                else if (maxValue <= 8)
                {
                    calculatedMax = 8.0;
                }
                else if (maxValue <= 10)
                {
                    calculatedMax = 10.0;
                }
                else if (maxValue <= 12)
                {
                    calculatedMax = 12.0;
                }
                else if (maxValue <= 15)
                {
                    calculatedMax = 15.0;
                }
                else if (maxValue <= 20)
                {
                    calculatedMax = 20.0;
                }
                else if (maxValue <= 25)
                {
                    calculatedMax = 25.0;
                }
                else if (maxValue <= 30)
                {
                    calculatedMax = 30.0;
                }
                else if (maxValue <= 40)
                {
                    calculatedMax = 40.0;
                }
                else if (maxValue <= 50)
                {
                    calculatedMax = 50.0;
                }
                else
                {
                    // Với số lớn hơn, làm tròn lên bội số của 10 hoặc 20
                    int increment = maxValue <= 100 ? 10 : 20;
                    calculatedMax = Math.Ceiling((double)maxValue / increment) * increment;
                }

                gunaChart.YAxes.Ticks.Maximum = calculatedMax;
                gunaChart.YAxes.Ticks.HasMaximum = true;

                gunaChart.Legend.Display = false;
                gunaChart.Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật biểu đồ: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UpdatePositionList()
        {
            try
            {
                // Lấy 15 vị trí gần nhất
                var viTriCanHienThi = listViTri.Take(15).ToList();

                // Ẩn tất cả label và progress bar trước
                for (int i = 0; i < labelViTri.Length; i++)
                {
                    labelViTri[i].Visible = false;
                    progressBars[i].Visible = false;
                }

                // Hiển thị các vị trí có dữ liệu
                for (int i = 0; i < viTriCanHienThi.Count && i < labelViTri.Length; i++)
                {
                    var viTri = viTriCanHienThi[i];

                    // Hiển thị tên vị trí
                    labelViTri[i].Text = viTri.TenViTri;
                    labelViTri[i].Visible = true;

                    // Cập nhật progress bar
                    progressBars[i].Visible = true;

                    // Thiết lập giá trị maximum
                    if (int.TryParse(viTri.SoLuong, out int soLuongYeuCau))
                    {
                        progressBars[i].Maximum = soLuongYeuCau;
                    }
                    else
                    {
                        progressBars[i].Maximum = 1;
                    }

                    // Đếm số ứng viên đã tuyển
                    int soUngVienDaTuyen = listUngVien.Count(uv =>
                        uv.TrangThai == "Đã tuyển" && uv.ViTri == viTri.TenViTri);

                    progressBars[i].Value = Math.Min(soUngVienDaTuyen, progressBars[i].Maximum);

                    // Thiết lập màu sắc progress bar
                    Color[] colors = new Color[]
                    {
                        ColorTranslator.FromHtml("#14B8A6"), // Teal đậm - Chủ đạo
                        ColorTranslator.FromHtml("#10B981"), // Xanh lá - Hired
                        ColorTranslator.FromHtml("#F59E0B"), // Vàng - Part-Time
                        ColorTranslator.FromHtml("#F87171"), // Đỏ nhạt - Internship
                        ColorTranslator.FromHtml("#3B82F6"), // Xanh dương - Applied
                        ColorTranslator.FromHtml("#8B5CF6"), // Tím - Offer
                        ColorTranslator.FromHtml("#EF4444"), // Đỏ - Thất bại
                        ColorTranslator.FromHtml("#6EE7B7"), // Teal mint - phụ
                        ColorTranslator.FromHtml("#A7F3D0"), // Teal nhạt - phụ
                        ColorTranslator.FromHtml("#FDE68A"), // Vàng nhạt - phụ
                        ColorTranslator.FromHtml("#C084FC"), // Tím nhạt - phụ
                        ColorTranslator.FromHtml("#60A5FA"), // Xanh dương nhạt - phụ
                        ColorTranslator.FromHtml("#FB7185"), // Đỏ hồng - phụ
                        ColorTranslator.FromHtml("#0F766E"), // Teal rất đậm - phụ đậm
                        ColorTranslator.FromHtml("#2563EB"), // Xanh dương đậm - phụ đậm
                    };
                    progressBars[i].ProgressColor = colors[i % colors.Length];
                }

                // Gọi lại AdjustInnerPanels để đảm bảo layout được cập nhật
                AdjustInnerPanels();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật danh sách vị trí: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức public để làm mới thống kê
        public async Task RefreshStatistics()
        {
            await UpdateStatistics();
        }

        // Giải phóng tài nguyên tooltip khi form đóng
        private void TrangChu_FormClosed(object sender, FormClosedEventArgs e)
        {
            resizeTimer?.Stop();
            resizeTimer?.Dispose();
            toolTip?.Dispose();
        }

    }
}