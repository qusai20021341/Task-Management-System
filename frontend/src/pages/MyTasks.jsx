import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import { FiSearch } from "react-icons/fi";
import { useOutletContext } from "react-router-dom";
import TaskCard from "../components/TaskCard";

const API_URL = "https://localhost:7160";

const MyTasks = () => {
  const { currentUser } = useOutletContext();
  const [tasks, setTasks] = useState([]);
  const [searchText, setSearchText] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!currentUser?.userId) return undefined;

    const controller = new AbortController();
    const fetchTasks = async () => {
      setLoading(true);
      setError("");
      try {
        const token = localStorage.getItem("accessToken");
        if (!token) throw new Error("You need to sign in to view your tasks.");

        const response = await axios.get(
          `${API_URL}/api/Tasks/user/${currentUser.userId}`,
          {
            headers: { Authorization: `Bearer ${token}` },
            signal: controller.signal,
          }
        );
        if (!Array.isArray(response.data)) {
          throw new Error("The server returned an invalid task list.");
        }
        setTasks(response.data);
      } catch (fetchError) {
        if (!axios.isCancel(fetchError)) {
          setError(fetchError.response?.data?.message ?? fetchError.message ?? "Unable to load your tasks.");
        }
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    };

    fetchTasks();
    return () => controller.abort();
  }, [currentUser?.userId]);

  const filteredTasks = useMemo(() => {
    const query = searchText.trim().toLowerCase();
    return tasks.filter((task) =>
      `${task.title ?? ""} ${task.description ?? ""} ${task.projectName ?? ""}`
        .toLowerCase()
        .includes(query)
    );
  }, [tasks, searchText]);

  return (
    <main className="project-tasks">
      <div className="container">
        <div className="my-tasks-header">
          <div>
            <h1>My tasks</h1>
            <p>{tasks.length} {tasks.length === 1 ? "task" : "tasks"} assigned to you</p>
          </div>
          <label className="my-tasks-search">
            <FiSearch aria-hidden="true" />
            <input
              type="search"
              value={searchText}
              onChange={(event) => setSearchText(event.target.value)}
              placeholder="Search tasks..."
              aria-label="Search your tasks"
            />
          </label>
        </div>

        {error && <p className="friends-error" role="alert">{error}</p>}
        <div className="tasks">
          {loading ? (
            <p>Loading tasks...</p>
          ) : filteredTasks.length ? (
            filteredTasks.map((task) => (
              <TaskCard key={task.taskId} task={task} teamCreatorId={null} />
            ))
          ) : (
            <p>{searchText ? "No tasks match your search." : "You have no assigned tasks."}</p>
          )}
        </div>
      </div>
    </main>
  );
};

export default MyTasks;
