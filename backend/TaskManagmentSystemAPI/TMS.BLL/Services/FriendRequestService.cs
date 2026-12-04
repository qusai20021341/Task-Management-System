using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Mappers;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{
    public class FriendRequestService : IFriendRequestService
    {
        private readonly IFriendRequestRepository _friendRequestRepository;
        public FriendRequestService(IFriendRequestRepository friendRequestRepository)
        {
            _friendRequestRepository = friendRequestRepository;
        }

        public async Task<FriendRequestDto?> GetByIdAsync(int requestId, int receiverId)
        {
            var request = await _friendRequestRepository.GetByIdAsync(requestId, receiverId);
            if (request == null)
                return null;
            return FriendRequestMapper.ToFrendRequestDto(request);
        }

        public async Task<FriendRequestDto> AddAsync(CreateFriendRequestDto dto, int senderId)
        {
            
            var request = FriendRequestMapper.ToFriendRequest(dto, senderId);
            var addedRequest = await _friendRequestRepository.AddAsync(request);
            return FriendRequestMapper.ToFrendRequestDto(addedRequest);

        }

        public async Task<ServiceResults> AcceptFriendRequest(int requestId, int receiverId)
        {
            var request = await _friendRequestRepository.GetByIdAsync(requestId, receiverId);
            if (request == null)
                return ServiceResults.NotFound;
            if (request.Status != "Pending")
                return ServiceResults.BadRequest;
            request.Status = "Accepted";
            await _friendRequestRepository.UpdateAsync(request);
            return ServiceResults.Success;

        }

        public async Task<ServiceResults> RejectFriendRequest(int requestId, int receiverId)
        {
            var request = await _friendRequestRepository.GetByIdAsync(requestId, receiverId);
            if (request == null)
                return ServiceResults.NotFound;
            if (request.Status != "Pending")
                return ServiceResults.BadRequest;
            request.Status = "Rejected";
            await _friendRequestRepository.UpdateAsync(request);
            return ServiceResults.Success;
        }

        public async Task<ServiceResults> DeleteAsync(int requestId,int senderId)
        {
            var request = await _friendRequestRepository.GetByIdForSenderAsync(requestId, senderId);

            if (request == null)
                return ServiceResults.NotFound;

            if (request.Status != "Pending")
                return ServiceResults.BadRequest;

            await _friendRequestRepository.DeleteAsync(request);

            return ServiceResults.Success;
        }

        public async Task<IEnumerable<FriendRequestDto>> GetByReceiverIdAsync(int receiverId)
        {
            var receiverRequests = await _friendRequestRepository.GetByReceiverIdAsync(receiverId);
            return receiverRequests.Select(FriendRequestMapper.ToFrendRequestDto);
        }

        public async Task<IEnumerable<FriendRequestDto>> GetBySenderIdAsync(int senderId)
        {
            var senderRequests = await _friendRequestRepository.GetBySenderIdAsync(senderId);
            return senderRequests.Select(FriendRequestMapper.ToFrendRequestDto);

        }
        public async Task<bool> ExistsPendingAsync(int senderId, int receiverId)
        {
            return await _friendRequestRepository.ExistsPendingAsync(senderId, receiverId);
        }

        public async Task<IEnumerable<UserDto>> GetAcceptedFriendsAsync(int userId)
        {
            var requests = await _friendRequestRepository.GetAcceptedFriendsAsync(userId);

            return requests.Select(r =>
                r.SenderId == userId? UserMapper.ToUserDto(r.Receiver): UserMapper.ToUserDto(r.Sender)
            );

        }

        public async Task<bool> AreFriendsAsync(int user1Id, int user2Id)
        {
            return await _friendRequestRepository.AreFriendsAsync(user1Id, user2Id);
        }




    }
}
