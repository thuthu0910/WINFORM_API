using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForm_CK.Models;
using WinForm_CK;
using static WinForm_CK.FirebaseService;
using System.Reflection;

namespace WinForm_CK
{
    public partial class FormUngVien : Form
    {
        ApiService apiService = new ApiService();
        List<UngVien> listUV = new List<UngVien>();
        List<UngVien> listUVGoc = new List<UngVien>();
        string selectedId = "";

        // Thêm event để thông báo cho FormMain
        public event DataChangedEventHandler DataChanged;

        // Thêm method để trigger event
        private void OnDataChanged(string action, string entityId = null)
        {
            DataChanged?.Invoke(this, new DataChangedEventArgs(action, "UngVien", entityId));
        }

        public FormUngVien()
        {
            InitializeComponent();

            // GIẢI PHÁP 1: Ẩn DataGridView khi khởi tạo
            dgvDanhSachUngVien.Visible = false;

            // GIẢI PHÁP 2: Thiết lập cấu hình DataGridView ngay trong constructor
            ConfigureDataGridView();

            InitializeComboBoxes();
        }

        //Cấu hình DataGridView ngay từ đầu
        private void ConfigureDataGridView()
        {
            // Tắt double buffering để tránh flicker
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgvDanhSachUngVien, new object[] { true });

            // Thiết lập các thuộc tính cơ bản
            dgvDanhSachUngVien.AutoGenerateColumns = true;
            dgvDanhSachUngVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvDanhSachUngVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Thiết lập style ngay từ đầu
            //dgvDanhSachUngVien.EnableHeadersVisualStyles = false;
            dgvDanhSachUngVien.RowTemplate.Height = 40;

            // Padding trái
            dgvDanhSachUngVien.ColumnHeadersDefaultCellStyle.Padding = new Padding(15, 0, 0, 0);

            // Đăng ký events
            dgvDanhSachUngVien.CellClick += dgvDanhSachUngVien_CellClick;
            dgvDanhSachUngVien.SelectionChanged += dgvDanhSachUngVien_SelectionChanged;
        }

        private async void InitializeComboBoxes()
        {
            // Khởi tạo ComboBox Tìm kiếm theo trạng thái
            cbTimTrangThai.Items.Clear();
            cbTimTrangThai.Items.Add("Lọc trạng thái"); // Item placeholder
            cbTimTrangThai.Items.Add("Tất cả");
            cbTimTrangThai.Items.Add("Đang chờ");
            cbTimTrangThai.Items.Add("Đã tuyển");
            cbTimTrangThai.Items.Add("Từ chối");
            cbTimTrangThai.SelectedIndex = 0; // Mặc định chọn "Tìm theo trạng thái"

            // Khởi tạo ComboBox Sắp xếp
            cbSapXep.Items.Clear();
            cbSapXep.Items.Add("Sắp xếp theo"); // Item placeholder
            cbSapXep.Items.Add("Tên A-Z");
            cbSapXep.Items.Add("Tên Z-A");
            cbSapXep.Items.Add("Ngày gần nhất");
            cbSapXep.Items.Add("Ngày xa nhất");
            cbSapXep.SelectedIndex = 0; // Mặc định chọn "Sắp xếp theo"

            // Khởi tạo ComboBox Vị trí ứng viên
            await InitializeViTriComboBox();

            // Đăng ký sự kiện
            cbTimTrangThai.SelectedIndexChanged += CbTimTrangThai_SelectedIndexChanged;
            cbSapXep.SelectedIndexChanged += CbSapXep_SelectedIndexChanged;
            cbViTriUngVien.SelectedIndexChanged += CbViTriUngVien_SelectedIndexChanged;

            // Đăng ký sự kiện cho TextBox tìm kiếm
            txtTimKiemUngVien.TextChanged += TxtTimKiemUngVien_TextChanged;
        }

        private async Task InitializeViTriComboBox()
        {
            try
            {
                cbViTriUngVien.Items.Clear();
                cbViTriUngVien.Items.Add("Tìm theo vị trí"); // Item placeholder
                cbViTriUngVien.Items.Add("Tất cả vị trí");

                // Lấy danh sách vị trí từ API
                var viTriList = await apiService.GetAllViTri();
                foreach (var viTri in viTriList)
                {
                    cbViTriUngVien.Items.Add(viTri.TenViTri);
                }

                cbViTriUngVien.SelectedIndex = 0; // Mặc định chọn "Tìm theo vị trí"
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách vị trí: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtTimKiemUngVien_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
        // Cập nhật các sự kiện để bỏ qua placeholder
        private void CbTimTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTimTrangThai.SelectedItem?.ToString() != "Lọc trạng thái")
            {
                ApplyFilters();
            }
        }

