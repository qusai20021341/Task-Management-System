using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;

namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TeamInvitationsController : ControllerBase
    {
        private readonly ITeamInvitationService _teamInvitationService;
        private readonly IUserService _userService;
        private readonly ITeamMemberService _teamMemberService;
        private readonly ITeamService _teamService;
        public TeamInvitationsController(ITeamInvitationService teamInvitationService, ITeamService teamService, IUserService userService, ITeamMemberService teamMemberService)
        {
            _teamInvitationService = teamInvitationService;
            _teamService = teamService;
            _userService = userService;
            _teamMemberService = teamMemberService;

        }

        [HttpGet("my-invitations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<TeamInvitationDto>>> GetMyInvitations()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var invitations = await _teamInvitationService.GetInvitationsByUserID(currentUserId);
            return Ok(invitations);
        }

        [HttpGet("{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TeamInvitationDto?>> GetInvitationById(int invitationId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var invitation = await _teamInvitationService.GetInvitationById(invitationId, currentUserId);
            if (invitation == null)
                return NotFound("Invitation NotFount");
            return Ok(invitation);

        }

        [HttpPost("teams/{teamId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TeamInvitationDto>> SendInvitation(
    int teamId,
    CreateTeamInvitationDto dto)
        {
            var currentUserId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // Check team
            var team = await _teamService.GetByIdAsync(teamId);

            if (team == null)
                return NotFound("Team Not Found");

            // Check team leader
            if (team.CreatedBy != currentUserId)
                return Forbid("Only Team Leader Can Send Invitations");

            // Check invited user
            var invitedUser = await _userService.GetByIdAsync(dto.InvitedUserId);

            if (invitedUser == null)
                return NotFound("User Not Found");

            // Check if already a member
            var member = await _teamMemberService
                .GetAsync(teamId, dto.InvitedUserId);

            if (member != null)
                return BadRequest("User is already a member of the team");

            // Check if there is already a pending invitation
            var hasPendingInvitation =
                await _teamInvitationService
                    .ExistsPendingAsync(teamId, dto.InvitedUserId);

            if (hasPendingInvitation)
                return BadRequest("User already has a pending invitation");

            // Create invitation
            var invitation = await _teamInvitationService
                .CreateInvitation(dto, teamId, currentUserId);

            return CreatedAtAction(
                nameof(GetInvitationById),
                new { invitationId = invitation.InvitationId },
                invitation);
        }


        [HttpPost("accepte/{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> AcceptInvitation(int invitationId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _teamInvitationService.AcceptInvitation(invitationId, currentUserId);
            if (result != ServiceResults.Success)
                return BadRequest("Faild To Accept Invitation");
            return Ok("Accepted Successfully");


        }

        [HttpPost("reject/{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> RejectInvitation(int invitationId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _teamInvitationService.RejectInvitation(invitationId, currentUserId);
            if (result != ServiceResults.Success)
                return BadRequest("Faild To Reject Invitation");
            return Ok("Rejected Successfully");
        }

        [HttpDelete("{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> DeleteInvitation(int invitationId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _teamInvitationService
                .DeleteInvitation(invitationId, currentUserId);

            if (result == ServiceResults.NotFound)
                return NotFound();
            return Ok("Deleted Successfully");
        }

        [HttpGet("team/{teamId}/pending")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<TeamInvitationDto>>> GetPendingByTeamId(int teamId)
        {
            var invitations =
                await _teamInvitationService.GetPendingByTeamIdAsync(teamId);

            return Ok(invitations);
        }


    }
}
