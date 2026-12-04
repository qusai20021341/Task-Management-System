using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.Enums;

namespace TMS.BLL.DTOs
{
    public class ProjectDto
    {
        public int ProjectId { get; set; }

        public int TeamId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }

        public ProjectSatus Status { get; set; } 
        public int TasksCount { get; set; }

        public int CompletedTasksCount { get; set; }
        public int ProgressPercentage { get; set; }
    }

    public class CreateProjectDto
    {

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

    }
    public class UpdateProjectDto
    {


        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

    }
}