        private void CbSapXep_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSapXep.SelectedItem?.ToString() != "Sắp xếp theo")
            {
                ApplyFilters();
            }
        }
        private void CbViTriUngVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbViTriUngVien.SelectedItem?.ToString() != "Tìm theo vị trí")
            {
                ApplyFilters();
            }
        }

        private async void FormUngVien_Load(object sender, EventArgs e)
        {
            await LoadData();

            // GIẢI PHÁP 1: Hiện lại DataGridView sau khi load xong
            dgvDanhSachUngVien.Visible = true;

            // Đăng ký sự kiện DataChanged từ FormMain
            if (this.TopLevelControl is FormMain mainForm)
            {
                mainForm.DataChanged += async (s, args) =>
                {
                    if (args.EntityType == "ViTri" && (args.Action == "Update" || args.Action == "Add" || args.Action == "Delete" || args.Action == "UpdateViTriName"))
                    {
                        await LoadData();
                    }
                };
            }
        }

        public async Task LoadData()
        {
            // GIẢI PHÁP 3: Suspend layout để tránh flicker
            dgvDanhSachUngVien.SuspendLayout();

            try
            {
                listUVGoc = await apiService.GetAllUngVien();
                listUV = new List<UngVien>(listUVGoc);

                dgvDanhSachUngVien.DataSource = null;
                dgvDanhSachUngVien.DataSource = listUV;

                // Xóa chọn dòng đầu tiên mặc định
                dgvDanhSachUngVien.ClearSelection();

                // Cập nhật lại ComboBox vị trí khi reload data
                await InitializeViTriComboBox();

                DinhDangDataGridView();
            }
            finally
            {
                // GIẢI PHÁP 3: Resume layout
                dgvDanhSachUngVien.ResumeLayout();
            }
        }

        private void DinhDangDataGridView()
        {
            // Chỉ cập nhật những gì cần thiết, không thiết lập lại toàn bộ
            var padding = new Padding(19, 0, 0, 0);

            // Chỉ thiết lập padding cho các cột nếu chưa có
            foreach (DataGridViewColumn col in dgvDanhSachUngVien.Columns)
            {
                if (col.DefaultCellStyle.Padding != padding)
                {
                    col.DefaultCellStyle.Padding = padding;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
            }

            // Thiết lập header text
            if (dgvDanhSachUngVien.Columns["HoTen"] != null) dgvDanhSachUngVien.Columns["HoTen"].HeaderText = "Họ tên";
            if (dgvDanhSachUngVien.Columns["Email"] != null) dgvDanhSachUngVien.Columns["Email"].HeaderText = "Email";
            if (dgvDanhSachUngVien.Columns["SoDienThoai"] != null) dgvDanhSachUngVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            if (dgvDanhSachUngVien.Columns["ViTri"] != null) dgvDanhSachUngVien.Columns["ViTri"].HeaderText = "Vị trí ứng tuyển";
            if (dgvDanhSachUngVien.Columns["GioiTinh"] != null) dgvDanhSachUngVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            if (dgvDanhSachUngVien.Columns["NgaySinh"] != null) dgvDanhSachUngVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            if (dgvDanhSachUngVien.Columns["NgayNopDon"] != null) dgvDanhSachUngVien.Columns["NgayNopDon"].HeaderText = "Ngày Nộp Đơn";
            if (dgvDanhSachUngVien.Columns["TrangThai"] != null) dgvDanhSachUngVien.Columns["TrangThai"].HeaderText = "Trạng Thái";

            // Ẩn các cột không cần thiết
            if (dgvDanhSachUngVien.Columns["Id"] != null) dgvDanhSachUngVien.Columns["Id"].Visible = false;
            if (dgvDanhSachUngVien.Columns["Email"] != null) dgvDanhSachUngVien.Columns["Email"].Visible = false;
            if (dgvDanhSachUngVien.Columns["SoDienThoai"] != null) dgvDanhSachUngVien.Columns["SoDienThoai"].Visible = false;
            if (dgvDanhSachUngVien.Columns["GioiTinh"] != null) dgvDanhSachUngVien.Columns["GioiTinh"].Visible = false;
            if (dgvDanhSachUngVien.Columns["NgaySinh"] != null) dgvDanhSachUngVien.Columns["NgaySinh"].Visible = false;

            // Thiết lập alignment cho các cột hiển thị
            if (dgvDanhSachUngVien.Columns["HoTen"] != null)
                dgvDanhSachUngVien.Columns["HoTen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            if (dgvDanhSachUngVien.Columns["ViTri"] != null)
                dgvDanhSachUngVien.Columns["ViTri"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            if (dgvDanhSachUngVien.Columns["TrangThai"] != null)
                dgvDanhSachUngVien.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            if (dgvDanhSachUngVien.Columns["NgayNopDon"] != null)
                dgvDanhSachUngVien.Columns["NgayNopDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Đăng ký sự kiện cell formatting nếu chưa có
            dgvDanhSachUngVien.CellFormatting -= DgvDanhSachUngVien_CellFormatting;
            dgvDanhSachUngVien.CellFormatting += DgvDanhSachUngVien_CellFormatting;
        }

        private void DgvDanhSachUngVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDanhSachUngVien.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                if (e.Value != null)
                {
                    string trangThai = e.Value.ToString();
                    switch (trangThai)
                    {
                        case "Đang chờ":
                            e.CellStyle.ForeColor = Color.FromArgb(255, 171, 0);
                            break;
                        case "Đã tuyển":
                            e.CellStyle.ForeColor = Color.FromArgb(76, 175, 80);
                            break;
                        case "Từ chối":
                            e.CellStyle.ForeColor = Color.FromArgb(220, 99, 99);
                            break;
                    }
                    e.CellStyle.Font = new Font("Montserrat", 9, FontStyle.Bold);
                }
            }
        }


        private void ApplyFilters()
        {
            // GIẢI PHÁP 4: Suspend layout trong ApplyFilters
            dgvDanhSachUngVien.SuspendLayout();

            try
            {
                List<UngVien> filteredList = new List<UngVien>(listUVGoc);

                // Lọc theo từ khóa tìm kiếm
                if (!string.IsNullOrEmpty(txtTimKiemUngVien.Text.Trim()))
                {
                    string tuKhoa = txtTimKiemUngVien.Text.ToLower().Trim();
                    filteredList = filteredList.Where(uv =>
                        (!string.IsNullOrEmpty(uv.HoTen) && uv.HoTen.ToLower().Contains(tuKhoa)) ||
                        (!string.IsNullOrEmpty(uv.TrangThai) && uv.TrangThai.ToLower().Contains(tuKhoa)) ||
                        (!string.IsNullOrEmpty(uv.ViTri) && uv.ViTri.ToLower().Contains(tuKhoa))
                    ).ToList();
                }

                if (cbViTriUngVien.SelectedItem != null && cbViTriUngVien.SelectedItem.ToString() != "Tất cả vị trí" && cbViTriUngVien.SelectedItem.ToString() != "Tìm theo vị trí")
                {
                    string viTriFilter = cbViTriUngVien.SelectedItem.ToString();
                    filteredList = filteredList.Where(uv => uv.ViTri == viTriFilter).ToList();
                }

                if (cbTimTrangThai.SelectedItem != null && cbTimTrangThai.SelectedItem.ToString() != "Tất cả" && cbTimTrangThai.SelectedItem.ToString() != "Lọc trạng thái")
                {
                    string trangThaiFilter = cbTimTrangThai.SelectedItem.ToString();
                    filteredList = filteredList.Where(uv => uv.TrangThai == trangThaiFilter).ToList();
                }

                if (cbSapXep.SelectedItem != null && cbSapXep.SelectedItem.ToString() != "Sắp xếp theo")
                {
                    string sapXep = cbSapXep.SelectedItem.ToString();
                    switch (sapXep)
                    {
                        case "Tên A-Z":
                            filteredList = filteredList.OrderBy(uv => uv.HoTen).ToList();
                            break;
                        case "Tên Z-A":
                            filteredList = filteredList.OrderByDescending(uv => uv.HoTen).ToList();
                            break;
                        case "Ngày gần nhất":
                            filteredList = filteredList.OrderByDescending(uv =>
                            {
                                try { return DateTime.ParseExact(uv.NgayNopDon, "dd/MM/yyyy", null); }
                                catch { return DateTime.MinValue; }
                            }).ToList();
                            break;
                        case "Ngày xa nhất":
                            filteredList = filteredList.OrderBy(uv =>
                            {
                                try { return DateTime.ParseExact(uv.NgayNopDon, "dd/MM/yyyy", null); }
                                catch { return DateTime.MinValue; }
                            }).ToList();
                            break;
                    }
                }

                // Cập nhật DataGridView
                listUV = filteredList;
                dgvDanhSachUngVien.DataSource = null;
                dgvDanhSachUngVien.DataSource = listUV;

                // Xóa chọn dòng đầu tiên mặc định
                dgvDanhSachUngVien.ClearSelection();

                DinhDangDataGridView();
            }
            finally
            {
                dgvDanhSachUngVien.ResumeLayout();
            }
        }

        // Các method khác giữ nguyên như cũ...
        public void TimKiem(string tuKhoa)
        {
            tuKhoa = tuKhoa.ToLower().Trim();
            dgvDanhSachUngVien.ClearSelection();

            for (int i = 0; i < dgvDanhSachUngVien.Rows.Count; i++)
            {
                var row = dgvDanhSachUngVien.Rows[i];
                string hoTen = row.Cells["HoTen"].Value?.ToString().ToLower();

                if (!string.IsNullOrEmpty(hoTen) && hoTen.Contains(tuKhoa))
                {
                    row.Selected = true;
                    dgvDanhSachUngVien.FirstDisplayedScrollingRowIndex = i;
                    break;
                }
            }
        }

        private void dgvDanhSachUngVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDanhSachUngVien.Rows[e.RowIndex];
                selectedId = row.Cells["Id"].Value?.ToString();

                dgvDanhSachUngVien.ClearSelection();
                row.Selected = true;
            }
        }

        private void dgvDanhSachUngVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSachUngVien.SelectedRows.Count > 0)
            {
                var row = dgvDanhSachUngVien.SelectedRows[0];
                selectedId = row.Cells["Id"].Value?.ToString();
            }
            else
            {
                selectedId = "";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            FormThemUngVien formThem = new FormThemUngVien();

            formThem.DataAdded += async (s, args) =>
            {
                await LoadData();
                OnDataChanged("Add");
            };

            formThem.ShowDialog();
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn ứng viên để sửa!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvDanhSachUngVien.SelectedRows.Count > 0)
            {
                var row = dgvDanhSachUngVien.SelectedRows[0];
                var uv = new UngVien
                {
                    Id = selectedId,
                    HoTen = row.Cells["HoTen"].Value?.ToString(),
                    SoDienThoai = row.Cells["SoDienThoai"].Value?.ToString(),
                    Email = row.Cells["Email"].Value?.ToString(),
                    ViTri = row.Cells["ViTri"].Value?.ToString(),
                    GioiTinh = row.Cells["GioiTinh"].Value?.ToString(),
                    NgaySinh = row.Cells["NgaySinh"].Value?.ToString(),
                    NgayNopDon = row.Cells["NgayNopDon"].Value?.ToString(),
                    TrangThai = row.Cells["TrangThai"].Value?.ToString()
                };

                FormThemUngVien formSua = new FormThemUngVien(uv, selectedId);
                formSua.DataUpdated += async (s, args) =>
                {
                    await LoadData();
                    OnDataChanged("Update", selectedId);
                };
                formSua.ShowDialog();
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn ứng viên để xóa!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvDanhSachUngVien.SelectedRows.Count > 0)
            {
                var row = dgvDanhSachUngVien.SelectedRows[0];
                string tenUngVien = row.Cells["HoTen"].Value?.ToString();
                string tenViTri = row.Cells["ViTri"].Value?.ToString();

                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa ứng viên '{tenUngVien}'?\n\nHành động này không thể hoàn tác!",
                                            "Xác nhận xóa",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await apiService.DeleteUngVien(selectedId);
                        OnDataChanged("Delete", selectedId);
                        MessageBox.Show("Xóa ứng viên thành công!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await UpdateViTriStatusIfNeeded(tenViTri);

                        selectedId = "";
                        await LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Có lỗi xảy ra khi xóa: {ex.Message}", "Lỗi",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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

                    if (soLuongDaTuyen < soLuongCanTuyen && viTri.TrangThai == "Đã đủ")
                    {
                        viTri.TrangThai = "Còn tuyển";
                        await apiService.UpdateViTri(viTri.Id, viTri);
                        OnDataChanged("Update", viTri.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật trạng thái vị trí: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void TimKiemText(string tuKhoa)
        {
            txtTimKiemUngVien.Text = tuKhoa;
        }
    }
}