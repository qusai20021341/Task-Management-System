import { useEffect, useState } from "react";
import TeamCard from "../components/TeamCard"
import { IoMdAdd } from "react-icons/io";
import axios from "axios";
  const API_URL = "https://localhost:7160";

const Teams = () => {
  const [loading ,setLoading]=useState(false);
  const [teams ,setTeams]=useState([])
  const [sortBy ,setSortBy]=useState("name");
  const [searchText ,setSeachText]=useState("");
  const [teamInfo, setTeamInfo]=useState({name:"",description:""})

  const fetchTeams=async()=>{
      const token= localStorage.getItem("accessToken")
      setLoading(true)
      const res=await axios.get(API_URL+"/api/Teams/MyTeams",{headers:{Authorization:`Bearer ${token}`}})
      console.log("TEAMS:", res.data);

      setTeams(res.data);
      setLoading(false);

    }
  useEffect(()=>{

    
    fetchTeams();
  },[])

  const teamsMembersCount = () => {
    let count = 0;

    for (const team of teams) {
        count += parseInt(team.membersCount);
    }

    return count;
};


const sortedTeams = [...teams].filter(t=>t.name.toLowerCase().includes(searchText.toLocaleLowerCase())  || t.creatorName?.toLocaleLowerCase().includes(searchText.toLocaleLowerCase()))
.sort((a, b) => {
    if (sortBy === "name") {
        return a.name.localeCompare(b.name);
    }

    return b.membersCount - a.membersCount;
});

const handelSearch=(e)=>{
  setSeachText(e.target.value)
}

const handelNameChnage=(e)=>{
   setTeamInfo({...teamInfo,name:e.target.value})
}
const handelDescriptionChange=(e)=>{
  setTeamInfo({...teamInfo,description:e.target.value})
}

const andelCreateTeam=async()=>{
  if(teamInfo.name.trim().length==0)
    return alert("Team name is required")
  try{
    const token= localStorage.getItem("accessToken")
    const res= await axios.post(API_URL+"/api/Teams",teamInfo,{headers:{Authorization:`Bearer ${token}`}})
    if(res.data ==null)
      return alert("faild to create team")

    setTeamInfo({name:"",description:""})
    document.getElementById("closeTeamModal").click();
    await fetchTeams()
    alert("Team Created Successfully")


  }catch(error){
    alert("Creation Faild")
  }
}

  return (
    <div className="teams-page">
      <div className="teams-page container pt-3 ">
        <div className="teams-header">
          <div className="teams-info mb-3">
            <h2 className="display-3 mb-0">Teams:</h2>
            <span className="lead  ">{teams.length} {teams.length>1?"teams":"team"} </span>
            <span> . </span>
            <span className="lead   ">{teamsMembersCount()} members</span>
          </div>
          <div>
              <button className="add-team-btn" data-bs-toggle="modal" data-bs-target="#addTeamModal"> <IoMdAdd style={{fontSize:"25px"}} /> New team</button>
          </div>
        </div>
        <div className="teams-search">
          <input value={searchText} onChange={handelSearch} type="text" placeholder="Search teams..."/>
          <select className="teams-sort" value={sortBy} onChange={(e)=>setSortBy(e.target.value)}>
            <option value="name"  >Name</option>
            <option value="members" >Members</option>

          </select>

        </div>

        {(!loading && 
        <div className="teams-cards">
            {
              sortedTeams.map(team=><TeamCard key={team.teamId} team={team} />)
            }
        </div>
        )}
      </div>

     

      <div className="modal fade " id="addTeamModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div className="modal-dialog">
          <div className="modal-content">
            <div className="modal-header">
              <h3 className=" modal-title " id="exampleModalLabel">New Team</h3>
              <button type="button" className="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div className="modal-bodyd">
              <div className="team-name-input">
                <input value={teamInfo.name} onChange={handelNameChnage} type="text"  placeholder="Team Name" required/>
              </div>
              <div className="team-description">
                <textarea value={teamInfo.description} onChange={handelDescriptionChange} className="p-1"  type="text"  placeholder="Description" />
              </div>

            </div>
            <div className="modal-footer">
              <button type="button" className="close-modal-btn" data-bs-dismiss="modal">Close</button>
              <button type="button" className="create-modal-btn" onClick={andelCreateTeam}>Create</button>
            </div>
          </div>
        </div>
                <button id="closeTeamModal" data-bs-dismiss="modal" hidden ></button>

      </div>
    </div>
    
  )
}

export default Teams
