using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class TeamMapper
    {
        public static Team ToTeam(CreateTeamDto dto,int createdBy)
        {
            return new Team
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
            };
        }

        public static  TeamDto ToTeamDto(Team team)
        {
            return new TeamDto
            {
                TeamId = team.TeamId,
                Name = team.Name,
                Description = team.Description,
                CreatedBy = team.CreatedBy,
                CreatorName = team.CreatedByNavigation.FirstName+" "+team.CreatedByNavigation.LastName,
                MembersCount=team.TeamMembers.Count(),
                CreatedAt = team.CreatedAt,

            };
        }
    }
}
