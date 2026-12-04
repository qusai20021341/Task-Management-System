import { Outlet } from "react-router-dom";
import Navbar from "../components/Navbar";

const ProtectedLayout = ({ currentUser, onLogout }) => {
    return (
        <>
            <Navbar currentUser={currentUser} onLogout={onLogout} />
            <Outlet context={{currentUser}} />
        </>
    );
};

export default ProtectedLayout;