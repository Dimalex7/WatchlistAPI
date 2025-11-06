namespace WatchlistAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }

        // navigation property
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    }
}
