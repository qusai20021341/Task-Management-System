using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Results;
using TMS.DAL.Entities;

namespace TMS.BLL.Services.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectDto?> GetByIdAsync(int projectId);
        Task<IEnumerable<ProjectDto>> GetByTeamId(int teamId);
        Task<ProjectDto> AddAsync(int teamId,CreateProjectDto dto);
        Task<ServiceResults> UpdateAsync(int projectId,UpdateProjectDto dto);
        Task<ServiceResults> DeleteAsync(int projectId);
    }
}
