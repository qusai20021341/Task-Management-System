import { useEffect, useState } from "react"
import TaskCard from "../components/TaskCard"
import { useOutletContext, useParams } from "react-router-dom"
import { IoMdAdd } from "react-icons/io";
import axios from "axios";
const API_URL = "https://localhost:7160";

const Tasks = () => {
const {currentUser}= useOutletContext();
const {projectId,teamCreatorId}= useParams();
const [tasks ,setTasks]=useState([]);
const [teamMembers ,setTeamMembers]=useState([])
const [project ,setProject]=useState(null)
const [taskLoading, setTaskLoading]=useState(false)
const [selectedTab ,setSelectedTab]=useState("all")
const [task, setTask] = useState({assignedTo:0,title:"",description:"",priority:0,dueDate:null})
const [searchText, setSearchText] = useState("")
const [isDueDateEnabled, setIsDueDateEnabled] = useState(true);
const [selectedTask ,setSelectedTask]=useState(null);
const [taskToDelete, setTaskToDelete] = useState(null);
const [taskSearch, setTaskSearch] = useState("")

const emptyTask={assignedTo:0,title:"",description:"",priority:0,dueDate:null}

const fetchProject=async()=>{
  const token= localStorage.getItem("accessToken")
  const res = await axios.get(API_URL+`/api/Projects/${projectId}`,{headers:{Authorization:`Bearer ${token}`}})
  setProject(res.data)
}

const fetchProjectTasks=async()=>{
  const token= localStorage.getItem("accessToken")
  setTaskLoading(true)
  const res= await axios.get(API_URL+`/api/Tasks/project/${projectId}`,{headers:{Authorization:`Bearer ${token}`}})
  setTasks(res.data)
  setTaskLoading(false)
}

const fetchTeamMembers=async()=>{
  const token= localStorage.getItem("accessToken")
  const res = await axios.get(API_URL+`/api/TeamMembers/team/${project.teamId}`,{headers:{Authorization:`Bearer ${token}`}})
  setTeamMembers(res.data)
}

useEffect(()=>{
  fetchProject()
  fetchProjectTasks()
},[projectId])

useEffect(()=>{
  if(project?.teamId) fetchTeamMembers(project.teamId)
},[project?.teamId])

const openModal=()=>document.getElementById("openTaskModalBtn").click()
const closeModal=()=>document.getElementById("closeTaskModalBtn").click()

const handleAddClick=()=>{
  setSelectedTask(null)
  setTask(emptyTask)
  setIsDueDateEnabled(true)
  setSearchText("")
  openModal()
}

const handleEdit = (t) => {
  setSelectedTask(t)
  setTask({
    assignedTo: t.assignedTo,
    title: t.title,
    description: t.description,
    priority: t.priority,
    dueDate: t.dueDate ? t.dueDate.slice(0,10) : null
  })
  setIsDueDateEnabled(!!t.dueDate)
  setSearchText("")
  openModal()
}

const handleTaskTitleChange=(e)=>{
  setTask({...task,title:e.target.value})
}

const handleTaskDescriptionChange=(e)=>{
  setTask({...task,description:e.target.value})
}

const handleTaskPriorityChange=(number)=>{
  setTask({...task,priority:number})
}

const handleTaskDueDateChange=(e)=>{
  setTask({...task,dueDate:e.target.value || null})
}

const handleAssigning=(userId)=>{
  setTask({...task,assignedTo:userId})
}

const handleSaveTask = async () => {
  if (!task.title || !task.description || !task.assignedTo) {
    alert("Please fill all the required fields")
    return
  }
  try {
    const token = localStorage.getItem("accessToken")
    const config = { headers: { Authorization: `Bearer ${token}` } }
    if (selectedTask) {
      await axios.put(API_URL + `/api/Tasks/${selectedTask.taskId}`, task, config)
    } else {
      await axios.post(API_URL + `/api/Tasks/${projectId}`, task, config)
    }
    await fetchProjectTasks()
    closeModal()
  } catch (error) {
    console.log("Error:", error.response?.data)
    console.log("Status:", error.response?.status)
  }
}
const handleDeleteTask = (t) => {
  setTaskToDelete(t);
};

const confirmDeleteTask = async () => {
  if (!taskToDelete) return;
  try {
    const token = localStorage.getItem("accessToken");
    await axios.delete(API_URL + `/api/Tasks/${taskToDelete.taskId}`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    await fetchProjectTasks();
    setTaskToDelete(null);
  } catch (error) {
    console.log("Error:", error.response?.data);
  }
};

const cancelDelete = () => setTaskToDelete(null);

const handleDueDateToggle = () => {
  setIsDueDateEnabled(prev => !prev);
  if (isDueDateEnabled) {
    setTask(prev => ({
      ...prev,
      dueDate: null
    }));
  }
};

const filteredMembers = teamMembers.filter(member =>
  member.userDetails.firstName.toLowerCase().includes(searchText.toLowerCase()) ||
  member.userDetails.lastName.toLowerCase().includes(searchText.toLowerCase()) ||
  member.userDetails.username.toLowerCase().includes(searchText.toLowerCase())
)

const visibleTasks = selectedTab=="all" ? tasks : tasks.filter(t=>t.assignedTo===currentUser?.userId)
const filteredTasks = visibleTasks.filter((task) =>
  task.title.toLowerCase().includes(taskSearch.toLowerCase())
);
return (
  <div className="project-tasks">
    <div className="container">
      <div className="tasks-header d-flex align-items-center justify-content-between">
        <div className="tasks-project-name">
          <h2 >{project?.name}</h2>
          <p style={{lineHeight: ".5"}} className="">{tasks.length} Task(s) </p>

          <p
            className="text-muted mb-4 p-1 rounded me-2"
            style={{
              maxHeight: "90px",
              overflowY: "auto",
              lineHeight: "1.5",
              fontSize: "14px",
              scrollbarWidth: "none",
              background: "#f3f4f6",
              width: "fit-content",
              whiteSpace: "pre-wrap",
              wordWrap: "break-word",

              
            }}
          >
            {project?.description}  
          </p>
        </div>
        {currentUser?.userId==teamCreatorId&&
          <div className="add-task-btn">
            <button onClick={handleAddClick} ><IoMdAdd />New Task</button>
          </div>
        }
      </div>

      <div>
        <input className="form-control mb-2" type="text" placeholder="Search tasks..." value={taskSearch} onChange={(e) => setTaskSearch(e.target.value)} />
      </div>

      <div className="task-tabs">
        <div className="tasks-tabs-btns">
          <button className="tab-header" onClick={()=>setSelectedTab("all")} style={{borderBottom:selectedTab=="all"?"3px solid #ea580c":"none",color:selectedTab=="all"?"#ea580c":"#57534e"}}> All </button>
          <button className="tab-header" onClick={()=>setSelectedTab("mine")} style={{borderBottom:selectedTab=="mine"?"3px solid #ea580c":"none",color:selectedTab=="mine"?"#ea580c":"#57534e"}}> Mine </button>
        </div>
      </div>

      <div className="tasks">
        {taskLoading ? <h1>loading...</h1> :
          filteredTasks.length > 0 ?
            filteredTasks.map(t => <TaskCard onEdit={handleEdit} onDelete={handleDeleteTask} key={t.taskId} task={t} teamCreatorId={teamCreatorId} />) :
            <h6>{selectedTab == "all" ? "No Tasks" : "No Task Assigned to you"}</h6>
        }
      </div>

      <button id="openTaskModalBtn" data-bs-toggle="modal" data-bs-target="#addTaskModal" style={{display:"none"}}></button>

      <div className="modal fade" id="addTaskModal" tabIndex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div className="modal-dialog">
          <div className="modal-content">
            <div className="modal-heade d-flex align-items-center p-2 justify-content-between">
              <h2 className="add-task-modal-title">{selectedTask ? "Edit Task" : "Add Task"}</h2>
              <button type="button" className="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div className="modal-body">
              <div className="Task-title-input d-flex flex-column gap-1 px-2">
                <label> Title</label>
                <input type="text" value={task.title} onChange={handleTaskTitleChange} />
              </div>
              <div className="Task-description-input d-flex flex-column gap-1 px-2">
                <label> Description</label>
                <textarea value={task.description} onChange={handleTaskDescriptionChange} />
              </div>
              <div className="Assignee d-flex flex-column gap-1 px-2">
                <label> Assignee</label>
                <input type="text" value={searchText} onChange={(e) => setSearchText(e.target.value)} placeholder="Search for team members..." />
                <div className="Team-members-list d-flex flex-wrap gap-2 mt-1">
                  {filteredMembers.map(member=>
                    <div
                      onClick={()=>handleAssigning(member.userId)}
                      key={member.userId}
                      style={{background:"lightgray",border:member.userId==task.assignedTo?"2px solid orange":"",cursor:"pointer",padding:"2px 8px",borderRadius:"5px",lineHeight:"1.1"}}
                    >
                      {member.userDetails.firstName} {member.userDetails.lastName}
                      <br />
                      <span className="text-muted" style={{fontSize:"12px"}}>{member.userDetails.username}</span>
                    </div>
                  )}
                </div>
              </div>

              <div className="Task-priority d-flex flex-column gap-1 px-2 mt-4">
                <label> Priority</label>
                <div className="priority-options d-flex gap-2">
                  {[
                    {value:0,label:"Low",color:"gray"},
                    {value:1,label:"Medium",color:"lightblue"},
                    {value:2,label:"High",color:"lightcoral"},
                    {value:3,label:"Critical",color:"maroon"}
                  ].map(p=>
                    <div
                      key={p.value}
                      onClick={() => handleTaskPriorityChange(p.value)}
                      className="priority-option d-flex align-items-center gap-2"
                      style={{border:task.priority===p.value?"2px solid orange":"",cursor:"pointer"}}
                    >
                      <div className="priority-color" style={{width:"10px",height:"10px",backgroundColor:p.color,borderRadius:"50%"}}></div>
                      <span>{p.label}</span>
                    </div>
                  )}
                </div>
              </div>

              <div className="Task-due-date d-flex flex-column gap-1 px-2 mt-3">
                <div>
                  <input checked={isDueDateEnabled} onChange={handleDueDateToggle} type="checkbox" className="form-check-input me-1" />
                  <label> Due Date </label>
                </div>
                {isDueDateEnabled&&(
                  <div className="due-date-input">
                    <input value={task.dueDate || ""} type="date" onChange={handleTaskDueDateChange} />
                  </div>
                )}
              </div>
            </div>
            <div className="ms-auto d-flex gap-2 p-2">
              <button id="closeTaskModalBtn" type="button" className="btn btn-secondary" data-bs-dismiss="modal">Close</button>
              <button type="button" className="create-task-btn" onClick={handleSaveTask}>{selectedTask ? "Save" : "Create"}</button>
            </div>
          </div>
        </div>
      </div>
    </div>



    {taskToDelete && (
  <div
    style={{
      position: "fixed",
      inset: 0,
      background: "rgba(0,0,0,0.45)",
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      zIndex: 1050,
    }}
  >
    <div
      style={{
        background: "white",
        borderRadius: "10px",
        padding: "24px",
        maxWidth: "400px",
        width: "90%",
        boxShadow: "0 10px 40px rgba(0,0,0,0.2)",
      }}
    >
      <h5 style={{ marginBottom: "12px" }}>Delete Task</h5>
      <p style={{ marginBottom: "8px" }}>
        Are you sure you want to delete <strong>"{taskToDelete.title}"</strong>?
      </p>
      <p style={{ color: "#6b7280", fontSize: "14px", marginBottom: "20px" }}>
        This action cannot be undone.
      </p>

      <div style={{ display: "flex", justifyContent: "flex-end", gap: "10px" }}>
        <button
          onClick={cancelDelete}
          style={{
            padding: "8px 16px",
            border: "1px solid #d1d5db",
            borderRadius: "6px",
            background: "white",
            cursor: "pointer",
          }}
        >
          Cancel
        </button>
        <button
          onClick={confirmDeleteTask}
          style={{
            padding: "8px 16px",
            border: "none",
            borderRadius: "6px",
            background: "#dc2626",
            color: "white",
            cursor: "pointer",
          }}
        >
          Delete
        </button>
      </div>
    </div>
  </div>
)}
  </div>
)
}

export default Tasks