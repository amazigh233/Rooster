import { Activity, BarChart3, CalendarDays, Clock3, History, LayoutDashboard, LogOut, Settings, Users } from "lucide-react";
import { NavLink } from "react-router-dom";
import { PropsWithChildren } from "react";
import { useAuth } from "../state/AuthContext";
import { canUseBackOffice, canUseOwnerTools } from "../auth/routes";

const navItems = [
  { to: "/dashboard", label: "Dashboard", icon: LayoutDashboard },
  { to: "/employees", label: "Medewerkers", icon: Users },
  { to: "/schedules", label: "Rooster", icon: CalendarDays },
  { to: "/schedules/history", label: "Historie", icon: History },
  { to: "/reports", label: "Rapportages", icon: BarChart3 },
  { to: "/settings", label: "Instellingen", icon: Settings }
];

const ownerNavItems = [
  { to: "/api-status", label: "API beheer", icon: Activity }
];

export function AppShell({ children }: PropsWithChildren) {
  const { logout, user } = useAuth();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <strong>Sultana Staff Planner</strong>
          <span>{user?.role}</span>
        </div>
        <NavLink to="/time-clock" className={({ isActive }) => `clock-shortcut ${isActive ? "active" : ""}`}>
          <Clock3 size={22} />
          <span>Inklokken</span>
        </NavLink>
        <nav className="nav-list">
          {canUseBackOffice(user?.role) && navItems.map((item) => {
            const Icon = item.icon;
            return (
              <NavLink key={item.to} to={item.to} className={({ isActive }) => `nav-item ${isActive ? "active" : ""}`}>
                <Icon size={20} />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
          {canUseOwnerTools(user?.role) && ownerNavItems.map((item) => {
            const Icon = item.icon;
            return (
              <NavLink key={item.to} to={item.to} className={({ isActive }) => `nav-item ${isActive ? "active" : ""}`}>
                <Icon size={20} />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
        </nav>
        <button className="nav-item logout" type="button" onClick={logout} title="Uitloggen">
          <LogOut size={20} />
          <span>Uitloggen</span>
        </button>
      </aside>
      <main className="content">{children}</main>
    </div>
  );
}
