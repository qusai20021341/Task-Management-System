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
    public class ProjectRepository:IProjectRepository
    {
        private readonly TMSDbContext _dbContext;
        public ProjectRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Project?> GetByIdAsync(int projectId)
        {
            var project = await _dbContext.Projects.FindAsync(projectId);
            return project;
        }
        public async Task<IEnumerable<Project>> GetByTeamId(int teamId)
        {
            var projects= await _dbContext.Projects.Where(project=>project.TeamId==teamId).ToListAsync();
            return projects;
        }

        public async Task<Project> AddAsync(Project project)
        {
            _dbContext.Projects.Add(project);
            await _dbContext.SaveChangesAsync();
            return project;
        }
        public async Task UpdateAsync(Project project)
        {
            _dbContext.Projects.Update(project);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(Project project)
        {
            _dbContext.Projects.Remove(project);
            await _dbContext.SaveChangesAsync();
        }

    }
}
