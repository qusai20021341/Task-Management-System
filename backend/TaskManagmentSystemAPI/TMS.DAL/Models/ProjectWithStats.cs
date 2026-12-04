using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.DAL.Models
{
    public  class ProjectWithStats
    {
        public int ProjectId { get; set; }
        public int TeamId { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }

        public string Status { get; set; }= null!;

        public int TasksCount { get; set; }
        public int CompletedTasksCount { get; set; }
    }
}
