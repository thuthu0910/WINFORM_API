using Microsoft.AspNetCore.Mvc;
using REST_API.Models;
using REST_API.Services;
using System.Threading.Tasks;

namespace REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NguoiDungController : ControllerBase
    {
        private readonly FirebaseService _firebaseService;

        public NguoiDungController(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpGet("login")]
        public async Task<ActionResult<NguoiDung>> DangNhap(string email, string matKhau)
        {
            var nguoiDung = await _firebaseService.DangNhap(email, matKhau);
            if (nguoiDung == null)
            {
                return NotFound("Email hoặc mật khẩu không đúng");
            }
            return Ok(nguoiDung);
        }

        [HttpGet("check-email")]
        public async Task<ActionResult<bool>> KiemTraEmailTonTai(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest("Email không được để trống");
                }

                var exists = await _firebaseService.KiemTraEmailTonTai(email);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<object>> DangKy([FromBody] NguoiDung nguoiDung)
        {
            try
            {
                // Validate dữ liệu đầu vào
                if (nguoiDung == null)
                {
                    return BadRequest("Dữ liệu người dùng không hợp lệ");
                }

                if (string.IsNullOrWhiteSpace(nguoiDung.Email) ||
                    string.IsNullOrWhiteSpace(nguoiDung.Ten) ||
                    string.IsNullOrWhiteSpace(nguoiDung.MatKhau))
                {
                    return BadRequest("Vui lòng nhập đầy đủ thông tin");
                }

                // Kiểm tra email trùng lặp
                var emailExists = await _firebaseService.KiemTraEmailTonTai(nguoiDung.Email);
                if (emailExists)
                {
                    return BadRequest("Email đã được sử dụng");
                }

                var firebaseKey = await _firebaseService.AddNguoiDung(nguoiDung);

                return Ok(new
                {
                    message = "Đăng ký thành công",
                    firebaseKey = firebaseKey,
                    nguoiDung = nguoiDung
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
    }
}