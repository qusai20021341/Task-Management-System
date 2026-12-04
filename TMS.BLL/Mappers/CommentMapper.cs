using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class CommentMapper
    {
        public static Comment ToComment(CreateCommentDto dto,int taskId,int userId)
        {
            return new Comment
            {
                TaskId = taskId,
                UserId = userId,
                Content=dto.Content,
                CreatedAt=DateTime.UtcNow,
            };
        }
        public static CommentDto ToCommentDto(Comment comment)
        {
            return new CommentDto
            {
                CommentId= comment.CommentId,
                TaskId= comment.TaskId,
                UserId= comment.UserId,
                Content= comment.Content,
                CreatedAt=comment.CreatedAt
            };
        }
    }
}
