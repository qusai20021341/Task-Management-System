using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Data;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.DAL.Repositories
{
    public class TeamInvitationRepository:ITeamInvitationRepository
    {
        private readonly TMSDbContext _dbContext;
        public TeamInvitationRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TeamInvitation?> GetByIdAsync(int invitationId,int invitedUserId)
        {
            var invitation = await _dbContext.TeamInvitations
                .Include(i => i.InvitedByUser)
                .Include(i => i.Team)
                .FirstOrDefaultAsync(i => i.InvitationId == invitationId && i.InvitedUserId == invitedUserId);
            return invitation;
        }

        public async Task<TeamInvitation> AddAsync(TeamInvitation invitation)
        {
            _dbContext.TeamInvitations.Add(invitation);
            await _dbContext.SaveChangesAsync();
            return invitation;
        }

        public async Task UpdateAsync(TeamInvitation invitation)
        {
            _dbContext.Update(invitation);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(TeamInvitation invitation)
        {
            _dbContext.Remove(invitation);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeamInvitation>> GetByUserIdAsync(int userId)
        {
            var invitations = await _dbContext.TeamInvitations
           .Include(i => i.InvitedByUser)
           .Include(i => i.Team)
           .Where(i => i.InvitedUserId == userId && i.Status == "Pending")
           .ToListAsync();

            return invitations;
        }
        public async Task<TeamInvitation?> GetByIdForSenderAsync(int invitationId,int currentUserId)
        {
            return await _dbContext.TeamInvitations
                .FirstOrDefaultAsync(i =>i.InvitationId == invitationId &&i.InvitedByUserId == currentUserId);
        }
        public async Task<bool> ExistsPendingAsync(int teamId,int invitedUserId)
        {
            return await _dbContext.TeamInvitations
                .AnyAsync(i =>
                    i.TeamId == teamId &&
                    i.InvitedUserId == invitedUserId &&
                    i.Status == "Pending");
        }
        public async Task<IEnumerable<TeamInvitation>> GetPendingByTeamIdAsync(int teamId)
        {
            return await _dbContext.TeamInvitations
       .Include(i => i.Team)
       .Include(i => i.InvitedByUser)
       .Where(i => i.TeamId == teamId && i.Status == "Pending")
       .ToListAsync();
        }
    }
}
