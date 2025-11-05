namespace WatchlistAPI.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}