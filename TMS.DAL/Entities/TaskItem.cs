using System;
using System.Collections.Generic;

namespace TMS.DAL.Entities;

public partial class TaskItem
{
    public int TaskId { get; set; }

    public int ProjectId { get; set; }

    public int AssignedTo { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public virtual User AssignedToNavigation { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Project Project { get; set; } = null!;
}
