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

namespace WinForm_CK
{
    public partial class FormMain : Form, IDataRefresh
    {
        private Guna.UI2.WinForms.Guna2Button currentGunaBtn = null;
        private Form currentFormChild;
        public event DataChangedEventHandler DataChanged; // Thêm sự kiện DataChanged
        
        public FormMain()
        {
            InitializeComponent();
            sideBarTimer.Interval = TIMER_INTERVAL;
            ApplyRoleBasedAccess();
        }
        
        private void FormMain_Resize(object sender, EventArgs e)
        {
            int maxWidth = 600;
            int newWidth = Math.Min(this.ClientSize.Width - 300, maxWidth);
        }

        private void OpenChildForm(Form childForm)
        {
            // Ngừng animation nếu đang chạy để tránh xung đột
            if (sideBarTimer.Enabled)
                sideBarTimer.Stop();

            // Đóng form cũ nếu có
            if (currentFormChild != null && !currentFormChild.IsDisposed)
            {
                try
                {
                    // Gọi Dispose() để giải phóng chart
                    currentFormChild.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đóng form cũ: " + ex.Message);
                }
            }

            // Gán form mới
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelChildForm.Controls.Clear();
            panelChildForm.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }


        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            //ActivateGunaButton(btnTrangChu);
            OpenChildForm(new TrangChu());
        }

        private void btnUngVien_Click(object sender, EventArgs e)
        {
            //ActivateGunaButton(btnUngVien);
            OpenChildForm(new FormUngVien());
        }

        private void btnViTri_Click(object sender, EventArgs e)
        {
            //ActivateGunaButton(btnViTri);
            OpenChildForm(new FormViTri());
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            //ActivateGunaButton(btnBaoCao);
            OpenChildForm(new FormBaoCao());
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            this.Resize += FormMain_Resize;
            //ActivateGunaButton(btnTrangChu);
            OpenChildForm(new TrangChu());
        }

        public void CapNhatComboBoxSapXep(List<string> items)
        {
            // Cập nhật combo box sắp xếp nếu cần
        }

        public void ResetComboBoxSapXep()
        {
            // Reset combo box sắp xếp nếu cần
        }

        public async Task RefreshAllForms()
        {
            // Refresh FormViTri
            if (currentFormChild is FormViTri formViTri)
            {
                await formViTri.LoadData();
            }

            // Refresh FormUngVien
            if (currentFormChild is FormUngVien formUngVien)
            {
                await formUngVien.LoadData();
            }
        }

        public async Task RefreshStatistics()
        {
            if (currentFormChild is TrangChu trangChu)
            {
                await trangChu.RefreshStatistics();
            }
        }

        public void OnDataChanged()
        {
            // Không cần triển khai nếu chỉ sử dụng để phát sự kiện
        }

        // Phương thức để phát sự kiện DataChanged
        public void RaiseDataChangedEvent(string action, string entityType, string entityId = null)
        {
            DataChanged?.Invoke(this, new DataChangedEventArgs(action, entityType, entityId));
        }

        bool sidebarExpand;
        private const int ANIMATION_SPEED = 15; // Tốc độ animation (pixels per tick)
        private const int TIMER_INTERVAL = 10; // ~60 FPS (1000ms/60 ≈ 16ms)

        // Trong constructor FormMain(), thêm dòng này:
        // sideBarTimer.Interval = TIMER_INTERVAL;

        private void sideBarTimer_Tick(object sender, EventArgs e)
        {
            int targetWidth = sidebarExpand ? panelButton.MinimumSize.Width : panelButton.MaximumSize.Width;
            int currentWidth = panelButton.Width;

            if (sidebarExpand)
            {
                // Đang thu nhỏ
                int newWidth = currentWidth - ANIMATION_SPEED;
                if (newWidth <= targetWidth)
                {
                    panelButton.Width = targetWidth;
                    sidebarExpand = false;
                    sideBarTimer.Stop();
                }
                else
                {
                    panelButton.Width = newWidth;
                }
            }
            else
            {
                // Đang mở rộng  
                int newWidth = currentWidth + ANIMATION_SPEED;
                if (newWidth >= targetWidth)
                {
                    panelButton.Width = targetWidth;
                    sidebarExpand = true;
                    sideBarTimer.Stop();
                }
                else
                {
                    panelButton.Width = newWidth;
                }
            }
        }
        private void MenuButton_Click(object sender, EventArgs e)
        {
            sideBarTimer.Start();
        }
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Program.CurrentUser = null;
                FormDangNhap formDangNhap = new FormDangNhap();
                formDangNhap.Show();
                this.Close();
            }
        }
        private void ApplyRoleBasedAccess()
        {
            // Kiểm tra null để tránh lỗi nếu CurrentUser chưa được gán
            if (Program.CurrentUser == null)
            {
                MessageBox.Show("Không tìm thấy thông tin người dùng. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormDangNhap formDangNhap = new FormDangNhap();
                formDangNhap.Show();
                this.Close();
                return;
            }

            // Phân quyền: Ẩn và vô hiệu hóa nút Báo Cáo cho Nhân viên
            if (Program.CurrentUser.VaiTro == "NhanVien")
            {
                btnBaoCao.Enabled = false; // Vô hiệu hóa nút
                btnBaoCao.Visible = false; // Ẩn nút khỏi giao diện
            }
        }
    }
}