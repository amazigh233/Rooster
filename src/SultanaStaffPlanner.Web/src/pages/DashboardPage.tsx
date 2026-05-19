import { useEffect, useState } from "react";
import { AlertTriangle, Clock, Coffee, LogIn, LogOut, UserCheck, UserX } from "lucide-react";
import { api, ClockEmployee, Dashboard } from "../api/client";
import { useAuth } from "../state/AuthContext";

export function DashboardPage() {
  const [dashboard, setDashboard] = useState<Dashboard | null>(null);
  const [employees, setEmployees] = useState<ClockEmployee[]>([]);
  const [clockError, setClockError] = useState<string | null>(null);
  const [activeEmployeeId, setActiveEmployeeId] = useState<string | null>(null);
  const { user } = useAuth();

  async function load() {
    const [dashboardData, clockData] = await Promise.all([
      api<Dashboard>("/dashboard"),
      api<{ employees: ClockEmployee[] }>("/timeclock/today")
    ]);
    setDashboard(dashboardData);
    setEmployees(clockData.employees);
  }

  useEffect(() => {
    load().catch(console.error);
  }, []);

  async function clock(employeeId: string, actionName: "clock-in" | "clock-out") {
    setActiveEmployeeId(employeeId);
    setClockError(null);
    try {
      await api<ClockEmployee>(`/timeclock/${employeeId}/${actionName}`, {
        method: "POST",
        body: JSON.stringify({})
      });
      await load();
    } catch (err) {
      setClockError(err instanceof Error ? err.message : "Klokactie mislukt.");
    } finally {
      setActiveEmployeeId(null);
    }
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Dashboard</h1>
        <span>Vandaag in een oogopslag</span>
      </div>
      <div className="metric-grid">
        <Metric icon={<UserCheck />} label="Aanwezig" value={dashboard?.presentCount ?? 0} tone="green" />
        <Metric icon={<Coffee />} label="Pauze" value={dashboard?.onBreakCount ?? 0} tone="orange" />
        <Metric icon={<UserX />} label="Niet verschenen" value={dashboard?.noShowCount ?? 0} tone="red" />
        <Metric icon={<AlertTriangle />} label="Te laat" value={dashboard?.lateCount ?? 0} tone="red" />
        <Metric icon={<Clock />} label="Uren vandaag" value={dashboard?.totalWorkedHoursToday ?? 0} tone="blue" />
        <Metric icon={<Clock />} label="Uren week" value={dashboard?.totalWorkedHoursThisWeek ?? 0} tone="blue" />
      </div>
      <div className="section-band">
        <h2>Gepland vs werkelijk</h2>
        <div className="inline-stats">
          <span>Gepland: {dashboard?.plannedHoursThisWeek ?? 0} uur</span>
          <span>Werkelijk: {dashboard?.totalWorkedHoursThisWeek ?? 0} uur</span>
          <span>Verschil: {dashboard?.actualVsPlannedDifference ?? 0} uur</span>
        </div>
      </div>
      {user?.role === "Owner" && dashboard && <StatusTodayChart dashboard={dashboard} />}
      <section className="section-band employee-status-panel">
        <div className="panel-heading">
          <h2>Medewerkers vandaag</h2>
          <span>{employees.length} medewerkers</span>
        </div>
        {clockError && <p className="error" role="alert">{clockError}</p>}
        <div className="employee-status-list">
          {employees.map((employee) => (
            <article className="employee-status-row" key={employee.employeeId}>
              <div className="employee-status-main">
                <strong>{employee.employeeName}</strong>
                <span>{employee.jobTitle}</span>
              </div>
              <span className={`pill ${tone(employee.status)}`}>{label(employee.status)}</span>
              <span>{Math.round(employee.totalWorkedMinutesToday / 6) / 10} uur</span>
              <div className="employee-status-actions">
                <button className="primary" type="button" onClick={() => clock(employee.employeeId, "clock-in")} disabled={activeEmployeeId === employee.employeeId}>
                  <LogIn size={18} />
                  In
                </button>
                <button className="danger" type="button" onClick={() => clock(employee.employeeId, "clock-out")} disabled={activeEmployeeId === employee.employeeId}>
                  <LogOut size={18} />
                  Uit
                </button>
              </div>
            </article>
          ))}
        </div>
      </section>
      {!!dashboard?.warnings.length && (
        <div className="warning-list">
          {dashboard.warnings.map((warning) => <div key={warning}>{warning}</div>)}
        </div>
      )}
    </section>
  );
}

function tone(status: string) {
  if (status === "ClockedIn") return "green";
  if (status === "OnBreak") return "orange";
  if (status === "ClockedOut") return "blue";
  return "red";
}

function label(status: string) {
  if (status === "ClockedIn") return "Ingeklokt";
  if (status === "OnBreak") return "Pauze";
  if (status === "ClockedOut") return "Uitgeklokt";
  return "Niet ingeklokt";
}

function StatusTodayChart({ dashboard }: { dashboard: Dashboard }) {
  const rows = [
    { label: "Aanwezig", value: dashboard.presentCount, tone: "green" },
    { label: "Pauze", value: dashboard.onBreakCount, tone: "orange" },
    { label: "Niet verschenen", value: dashboard.noShowCount, tone: "red" },
    { label: "Te laat", value: dashboard.lateCount, tone: "blue" }
  ];
  const max = Math.max(...rows.map((row) => row.value), 1);

  return (
    <section className="section-band status-chart" aria-label="Status vandaag">
      <h2>Status vandaag</h2>
      <div className="chart-bars">
        {rows.map((row) => (
          <div className="chart-row" key={row.label}>
            <span>{row.label}</span>
            <div className="chart-track">
              <div className={`chart-bar ${row.tone}`} style={{ width: `${Math.max((row.value / max) * 100, row.value > 0 ? 8 : 0)}%` }} />
            </div>
            <strong>{row.value}</strong>
          </div>
        ))}
      </div>
    </section>
  );
}

function Metric({ icon, label, value, tone }: { icon: React.ReactNode; label: string; value: number; tone: string }) {
  return (
    <div className={`metric ${tone}`}>
      {icon}
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}
