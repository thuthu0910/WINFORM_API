using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm_CK
{
    public partial class FormDangNhap : Form
    {
        private readonly ApiService _apiService;

        public FormDangNhap()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ email và mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var nguoiDung = await _apiService.DangNhap(email, matKhau);
                if (nguoiDung != null)
                {
                    // Lưu thông tin người dùng (có thể sử dụng biến tĩnh hoặc cấu hình toàn cục)
                    Program.CurrentUser = nguoiDung;

                    // Chuyển đến FormMain
                    FormMain formMain = new FormMain();
                    formMain.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Email hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick(); // Gọi click nút đăng nhập
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // Chuyển đến FormDangKy
            FormDangKy formDangKy = new FormDangKy();
            formDangKy.Show();
            this.Hide();
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
