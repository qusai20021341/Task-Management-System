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
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly TMSDbContext _dbContext;
        public TaskItemRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TaskItem?> GetByIdAsync(int taskId)
        {
            var task= await _dbContext.Tasks
                .Include(t=>t.AssignedToNavigation)
                .FirstOrDefaultAsync(t=>t.TaskId==taskId);
            return task;
        }
        public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId)
        {
            var tasks= await _dbContext.Tasks.Where(task=>task.ProjectId == projectId)
                .Include(t=>t.AssignedToNavigation)
                .ToListAsync();
            return tasks;
        }

        public async Task<IEnumerable<TaskItem>> GetByAssignedUserAsync(int userId)
        {
            var tasks = await _dbContext.Tasks.Where(task => task.AssignedTo == userId)
                .Include(t=>t.AssignedToNavigation)
                .ToListAsync();
            return tasks;
        }
        public async Task<TaskItem> AddAsync(TaskItem taskItem)
        {
             _dbContext.Tasks.Add(taskItem);
            await _dbContext.SaveChangesAsync();
            return taskItem;
        }
        public async Task UpdateAsync(TaskItem taskItem)
        {
            _dbContext.Update(taskItem);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(TaskItem taskItem)
        {
            _dbContext.Remove(taskItem);
            await _dbContext.SaveChangesAsync();
        }

    }
}
