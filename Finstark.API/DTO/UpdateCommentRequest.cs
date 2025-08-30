namespace Finstark.API.DTO
{
    public class UpdateCommentRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
