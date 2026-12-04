using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;
using TMS.BLL.Results;
using TMS.BLL.Enums;

namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ITeamMemberService _teamMemberService;
        private readonly ITeamService _teamService;

        public ProjectsController(IProjectService projectService,ITeamMemberService teamMemberService,ITeamService teamService)
        {
            _projectService = projectService;
            _teamMemberService = teamMemberService;
            _teamService = teamService;
        }

        [HttpGet("{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ProjectDto>> GetProjectById(int projectId)
        {
            var project = await _projectService.GetByIdAsync(projectId);
            if(project == null) 
                return NotFound("Project Not Found");
           
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            bool isMember = await _teamMemberService.ExistsAsync(currentUserId, project.TeamId);
            if (!isAdmin && !isMember)
                return Forbid();

            return Ok(project);
        }

        [HttpGet("team/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetTeamProjects(int teamId)
        {
            var team = await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound("Team Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            bool isMember = await _teamMemberService.ExistsAsync(currentUserId, teamId);

            if (!isAdmin && !isMember)
                return Forbid();
            var projects = await _projectService.GetByTeamId(teamId);
            return Ok(projects);
        }

        [HttpPost("{teamId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ProjectDto>> CreateProject(int teamId,CreateProjectDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name))
                return BadRequest("Invalid Project Data");
            var team = await _teamService.GetByIdAsync(teamId);
            if (team == null)
                return NotFound("Team Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();
            var project = await _projectService.AddAsync(teamId, dto);
            return CreatedAtAction(nameof(GetProjectById), new { projectId = project.ProjectId }, project);
        }

        [HttpPut("{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> UpdateProject(int projectId,UpdateProjectDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name) || !Enum.IsDefined(typeof(ProjectSatus), dto.Status))
                return BadRequest("Invalid Project Data");
            var project = await _projectService.GetByIdAsync(projectId);
            if (project == null)
                return NotFound("Project Not Found");
            var team = await _teamService.GetByIdAsync(project.TeamId);
            if (team == null)
                return NotFound("Team Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();
            var result = await _projectService.UpdateAsync(projectId, dto);
            if (result == ServiceResults.Success)
                return Ok("Project Updated Successfully");
            else
                return NotFound("Project Not Found");

        }

        [HttpDelete("{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> DeleteProject(int projectId)
        {
           
            var project = await _projectService.GetByIdAsync(projectId);
            if (project == null)
                return NotFound("Project Not Found");
            var team = await _teamService.GetByIdAsync(project.TeamId);
            if (team == null)
                return NotFound("Team Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();
            var result = await _projectService.DeleteAsync(projectId);
            if (result == ServiceResults.Success)
                return Ok("Project Deleted Successfully");
            else
                return NotFound("Project Not Found");

        }



    }
}
