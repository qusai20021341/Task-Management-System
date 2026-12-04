using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.BLL.DTOs
{
    public class TeamDto
    {
        public int TeamId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public int CreatedBy { get; set; }

        public string CreatorName { get; set; }

        public int MembersCount { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CreateTeamDto
    {

        public string Name { get; set; }

        public string? Description { get; set; }


    }
    public class UpdateTeamDto
    {

        public string Name { get; set; }

        public string? Description { get; set; }

    }
}
