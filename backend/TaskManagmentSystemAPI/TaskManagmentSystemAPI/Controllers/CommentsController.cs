using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;
using TMS.BLL.Results;
namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly ITaskItemService _taskItemService;
        private readonly IProjectService _projectService;
        private readonly ITeamMemberService _teamMemberService;
        private readonly ITeamService _teamService;
        public CommentsController(ICommentService commentService,
            ITaskItemService taskItemService,
            IProjectService projectService,
            ITeamMemberService teamMemberService,
            ITeamService teamService)
        {
            _commentService = commentService;
            _taskItemService = taskItemService;
            _projectService = projectService;
            _teamMemberService = teamMemberService;
            _teamService= teamService;
        }


        [HttpGet("{commentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<CommentDto>>GetCommentById(int commentId)
        {
            var comment = await _commentService.GetByIdAsync(commentId);
            if (comment == null)
                return NotFound("Comment Not Found");
            var task = await _taskItemService.GetByIdAsync(comment.TaskId);
            if (task == null)
                return NotFound("Task Not Found");
            var project = await _projectService.GetByIdAsync(task.ProjectId);
            if (project == null)
                return NotFound("Project Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            bool isMember = await _teamMemberService.ExistsAsync(currentUserId, project.TeamId);
            if (!isAdmin && !isMember)
                return Forbid();
            return Ok(comment);
        }


        [HttpGet("task/{taskId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<CommentDto>>>GetTaskComments(int taskId)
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
            if (!isAdmin && !isMember)
                return Forbid();
            var comments = await _commentService.GetByTaskIdAsync(taskId);
            return Ok(comments);
        }

        [HttpPost("task/{taskId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<CommentDto>>CreateComment(int taskId,CreateCommentDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Content))
                return BadRequest("Invalid Comment Data");
            var task = await _taskItemService.GetByIdAsync(taskId);
            if (task == null)
                return NotFound("Task Not Found");
            var project = await _projectService.GetByIdAsync(task.ProjectId);
            if (project == null)
                return NotFound("Project Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");
            bool isMember = await _teamMemberService.ExistsAsync(currentUserId,project.TeamId);
            if (!isAdmin && !isMember)
                return Forbid();
            var comment = await _commentService.AddAsync(dto, taskId, currentUserId);
            return CreatedAtAction(nameof(GetCommentById), new { commentId = comment.CommentId }, comment);
            
        }

        [HttpPut("{commentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>UpdateComment(int commentId,UpdateCommentDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Content))
                return BadRequest("Invalid Comment Data");
            var comment = await _commentService.GetByIdAsync(commentId);
            if (comment == null)
                return NotFound("Comment Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (comment.UserId != currentUserId)
                return Forbid();
            var result = await _commentService.UpdateAsync(commentId, dto);
            if (result == ServiceResults.Success)
                return Ok("Comment Updated Successfully");
            else
                return NotFound("Comment Not Found");
        }


        [HttpDelete("{commentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> DeleteComment(int commentId)
        {
            
            var comment = await _commentService.GetByIdAsync(commentId);
            if (comment == null)
                return NotFound("Comment Not Found");
           
            

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && comment.UserId != currentUserId )
            {
                var task = await _taskItemService.GetByIdAsync(comment.TaskId);
                if (task == null)
                    return NotFound("Task Not Found");
                var project = await _projectService.GetByIdAsync(task.ProjectId);
                if (project == null)
                    return NotFound("Project Not Found");
                var team = await _teamService.GetByIdAsync(project.TeamId);
                if (team == null)
                    return NotFound("Team Not Found");
                if (currentUserId != team.CreatedBy)
                    return Forbid();
            }
            var result = await _commentService.DeleteAsync(commentId);
            if (result == ServiceResults.Success)
                return Ok("Comment Deleted Successfully");
            else
                return NotFound("Comment Not Found");
        }

    }
}
