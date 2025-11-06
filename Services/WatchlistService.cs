using WatchlistAPI.Models;

namespace WatchlistAPI.Services
{
    public class WatchlistService
    {
        private readonly List<WatchlistItem> _watchlist = new();

        public IEnumerable<WatchlistItem> GetUserWatchlist(int userId)
        {
            return _watchlist.Where(x => x.UserId == userId);
        }

        public void AddToWatchlist(int userId, int assetUploadId)
        {
            var item = new WatchlistItem
            {
                Id = _watchlist.Count + 1,
                UserId = userId,
                AssetUploadId = assetUploadId,
                AddedAt = DateTime.UtcNow,
                AssetUpload = new AssetUpload
                {
                    Id = assetUploadId,
                    Name = $"Asset {assetUploadId}",
                    Url = $"https://example.com/assets/{assetUploadId}"
                },
                User = new User
                {
                    Id = userId,
                    Username = $"User{userId}"
                }
            };

            _watchlist.Add(item);
        }

        public void RemoveFromWatchlist(int userId, int assetUploadId)
        {
            var item = _watchlist.FirstOrDefault(x =>
                x.UserId == userId && x.AssetUploadId == assetUploadId);
            if (item != null)
                _watchlist.Remove(item);
        }

        public IEnumerable<AssetUpload> GetAllWatchlistAssets()
        {
            return _watchlist
                .Select(x => x.AssetUpload)
                .DistinctBy(a => a.Id)
                .ToList();
        }

    }
}
