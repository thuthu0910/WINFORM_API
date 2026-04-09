using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForm_CK.Models;
using WinForm_CK;

namespace WinForm_CK
{
    public partial class FormViTri : Form
    {
        string selectedId = "";
        private ApiService apiService;
        private List<ViTri> listViTri = new List<ViTri>();
        private List<ViTri> originalListViTri = new List<ViTri>(); // Lưu danh sách gốc để tìm kiếm

        // Thêm event để thông báo cho FormMain
        public event DataChangedEventHandler DataChanged;

        // Thêm method để trigger event
        private void OnDataChanged(string action, string entityId = null)
        {
            if (this.TopLevelControl is FormMain mainForm)
            {
                mainForm.RaiseDataChangedEvent(action, "ViTri", entityId);
            }
        }

        public FormViTri()
        {
            InitializeComponent();
            apiService = new ApiService();
            this.FormClosed += FormViTri_FormClosed;
        }

        private async void FormViTri_Load(object sender, EventArgs e)
        {
            // Thiết lập ComboBox sắp xếp TRƯỚC
            cbSapXep.Items.Clear();
            cbSapXep.Items.AddRange(new string[] { "Tên vị trí", "Trạng thái", "Số lượng" });
            cbSapXep.SelectedIndexChanged += cbSapXep_SelectedIndexChanged;

            // Thiết lập TextBox tìm kiếm
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            // Thiết lập DataGridView properties TRƯỚC khi load data
            InitializeDataGridViewSettings();

            // Cập nhật ComboBox sắp xếp
            CapNhatComboBoxSapXep();

            // Load data SAU KHI đã thiết lập xong
            await LoadData();
        }

        private void InitializeDataGridViewSettings()
        {
            // Thiết lập các properties cơ bản
            dgvDanhSachViTri.AutoGenerateColumns = true;
            dgvDanhSachViTri.ColumnHeadersHeight = 40;
            dgvDanhSachViTri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDanhSachViTri.RowTemplate.Height = 40; // Thiết lập TRƯỚC khi có dữ liệu

            // Thiết lập row height mode để đảm bảo height được áp dụng
            dgvDanhSachViTri.RowHeadersVisible = false; // Ẩn row headers nếu không cần
            dgvDanhSachViTri.AllowUserToResizeRows = false; // Không cho phép resize rows
            dgvDanhSachViTri.AllowUserToAddRows = false; // Không cho phép thêm rows
            dgvDanhSachViTri.ReadOnly = true; // Chỉ đọc
            dgvDanhSachViTri.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả row
            dgvDanhSachViTri.MultiSelect = false; // Chỉ chọn 1 row
        }

        private void FormViTri_FormClosed(object sender, FormClosedEventArgs e)
        {
            ResetComboBoxSapXep();
        }

        private void CapNhatComboBoxSapXep()
        {
            if (this.TopLevelControl is FormMain main)
            {
                main.CapNhatComboBoxSapXep(new List<string> { "MaViTri", "TenViTri", "PhongBan" });
            }
        }

        private void ResetComboBoxSapXep()
        {
            if (this.TopLevelControl is FormMain main)
            {
                main.ResetComboBoxSapXep();
            }
        }

