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
    public class TeamMemberRepository : ITeamMemberRepository
    {
        private readonly TMSDbContext _dbContext;
        public TeamMemberRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }   
        public async Task<TeamMember?> GetByIdAsync(int teamMemberId)
        {
            return await _dbContext.TeamMembers
           .Include(tm => tm.User)
           .Include(tm => tm.Team)
           .FirstOrDefaultAsync(tm => tm.TeamMemberId == teamMemberId);
            
        }

        public async Task<IEnumerable<TeamMember>> GetByTeamIdAsync(int teamId)
        {
            var teamMembers = await _dbContext.TeamMembers.Where(member => member.TeamId == teamId).ToListAsync();
            return teamMembers;
        }

        public async Task<IEnumerable<TeamMember>> GetByUserIdAsync(int userId)
        {
            return await _dbContext.TeamMembers
            .Include(tm => tm.User)
            .Where(tm => tm.UserId == userId)
            .ToListAsync();
        }

        public async Task<TeamMember?> GetAsync(int teamId, int userId)
        {
            var teamMember = await _dbContext.TeamMembers.FirstOrDefaultAsync(member => member.TeamId == teamId && member.UserId == userId);
            return teamMember;
        }
        public async Task<TeamMember> AddAsync(TeamMember teamMember)
        {
             _dbContext.TeamMembers.Add(teamMember);
            await _dbContext.SaveChangesAsync();
            return teamMember;
        }
        public async Task DeleteAsync(TeamMember teamMember)
        {
            _dbContext.TeamMembers.Remove(teamMember);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int userId, int teamId)
        {
            bool isExist= await _dbContext.TeamMembers.AnyAsync(member=>member.UserId==userId && member.TeamId==teamId);
            return isExist;
        }
    }
}
