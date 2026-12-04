using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.BLL.DTOs
{
    public class CommentDto
    {
        public int CommentId { get; set; }

        public int TaskId { get; set; }

        public int UserId { get; set; }

        public string Content { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

    }

    public class CreateCommentDto
    {
        public string Content { get; set; } = null!;
    }

    public class UpdateCommentDto
    {
        public string Content { get; set; } = null!;
    }

}
