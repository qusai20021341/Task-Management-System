using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Results;
using TMS.DAL.Entities;

namespace TMS.BLL.Services.Interfaces
{
    public interface IFriendRequestService
    {
        Task<FriendRequestDto?> GetByIdAsync(int requestId, int receiverId);

        Task<FriendRequestDto> AddAsync(CreateFriendRequestDto dto , int senderId);

        Task<ServiceResults> AcceptFriendRequest(int requestId, int receiverId);
        Task<ServiceResults> RejectFriendRequest(int requestId, int receiverId);

        Task<ServiceResults> DeleteAsync(int requestId, int senderId);
        Task<IEnumerable<FriendRequestDto>> GetByReceiverIdAsync(int receiverId);

        Task<IEnumerable<FriendRequestDto>> GetBySenderIdAsync(int senderId);

        Task<bool> ExistsPendingAsync(int senderId, int receiverId);

        Task<IEnumerable<UserDto>> GetAcceptedFriendsAsync(int userId);

        Task<bool> AreFriendsAsync(int user1Id, int user2Id);
    }
}
