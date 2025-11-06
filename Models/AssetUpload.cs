namespace WatchlistAPI.Models
{
    public class AssetUpload
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }

        // navigation property
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    }
}
