using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Enums;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Data;
using TMS.DAL.Repositories;


namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ITeamMemberService _teamMemberService;
        private readonly ITaskItemService _taskItemService;
        private readonly ITeamService _teamService;
        public TasksController(ITaskItemService taskItemService, ITeamMemberService teamMemberService, IProjectService projectService, ITeamService teamService)
        {
            _taskItemService = taskItemService;
            _teamMemberService = teamMemberService;
            _projectService = projectService;
            _teamService = teamService;
        }


        [HttpGet("{taskId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TaskItemDto>> GetTaskById(int taskId)
        {
            var task = await _taskItemService.GetByIdAsync(taskId);
            if (task == null)
                return NotFound("Task Not Found");
            var project = await _projectService.GetByIdAsync(task.ProjectId);
            if (project == null)
                return NotFound("Project Not Found");

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");


            bool isMember = await _teamMemberService.ExistsAsync(currentUserId, project.TeamId);
            if (!isAdmin && currentUserId != task.AssignedTo && !isMember)
                return Forbid();

            return Ok(task);
        }


        [HttpGet("project/{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status304NotModified)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetProjectTasks(int projectId)
        {
            var project = await _projectService.GetByIdAsync(projectId);
            if (project == null)
                return NotFound("Project Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            bool isMember = await _teamMemberService.ExistsAsync(currentUserId, project.TeamId);
            if (!isAdmin && !isMember)
                return Forbid();
            var projectTasks = await _taskItemService.GetByProjectIdAsync(projectId);
            return Ok(projectTasks);
        }

        [HttpGet("user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status304NotModified)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetUserTasks(int userId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != userId)
                return Forbid();
            var userTasks = await _taskItemService.GetByAssignedUserAsync(userId);
            return Ok(userTasks);
        }


        [HttpPost("{projectId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TaskItemDto>> CreateTask(int projectId, CreateTaskItemDto dto)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            if (dto == null || dto.AssignedTo < 0 || string.IsNullOrEmpty(dto.Title) || !Enum.IsDefined(typeof(TaskItemPriority), dto.Priority))
                return BadRequest("Invalid Task Data");

            var project = await _projectService.GetByIdAsync(projectId);
            if (project == null)
                return NotFound("Project Not Found");
            var team = await _teamService.GetByIdAsync(project.TeamId);
            if (team == null)
                return NotFound("Team Not Found");

            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();

            bool isMember = await _teamMemberService.ExistsAsync(dto.AssignedTo, project.TeamId);
            if (!isMember)
                return BadRequest("You can assign tasks to team members only");



            var task = await _taskItemService.AddAsync(projectId, dto);
            return CreatedAtAction(nameof(GetTaskById), new { taskId = task.TaskId }, task);

        }

        [HttpPut("{taskId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> UpdateTask(int taskId, UpdateTaskItemDto dto)
        {
            if (dto == null || dto.AssignedTo <= 0 || string.IsNullOrEmpty(dto.Title) || !Enum.IsDefined(typeof(TaskItemPriority), dto.Priority) || !Enum.IsDefined(typeof(TaskItemStatus), dto.Status))
                return BadRequest("Invalid Task Data");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var task = await _taskItemService.GetByIdAsync(taskId);
            if (task == null)
                return NotFound("task Not Found");
            var project = await _projectService.GetByIdAsync(task.ProjectId);
            if (project == null)
                return NotFound("Project Not Found");
            var team = await _teamService.GetByIdAsync(project.TeamId);
            if (team == null)
                return NotFound("Team Not Found");

            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();
            bool isMember = await _teamMemberService.ExistsAsync(dto.AssignedTo, project.TeamId);
            if (!isMember)
                return BadRequest("You can assign tasks to team members only");
            var result = await _taskItemService.UpdateAsync(taskId, dto);
            if (result == ServiceResults.Success)
                return Ok("Updated Successfully");
            else
                return NotFound("Task Not Found");
        }


        [HttpDelete("{taskId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> DeleteTask(int taskId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var task = await _taskItemService.GetByIdAsync(taskId);
            if (task == null)
                return NotFound("task Not Found");
            var project = await _projectService.GetByIdAsync(task.ProjectId);
            if (project == null)
                return NotFound("Project Not Found");
            var team = await _teamService.GetByIdAsync(project.TeamId);
            if (team == null)
                return NotFound("Team Not Found");

            if (!isAdmin && currentUserId != team.CreatedBy)
                return Forbid();
            var result = await _taskItemService.DeleteAsync(taskId);
            if (result == ServiceResults.Success)
                return Ok("Deleted Successfully");
            else
                return NotFound("Task Not Found");
        }

        [HttpPut("update-status/{taskId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> UpdateTaskStatus(int taskId, int newStatus)
        {
            if (newStatus < 0 || newStatus > 4)
                return BadRequest("Invalid Task Status!");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var task = await _taskItemService.GetByIdAsync(taskId);
            if (task == null)
                return NotFound("task Not Found");

            if (!isAdmin && currentUserId != task.AssignedTo)
                return Forbid("Only the users assigned to this task can change the status");
            UpdateTaskItemDto dto = new UpdateTaskItemDto
            {
                AssignedTo = task.AssignedTo,
                Title = task.Title,
                Description = task.Description,
                Status = (TaskItemStatus)newStatus,
                Priority=task.Priority,
                DueDate=task.DueDate
            };


            var result=await _taskItemService.UpdateAsync(taskId, dto);
            if (result == ServiceResults.Success)
                return Ok("Updated Successfully");
            else
                return NotFound("Task Not Found");

        }

    }
}
