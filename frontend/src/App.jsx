import { useEffect, useState } from "react";
import "./App.css";
import Login from "./pages/Login";
import "bootstrap/dist/css/bootstrap.css";
import Signup from "./pages/Signup";
import { BrowserRouter as Router, Routes, Route, Navigate } from "react-router-dom";
import Teams from "./pages/Teams";
import Projects from "./pages/Projects";
import Tasks from "./pages/Tasks";
import MyTasks from "./pages/MyTasks";
import ProtectedLayout from "./layouts/ProtectedLayout";
import ProtectedRoute from "./components/ProtectedRoute";
import axios from "axios";
import "bootstrap/dist/js/bootstrap.bundle.min.js";
import Team from "./pages/Team";
import Friends from "./pages/Friends";
import Invitations from "./pages/Invitations";
const API_URL = "https://localhost:7160";

function App() {
      const [currentUser, setcurrentUser]=useState(null);

       const getCurrentUser= async()=>{
          const token= localStorage.getItem("accessToken")
          if(!token)
          {
            return 
          }
             
          const res= await axios.get(API_URL+"/api/Users/current-user",{headers:{Authorization:`Bearer ${token}`}})
          setcurrentUser(res.data)
        }
      useEffect(() => {
        const token = localStorage.getItem("accessToken");
        if (!token) return undefined;

        let isMounted = true;
        axios.get(`${API_URL}/api/Users/current-user`, {
          headers: { Authorization: `Bearer ${token}` },
        }).then((res) => {
          if (isMounted) setcurrentUser(res.data);
        }).catch((error) => {
          console.error("Unable to load current user:", error);
        });

        return () => {
          isMounted = false;
        };
      }, []);

     
  return (
    <Router>
      <Routes>
        {/* Public */}
        <Route path="/login" element={<Login  onLoginSuccess={getCurrentUser} />} />
        <Route path="/signup" element={<Signup />} />

        {/* Protected */}
        <Route element={<ProtectedRoute />}>
          <Route element={<ProtectedLayout currentUser={currentUser} onLogout={() => setcurrentUser(null)} />}>
            <Route path="/" element={<Teams />} />
            <Route path="/teams" element={<Navigate to="/" replace />} />
            <Route path="/projects" element={<Projects />} />
            <Route path="/tasks" element={<MyTasks />} />
            <Route path="/team" element={<Team />} />
            <Route path="/friends" element={<Friends />} />
            <Route path="/invitations" element={<Invitations />} />
            <Route path="/tasks/:projectId/:teamCreatorId" element={<Tasks />} />
          </Route>
        </Route>
      </Routes>
    </Router>
    
  );
}

export default App;
