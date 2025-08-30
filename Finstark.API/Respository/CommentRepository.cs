using Finstark.API.Data;
using Finstark.API.DTO;
using Finstark.API.Interface.Comment_Interface;

namespace Finstark.API.Respository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _db;
        public CommentRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Comment AddComment(CreateCommentRequest createCommentRequest)
        {
            var comment = new Comment()
            {
                Title = createCommentRequest.Title,
                Content = createCommentRequest.Content,
                CreatedAt = DateTime.Now,
                StockId = createCommentRequest.StockId,
            };
            _db.Comments.Add(comment);
            _db.SaveChanges();
            return comment;
        }

        public void DeleteComment(int id)
        {
            var comment = _db.Comments.FirstOrDefault(n => n.Id == id);
            if (comment != null)
            {
                throw new Exception("Id not found");
            }
            _db.Comments.Remove(comment);
            _db.SaveChanges();
        }

        public CommentDto GetById(int id)
        {
            var result = _db.Comments.FirstOrDefault(x => x.Id == id);
            if (result == null)
            {
                throw new Exception("Id could not be found the database");
            }
            var results = new CommentDto()
            {
                Title = result.Title,
                Content = result.Content,
                CreatedAt = result.CreatedAt
            };

            return results;
        }

        public List<Comment> GetComments()
        {
            var comments = _db.Comments.ToList();
            return comments;
        }

        public void UpdateComment(int id, UpdateCommentRequest updateCommentRequest)
        {
            var comment = _db.Comments.FirstOrDefault(n => n.Id == id);
            if(comment == null)
            {
                throw new Exception("Id does not exist in current database");
            }
            comment.Title = updateCommentRequest.Title;
            comment.Content = updateCommentRequest.Content;
            comment.CreatedAt = updateCommentRequest.CreatedAt;
            _db.Comments.Add(comment);
            _db.SaveChanges();

        }
    }
}
