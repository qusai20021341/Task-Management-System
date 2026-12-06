import { FaCalendar } from "react-icons/fa";
import { FaCommentAlt } from "react-icons/fa";
import { useOutletContext } from "react-router-dom";
import { BsThreeDotsVertical } from "react-icons/bs";
import Tasks from "../pages/Tasks";
import axios from "axios";
import { useState } from "react";
import { MdEdit } from "react-icons/md";
import { MdDelete } from "react-icons/md";
import { FaInfoCircle } from "react-icons/fa";

const API_URL = "https://localhost:7160";

const TaskCard = ({ task, teamCreatorId, onEdit, onDelete }) => {
  const { currentUser } = useOutletContext();
  const [currentStatus, setCurentStatus] = useState(task.status);

  const GetTaskStatus = (statusNumber) => {
    switch (statusNumber) {
      case 0:
        return "To Do";
      case 1:
        return "In Progress";
      case 2:
        return "Blocked";
      case 3:
        return "Completed";
      case 4:
        return "Cancelled";
    }
  };
  const GetStatusColor = (statusNumber) => {
    switch (statusNumber) {
      case 0:
        return { background: "#e2e8f0", color: "#334155" };
      case 1:
        return { background: "darkblue", color: "lightblue" };
      case 2:
        return { background: "#7c2d12", color: "#fed7aa" };
      case 3:
        return { background: "#166534", color: "#bbf7d0" };
      case 4:
        return { background: "#7f1d1d", color: "#fecaca" };
      default:
        return { background: "#e2e8f0", color: "#334155" };
    }
  };
  const GetPriorityColor = (priority) => {
    switch (priority) {
      case 0:
        return { background: "#dcfce7", color: "#166534" };
      case 1:
        return { background: "#fef3c7", color: "#92400e" };
      case 2:
        return { background: "lightcoral", color: "#7f1d1d" };
      case 3:
        return { background: "maroon", color: "#fecaca" };
      default:
        return { background: "#e2e8f0", color: "#334155" };
    }
  };
  const avatarColors = [
    "#EA580C",
    "#2563EB",
    "#16A34A",
    "#7C3AED",
    "#F59E0B",
    "#DC2626",
  ];
  const getAvatarColor = (assignedTo) =>
    avatarColors[assignedTo % avatarColors.length];

  const GetTaskPriority = (priorityNumber) => {
    switch (priorityNumber) {
      case 0:
        return "Low";
      case 1:
        return "Medium";
      case 2:
        return "High";
      case 3:
        return "Critical";
    }
  };
  const getInitials = (name) => {
    return name
      .split(" ")
      .map((word) => word[0])
      .join("")
      .toUpperCase()
      .slice(0, 2);
  };
  const formatDueDate = (dueDate) => {
    const date = new Date(dueDate);
    const day = date.getDate();
    const month = date.toLocaleString("en-US", { month: "short" });
    return `${day} ${month}`;
  };

  const handleStatusChange = async (newStatus) => {
    try {
      const token = localStorage.getItem("accessToken");

      const res = await axios.put(
        `${API_URL}/api/Tasks/update-status/${task.taskId}?newStatus=${newStatus}`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        },
      );

      console.log("Response:", res);
      console.log("New status:", newStatus);

      setCurentStatus(newStatus);
    } catch (error) {
      console.log("STATUS:", error.response?.status);
      console.log("DATA:", error.response?.data);
      console.log("URL:", error.config?.url);
    }
  };

  return (
    <div className="task-card">
      <div className="task-header">
        <div className="task-name">
          <span>{task.title} </span>
        </div>

        <div className="d-flex">
          <div
            className="task-priority"
            style={GetPriorityColor(task.priority)}
          >
            <span>{GetTaskPriority(task.priority)}</span>
          </div>

          {teamCreatorId == currentUser?.userId && (
            <div className="dropdown task-options">
              <button
                className="btn btn-sm"
                type="button"
                data-bs-toggle="dropdown"
                aria-expanded="false"
              >
                <BsThreeDotsVertical />
              </button>

              <ul className="dropdown-menu">
                <li>
                  <button
                    className="dropdown-item px-2"
                    onClick={(e) => {
                      e.preventDefault();
                      onEdit(task);
                    }}
                  >
                    <MdEdit /> Edit Task
                  </button>
                </li>
                <li>
                  <button
                    className="dropdown-item px-2"
                    onClick={(e) => {
                      e.preventDefault();
                      onDelete(task);
                    }}
                  >
                    <MdDelete style={{ color: "red" }} /> Delete Task
                  </button>
                </li>
                <li>
                  <button
                    type="button"
                    className="dropdown-item px-2"
                    data-bs-toggle="modal"
                    data-bs-target={`#exampleModal-${task.taskId}`}
                  >
                    <FaInfoCircle style={{ color: "blue" }} /> See Description
                  </button>
                </li>
              </ul>
            </div>
          )}
        </div>
      </div>

      <div className="task-info">
        <div className="task-status" style={GetStatusColor(currentStatus)}>
          {currentUser.userId == task.assignedTo ? (
            <div class="dropdown">
              <button
                class="dropdown-toggle"
                type="button"
                data-bs-toggle="dropdown"
                aria-expanded="false"
                style={GetStatusColor(currentStatus)}
              >
                {GetTaskStatus(currentStatus)}
              </button>
              <ul class="dropdown-menu">
                <li onClick={() => handleStatusChange(0)}>
                  <a class="dropdown-item">To Do</a>
                </li>
                <li onClick={() => handleStatusChange(1)}>
                  <a class="dropdown-item">In Progress</a>
                </li>
                <li onClick={() => handleStatusChange(2)}>
                  <a class="dropdown-item">Blocked</a>
                </li>
                <li onClick={() => handleStatusChange(3)}>
                  <a class="dropdown-item">Completed</a>
                </li>
                <li onClick={() => handleStatusChange(4)}>
                  <a class="dropdown-item">Cancelled</a>
                </li>
              </ul>
            </div>
          ) : (
            <span style={GetStatusColor(task.status)}>
              {GetTaskStatus(task.status)}
            </span>
          )}
        </div>
        {task.dueDate && (
          <div className="task-due-date d-flex align-items-center gap-1">
            <FaCalendar />
            <span>{formatDueDate(task.dueDate)}</span>
          </div>
        )}
      </div>
      <div className="task-footer">
        <div className="assigned-to">
          <div
            className="assigned-profile"
            style={{
              backgroundColor: getAvatarColor(task.assignedTo),
              color: "white",
            }}
          >
            {getInitials(task.assignedToName)}
          </div>
          <div className="assigned-name">
            <span>{task.assignedToName}</span>
            <br />
          </div>
        </div>
      </div>

      <div
        class="modal fade"
        id={`exampleModal-${task.taskId}`}
        tabindex="-1"
        aria-labelledby="exampleModalLabel"
        aria-hidden="true"
      >
        <div class="modal-dialog">
          <div class="modal-content">
            <div class="modal-header">
              <h1 class="modal-title fs-5" id="exampleModalLabel">
                {task.title}
              </h1>
              <button
                type="button"
                class="btn-close"
                data-bs-dismiss="modal"
                aria-label="Close"
              ></button>
            </div>
            <div
              class="modal-body"
              style={{ whiteSpace: "pre-wrap", wordWrap: "break-word" }}
            >
              {task.description}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default TaskCard;
