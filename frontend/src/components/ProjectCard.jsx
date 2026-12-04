import axios from "axios";
import { useState } from "react";
import { BsThreeDotsVertical } from "react-icons/bs";
import { useNavigate, useOutletContext } from "react-router-dom";
const API_URL = "https://localhost:7160";

const ProjectCard = ({project,teamCreatorId,onProjectDelete}) => {
      const navigate= useNavigate();
      const {currentUser}= useOutletContext();
      const [updatedPorject, setUpdatedProject]=useState({name:project.name,description:project.description ?? "",dueDate: project.dueDate? project.dueDate.split("T")[0]: ""});
      const [putDueDate, setPutDueDate]=useState(project.dueDate!=null)
    const getStatus=(statusNumber)=>{
        if(statusNumber == 0)
            return "Not Started"
        else if(statusNumber == 1)
            return "In Progress"
        else if(statusNumber == 2)
            return "Completed"
        else if(statusNumber == 3)
            return "Overdue"
    }
    const getStatusStyle = (statusNumber) => {
      switch (statusNumber) {
          case 0: return { background: "#E7E5E4", color: "#57534E" }; 
          case 1: return { background: "#FEF3C7", color: "#92400E" }; 
          case 2: return { background: "#D1FAE5", color: "#065F46" }; 
          case 3: return { background: "#FEE2E2", color: "#991B1B" }; 
          }
    };
    const handelDeleteProject=async()=>{
      try{
        const token= localStorage.getItem("accessToken")
        await axios.delete(API_URL+`/api/Projects/${project.projectId}`,{headers:{Authorization:`Bearer ${token}`}})
        document.getElementById(`closeDeleteProjectModal-${project.projectId}`).click();
        await onProjectDelete()



      }catch(err){
        console.log(err)
      }
    }
    const handelUpdateProject=async()=>{
       try{
        const token= localStorage.getItem("accessToken")
         const projectToUpdate = {
            ...updatedPorject,
            dueDate: putDueDate ? updatedPorject.dueDate : null
          };

        await axios.put(API_URL+`/api/Projects/${project.projectId}`,projectToUpdate,{headers:{Authorization:`Bearer ${token}`}})
        document.getElementById(`closeUpdateProjectModal-${project.projectId}`).click();
        await onProjectDelete()



      }catch(err){
        console.log(err)
      }
    }
   
  return (
    <div className="project-card" style={{border:project.dueDate && new Date(project.dueDate).setHours(0,0,0,0) < new Date().setHours(0,0,0,0) ?"2px solid red":"1px solid gray"}}>

      <div className="project-header">
        <div className="project-name">
            <h5>{project.name}</h5>
        </div>
        <div className="d-flex">
          <div className="project-status" style={getStatusStyle(project.status)}>
              <span>{getStatus(project.status)}</span>
          </div>
          <div className="creator-project-options" style={{display:currentUser.userId==teamCreatorId?"block":"none"}} >
            <div className="dropdown">
                <button className=" btn-secondary project-options-button" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                  <BsThreeDotsVertical />

                </button>
                <ul className="dropdown-menu">
                  <li><button className="dropdown-item text-danger" data-bs-toggle="modal" data-bs-target={`#deleteProjectModal-${project.projectId}`} >Delete Project</button></li>
                  <li><button className="dropdown-item" data-bs-toggle="modal" data-bs-target={`#updateProjectModal-${project.projectId}`} >Update Project</button></li>
                </ul>
              </div>
          </div>
        </div>
       

      </div>

      <div className="project-progressbar" >
       <div className="progress" role="progressbar" aria-label="Example 1px high" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100" style={{height: "5px"}}>
            <div className="progress-bar" style={{ width: project.progressPercentage+"%",background:"red" }}></div>
        </div>
      </div>
      <div className="project-data">
        <small>{project.completedTasksCount}/{project.tasksCount} tasks  {project.dueDate==null?"": ". "+ new Date(project.dueDate).toLocaleDateString()}</small>
      </div>
      <div className="view-taks-btn">
        <button onClick={()=>navigate(`/tasks/${project.projectId}/${teamCreatorId}`,{state:{teamCreatorId:teamCreatorId}})}>View tasks</button>
      </div>

    

      <div className="modal fade" id={`deleteProjectModal-${project.projectId}`} tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div className="modal-dialog">
          <div className="modal-content">
            <button
                id={`closeDeleteProjectModal-${project.projectId}`}
                data-bs-dismiss="modal"
                hidden
              ></button>
            <div className="modal-header">
              <h1 className="delte-project-title " id="exampleModalLabel">Delete Project</h1>
              <button type="button" className="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div className="modal-body">
              <h5>Deleting this project will also delete all of its tasks. This action cannot be undone.</h5>
            </div>
            <div className="modal-footer">
              <button type="button" className="btn btn-secondary" data-bs-dismiss="modal">Cancle</button>
              <button type="button" onClick={handelDeleteProject} className="btn btn-danger">Delete</button>
            </div>
          </div>
        </div>
      </div>




      <div class="modal fade" id={`updateProjectModal-${project.projectId}`} data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
        <div class="modal-dialog">
          <div class="modal-content">
            <button
                id={`closeUpdateProjectModal-${project.projectId}`}
                data-bs-dismiss="modal"
                hidden
              ></button>
            <div class="modal-header">
              <h2 class="update-project-title " id="staticBackdropLabel">Update Project</h2>
              <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
              <div  className="update-projectName">
                <input value={updatedPorject.name} onChange={(e)=>setUpdatedProject({...updatedPorject,name:e.target.value})} type="text" />
              </div>
              <div className="update-projectDesc">
                <textarea value={updatedPorject.description} onChange={(e)=>setUpdatedProject({...updatedPorject,description:e.target.value})} name="" id=""></textarea>
              </div>
              <div className="d-flex align-items-center gap-1 mb-1">
                <input checked={putDueDate} onChange={()=>setPutDueDate(!putDueDate)} type="checkbox" className="mt-1" />
                <span>set Due Date?</span>
              </div>
              <div className="update-projectDueDate" style={{display:putDueDate?"block":"none"}}>
                <input value={updatedPorject.dueDate} onChange={(e)=>setUpdatedProject({...updatedPorject,dueDate:e.target.value})} type="date" />
              </div>
            
            </div>
            <div class="modal-footer">
              <button type="button" class="close-project-btn" data-bs-dismiss="modal">Close</button>
              <button type="button" class=" update-project-btn" onClick={handelUpdateProject}>Update</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}

export default ProjectCard
