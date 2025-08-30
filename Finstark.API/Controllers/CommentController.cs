using Finstark.API.Data;
using Finstark.API.DTO;
using Finstark.API.Interface.Comment_Interface;
using Finstark.API.Respository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finstark.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;
        public CommentController(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        [HttpGet]
        public IActionResult GetComment()
        {
            var comment = _commentRepository.GetComments();
            return Ok(comment);
        }

        [HttpPost]
        public IActionResult PostComment([FromBody] CreateCommentRequest createCommentRequest)
        {
            var comment = _commentRepository.AddComment(createCommentRequest);
            return Ok(comment);
        }

        [HttpGet("{id}")]
        public IActionResult GetComments([FromRoute] int id)
        {
            var check = _commentRepository.GetById(id);
            return Ok(check);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateComments([FromRoute] int id, [FromRoute] UpdateCommentRequest updateCommentRequest)
        {
            _commentRepository.UpdateComment(id, updateCommentRequest);
            return NoContent();
        }

        [HttpDelete]
        public IActionResult DeleteComments([FromRoute] int id)
        {
            _commentRepository.DeleteComment(id);
            return NoContent();
        }
    }
}