        // Sửa lại method LoadData để đảm bảo refresh UI
        public async Task LoadData()
        {
            try
            {
                // Lấy dữ liệu mới
                listViTri = await apiService.GetAllViTri();
                originalListViTri = new List<ViTri>(listViTri); // Lưu bản copy gốc

                // Lưu lại current selection
                string currentSelectedId = selectedId;

                // KHÔNG thiết lập lại properties ở đây nữa
                // Chỉ set DataSource
                dgvDanhSachViTri.DataSource = null;
                dgvDanhSachViTri.DataSource = listViTri;

                // Chỉ định dạng columns và headers
                DinhDangDataGridView();

                //Bỏ chọn dòng đầu
                dgvDanhSachViTri.ClearSelection();

                // Khôi phục selection nếu có
                RestoreSelection(currentSelectedId);

                // Force refresh
                dgvDanhSachViTri.Refresh();
                dgvDanhSachViTri.Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tách riêng method setup properties
        private void SetupDataGridViewProperties()
        {
            dgvDanhSachViTri.AutoGenerateColumns = true;
            dgvDanhSachViTri.ColumnHeadersHeight = 40;
            dgvDanhSachViTri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDanhSachViTri.RowTemplate.Height = 40;
        }

        // Tách riêng method khôi phục selection
        private void RestoreSelection(string targetId)
        {
            if (!string.IsNullOrEmpty(targetId))
            {
                for (int i = 0; i < dgvDanhSachViTri.Rows.Count; i++)
                {
                    if (dgvDanhSachViTri.Rows[i].Cells["Id"].Value?.ToString() == targetId)
                    {
                        dgvDanhSachViTri.ClearSelection();
                        dgvDanhSachViTri.Rows[i].Selected = true;
                        dgvDanhSachViTri.FirstDisplayedScrollingRowIndex = i;
                        selectedId = targetId; // Đảm bảo selectedId được khôi phục
                        break;
                    }
                }
            }
        }

        private void DinhDangDataGridView()
        {
            dgvDanhSachViTri.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvDanhSachViTri.EnableHeadersVisualStyles = false;
            dgvDanhSachViTri.RowTemplate.Height = 40;
            // Chỉ format padding và alignment cho columns
            dgvDanhSachViTri.ColumnHeadersDefaultCellStyle.Padding = new Padding(15, 0, 0, 0);
            var padding = new Padding(19, 0, 0, 0);

            foreach (DataGridViewColumn col in dgvDanhSachViTri.Columns)
            {
                col.DefaultCellStyle.Padding = padding;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // Chỉ thiết lập headers và visibility, KHÔNG động vào row height
            if (dgvDanhSachViTri.Columns["Id"] != null)
            {
                dgvDanhSachViTri.Columns["Id"].HeaderText = "Id";
                dgvDanhSachViTri.Columns["Id"].Visible = false;
            }

            if (dgvDanhSachViTri.Columns["TenViTri"] != null)
                dgvDanhSachViTri.Columns["TenViTri"].HeaderText = "Tên vị trí";

            if (dgvDanhSachViTri.Columns["SoLuong"] != null)
                dgvDanhSachViTri.Columns["SoLuong"].HeaderText = "Số lượng";

            if (dgvDanhSachViTri.Columns["MoTa"] != null)
                dgvDanhSachViTri.Columns["MoTa"].HeaderText = "Mô tả";

            if (dgvDanhSachViTri.Columns["TrangThai"] != null)
                dgvDanhSachViTri.Columns["TrangThai"].HeaderText = "Trạng thái";

            // KHÔNG thiết lập lại RowTemplate.Height ở đây
        }

        // Nút Thêm - Mở form tạo vị trí mới
        // Trong btnThem_Click - sau khi form thêm đóng:
        private async void btnThem_Click(object sender, EventArgs e)
        {
            var formTaoViTri = new FormTaoViTriMoi();
            CenterFormToParent(formTaoViTri);

            // Đăng ký sự kiện khi thêm thành công
            formTaoViTri.DataAdded += (s, args) => OnDataChanged("Add");

            formTaoViTri.ShowDialog(this);

            // Reload dữ liệu sau khi đóng form
            await LoadData();

            // Thông báo cho FormMain cập nhật thống kê
            OnDataChanged("Add");
        }

        // Nút Sửa - Mở form với dữ liệu đã chọn
        // Trong btnSua_Click - sau khi form sửa đóng:
        // Thêm method này vào FormViTri.cs

        // Method để cập nhật tên vị trí cho tất cả ứng viên khi thay đổi tên vị trí
        private async Task UpdateUngVienViTriName(string oldViTriName, string newViTriName)
        {
            try
            {
                // Lấy tất cả ứng viên
                var allUngVien = await apiService.GetAllUngVien();

                // Tìm các ứng viên có vị trí trùng với tên cũ
                var ungVienCanCapNhat = allUngVien.Where(uv => uv.ViTri == oldViTriName).ToList();

                // Cập nhật tên vị trí cho từng ứng viên
                foreach (var ungVien in ungVienCanCapNhat)
                {
                    ungVien.ViTri = newViTriName;
                    await apiService.UpdateUngVien(ungVien.Id, ungVien);
                }

                // Thông báo cho FormMain để cập nhật FormUngVien
                if (ungVienCanCapNhat.Count > 0)
                {
                    OnDataChanged("UpdateViTriName");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật tên vị trí cho ứng viên: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // method btnSua_Click trong FormViTri.cs
        // Cập nhật lại method btnSua_Click trong FormViTri.cs
        // Sửa lại method btnSua_Click trong FormViTri.cs

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn vị trí cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var viTriCanSua = listViTri.FirstOrDefault(x => x.Id == selectedId);
            if (viTriCanSua != null)
            {
                // Lưu tên vị trí cũ để so sánh
                string oldViTriName = viTriCanSua.TenViTri;

                var formTaoViTri = new FormTaoViTriMoi(viTriCanSua);
                CenterFormToParent(formTaoViTri);

                // Hiển thị dialog và chờ kết quả
                var dialogResult = formTaoViTri.ShowDialog(this);

                // Chỉ xử lý khi user nhấn OK (lưu thành công)
                if (dialogResult == DialogResult.OK)
                {
                    try
                    {
                        // Chỉ cần gọi LoadData - nó sẽ giữ nguyên formatting
                        await LoadData();

                        // Lấy thông tin vị trí sau khi cập nhật
                        var updatedViTri = listViTri.FirstOrDefault(x => x.Id == selectedId);
                        if (updatedViTri != null && updatedViTri.TenViTri != oldViTriName)
                        {
                            // Nếu tên vị trí đã thay đổi, cập nhật cho tất cả ứng viên
                            await UpdateUngVienViTriName(oldViTriName, updatedViTri.TenViTri);
                        }

                        // Thông báo cho FormMain cập nhật thống kê
                        OnDataChanged("Update", selectedId);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi cập nhật dữ liệu: {ex.Message}", "Lỗi",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        // Phương thức để căn giữa form con vào form cha
        private void CenterFormToParent(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí giữa
            int x = this.Location.X + (this.Width - childForm.Width) / 2;
            int y = this.Location.Y + (this.Height - childForm.Height) / 2;

            // Đảm bảo form không bị đẩy ra ngoài màn hình
            if (x < 0) x = 0;
            if (y < 0) y = 0;

            if (x + childForm.Width > Screen.PrimaryScreen.WorkingArea.Width)
                x = Screen.PrimaryScreen.WorkingArea.Width - childForm.Width;

            if (y + childForm.Height > Screen.PrimaryScreen.WorkingArea.Height)
                y = Screen.PrimaryScreen.WorkingArea.Height - childForm.Height;

            childForm.Location = new Point(x, y);
        }

        // Nút Xóa
        // Trong btnXoa_Click - sau khi xóa thành công:
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn vị trí cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var viTriCanXoa = listViTri.FirstOrDefault(x => x.Id == selectedId);
            if (viTriCanXoa != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa vị trí '{viTriCanXoa.TenViTri}' không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await apiService.DeleteViTri(selectedId);
                        await LoadData();

                        // Thông báo cho FormMain cập nhật thống kê
                        OnDataChanged("Delete", selectedId);

                        selectedId = "";
                        MessageBox.Show("Xóa vị trí thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa vị trí: {ex.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Sự kiện click vào dòng trong DataGridView
        private void dgvDanhSachViTri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDanhSachViTri.Rows[e.RowIndex];
                selectedId = row.Cells["Id"].Value?.ToString() ?? "";
            }
        }

        // Tìm kiếm theo tên vị trí hoặc trạng thái
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                // Hiển thị toàn bộ danh sách
                dgvDanhSachViTri.DataSource = listViTri;
            }
            else
            {
                // Lọc danh sách theo từ khóa
                var ketQuaTimKiem = listViTri.Where(x =>
                    (!string.IsNullOrEmpty(x.TenViTri) && x.TenViTri.ToLower().Contains(tuKhoa)) ||
                    (!string.IsNullOrEmpty(x.TrangThai) && x.TrangThai.ToLower().Contains(tuKhoa))
                ).ToList();

                dgvDanhSachViTri.DataSource = ketQuaTimKiem;
            }

            DinhDangDataGridView();
        }

        // Sắp xếp theo ComboBox
        private void cbSapXep_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSapXep.SelectedItem == null) return;

            string loaiSapXep = cbSapXep.SelectedItem.ToString();
            List<ViTri> danhSachSapXep;

            switch (loaiSapXep)
            {
                case "Tên vị trí":
                    danhSachSapXep = listViTri.OrderBy(x => x.TenViTri).ToList();
                    break;
                case "Trạng thái":
                    danhSachSapXep = listViTri.OrderBy(x => x.TrangThai).ToList();
                    break;
                case "Số lượng":
                    danhSachSapXep = listViTri.OrderBy(x =>
                        int.TryParse(x.SoLuong, out int soLuong) ? soLuong : 0).ToList();
                    break;
                default:
                    danhSachSapXep = listViTri;
                    break;
            }

            dgvDanhSachViTri.DataSource = danhSachSapXep;
            DinhDangDataGridView();
        }

        // Phương thức tìm kiếm công khai (có thể gọi từ bên ngoài)
        public void TimKiem(string tuKhoa)
        {
            tuKhoa = tuKhoa.ToLower().Trim();
            dgvDanhSachViTri.ClearSelection();

            for (int i = 0; i < dgvDanhSachViTri.Rows.Count; i++)
            {
                var row = dgvDanhSachViTri.Rows[i];
                string tenViTri = row.Cells["TenViTri"].Value?.ToString().ToLower();
                string trangThai = row.Cells["TrangThai"].Value?.ToString().ToLower();

                if ((!string.IsNullOrEmpty(tenViTri) && tenViTri.Contains(tuKhoa)) ||
                    (!string.IsNullOrEmpty(trangThai) && trangThai.Contains(tuKhoa)))
                {
                    row.Selected = true;
                    dgvDanhSachViTri.FirstDisplayedScrollingRowIndex = i;
                    break;
                }
            }
        }

        private void dgvDanhSachViTri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}