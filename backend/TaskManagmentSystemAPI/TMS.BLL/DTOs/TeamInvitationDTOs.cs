using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.BLL.DTOs
{
    public class TeamInvitationDto
    {
        public int InvitationId { get; set; }

        public int TeamId { get; set; }
        public string TeamName { get; set; } = null!;

        public int InvitedUserId { get; set; }

        public int InvitedByUserId { get; set; }
        public string InvitedByName { get; set; } = null!;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
    }

    public class CreateTeamInvitationDto
    {
        public int InvitedUserId { get; set; }
    }
    public class UpdateTeamInvitationDto
    {
        public string Status { get; set; } = null!;
    }

}
