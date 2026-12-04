using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.DAL.Entities
{
    public class TeamInvitation
    {
        public int InvitationId { get; set; }

        public int TeamId { get; set; }

        public int InvitedUserId { get; set; }

        public int InvitedByUserId { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }

        public virtual Team Team { get; set; } = null!;

        public virtual User InvitedUser { get; set; } = null!;

        public virtual User InvitedByUser { get; set; } = null!;
    }
}
