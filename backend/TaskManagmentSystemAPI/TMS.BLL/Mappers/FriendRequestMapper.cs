using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class FriendRequestMapper
    {
        public static FriendRequest ToFriendRequest(CreateFriendRequestDto dto,int senderId)
        {
            return new FriendRequest
            {
                SenderId=senderId,
                ReceiverId=dto.ReceiverId,
                Status="Pending",
                CreatedAt=DateTime.UtcNow,
            };
        }

        public static FriendRequestDto ToFrendRequestDto(FriendRequest request)
        {
            return new FriendRequestDto
            {
                FriendRequestId=request.FriendRequestId,
                SenderId = request.SenderId,
                SenderName=request.Sender.FirstName+ " "+request.Sender.LastName,
                ReceiverId = request.ReceiverId,
                ReceiverName=request.Receiver.FirstName+ " "+request.Receiver.LastName,
                Status=request.Status,
                CreatedAt = request.CreatedAt,
            };
        }
    }
}
