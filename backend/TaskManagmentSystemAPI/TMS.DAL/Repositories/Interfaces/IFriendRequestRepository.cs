using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public interface IFriendRequestRepository
    {
        Task<FriendRequest?> GetByIdAsync(int requestId, int receiverId);

        Task<FriendRequest?> GetByIdForSenderAsync(int requestId, int senderId);

        Task<FriendRequest> AddAsync(FriendRequest friendRequest);

        Task UpdateAsync(FriendRequest friendRequest);

        Task DeleteAsync(FriendRequest friendRequest);

        Task<IEnumerable<FriendRequest>> GetByReceiverIdAsync(int receiverId);

        Task<IEnumerable<FriendRequest>> GetBySenderIdAsync(int senderId);

        Task<bool> ExistsPendingAsync(int senderId, int receiverId);

        Task<IEnumerable<FriendRequest>> GetAcceptedFriendsAsync(int userId);

        Task<bool> AreFriendsAsync(int user1Id, int user2Id);
    }
}
