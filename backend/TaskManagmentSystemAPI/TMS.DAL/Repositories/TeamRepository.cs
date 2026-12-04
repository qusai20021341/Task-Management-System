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
    public class TeamRepository:ITeamRepository
    {
        private readonly TMSDbContext _dbContext;
        public TeamRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Team?> GetByIdAsync(int teamId)
        {
            var team = await _dbContext.Teams
         .Include(t => t.TeamMembers)
             .ThenInclude(tm => tm.User)
         .FirstOrDefaultAsync(t => t.TeamId == teamId);
            return team;
        }

        public async Task<IEnumerable<Team>> GetAllAsync()
        {
            var teams = await _dbContext.Teams.ToListAsync();
            return teams;
        }
        public async Task<IEnumerable<Team>> GetByUserIdAsync(int userId)
        {
            var teams= await _dbContext.Teams
                .Include(t => t.CreatedByNavigation)
                .Include(t => t.TeamMembers)
                .Where(team=>team.TeamMembers.Any(t=>t.UserId==userId)).ToListAsync();
            return teams;
        }
        public async Task<Team> AddAsync(Team team)
        {
             _dbContext.Teams.Add(team);
            await _dbContext.SaveChangesAsync();
            return team;
        }
        public async Task UpdateAsync(Team team)
        {
            _dbContext.Teams.Update(team);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Team team)
        {
            _dbContext.Teams.Remove(team);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int teamId)
        {
            return await _dbContext.Teams.AnyAsync(team=>team.TeamId==teamId);
        }
    }
}
