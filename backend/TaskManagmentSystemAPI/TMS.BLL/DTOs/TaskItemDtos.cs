using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.Enums;

namespace TMS.BLL.DTOs
{
    public class TaskItemDto
    {
        public int TaskId { get; set; }

        public int ProjectId { get; set; }

        public int AssignedTo { get; set; }

        public string AssignedToName { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public TaskItemStatus Status { get; set; } 

        public TaskItemPriority Priority { get; set; } 

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }
    }

    public class CreateTaskItemDto
    {

        public int AssignedTo { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public TaskItemPriority Priority { get; set; }

        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskItemDto
    {
        public int AssignedTo { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public TaskItemStatus Status { get; set; }

        public TaskItemPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
