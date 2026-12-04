using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<TaskItem?> GetByIdAsync(int tasiId);
        Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);

        Task<IEnumerable<TaskItem>> GetByAssignedUserAsync(int userId);
        Task<TaskItem> AddAsync(TaskItem taskItem);
        Task UpdateAsync(TaskItem taskItem);
        
        Task DeleteAsync(TaskItem taskItem);

    }
}
