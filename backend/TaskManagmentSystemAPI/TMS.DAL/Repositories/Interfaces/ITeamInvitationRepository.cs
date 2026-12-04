using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public interface ITeamInvitationRepository
    {
        Task<TeamInvitation?> GetByIdAsync(int invitationId ,int invitedUserId);
        Task<TeamInvitation> AddAsync(TeamInvitation invitation);
        Task UpdateAsync(TeamInvitation invitation);
        Task DeleteAsync(TeamInvitation invitation);
        Task <IEnumerable<TeamInvitation>> GetByUserIdAsync(int userId);
        Task<TeamInvitation?> GetByIdForSenderAsync(int invitationId, int currentUserId);
        Task<bool> ExistsPendingAsync(int teamId, int invitedUserId);
        Task<IEnumerable<TeamInvitation>> GetPendingByTeamIdAsync(int teamId);


    }
}
