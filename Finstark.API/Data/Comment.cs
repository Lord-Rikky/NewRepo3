namespace Finstark.API.Data
{
    public class Comment
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int StockId { get; set; }
        public Stock Stock { get; set; }
    }
}
