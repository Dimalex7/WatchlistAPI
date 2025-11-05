using Microsoft.AspNetCore.Mvc;
using WatchlistAPI.Models;
using WatchlistAPI.Services;

namespace WatchlistAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly WatchlistService _service;

        public WatchlistController(WatchlistService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] WatchlistItem item)
        {
            _service.Add(item);
            return Ok(item);
        }

        [HttpDelete("remove/{id}")]
        public IActionResult Remove(int id)
        {
            var success = _service.Remove(id);
            if (!success)
                return NotFound(new { message = "Item not found" });
            return Ok(new { message = "Removed successfully" });
        }
    }
}
