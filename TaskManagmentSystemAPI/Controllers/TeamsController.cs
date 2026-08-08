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
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService _teamService;
        private readonly ITeamMemberService _teamMemberService;
        public TeamsController(ITeamService teamService, ITeamMemberService teamMemberService)
        {
            _teamService = teamService;
            _teamMemberService = teamMemberService;
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<IEnumerable<TeamDto>>> GetAll()
        {
            var teams = await _teamService.GetAllAsync();
            return Ok(teams);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TeamDto>> GetById(int id)
        {
            var team = await _teamService.GetByIdAsync(id);

            if (team == null)
                return NotFound("Team Not Found");

            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                var currentUserId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                var teamMember = await _teamMemberService.GetAsync(id, currentUserId);

                if (teamMember == null)
                    return Forbid();
            }

            return Ok(team);
        }


        [HttpGet("MyTeams/")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<TeamDto>>> GetUserteams()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
       
            var teams = await _teamService.GetByUserIdAsync(currentUserId);
            return Ok(teams);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        public async Task<ActionResult<TeamDto>>CreateTeam(CreateTeamDto dto)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var team = await _teamService.AddAsync(currentUserId, dto);
            return CreatedAtAction(nameof(GetById),new { id=team.TeamId }, team);
        }

        [HttpPut("{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult>UpdateTeam(int teamId,UpdateTeamDto dto)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            var team = await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound("Team Not Found");
            if (!isAdmin && team.CreatedBy != currentUserId)
                return Forbid();

            if (dto == null || string.IsNullOrEmpty(dto.Name))
                return BadRequest();

            var result = await _teamService.UpdateAsync(teamId, dto);
            if (result == ServiceResults.Success)
                return Ok("Team Updated Successfully");
            else
                return NotFound();
           

        }

        [HttpDelete("{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult>DeleteTeam(int teamId)
        {
            var team=await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound("Team Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && team.CreatedBy != currentUserId)
                return Forbid();
            var resutlt= await _teamService.DeleteAsync(teamId);
            if (resutlt == ServiceResults.Success)
                return Ok("Team Deleted Successfully");
            else
                return NotFound("Team Not Found");
        }







    }
}
