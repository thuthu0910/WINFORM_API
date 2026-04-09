using Microsoft.AspNetCore.Mvc;
using REST_API.Services;
using REST_API.Models;
using System.Threading.Tasks;

namespace REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XetDuyetController : ControllerBase
    {
        private readonly FirebaseService _firebaseService;

        public XetDuyetController(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var xetDuyets = await _firebaseService.GetAllXetDuyet();
            return Ok(xetDuyets);
        }

        [HttpPost]
        public async Task<IActionResult> Add(XetDuyet xetDuyet)
        {
            await _firebaseService.AddXetDuyet(xetDuyet);
            return CreatedAtAction(nameof(GetAll), xetDuyet);
        }
    }
}