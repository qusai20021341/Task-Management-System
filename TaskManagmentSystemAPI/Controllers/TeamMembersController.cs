using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;
using TMS.BLL.Results;

namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TeamMembersController : ControllerBase
    {
        private readonly ITeamMemberService _teamMemberService;
        private readonly ITeamService _teamService;
        public TeamMembersController(ITeamMemberService teamMemberService,ITeamService teamService)
        {
            _teamMemberService = teamMemberService;
            _teamService = teamService;
        }

        [HttpGet("member/{teamMemberId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TeamMemberDto>> GetTeamMember(int teamMemberId)
        {
            var teamMember = await _teamMemberService.GetByIdAsync(teamMemberId);
            if (teamMember == null)
                return NotFound("Member Not Found");

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            if(!isAdmin)
            {
                bool isMemeber = await _teamMemberService.ExistsAsync(currentUserId, teamMember.TeamId);
                if (!isMemeber)
                    return Forbid();
            }
            return Ok(teamMember);
        }

        [HttpGet("team/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<TeamMemberDto>>> GetMembersByTeamId(int teamId)
        {
            var team = await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound();
            var teamMembers= await _teamMemberService.GetByTeamIdAsync(teamId);
            var curretnUserId= int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if(!isAdmin)
            {
                bool isMember = await _teamMemberService.ExistsAsync(curretnUserId, teamId);
                if (!isMember)
                    return Forbid();
            }
            return Ok(teamMembers);
        }


        [HttpGet("memberships")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<TeamMemberDto>>> GetUserMemberships()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var userMemberships = await _teamMemberService.GetByUserIdAsync(currentUserId);
            return Ok(userMemberships);
        }


        [HttpPost("{teamId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TeamMemberDto>> AddMember(int teamId,CreateTeamMemberDto dto)
        {
            if (dto == null || dto.UserId <= 0)
                return BadRequest("Invalid Member Data");

            var team = await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound("Team Not Found");

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && team.CreatedBy != currentUserId)
                return Forbid();
            bool isExist = await _teamMemberService.ExistsAsync(dto.UserId, teamId);
            if (isExist)
                return BadRequest("User is already a member in this team");

           
            var member = await _teamMemberService.AddAsync(teamId, dto);
            return CreatedAtAction(nameof(GetTeamMember), new { teamMemberId = member.TeamMemberId }, member);

        }

        [HttpDelete("{memberId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> DeleteMember(int memberId)
        {
            var member = await _teamMemberService.GetByIdAsync(memberId);
            if (member == null)
                return NotFound("Member Not Found");
            var team = await _teamService.GetByIdAsync(member.TeamId);
            if (team == null)
                return NotFound("Team Not Found");
            if (member.UserId == team.CreatedBy)
                return BadRequest("Owner Cant Leave The Team");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != member.UserId && currentUserId != team.CreatedBy)
                return Forbid();
            var result= await _teamMemberService.DeleteAsync(memberId);
            if (result == ServiceResults.Success)
                return Ok("Deleted Successfully");
            else
                return NotFound("Member Not Found");
        }




    }
}
