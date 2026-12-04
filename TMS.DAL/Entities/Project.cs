using System;
using System.Collections.Generic;

namespace TMS.DAL.Entities;

public partial class Project
{
    public int ProjectId { get; set; }

    public int TeamId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    public virtual Team Team { get; set; } = null!;
}
