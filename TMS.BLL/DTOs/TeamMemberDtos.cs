using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.BLL.DTOs
{
    public class TeamMemberDto
    {
        public int TeamMemberId { get; set; }

        public int TeamId { get; set; }

        public int UserId { get; set; }

        public UserDto UserDetails { get; set; } = null!;

        public DateTime JoinedAt { get; set; }
    }
    public class CreateTeamMemberDto
    {
        public int UserId { get; set; }

    }

    

}
