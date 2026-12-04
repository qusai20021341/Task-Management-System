using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.BLL.DTOs;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;

namespace TaskManagmentSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FriendRequestsController : ControllerBase
    {
        private readonly IFriendRequestService _friendRequestService;
        private readonly IUserService _userService;
        public FriendRequestsController(IFriendRequestService friendRequestService,IUserService userService)
        {
            _friendRequestService = friendRequestService;
            _userService = userService;
        }

        [HttpGet("{friendRequestId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<FriendRequestDto?>> GetByIdAsync(int friendRequestId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var friendRequest = await _friendRequestService.GetByIdAsync(friendRequestId, currentUserId);
            if (friendRequest == null)
                return NotFound("Friend Request Not Found");
            return Ok(friendRequest);
        }


        [HttpPost("send-request")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<FriendRequestDto>>SendFrendRequest(CreateFriendRequestDto dto)
        {
            if (await _userService.GetByIdAsync(dto.ReceiverId) == null)
                return NotFound("Receiver Not Found");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (dto.ReceiverId == currentUserId)
                return BadRequest("You can't send request to yourself.");
            if (await _friendRequestService.AreFriendsAsync(currentUserId, dto.ReceiverId))
                return BadRequest("You are already friends.");
            if (await _friendRequestService.ExistsPendingAsync(currentUserId, dto.ReceiverId))
                return BadRequest("There is already a pending request.");
            var request = await _friendRequestService.AddAsync(dto, currentUserId);
            return StatusCode(StatusCodes.Status201Created, request);


        }


        [HttpPost("accept/{friendRequestId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> AcceptFriendRequest(int friendRequestId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
           
            var result = await _friendRequestService.AcceptFriendRequest(friendRequestId, currentUserId);
            if (result == ServiceResults.Success)
                return Ok("Friend Request Accepted Successfully");
            else
                return NotFound("Request Not Found");

        }

        [HttpPost("reject/{friendRequestId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> RejectFriendRequest(int friendRequestId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _friendRequestService.RejectFriendRequest(friendRequestId, currentUserId);
            if (result == ServiceResults.Success)
                return Ok("Friend Request Rejected Successfully");
            else
                return NotFound("Request Not Found");
        }



        [HttpDelete("delete/{friendRequestId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> DeleteAsync(int friendRequestId)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _friendRequestService.DeleteAsync(friendRequestId, currentUserId);
            if (result == ServiceResults.Success)
                return Ok("Friend Request Deleted Successfully");
            else
                return NotFound("Request Not Found");
        }

        [HttpGet("received-requests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FriendRequestDto>>> GetByReceiverIdAsync()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var requests = await _friendRequestService.GetByReceiverIdAsync(currentUserId);
            return Ok(requests);
        }

        [HttpGet("sent-requests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FriendRequestDto>>> GetBySenderIdAsync()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var requests = await _friendRequestService.GetBySenderIdAsync(currentUserId);
            return Ok(requests);
        }

        [HttpGet("friends")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAcceptedFriendsAsync()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var friendsList = await _friendRequestService.GetAcceptedFriendsAsync(currentUserId);
            return Ok(friendsList);

        }





    }
}
