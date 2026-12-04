using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Results;

namespace TMS.BLL.Services.Interfaces
{
    public interface ITeamInvitationService
    {
        Task <TeamInvitationDto?>GetInvitationById(int invitationId,int invitedUserId);

        Task<IEnumerable<TeamInvitationDto>>GetInvitationsByUserID(int userId);

        Task<TeamInvitationDto> CreateInvitation(CreateTeamInvitationDto dto, int teamId, int invitedByUserId);

        Task<ServiceResults> AcceptInvitation(int invitationId, int invitedUserId);
        Task<ServiceResults> RejectInvitation(int invitationId, int invitedUserId);
        Task<ServiceResults> DeleteInvitation(int invitationId,int invitedUserId);

        Task<bool> ExistsPendingAsync(int teamId, int invitedUserId);
        Task<IEnumerable<TeamInvitationDto>> GetPendingByTeamIdAsync(int teamId);



    }
}
