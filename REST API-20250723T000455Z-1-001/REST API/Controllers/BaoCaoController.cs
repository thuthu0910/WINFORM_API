using Microsoft.AspNetCore.Mvc;
using REST_API.Models;
using REST_API.Services;
using System.Threading.Tasks;

namespace REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoCaoController : ControllerBase
    {
        private readonly FirebaseService _firebaseService;

        public BaoCaoController(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var baoCaos = await _firebaseService.GetAllBaoCao();
            return Ok(baoCaos);
        }

        [HttpPost]
        public async Task<IActionResult> Add(BaoCao baoCao)
        {
            await _firebaseService.AddBaoCao(baoCao);
            return CreatedAtAction(nameof(GetAll), baoCao);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, BaoCao baoCao)
        {
            await _firebaseService.UpdateBaoCao(id, baoCao);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _firebaseService.DeleteBaoCao(id);
            return NoContent();
        }
    }
}