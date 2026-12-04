using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.DAL.Entities
{
    public  class FriendRequest
    {
        public int FriendRequestId { get; set; }

        public int SenderId { get; set; }

        public int ReceiverId { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }

        public virtual User Sender { get; set; } = null!;

        public virtual User Receiver { get; set; } = null!;
    }
}
