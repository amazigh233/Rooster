import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "./shell/AppShell";
import { AuthProvider, useAuth } from "./state/AuthContext";
import { ApiStatusPage } from "./pages/ApiStatusPage";
import { DashboardPage } from "./pages/DashboardPage";
import { EmployeesPage } from "./pages/EmployeesPage";
import { LoginPage } from "./pages/LoginPage";
import { ReportsPage } from "./pages/ReportsPage";
import { ScheduleHistoryPage } from "./pages/ScheduleHistoryPage";
import { SchedulesPage } from "./pages/SchedulesPage";
import { SettingsPage } from "./pages/SettingsPage";
import { TimeClockPage } from "./pages/TimeClockPage";
import { canUseBackOffice, canUseOwnerTools, defaultRouteForRole } from "./auth/routes";
import "./styles.css";

function ProtectedRoutes() {
  const { token, user } = useAuth();

  if (!token) {
    return <Navigate to="/login" replace />;
  }

  const defaultRoute = defaultRouteForRole(user?.role);

  return (
    <AppShell>
      <Routes>
        <Route path="/dashboard" element={<BackOfficeRoute><DashboardPage /></BackOfficeRoute>} />
        <Route path="/employees" element={<BackOfficeRoute><EmployeesPage /></BackOfficeRoute>} />
        <Route path="/schedules" element={<BackOfficeRoute><SchedulesPage /></BackOfficeRoute>} />
        <Route path="/schedules/history" element={<BackOfficeRoute><ScheduleHistoryPage /></BackOfficeRoute>} />
        <Route path="/time-clock" element={<TimeClockPage />} />
        <Route path="/reports" element={<BackOfficeRoute><ReportsPage /></BackOfficeRoute>} />
        <Route path="/settings" element={<BackOfficeRoute><SettingsPage /></BackOfficeRoute>} />
        <Route path="/api-status" element={<OwnerRoute><ApiStatusPage /></OwnerRoute>} />
        <Route path="*" element={<Navigate to={defaultRoute} replace />} />
      </Routes>
    </AppShell>
  );
}

function BackOfficeRoute({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  return canUseBackOffice(user?.role) ? children : <Navigate to={defaultRouteForRole(user?.role)} replace />;
}

function OwnerRoute({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  return canUseOwnerTools(user?.role) ? children : <Navigate to={defaultRouteForRole(user?.role)} replace />;
}

ReactDOM.createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/*" element={<ProtectedRoutes />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  </React.StrictMode>
);
