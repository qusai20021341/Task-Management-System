using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;
using TMS.BLL.Mappers;
using TMS.DAL.Repositories.Interfaces;
using TMS.DAL.Entities;
using TMS.BLL.Results;


namespace TMS.BLL.Services
{
    public class TeamInvitationService:ITeamInvitationService
    {
        private readonly ITeamInvitationRepository _teamInvitationRepository;
        private readonly ITeamMemberRepository _teamMemberRepository;
        public TeamInvitationService(ITeamInvitationRepository teamInvitationRepository,ITeamMemberRepository teamMemberRepository)
        {
            _teamInvitationRepository = teamInvitationRepository;
            _teamMemberRepository = teamMemberRepository;
        }

        public async Task<TeamInvitationDto?> GetInvitationById(int invitationId,int invitedUserId)
        {
            var invitation = await _teamInvitationRepository.GetByIdAsync(invitationId, invitedUserId);
            if (invitation == null)
                return null;
            return TeamInvitationMapper.ToTeamInvitationDto(invitation);
        }

        public async Task<IEnumerable<TeamInvitationDto>> GetInvitationsByUserID(int userId)
        {
            var invitations = await _teamInvitationRepository.GetByUserIdAsync(userId);
            return invitations.Select(TeamInvitationMapper.ToTeamInvitationDto);
        }

        public async Task<TeamInvitationDto> CreateInvitation(CreateTeamInvitationDto dto,int teamId, int invitedByUserId)
        {
            var teamInvitation = TeamInvitationMapper.ToTeamInvitation(dto,teamId,invitedByUserId);

            var invitation=await _teamInvitationRepository.AddAsync(teamInvitation);
            return TeamInvitationMapper.ToTeamInvitationDto(invitation);


        }

        public async Task<ServiceResults> AcceptInvitation(int invitationId, int invitedUserId)
        {
            var invitation = await _teamInvitationRepository.GetByIdAsync(invitationId, invitedUserId);

            if (invitation == null)
                return ServiceResults.NotFound;

            if (invitation.Status != "Pending")
                return ServiceResults.BadRequest;

            if (await _teamMemberRepository.ExistsAsync(invitedUserId, invitation.TeamId))
                return ServiceResults.BadRequest;

            var member = new TeamMember
            {
                TeamId = invitation.TeamId,
                UserId = invitedUserId,
                JoinedAt = DateTime.UtcNow
            };

            var addedMember = await _teamMemberRepository.AddAsync(member);

            if (addedMember == null)
                return ServiceResults.BadRequest;

            invitation.Status = "Accepted";

            await _teamInvitationRepository.UpdateAsync(invitation);

            return ServiceResults.Success;

        }

        public async Task<ServiceResults> RejectInvitation(int invitationId, int invitedUserId)
        {
            var invitation = await _teamInvitationRepository.GetByIdAsync(invitationId, invitedUserId);
            if (invitation == null)
                return ServiceResults.NotFound;
            if (invitation.Status != "Pending")
                return ServiceResults.BadRequest;
            invitation.Status = "Rejected";
            await _teamInvitationRepository.UpdateAsync(invitation);
            return ServiceResults.Success;
        }



        public async Task<ServiceResults> DeleteInvitation(int invitationId,int currentUserId)
        {
            var invitation = await _teamInvitationRepository.GetByIdForSenderAsync(invitationId, currentUserId);

            if (invitation == null)
                return ServiceResults.NotFound;

            await _teamInvitationRepository.DeleteAsync(invitation);

            return ServiceResults.Success;
        }

        public async Task<bool> ExistsPendingAsync(int teamId, int invitedUserId)
        {
            var existingInvitation =await _teamInvitationRepository.ExistsPendingAsync(teamId,invitedUserId);
            return existingInvitation;

        }
        public async Task<IEnumerable<TeamInvitationDto>> GetPendingByTeamIdAsync(int teamId)
        {
            var invitations =
                await _teamInvitationRepository.GetPendingByTeamIdAsync(teamId);

            return invitations.Select(TeamInvitationMapper.ToTeamInvitationDto);
        }

    }
}
 