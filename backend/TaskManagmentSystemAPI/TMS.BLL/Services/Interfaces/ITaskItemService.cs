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
    public interface ITaskItemService
    {
        Task<TaskItemDto?> GetByIdAsync(int taskItemId);
        Task<IEnumerable<TaskItemDto>> GetByProjectIdAsync(int projectId);

        Task<IEnumerable<TaskItemDto>> GetByAssignedUserAsync(int userId);
        Task<TaskItemDto> AddAsync(int projectId,CreateTaskItemDto dto);
        Task<ServiceResults> UpdateAsync(int taskItemId,UpdateTaskItemDto dto);
        Task<ServiceResults>DeleteAsync(int taskItemId);
    }
}
