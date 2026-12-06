import { useState } from "react";
import axios from "axios";
import { FiLogOut, FiX } from "react-icons/fi";
import { GiHamburgerMenu } from "react-icons/gi";
import { Link, useNavigate } from "react-router-dom";

const API_URL = "https://localhost:7160";

const Navbar = ({ currentUser, onLogout }) => {
  const [isOpen, setIsOpen] = useState(false);
  const [isLoggingOut, setIsLoggingOut] = useState(false);
  const navigate = useNavigate();

  const handleLogout = async () => {
    if (isLoggingOut) return;
    setIsLoggingOut(true);

    let logoutError;
    try {
      const accessToken = localStorage.getItem("accessToken");
      const refreshToken = localStorage.getItem("refreshToken");
      await axios.post(
        `${API_URL}/api/Auth/Logout`,
        { refreshToken: refreshToken ?? "" },
        accessToken ? { headers: { Authorization: `Bearer ${accessToken}` } } : undefined
      );
    } catch (error) {
      logoutError = error;
    } finally {
      localStorage.removeItem("accessToken");
      localStorage.removeItem("refreshToken");
      setIsOpen(false);
      onLogout();
      navigate("/login", { replace: true });
    }

    if (logoutError) {
      console.error("Server logout failed:", logoutError);
      window.alert("You were signed out on this device, but the server could not end the session.");
    }
  };

  const closeMenu = () => setIsOpen(false);

  return (
    <header className="app-navbar">
      <div className="app-navbar-inner container">
        <Link className="app-brand" to="/" onClick={closeMenu}>TMS</Link>

        <div className="nav-user">
          <div className="profile" aria-hidden="true">
            {currentUser?.firstName?.[0]?.toUpperCase()}
          </div>
          <p className="nav-user-name">
            {currentUser?.firstName} {currentUser?.lastName}
          </p>
        </div>

        <nav className="app-nav-items" aria-label="Main navigation">
          <Link className="nav-item" to="/">Teams</Link>
          <Link className="nav-item" to="/tasks">Tasks</Link>
          <Link className="nav-item" to="/friends">Friends</Link>
          <Link className="nav-item" to="/invitations">Invitations</Link>
          <button className="nav-logout" type="button" onClick={handleLogout} disabled={isLoggingOut}>
            <FiLogOut /> {isLoggingOut ? "Signing out..." : "Logout"}
          </button>
        </nav>

        <button
          className="app-hamburger"
          type="button"
          aria-label={isOpen ? "Close menu" : "Open menu"}
          aria-expanded={isOpen}
          aria-controls="mobile-navigation"
          onClick={() => setIsOpen((open) => !open)}
        >
          {isOpen ? <FiX /> : <GiHamburgerMenu />}
        </button>
      </div>

      {isOpen && <button className="app-menu-overlay" type="button" aria-label="Close menu" onClick={closeMenu} />}

      <aside id="mobile-navigation" className={`app-sidebar ${isOpen ? "open" : ""}`} aria-hidden={!isOpen}>
        <div className="app-sidebar-heading">
          <span>Menu</span>
          <button type="button" aria-label="Close menu" onClick={closeMenu}><FiX /></button>
        </div>
        <Link to="/" onClick={closeMenu}>Teams</Link>
        <Link to="/tasks" onClick={closeMenu}>Tasks</Link>
        <Link to="/friends" onClick={closeMenu}>Friends</Link>
        <Link to="/invitations" onClick={closeMenu}>Invitations</Link>
        <button className="app-sidebar-logout" type="button" onClick={handleLogout} disabled={isLoggingOut}>
          <FiLogOut /> {isLoggingOut ? "Signing out..." : "Logout"}
        </button>
      </aside>
    </header>
  );
};

export default Navbar;
