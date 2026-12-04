using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Data;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.DAL.Repositories
{
    public class FriendRequestRepository:IFriendRequestRepository
    {
        private readonly TMSDbContext _dbContext;
        public FriendRequestRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<FriendRequest?> GetByIdAsync(int requestId, int receiverId)
        {
            var request = await _dbContext.FriendRequests
                .Include(r => r.Sender)
                .Include(r => r.Receiver)
                .FirstOrDefaultAsync(r=> r.FriendRequestId == requestId && r.ReceiverId == receiverId);
            return request;
        }

        public async Task<FriendRequest?> GetByIdForSenderAsync(int requestId,int senderId)
        {
            return await _dbContext.FriendRequests
                .FirstOrDefaultAsync(r =>
                    r.FriendRequestId == requestId &&
                    r.SenderId == senderId);
        }
        public async Task<FriendRequest> AddAsync(FriendRequest friendRequest)
        {
            _dbContext.FriendRequests.Add(friendRequest);
            await _dbContext.SaveChangesAsync();

            var request = await _dbContext.FriendRequests
                .Include(r => r.Sender)
                .Include(r => r.Receiver)
                .FirstOrDefaultAsync(r => r.FriendRequestId == friendRequest.FriendRequestId);

            return request!;
        }

        public async Task UpdateAsync(FriendRequest friendRequest)
        {
            _dbContext.Update(friendRequest);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(FriendRequest friendRequest)
        {
            _dbContext.Remove(friendRequest);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<FriendRequest>> GetByReceiverIdAsync(int receiverId)
        {
            var requests= await _dbContext.FriendRequests
                .Include(r=>r.Sender)
                .Include(r => r.Receiver)
                .Where(r=>r.ReceiverId == receiverId && r.Status=="Pending")
                .ToListAsync();
            return requests;
        }

        public async Task<IEnumerable<FriendRequest>> GetBySenderIdAsync(int senderId)
        {
            var request = await _dbContext.FriendRequests
                .Include(r => r.Receiver)
                .Include(r => r.Sender)
                .Where(r => r.SenderId == senderId && r.Status == "Pending")
                .ToListAsync();
            return request;
        }

        public async Task<bool> ExistsPendingAsync(int senderId, int receiverId)
        {
            bool isThereRequest = await _dbContext.FriendRequests
                .AnyAsync(r=> r.SenderId== senderId && r.ReceiverId== receiverId && r.Status == "Pending");
            return isThereRequest;
        }

        public async Task<IEnumerable<FriendRequest>> GetAcceptedFriendsAsync(int userId)
        {
            var acceptedFriends = await _dbContext.FriendRequests
                .Include(r => r.Sender)
                .Include(r => r.Receiver)
                .Where(r =>  r.Status == "Accepted" && (r.SenderId == userId || r.ReceiverId == userId))
                .ToListAsync();
            return acceptedFriends;
        }


        public async Task<bool> AreFriendsAsync(int user1Id, int user2Id)
        {
            return await _dbContext.FriendRequests
                .AnyAsync(r =>
                    r.Status == "Accepted" &&
                    ((r.SenderId == user1Id && r.ReceiverId == user2Id) ||
                     (r.SenderId == user2Id && r.ReceiverId == user1Id)));
        }


    }
}
