using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WinForm_CK.FirebaseService;
using static WinForm_CK.FormUngVien;
using WinForm_CK.Models;
using System.Windows.Forms.Design;
using WinForm_CK;

namespace WinForm_CK
{
    public partial class FormThemUngVien : Form
    {
        //ApiService apiService = new ApiService();
        /*
        Trước (Firebase):
        //await firebase.GetAllViTri();
        //await firebase.AddUngVien(uv);
        await firebase.UpdateUngVien(selectedId, uv);

        // Sau (API):
        await apiService.GetAllViTri();
        await apiService.AddUngVien(uv);
        await apiService.UpdateUngVien(selectedId, uv);
        */
        ApiService apiService = new ApiService();
        private UngVien existingUngVien;
        private bool isEditMode = false;
        private string selectedId = "";
        private List<ViTri> danhSachViTri = new List<ViTri>();

        public event EventHandler DataAdded;
        public event EventHandler DataUpdated;

        public FormThemUngVien()
        {
            InitializeComponent();
            InitializeForm();
        }

        public FormThemUngVien(UngVien uv, string id)
        {
            InitializeComponent();
            InitializeForm();
            existingUngVien = uv;
            selectedId = id;
            isEditMode = true;
            LoadExistingData();
        }

        private void InitializeForm()
        {
            this.Text = isEditMode ? "Sửa thông tin ứng viên" : "Thêm ứng viên mới";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private async void FormThemUngVien_Load(object sender, EventArgs e)
        {
            // Khởi tạo ComboBox Giới tính
            if (cboGioiTinh.Items.Count == 0)
            {
                cboGioiTinh.Items.Add("Nam");
                cboGioiTinh.Items.Add("Nữ");
            }

            // Khởi tạo ComboBox Trạng thái
            if (cbTrangThai.Items.Count == 0)
            {
                cbTrangThai.Items.Add("Đang chờ");
                cbTrangThai.Items.Add("Đã tuyển");
                cbTrangThai.Items.Add("Từ chối");
            }

            // Load danh sách vị trí từ Firebase
            await LoadDanhSachViTri();

            // Thiết lập trạng thái mặc định
            if (!isEditMode)
            {
                cbTrangThai.SelectedIndex = 0; // Mặc định "Đang chờ"
                cbTrangThai.Enabled = true;   // Không cho phép chỉnh sửa khi thêm mới
            }
            else
            {
                cbViTri.Text = existingUngVien.ViTri;
                cbTrangThai.Text = existingUngVien.TrangThai;
                cbTrangThai.Enabled = true;    // Cho phép chỉnh sửa khi sửa
            }

            txtHoTen.Focus();
        }

        // Thêm method để load danh sách vị trí từ Firebase
      
        private async Task LoadDanhSachViTri()
        {
            try
            {
                danhSachViTri = await apiService.GetAllViTri();

                // Clear ComboBox trước khi thêm
                cbViTri.Items.Clear();

                // Thêm các vị trí vào ComboBox
                foreach (var viTri in danhSachViTri)
                {
                    cbViTri.Items.Add(viTri.TenViTri);
                }

                // Thêm option để người dùng có thể nhập tự do
                cbViTri.DropDownStyle = ComboBoxStyle.DropDown;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách vị trí: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadExistingData()
        {
            if (existingUngVien != null)
            {
                txtHoTen.Text = existingUngVien.HoTen;
                txtSDT.Text = existingUngVien.SoDienThoai;
                txtEmail.Text = existingUngVien.Email;

                
                cbViTri.Text = existingUngVien.ViTri;

                cboGioiTinh.Text = existingUngVien.GioiTinh;

                // Load trạng thái
                if (!string.IsNullOrEmpty(existingUngVien.TrangThai))
                {
                    cbTrangThai.Text = existingUngVien.TrangThai;
                }
                else
                {
                    cbTrangThai.SelectedIndex = 0; // Mặc định "Đang chờ"
                }

                if (DateTime.TryParse(existingUngVien.NgaySinh, out DateTime ngaySinh))
                {
                    dtpNgaySinh.Value = ngaySinh;
                }
            }
        }

        private void ClearForm()
        {
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            cbViTri.SelectedIndex = -1; // Reset ComboBox về trạng thái chưa chọn
            cbViTri.Text = "";
            cboGioiTinh.SelectedIndex = -1;
            cbTrangThai.SelectedIndex = 0; // Mặc định "Đang chờ"
            dtpNgaySinh.Value = DateTime.Now;
        }

        private async Task<bool> ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Email không đúng định dạng!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cbViTri.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập vị trí!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbViTri.Focus();
                return false;
            }

            if (cboGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGioiTinh.Focus();
                return false;
            }

            if (cbTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTrangThai.Focus();
                return false;
            }

            // Kiểm tra trạng thái vị trí nếu chọn "Đã tuyển"
            if (cbTrangThai.Text == "Đã tuyển")
            {
                var viTriList = await apiService.GetAllViTri();
                var viTri = viTriList.FirstOrDefault(v => v.TenViTri == cbViTri.Text.Trim());
                if (viTri != null && viTri.TrangThai == "Đã đủ")
                {
                    MessageBox.Show($"Vị trí '{viTri.TenViTri}' đã đủ, không thể thêm hoặc sửa ứng viên với trạng thái 'Đã tuyển'!",
                                   "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbTrangThai.Focus();
                    return false;
                }
            }

            return true;
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (!await ValidateInput())
            {
                return;
            }

            try
            {
                var uv = new UngVien
                {
                    HoTen = txtHoTen.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    ViTri = cbViTri.Text.Trim(),
                    GioiTinh = cboGioiTinh.Text,
                    NgaySinh = dtpNgaySinh.Value.ToString("dd/MM/yyyy"),
                    TrangThai = cbTrangThai.Text
                };

                if (isEditMode && !string.IsNullOrEmpty(selectedId))
                {
                    uv.Id = selectedId;
                    if (existingUngVien != null && !string.IsNullOrEmpty(existingUngVien.NgayNopDon))
                    {
                        uv.NgayNopDon = existingUngVien.NgayNopDon;
                    }
                    else
                    {
                        uv.NgayNopDon = DateTime.Now.ToString("dd/MM/yyyy");
                    }

                    await apiService.UpdateUngVien(selectedId, uv);
                    DataUpdated?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("Đã cập nhật thông tin thành công!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cập nhật trạng thái vị trí nếu cần
                    await UpdateViTriStatusIfNeeded(uv.ViTri);
                }
                else
                {
                    uv.NgayNopDon = DateTime.Now.ToString("dd/MM/yyyy");
                    uv.TrangThai = "Đang chờ";

                    await apiService.AddUngVien(uv);
                    DataAdded?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("Đã thêm ứng viên thành công!", "Thông báo",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cập nhật trạng thái vị trí nếu cần
                    await UpdateViTriStatusIfNeeded(uv.ViTri);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private async Task UpdateViTriStatusIfNeeded(string tenViTri)
        {
            try
            {
                var viTriList = await apiService.GetAllViTri();
                var viTri = viTriList.FirstOrDefault(v => v.TenViTri == tenViTri);
                if (viTri != null)
                {
                    int soLuongDaTuyen = await apiService.CountDaTuyenByViTri(tenViTri);
                    int soLuongCanTuyen;
                    if (!int.TryParse(viTri.SoLuong, out soLuongCanTuyen))
                    {
                        MessageBox.Show($"Số lượng của vị trí '{viTri.TenViTri}' không hợp lệ!", "Lỗi",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (soLuongDaTuyen >= soLuongCanTuyen && viTri.TrangThai != "Đã đủ")
                    {
                        viTri.TrangThai = "Đã đủ";
                        await apiService.UpdateViTri(viTri.Id, viTri);

                        // Thông báo cho FormMain cập nhật thống kê
                        if (this.TopLevelControl is FormMain mainForm)
                        {
                            mainForm.RaiseDataChangedEvent("Update", "ViTri", viTri.Id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật trạng thái vị trí: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có thay đổi dữ liệu
            bool hasChanges = false;

            if (!isEditMode)
            {
                // Khi thêm mới, kiểm tra xem có field nào được điền không
                hasChanges = !string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                           !string.IsNullOrWhiteSpace(txtEmail.Text) ||
                           !string.IsNullOrWhiteSpace(txtSDT.Text) ||
                           !string.IsNullOrWhiteSpace(cbViTri.Text) ||
                           cboGioiTinh.SelectedIndex != -1;
            }
            else
            {
                // Khi sửa, kiểm tra xem có thay đổi so với dữ liệu gốc không
                if (existingUngVien != null)
                {
                    hasChanges = txtHoTen.Text.Trim() != existingUngVien.HoTen ||
                               txtEmail.Text.Trim() != existingUngVien.Email ||
                               txtSDT.Text.Trim() != existingUngVien.SoDienThoai ||
                               cbViTri.Text.Trim() != existingUngVien.ViTri ||
                               cboGioiTinh.Text != existingUngVien.GioiTinh ||
                               cbTrangThai.Text != existingUngVien.TrangThai ||
                               dtpNgaySinh.Value.ToString("dd/MM/yyyy") != existingUngVien.NgaySinh;
                }
            }

            if (hasChanges)
            {
                var result = MessageBox.Show("Bạn có chắc chắn muốn hủy? Dữ liệu sẽ không được lưu.",
                                            "Xác nhận",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }

        private void FormThemUngVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLuu_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnHuy_Click(sender, e);
            }
        }

        private void FormThemUngVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Có thể thêm logic xử lý khi form đóng
        }

        private void cbTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xử lý khi thay đổi trạng thái nếu cần
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        // Event handler cho ComboBox vị trí
        private void cbViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Có thể thêm logic xử lý khi thay đổi vị trí nếu cần
        }

        // Method để refresh danh sách vị trí (có thể gọi từ bên ngoài)
        public async Task RefreshDanhSachViTri()
        {
            await LoadDanhSachViTri();
        }
    }
}