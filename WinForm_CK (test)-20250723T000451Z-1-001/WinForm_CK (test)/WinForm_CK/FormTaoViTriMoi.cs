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
    public partial class FormTaoViTriMoi : Form
    {
        ApiService apiService = new ApiService();
        private ViTri viTriCanSua = null; // Null = thêm mới, có dữ liệu = sửa
        private bool isEditMode = false;

        public event EventHandler DataAdded;
        public event EventHandler DataUpdated;

        // Constructor cho chế độ thêm mới
        public FormTaoViTriMoi()
        {
            InitializeComponent();
            apiService = new ApiService();
            isEditMode = false;
            this.Text = "Thêm vị trí mới";
        }

        // Constructor cho chế độ sửa
        public FormTaoViTriMoi(ViTri viTri)
        {
            InitializeComponent();
            apiService = new ApiService();
            viTriCanSua = viTri;
            isEditMode = true;
            this.Text = "Sửa vị trí";
        }

        private void FormTaoViTriMoi_Load(object sender, EventArgs e)
        {
            // Thiết lập ComboBox trạng thái
            cbTrangThai.Items.Clear();
            cbTrangThai.Items.AddRange(new string[] { "Còn tuyển", "Đã đủ" });
            cbTrangThai.SelectedIndex = 0; // Mặc định chọn "Còn tuyển"

            // Thiết lập placeholder cho các TextBox
            txtTenViTri.PlaceholderText = "Nhập tên vị trí...";
            txtSoLuong.PlaceholderText = "Nhập số lượng...";
            txtMoTa.PlaceholderText = "Nhập mô tả...";

            // Nếu là chế độ sửa, điền dữ liệu vào form
            if (isEditMode && viTriCanSua != null)
            {
                txtTenViTri.Text = viTriCanSua.TenViTri;
                txtSoLuong.Text = viTriCanSua.SoLuong;
                txtMoTa.Text = viTriCanSua.MoTa;
                cbTrangThai.Text = viTriCanSua.TrangThai;
            }

            // Thiết lập sự kiện ESC để thoát form
            this.KeyPreview = true;
            this.KeyDown += FormTaoViTriMoi_KeyDown;

            // Thiết lập focus vào txtTenViTri
            txtTenViTri.Focus();

            // Đảm bảo form luôn hiển thị ở giữa parent form
            CenterToParent();
        }

        private void FormTaoViTriMoi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnHuy_Click(sender, e);
            }
        }

        // Nút Lưu
        private async void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra validation
            if (!ValidateInput())
                return;

            try
            {
                // Kiểm tra trùng lặp tên vị trí
                if (await KiemTraTenViTriTonTai())
                {
                    MessageBox.Show("Tên vị trí đã tồn tại. Vui lòng nhập tên khác.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClearForm();
                    txtTenViTri.Focus();
                    return;
                }

                // Tạo đối tượng ViTri
                var viTri = new ViTri
                {
                    TenViTri = txtTenViTri.Text.Trim(),
                    SoLuong = txtSoLuong.Text.Trim(),
                    TrangThai = cbTrangThai.Text,
                    MoTa = txtMoTa.Text.Trim()
                };

                if (isEditMode)
                {
                    // Chế độ sửa
                    viTri.Id = viTriCanSua.Id;
                    await apiService.UpdateViTri(viTriCanSua.Id, viTri);

                    // Trigger event TRƯỚC khi hiển thị thông báo
                    DataUpdated?.Invoke(this, EventArgs.Empty);

                    MessageBox.Show("Cập nhật vị trí thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Chế độ thêm mới
                    await apiService.AddViTri(viTri);

                    // Trigger event TRƯỚC khi hiển thị thông báo
                    DataAdded?.Invoke(this, EventArgs.Empty);

                    MessageBox.Show("Thêm vị trí thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Hủy
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Validate input
        private bool ValidateInput()
        {
            // Kiểm tra tên vị trí
            if (string.IsNullOrWhiteSpace(txtTenViTri.Text))
            {
                MessageBox.Show("Vui lòng nhập tên vị trí.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenViTri.Focus();
                return false;
            }

            // Kiểm tra số lượng
            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return false;
            }

            // Kiểm tra số lượng có phải là số không
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                txtSoLuong.SelectAll();
                return false;
            }

            // Kiểm tra trạng thái
            if (cbTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn trạng thái.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTrangThai.Focus();
                return false;
            }

            return true;
        }

        // Kiểm tra tên vị trí đã tồn tại chưa
        private async Task<bool> KiemTraTenViTriTonTai()
        {
            try
            {
                var danhSachViTri = await apiService.GetAllViTri();
                string tenViTriMoi = txtTenViTri.Text.Trim().ToLower();

                foreach (var viTri in danhSachViTri)
                {
                    // Nếu là chế độ sửa, bỏ qua vị trí hiện tại
                    if (isEditMode && viTri.Id == viTriCanSua.Id)
                        continue;

                    if (!string.IsNullOrEmpty(viTri.TenViTri) &&
                        viTri.TenViTri.ToLower().Equals(tenViTriMoi))
                    {
                        return true; // Tên đã tồn tại
                    }
                }

                return false; // Tên chưa tồn tại
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra tên vị trí: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Xóa sạch form
        private void ClearForm()
        {
            txtTenViTri.Clear();
            txtSoLuong.Clear();
            txtMoTa.Clear();
            cbTrangThai.SelectedIndex = 0; // Trở về "Còn tuyển"
        }

        // Sự kiện Form Closing để xác nhận thoát
        private void FormTaoViTriMoi_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.None)
            {
                // Kiểm tra xem có dữ liệu chưa lưu không
                if (HasUnsavedChanges())
                {
                    var result = MessageBox.Show(
                        "Bạn có dữ liệu chưa lưu. Bạn có muốn thoát không?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }
        }

        // Kiểm tra có thay đổi chưa lưu không
        private bool HasUnsavedChanges()
        {
            if (isEditMode && viTriCanSua != null)
            {
                return txtTenViTri.Text.Trim() != viTriCanSua.TenViTri ||
                       txtSoLuong.Text.Trim() != viTriCanSua.SoLuong ||
                       txtMoTa.Text.Trim() != viTriCanSua.MoTa ||
                       cbTrangThai.Text != viTriCanSua.TrangThai;
            }
            else
            {
                return !string.IsNullOrWhiteSpace(txtTenViTri.Text) ||
                       !string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                       !string.IsNullOrWhiteSpace(txtMoTa.Text) ||
                       cbTrangThai.SelectedIndex != 0;
            }
        }
    }
}