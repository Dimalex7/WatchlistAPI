namespace WatchlistAPI.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int AssetUploadId { get; set; }
        public DateTime AddedAt { get; set; }

        // navigation properties
        public AssetUpload AssetUpload { get; set; }
        public User User { get; set; }
    }
}
