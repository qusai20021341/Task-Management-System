using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public  class TeamInvitationMapper
    {
        public static TeamInvitationDto ToTeamInvitationDto(TeamInvitation teamInvitation)
        {
            return new TeamInvitationDto
            {
                InvitationId = teamInvitation.InvitationId,
                TeamId = teamInvitation.TeamId,
                TeamName=teamInvitation.Team.Name,
                InvitedUserId=teamInvitation.InvitedUserId,
                InvitedByUserId=teamInvitation.InvitedByUserId,
                InvitedByName=teamInvitation.InvitedByUser.FirstName+" "+teamInvitation.InvitedByUser.LastName,
                Status = teamInvitation.Status,
                CreatedAt = teamInvitation.CreatedAt,
            };
        }

        public static TeamInvitation ToTeamInvitation(CreateTeamInvitationDto dto,int teamId,int  invitedByUserId)
        {
            return new TeamInvitation
            {
                TeamId = teamId,
                InvitedUserId = dto.InvitedUserId,
                InvitedByUserId=invitedByUserId,
                Status= "Pending",
                CreatedAt=DateTime.UtcNow

            };
        }
    }
}
