using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(int projectId);
        Task<IEnumerable<Project>> GetByTeamId(int teamId);
        
        Task<Project> AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
    }
}
