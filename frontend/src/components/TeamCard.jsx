import axios from "axios";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
const API_URL = "https://localhost:7160";

const TeamCard = ({ team }) => {
  const navigate = useNavigate();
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

  return (
    <div className="team-card">
      <div className="team-header">
        <div className="team-profile" style={{ backgroundColor: getAvatarColor(team.teamId) }}>
            <p>{getInitials(team.name)}</p>
        </div>
        <div className="team-details">
          <span className="team-name">{team.name}  </span>
          <span className="members-count">Members: {team.membersCount}</span>
        </div>
      </div>

      <button className="veiw-team-btn" onClick={()=>navigate("/team",{state:{ team} })}>Veiw Team</button>
      <div className="team-by">
        <p>By: {team.creatorName}</p>
      </div>
    </div>
  );
};

export default TeamCard;
