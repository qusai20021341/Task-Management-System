using System;
using System.Collections.Generic;

namespace TMS.DAL.Entities;

public partial class Comment
{
    public int CommentId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual TaskItem Task { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
