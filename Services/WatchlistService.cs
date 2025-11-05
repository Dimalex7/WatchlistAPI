using WatchlistAPI.Models;

namespace WatchlistAPI.Services
{
    public class WatchlistService
    {
        private readonly List<WatchlistItem> _items = new();

        public List<WatchlistItem> GetAll() => _items;

        public void Add(WatchlistItem item)
        {
            item.Id = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
            _items.Add(item);
        }

        public bool Remove(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item == null) return false;
            _items.Remove(item);
            return true;
        }
    }
}
