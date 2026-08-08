using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;
using TMS.BLL.Results;
namespace TMS.BLL.Services.Interfaces
{
    public interface ITeamService
    {
        Task<TeamDto?> GetByIdAsync(int teamId);
        Task<IEnumerable<TeamDto>> GetAllAsync();
        Task<IEnumerable<TeamDto>> GetByUserIdAsync(int userId);
        Task<TeamDto> AddAsync(int createdById,CreateTeamDto dto);
        Task<ServiceResults> UpdateAsync(int teamId,UpdateTeamDto dto);
        Task<ServiceResults> DeleteAsync(int teamId);
        Task<bool> ExistsAsync(int teamId);

    }
}
