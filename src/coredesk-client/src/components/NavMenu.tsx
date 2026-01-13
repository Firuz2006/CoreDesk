import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';

export function NavMenu() {
  const { user, logout, isManager, isAdmin } = useAuth();
  const location = useLocation();

  const isActive = (path: string) => location.pathname === path ? 'active' : '';

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-dark">
      <div className="container">
        <Link className="navbar-brand" to="/">CoreDesk</Link>
        <button
          className="navbar-toggler"
          type="button"
          data-bs-toggle="collapse"
          data-bs-target="#navbarNav"
        >
          <span className="navbar-toggler-icon"></span>
        </button>
        <div className="collapse navbar-collapse" id="navbarNav">
          <ul className="navbar-nav me-auto">
            <li className="nav-item">
              <Link className={`nav-link ${isActive('/')}`} to="/">Dashboard</Link>
            </li>
            <li className="nav-item dropdown">
              <a
                className="nav-link dropdown-toggle"
                href="#"
                role="button"
                data-bs-toggle="dropdown"
              >
                Leave
              </a>
              <ul className="dropdown-menu">
                <li><Link className="dropdown-item" to="/leave">My Leaves</Link></li>
                <li><Link className="dropdown-item" to="/leave/create">Request Leave</Link></li>
                {isManager && (
                  <li><Link className="dropdown-item" to="/leave/review">Review Leaves</Link></li>
                )}
              </ul>
            </li>
            {isManager && (
              <li className="nav-item dropdown">
                <a
                  className="nav-link dropdown-toggle"
                  href="#"
                  role="button"
                  data-bs-toggle="dropdown"
                >
                  Team
                </a>
                <ul className="dropdown-menu">
                  <li><Link className="dropdown-item" to="/team">Team Members</Link></li>
                  <li><Link className="dropdown-item" to="/team/calendar">Team Calendar</Link></li>
                </ul>
              </li>
            )}
            {isAdmin && (
              <li className="nav-item dropdown">
                <a
                  className="nav-link dropdown-toggle"
                  href="#"
                  role="button"
                  data-bs-toggle="dropdown"
                >
                  Admin
                </a>
                <ul className="dropdown-menu">
                  <li><Link className="dropdown-item" to="/admin/assets">Assets</Link></li>
                  <li><Link className="dropdown-item" to="/admin/employees">Employees</Link></li>
                  <li><Link className="dropdown-item" to="/admin/broadcast">Broadcast</Link></li>
                </ul>
              </li>
            )}
          </ul>
          <ul className="navbar-nav">
            <li className="nav-item dropdown">
              <a
                className="nav-link dropdown-toggle"
                href="#"
                role="button"
                data-bs-toggle="dropdown"
              >
                {user?.fullName}
              </a>
              <ul className="dropdown-menu dropdown-menu-end">
                <li><span className="dropdown-item-text text-muted">{user?.email}</span></li>
                <li><span className="dropdown-item-text text-muted">{user?.roles.join(', ')}</span></li>
                <li><hr className="dropdown-divider" /></li>
                <li>
                  <button className="dropdown-item" onClick={logout}>
                    Logout
                  </button>
                </li>
              </ul>
            </li>
          </ul>
        </div>
      </div>
    </nav>
  );
}
