import { useEffect, useState } from "react";
import { Coffee, LogIn, LogOut, PlayCircle, X } from "lucide-react";
import { api, ClockEmployee } from "../api/client";

export function TimeClockPage() {
  const [employees, setEmployees] = useState<ClockEmployee[]>([]);
  const [selected, setSelected] = useState<ClockEmployee | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function load() {
    const today = await api<{ employees: ClockEmployee[] }>("/timeclock/today");
    setEmployees(today.employees);
    if (selected) {
      const refreshed = today.employees.find((employee) => employee.employeeId === selected.employeeId);
      setSelected(refreshed ?? null);
    }
  }

  useEffect(() => {
    void load();
    const id = window.setInterval(load, 30000);
    return () => window.clearInterval(id);
  }, []);

  async function action(actionName: "clock-in" | "break-start" | "break-end" | "clock-out") {
    if (!selected) return;
    setIsSubmitting(true);
    setActionError(null);
    try {
      const status = await api<ClockEmployee>(`/timeclock/${selected.employeeId}/${actionName}`, {
        method: "POST",
        body: JSON.stringify({})
      });
      setSelected(status);
      await load();
    } catch (err) {
      setActionError(err instanceof Error ? err.message : "Actie mislukt.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Inklokken</h1>
        <span>Grote kaarten voor tabletgebruik</span>
      </div>
      <div className="clock-grid">
        {employees.map((employee) => (
          <button key={employee.employeeId} className={`clock-card ${tone(employee.status)}`} onClick={() => {
            setSelected(employee);
            setActionError(null);
          }} type="button">
            <strong>{employee.employeeName}</strong>
            <span>{employee.jobTitle}</span>
            <small>{label(employee.status)}</small>
            {employee.hasOpenEntryOver12Hours && <em>Controle nodig</em>}
          </button>
        ))}
      </div>
      {selected && (
        <div className="modal-backdrop">
          <section className="modal">
            <button className="icon-button close" type="button" onClick={() => setSelected(null)} title="Sluiten"><X size={20} /></button>
            <h2>{selected.employeeName}</h2>
            <div className="status-line">
              <span className={`dot ${tone(selected.status)}`} />
              <strong>{label(selected.status)}</strong>
            </div>
            <div className="inline-stats">
              <span>Shift: {selected.plannedStart ?? "-"} - {selected.plannedEnd ?? "-"}</span>
              <span>Vandaag: {Math.round(selected.totalWorkedMinutesToday / 6) / 10} uur</span>
              <span>Laatste actie: {selected.lastClockAction ? new Date(selected.lastClockAction).toLocaleTimeString("nl-NL") : "-"}</span>
            </div>
            {actionError && <p className="error" role="alert">{actionError}</p>}
            <div className="clock-actions">
              <button className="primary large" type="button" onClick={() => action("clock-in")} disabled={isSubmitting}><LogIn size={22} /> Inklokken</button>
              <button className="secondary large" type="button" onClick={() => action("break-start")} disabled={isSubmitting}><Coffee size={22} /> Pauze starten</button>
              <button className="secondary large" type="button" onClick={() => action("break-end")} disabled={isSubmitting}><PlayCircle size={22} /> Pauze stoppen</button>
              <button className="danger large" type="button" onClick={() => action("clock-out")} disabled={isSubmitting}><LogOut size={22} /> Uitklokken</button>
            </div>
          </section>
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
