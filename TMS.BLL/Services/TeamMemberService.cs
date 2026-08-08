using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Mappers;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{
    public class TeamMemberService:ITeamMemberService
    {
        private readonly ITeamMemberRepository _teamMemberRepository;
        public TeamMemberService(ITeamMemberRepository teamMemberRepository)
        {
            _teamMemberRepository = teamMemberRepository;
        }
        public async Task<TeamMemberDto?> GetByIdAsync(int teamMemberId)
        {
            var teamMember = await _teamMemberRepository.GetByIdAsync(teamMemberId);
            if (teamMember != null)
                return TeamMemberMapper.ToTeamMemberDto(teamMember);
            return null;
        }
        public async Task<IEnumerable<TeamMemberDto>> GetByTeamIdAsync(int teamId)
        {
            var teamMembers = await _teamMemberRepository.GetByTeamIdAsync(teamId);
            return teamMembers.Select(TeamMemberMapper.ToTeamMemberDto);
        }
        public async Task<IEnumerable<TeamMemberDto>> GetByUserIdAsync(int userId)
        {
            var teamMembers = await _teamMemberRepository.GetByUserIdAsync(userId);
            return teamMembers.Select(TeamMemberMapper.ToTeamMemberDto);
        }
        public async Task<TeamMemberDto?> GetAsync(int teamId, int userId)
        {
            var teamMember=await _teamMemberRepository.GetAsync(teamId, userId);
            if(teamMember ==null)
                return null;
            return TeamMemberMapper.ToTeamMemberDto(teamMember);
        }
        public async Task<TeamMemberDto> AddAsync(int teamId,CreateTeamMemberDto dto)
        {
            var teamMember = TeamMemberMapper.ToTeamMember(dto, teamId);

            await _teamMemberRepository.AddAsync(teamMember);

            var createdMember = await _teamMemberRepository.GetByIdAsync(teamMember.TeamMemberId);

            return TeamMemberMapper.ToTeamMemberDto(createdMember!);
        }
        public async Task<ServiceResults> DeleteAsync(int teamMemberId)
        {
            var teamMember=await _teamMemberRepository.GetByIdAsync(teamMemberId);
            if (teamMember == null)
                return ServiceResults.NotFound;
            await _teamMemberRepository.DeleteAsync(teamMember);
            return ServiceResults.Success;
        }
        public async Task<bool> ExistsAsync(int userId, int teamId)
        {
            bool isExist=await _teamMemberRepository.ExistsAsync(userId, teamId);
            return isExist;
        }
    }
}
