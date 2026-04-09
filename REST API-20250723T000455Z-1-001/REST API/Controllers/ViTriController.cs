using Microsoft.AspNetCore.Mvc;
using REST_API.Models;
using REST_API.Services;
using System.Threading.Tasks;

namespace REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ViTriController : ControllerBase
    {
        private readonly FirebaseService _firebaseService;

        public ViTriController(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var viTris = await _firebaseService.GetAllViTri();
            return Ok(viTris);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ViTri viTri)
        {
            await _firebaseService.AddViTri(viTri);
            return CreatedAtAction(nameof(GetAll), viTri);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, ViTri viTri)
        {
            await _firebaseService.UpdateViTri(id, viTri);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _firebaseService.DeleteViTri(id);
            return NoContent();
        }
    }
}