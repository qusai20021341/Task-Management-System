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
    public interface ITeamMemberService
    {
        Task<TeamMemberDto?> GetByIdAsync(int teamMemberId);
        Task<IEnumerable<TeamMemberDto>> GetByTeamIdAsync(int teamId);
        Task<IEnumerable<TeamMemberDto>> GetByUserIdAsync(int userId);
        Task<TeamMemberDto?> GetAsync(int teamId, int userId);
        Task<TeamMemberDto> AddAsync(int teamId,CreateTeamMemberDto dto);
        Task<ServiceResults> DeleteAsync(int teamMemberId);
        Task<bool> ExistsAsync(int userId, int teamId);
    }
}
