using Finstark.API.Data;
using Finstark.API.DTO;

namespace Finstark.API.Interface.Comment_Interface
{
    public interface ICommentRepository
    {
        List<Comment> GetComments();
        Comment AddComment(CreateCommentRequest createCommentRequest);
        CommentDto GetById(int id);
        void UpdateComment(int id, UpdateCommentRequest updateCommentRequest);
        void DeleteComment(int id);
    }
}
