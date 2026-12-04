using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.BLL.DTOs
{
    public  class FriendRequestDto
    {
        public int FriendRequestId { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = null!;
        public int ReceiverId { get; set; }
        public string ReceiverName { get; set; }= null!;

        public string Status { get; set; } =null!;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateFriendRequestDto
    {
        public int ReceiverId { get; set; }
    }
}
