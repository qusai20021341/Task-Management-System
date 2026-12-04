import axios from "axios";
import { useState } from "react";

const API_URL = "https://localhost:7160";
const InviteMemberCard = ({user,teamId ,isPending,invitationId}) => {

    const [pending ,setPending]=useState(isPending)
    const [currentInvitationId, setCurrentInvitationId]=useState(invitationId)

  const getInitials = (name) => {
    return name
      .split(" ")
      .map((word) => word[0])
      .join("")
      .toUpperCase()
      .slice(0, 2);
  };

  const sendInvitation=async()=>{
    const token= localStorage.getItem("accessToken")
    const res = await axios.post(API_URL+`/api/TeamInvitations/teams/${teamId}`,{invitedUserId:user.userId},{headers:{Authorization:`Bearer ${token}`}})
    if(res.data != null)
    {
        setPending(true)
        setCurrentInvitationId(res.data.invitationId)
    }
  }

  const cancleInvitation= async()=>{
        const token= localStorage.getItem("accessToken")
        await axios.delete(API_URL+`/api/TeamInvitations/${currentInvitationId}`,{headers:{Authorization:`Bearer ${token}`}})
        setPending(false)
        setCurrentInvitationId(null)
  }
  return (
    <div className="invite-card mb-1">
      <div className="invite-user-info">
        <div className="invite-profile">{getInitials(user.firstName+" "+user.lastName)}</div>
        <div className="">
           <span className="invite-name ">{user.firstName+" "+user.lastName} </span><br />
           <small className="text-secondary">{user.username}</small>
        </div>
      </div>
      <div>
        {
            pending?<span> Invited <button className="cancle-invite-btn" onClick={cancleInvitation}>Cancle</button></span> :<button className="invite-btn" onClick={sendInvitation} >Invite</button>
        }
        
      </div>
    </div>
  );
};

export default InviteMemberCard;
