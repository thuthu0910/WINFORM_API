using Microsoft.AspNetCore.Mvc;
using REST_API.Models;
using REST_API.Services;
using System.Threading.Tasks;

namespace REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UngVienController : ControllerBase
    {
        private readonly FirebaseService _firebaseService;

        public UngVienController(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ungViens = await _firebaseService.GetAllUngVien();
            return Ok(ungViens);
        }

        [HttpPost]
        public async Task<IActionResult> Add(UngVien ungVien)
        {
            await _firebaseService.AddUngVien(ungVien);
            return CreatedAtAction(nameof(GetAll), ungVien);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UngVien ungVien)
        {
            await _firebaseService.UpdateUngVien(id, ungVien);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _firebaseService.DeleteUngVien(id);
            return NoContent();
        }

        [HttpGet("count-da-tuyen/{tenViTri}")]
        public async Task<IActionResult> CountDaTuyenByViTri(string tenViTri)
        {
            var count = await _firebaseService.CountDaTuyenByViTri(tenViTri);
            return Ok(count);
        }
    }
}