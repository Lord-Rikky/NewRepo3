namespace Finstark.API.DTO
{
    public class CreateCommentRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int StockId { get; set; }
    }
}
