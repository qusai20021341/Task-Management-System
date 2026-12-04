using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public interface ITeamMemberRepository
    {
        Task<TeamMember?> GetByIdAsync(int teamMemberId);
        Task<IEnumerable<TeamMember>> GetByTeamIdAsync(int teamId);
        Task<IEnumerable<TeamMember>> GetByUserIdAsync(int userId);
        Task<TeamMember?> GetAsync(int teamId, int userId);
        Task<TeamMember> AddAsync(TeamMember teamMember);
        Task DeleteAsync(TeamMember teamMember);
        Task<bool> ExistsAsync(int userId, int teamId);


    }
}
