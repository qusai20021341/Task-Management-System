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
    public class TeamService:ITeamService
    {
        private readonly ITeamRepository _teamRepository;
        private readonly ITeamMemberRepository _teamMemberRepository;
        public TeamService(ITeamRepository teamRepository,ITeamMemberRepository teamMemberRepository)
        {
            _teamRepository = teamRepository;
            _teamMemberRepository = teamMemberRepository;
        }

        public async Task<IEnumerable<TeamDto>> GetAllAsync()
        {
            var teams = await _teamRepository.GetAllAsync();
            return teams.Select(TeamMapper.ToTeamDto);
        }


        public async Task<TeamDto?> GetByIdAsync(int teamId)
        {
            var team = await _teamRepository.GetByIdAsync(teamId);
            if (team == null)
                return null;
            return TeamMapper.ToTeamDto(team) ;
        }
        public async Task<IEnumerable<TeamDto>> GetByUserIdAsync(int userId)
        {
            var teams = await _teamRepository.GetByUserIdAsync(userId);
            return teams.Select(TeamMapper.ToTeamDto);
        }
        public async Task<TeamDto> AddAsync(int createdById,CreateTeamDto dto)
        {
            var team = TeamMapper.ToTeam(dto,createdById);
            await _teamRepository.AddAsync(team);
            var teamMember = new TeamMember
            {
                TeamId=team.TeamId,
                UserId=createdById,
                JoinedAt=DateTime.UtcNow,
            };
            await _teamMemberRepository.AddAsync(teamMember);
            var createdTeam = await _teamRepository.GetByIdAsync(team.TeamId);
           
            return TeamMapper.ToTeamDto(createdTeam);

        }
        public async Task<ServiceResults> UpdateAsync(int teamId, UpdateTeamDto dto)
        {
            var team= await _teamRepository.GetByIdAsync(teamId);
            if(team != null)
            {
                team.Name = dto.Name;
                team.Description = dto.Description;
                await _teamRepository.UpdateAsync(team);
                return ServiceResults.Success;
            }
            else
            {
                return ServiceResults.NotFound;
            }

        }
        public async Task<ServiceResults> DeleteAsync(int teamId)
        {
            var team=await _teamRepository.GetByIdAsync(teamId);
            if(team != null)
            {
                await _teamRepository.DeleteAsync(team);
                return ServiceResults.Success;
            }
            else
                return ServiceResults.NotFound;
        }

        public async Task<bool> ExistsAsync(int teamId)
        {
            bool isExist= await _teamRepository.ExistsAsync(teamId);
            return isExist;
        }



    }
}
