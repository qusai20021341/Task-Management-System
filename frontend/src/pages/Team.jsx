import { useEffect, useState } from "react";
import { Link, useLocation } from "react-router-dom"
import TeamMemberCard from "../components/TeamMemberCard";
import axios from "axios";
import { useOutletContext } from "react-router-dom";
import InviteMemberCard from "../components/InviteMemberCard";
import ProjectCard from "../components/ProjectCard";
import { IoMdAdd } from "react-icons/io";

const API_URL = "https://localhost:7160";


const Team = () => {
    const [selectedTab ,setSelectedTab]=useState("projects")
    const [teamMembers ,setTeamMembers] = useState([])
    const [teamProjects, setTeamProjects]= useState([])
    const [friendsList ,setFriendsList] = useState([])
    const [pendingInvitations, setPendingInvitations] = useState([])
    const [usersByUsernam, setusersByUsername]=useState([])
    const [project, setPorject]=useState({name:"",description:null,dueDate:null})
    const [loadingUsername, setLoadingUsername]= useState(false)
    const [loadingProjects, setLoadingProjects]= useState(false)
    const [inviteWith ,setInviteWith]= useState("friends")
    const [searchText ,setSearchText]=useState("")
    const [loading ,setLoading]=useState(false);
    const [loadingFriends ,setLoadingFriends]=useState(false)
    const [putDueDate, setPutDueDate]=useState(false)
    const location = useLocation();
    const {team} = location.state || {};
    const {currentUser}= useOutletContext();
    const fetchTeamMembers= async()=>{

        const token= localStorage.getItem("accessToken")
        setLoading(true)
        const res = await axios.get(API_URL+`/api/TeamMembers/team/${team.teamId}`,{headers:{Authorization:`Bearer ${token}`}})
        setTeamMembers(res.data)
        setLoading(false)
        
    };
    const fetchTeamProjects=async()=>{

        const token= localStorage.getItem("accessToken")
        setLoadingProjects(true)
        const res = await axios.get(API_URL+`/api/Projects/team/${team.teamId}`,{headers:{Authorization:`Bearer ${token}`}})
        setTeamProjects(res.data)
        setLoadingProjects(false)
    }
    useEffect(()=>{
        fetchTeamProjects()
        fetchTeamMembers()
    },[])
    const getInitials = (name) => {

        return name
        .split(" ")
        .map((word) => word[0])
        .join("")
        .toUpperCase()
        .slice(0, 2);
    };

    const handelFriendsSearch=async(e)=>{
        const value = e.target.value;

        setSearchText(value);

        if (inviteWith === "friends") {
            return;
        }

        if (value.trim() === "") {
            setusersByUsername([]);
            setLoadingUsername(false);
            return;
        }

        try {
            const token = localStorage.getItem("accessToken");

            setLoadingUsername(true);

            const res = await axios.get(
                API_URL + `/api/Users/search-username`,
                {
                    params: {
                        username: value.trim()
                    },
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }
            );

            setusersByUsername(res.data);

        } catch (error) {
            console.error(error);
            setusersByUsername([]);

        } finally {
            setLoadingUsername(false);
        }


    }

    const loadFriends=async()=>{

        const token=localStorage.getItem("accessToken")
        setLoadingFriends(true)
        const res = await axios.get(API_URL+`/api/FriendRequests/friends`,{headers:{Authorization:`Bearer ${token}`}})
        setFriendsList(res.data)
        setLoadingFriends(false)

    }
    const loadPendingInvitations = async () => {
        const token = localStorage.getItem("accessToken");
        const res = await axios.get(
            API_URL + `/api/TeamInvitations/team/${team.teamId}/pending`,
            {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            }
        );

        setPendingInvitations(res.data);
    };
   const availableFriends = friendsList.filter(
        (friend) => !teamMembers.some((member) => member.userId === friend.userId)
    );
    const availabeleUsers = usersByUsernam.filter(
        (friend) => !teamMembers.some((member) => member.userId === friend.userId)
    );

    const getActiveProjects=()=>{
        return teamProjects.filter(project =>project.status==1).length
    }
    const getCompletedProjects=()=>{
        return teamProjects.filter(project =>project.status==2).length
    }
    const handelCreateProject=async()=>{
        if(project.name.trim().length==0)
            return alert("Project name is required!")
        try{
            const token = localStorage.getItem("accessToken");
            const res = await axios.post(
                API_URL + `/api/Projects/${team.teamId}`,
                project
                ,{
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }
            );
            if(res.data != null)
                 alert("Project created Successfully")
            await fetchTeamProjects()
        }catch(err)
        {
            console.log(err)
        }finally{
             setPorject({name:"",description:null,dueDate:null})
            document.getElementById("closeProjectModal").click();
        }

            
           

    }
    
  return (
    <div className="team-page">
        <div className="container team-info" >
            <div className="d-flex align-items-center justify-content-between">
                <div className="d-flex align-items-start">
                    <div>
                        <div div className="team-page-profile">
                            <p>{getInitials(team.name)}</p>
                        </div>
                    </div>

                  <div className="">
                        <h3 className="ms-2 mt-4 mb-0">{team.name}</h3>
                        <div className="team-desc">
                            <p className="ms-2">
                                {team.description}
                            </p>
                        </div>
                  </div>   
                </div>
                <div className="add-member-button">
                    <button data-bs-toggle="modal" data-bs-target="#addMemebersModal" 
                    style={{display:currentUser?.userId==team.createdBy?"block":"none"}}
                    onClick={()=>{loadFriends();loadPendingInvitations()}}>Invite Member</button>
                </div>
            </div>
            
            <div className="team-statics">
                <div className="statics-box">
                    <p>Members</p>
                    <h5>{teamMembers.length}</h5>
                </div>
                <div className="statics-box">
                    <p>Active</p>
                    <h5>{getActiveProjects()}</h5>
                </div>
                <div className="statics-box">
                    <p>Done</p>
                    <h5>{getCompletedProjects()}</h5>
                </div>
            </div>

            <div className="tabs">
                <div className="d-flex align-items-center justify-content-between">
                    <div className="tabs-buttons mb-2">
                        <button className="tab-header" onClick={()=>setSelectedTab("projects")} style={{borderBottom:selectedTab=="projects"?"3px solid #ea580c":"none",color:selectedTab=="projects"?"#ea580c":"#57534e"}}> Projects ({teamProjects.length}) </button>
                        <button className="tab-header" onClick={()=>setSelectedTab("members")}  style={{borderBottom:selectedTab=="members"?"3px solid #ea580c":"none",color:selectedTab=="members"?"#ea580c":"#57534e"}}> Members ({teamMembers.length})</button>
                    </div> 
                    <button className="add-project-btn" style={{display:selectedTab == "projects" && currentUser?.userId==team.createdBy ?"inline":"none"}} data-bs-toggle="modal" data-bs-target="#addProject-modal"><IoMdAdd />Add Project</button>

                </div>
                
                {
                    selectedTab=="projects"?
                    
                        <div className="projects-tab">
                        
                        
                            {
                                loadingProjects?<h1>loadign...</h1>:
                                teamProjects.map(project=><ProjectCard onProjectDelete={fetchTeamProjects} teamCreatorId={team.createdBy} project={project}/>)
                            }

                        </div>
                
                    :
                    <div className="members-tab">
                        {loading?<h1>loading...</h1>:
                            teamMembers.map(member=><TeamMemberCard  key={member.teamMemberId} member={member} teamOwnerId={team.createdBy} onMemberRemoved={fetchTeamMembers} />)
                        }
                    </div>
                }

            </div>

           

            <div className="modal fade " id="addMemebersModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog ">
                <div className="modal-content ">
                    <div className="d-flex p-3">
                        <button type="button" className="btn-close ms-auto" onClick={()=>{setSearchText("");setInviteWith("friends");setusersByUsername([])}} data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
           
                <div className="modal-body">
                    <div className="invite-by">
                        <button className="from-friends" onClick={()=>setInviteWith("friends")} style={{background:inviteWith=="friends"?"#ea580c":"#e7e5e4" ,color:inviteWith=="friends"?"white":"gray"}}>From Friends</button>
                        <button className="by-username" onClick={()=>setInviteWith("username")} style={{background:inviteWith=="username"?"#ea580c":"#e7e5e4" ,color:inviteWith=="username"?"white":"gray"}}>By Username</button>
                    </div>
                    <div className="seach-with">
                        <input className="members-search-input" 
                        value={searchText}
                        onChange={handelFriendsSearch}
                         type="text"
                         placeholder={inviteWith === "friends" ? "Search friends..." : "Search username..."}/>
                    </div>
                    <div className="invited-users">
                       {inviteWith=="friends"?
                       (
                        loadingFriends?<h1>loading...</h1>:
                        availableFriends.filter(user=>user.firstName.toLowerCase().includes(searchText.trim().toLowerCase()) || user.lastName.toLowerCase().includes(searchText.trim().toLowerCase()) || user.username.toLowerCase().trim().includes(searchText.toLowerCase()))
                        .map(user => {
                            const isPending = pendingInvitations.some(invitation => invitation.invitedUserId === user.userId);
                            const pendingInvitation = pendingInvitations.find(invitation => invitation.invitedUserId === user.userId);

                            return (
                                <InviteMemberCard
                                    key={user.userId}
                                    user={user}
                                    teamId={team.teamId}
                                    isPending={!!isPending}
                                    invitationId={pendingInvitation?.invitationId}

                                />
                            );
                        })
                       )
                       :
                       (
                        loadingUsername?<h1>loading...</h1>:
                        availabeleUsers.filter(user=>user.firstName.toLowerCase().includes(searchText.trim().toLowerCase()) || user.lastName.toLowerCase().includes(searchText.trim().toLowerCase()) || user.username.toLowerCase().trim().includes(searchText.toLowerCase()))
                        .map(user => {
                            const isPending = pendingInvitations.some(invitation => invitation.invitedUserId === user.userId);
                            const pendingInvitation = pendingInvitations.find(invitation => invitation.invitedUserId === user.userId);

                            return (
                                <InviteMemberCard
                                    key={user.userId}
                                    user={user}
                                    teamId={team.teamId}
                                    isPending={!!isPending}
                                    invitationId={pendingInvitation?.invitationId}

                                />
                            );
                        })


                       )
                       }
                      
                    </div>
                   
                </div>
                <div className="d-flex p-3">
                    <button type="button" onClick={()=>{setSearchText("");setInviteWith("friends");setusersByUsername([])}} className="btn btn-secondary ms-auto" data-bs-dismiss="modal">Close</button>
                </div>
                </div>
            </div>
            </div>
          

           
        </div>
        

        <div className="modal fade" id="addProject-modal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div className="modal-dialog">
                <div className="modal-content">
                    <button
                        id="closeProjectModal"
                        data-bs-dismiss="modal"
                        hidden
                    ></button>
                <div className="add-project-header d-flex px-3 py-4 justify-content-between ">
                  
                    <h3 className="project-modal-title " id="exampleModalLabel">Add Project</h3>
                    <button type="button" className="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div className="modal-body">
                    <div className="project-name-input">
                       <input type="text" value={project.name} onChange={(e)=>setPorject({...project,name:e.target.value})} placeholder="Project Name..." />
                    </div>
                    <div className="project-desc-input">
                        <textarea value={project.description ??""} onChange={(e)=>setPorject({...project,description:e.target.value || null})} placeholder="Project Description..."></textarea>
                    </div>
                    <div className="project-dueDate">
                        <div className="d-flex align-items-center gap-2 mb-1">
                            <input id="dueDate" checked={putDueDate} onChange={(e)=>{setPutDueDate(e.target.checked); if(!e.target.checked){setPorject({...project,dueDate:null})}}} type="checkbox" />
                            <label htmlFor="dueDate">Set Due Date?</label>
                        </div>
                        <input type="date" value={project.dueDate ?? ""} onChange={(e)=>setPorject({...project,dueDate:e.target.value || null})} style={{display:putDueDate?"block":"none"}} />
                    </div>
                </div>
                <div className="d-flex ms-auto p-3 gap-2">
                    <button type="button" className="close-project-btn" data-bs-dismiss="modal">Close</button>
                    <button type="button" onClick={handelCreateProject} className="create-project-btn">Create Project</button>
                </div>
                </div>
            </div>
           
        </div>
        
    </div>
  )
}

export default Team
