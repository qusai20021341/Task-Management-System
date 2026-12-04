using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Data;
using TMS.DAL.Entities;
using TMS.DAL.Models;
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
            return await _dbContext.Projects
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);
        }
        public async Task<ProjectWithStats?> GetByIdWithStatsAsync(int projectId)
        {
            return await _dbContext.Projects
                .Where(p => p.ProjectId == projectId)
                .Select(p => new ProjectWithStats
                {
                    ProjectId = p.ProjectId,
                    TeamId = p.TeamId,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    DueDate = p.DueDate,
                    Status = p.Status,
                    TasksCount = p.Tasks.Count(),
                    CompletedTasksCount =
                        p.Tasks.Count(t => t.Status == "Completed")
                })
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<ProjectWithStats>> GetByTeamId(int teamId)
        {
            return await _dbContext.Projects
            .Where(p => p.TeamId == teamId)
            .Select(p => new ProjectWithStats
            {
                ProjectId = p.ProjectId,
                TeamId= p.TeamId,
                Name = p.Name,
                CreatedAt= p.CreatedAt,
                Description = p.Description,
                Status = p.Status,
                DueDate = p.DueDate,

                TasksCount = p.Tasks.Count(),

                CompletedTasksCount = p.Tasks.Count(
                    t => t.Status == "Completed"
                )
            })
            .ToListAsync();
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
