using Microsoft.AspNetCore.Mvc;
using WatchlistAPI.Models;
using WatchlistAPI.Services;

namespace WatchlistAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly WatchlistService _watchlistService;

        public WatchlistController(WatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }

        [HttpGet("get_watchlist_asset_by_userID")]
        public IActionResult GetWatchlist(int userId)
        {
            var items = _watchlistService.GetUserWatchlist(userId);
            return Ok(items);
        }

        [HttpPost("add")]
        public IActionResult AddToWatchlist([FromQuery] int userId, [FromQuery] int assetUploadId)
        {
            _watchlistService.AddToWatchlist(userId, assetUploadId);
            return Ok(new { message = "Asset added to watchlist" });
        }

        [HttpDelete("remove")]
        public IActionResult RemoveFromWatchlist([FromQuery] int userId, [FromQuery] int assetUploadId)
        {
            _watchlistService.RemoveFromWatchlist(userId, assetUploadId);
            return Ok(new { message = "Asset removed from watchlist" });
        }

        [HttpGet("get_watchlist_assets")]
        public IActionResult GetAllAssetsInWatchlists()
        {
            var assets = _watchlistService.GetAllWatchlistAssets();
            return Ok(assets);
        }

    }
}
