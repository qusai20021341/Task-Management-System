import axios from "axios";
import { BsThreeDotsVertical } from "react-icons/bs";
import { useOutletContext } from "react-router-dom";
const API_URL = "https://localhost:7160";

const TeamMemberCard = ({member,teamOwnerId,onMemberRemoved}) => {
  const {currentUser}=useOutletContext();
  const getInitials = (name) => {
    return name
      .split(" ")
      .map((word) => word[0])
      .join("")
      .toUpperCase()
      .slice(0, 2);
  };
  const avatarColors = [
    "#EA580C", 
    "#2563EB", 
    "#16A34A", 
    "#7C3AED", 
    "#F59E0B", 
    "#DC2626", 
  ];
const getAvatarColor = (userId) => avatarColors[userId % avatarColors.length];
const handelRemoveMember=async()=>{
  try{
        const token= localStorage.getItem("accessToken")
        await axios.delete(API_URL+`/api/TeamMembers/${member.teamMemberId}`,{headers:{Authorization:`Bearer ${token}`}})
        document.getElementById(`closeRemoveMemberModal-${member.teamMemberId}`).click();
        await onMemberRemoved()

      }catch(err){
        console.log(err)
      }
}
  return (
    <div className="member-card">

        <div className="member-profile">
          <div className="member-icon" style={{ backgroundColor: getAvatarColor(member.userId) ,color:"white"}}>
            <span>{getInitials(member.userDetails.firstName+" "+member.userDetails.lastName)}</span>
          </div>
          <div className="member-name">
            <span>{member.userDetails.firstName+" "+member.userDetails.lastName} </span>
            <small className="">({member.userDetails.username})</small>
            
          </div>
        </div>  
        <div className="d-flex gap-1">
          <div className="member-role" style={{background:member.userId == teamOwnerId ?"purple":"#bdafcc" }} >
            <span >{member.userId == teamOwnerId ?"Owner" :"Member"}</span>
          </div> 

          <div class="dropdown" style={{display:member.userId!=teamOwnerId && currentUser.userId==teamOwnerId?"block":"none"}}>
              <span class="member-options " type="button" data-bs-toggle="dropdown" aria-expanded="false">
                <BsThreeDotsVertical />
              </span>
              <ul class="dropdown-menu">
                <li><button class="dropdown-item text-danger" data-bs-toggle="modal" data-bs-target={`#removeMemberModal-${member.teamMemberId}`}>Remove Member</button></li>
              </ul>
          </div> 
        </div>

    

        <div class="modal fade" id={`removeMemberModal-${member.teamMemberId}`} tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
          <div class="modal-dialog">
            <div class="modal-content">
              <button
                id={`closeRemoveMemberModal-${member.teamMemberId}`}
                data-bs-dismiss="modal"
                hidden
              ></button>
              <div class="modal-header">
                <h2 class="text-danger" id="exampleModalLabel">Remove Member</h2>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
              </div>
              <div class="modal-body">
                <p>Are you sure you want to remove this member from the team? They will no longer have access to this team's projects and tasks.</p>
              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancle</button>
                <button type="button" class="btn btn-danger" onClick={handelRemoveMember}>Remove Member</button>
              </div>
            </div>
          </div>
        </div>
        
    </div>
  )
}

export default TeamMemberCard
