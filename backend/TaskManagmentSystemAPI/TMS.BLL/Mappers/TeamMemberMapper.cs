using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class TeamMemberMapper
    {
        public static  TeamMember ToTeamMember(CreateTeamMemberDto dto,int teamId)
        {
            return new TeamMember
            {
                TeamId = teamId,
                UserId = dto.UserId,
                JoinedAt=DateTime.UtcNow
            };
        }
        public static TeamMemberDto ToTeamMemberDto(TeamMember teamMember)
        {
            return new TeamMemberDto
            {
                TeamMemberId = teamMember.TeamMemberId,
                UserId = teamMember.UserId,
                TeamId = teamMember.TeamId,
                JoinedAt=teamMember.JoinedAt,
                UserDetails = new UserDto
                 {
                     UserId = teamMember.User.UserId,
                     FirstName = teamMember.User.FirstName,
                     LastName = teamMember.User.LastName,
                     Email = teamMember.User.Email,
                     Username=teamMember.User.Username,
                     Role = teamMember.User.Role,
                     CreatedAt = teamMember.User.CreatedAt
                 },
               
                

            };
        }
    }
}
