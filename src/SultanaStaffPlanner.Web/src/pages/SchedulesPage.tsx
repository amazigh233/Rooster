import { FormEvent, useEffect, useMemo, useState } from "react";
import { Copy, Megaphone, Plus } from "lucide-react";
import { api, Employee, Schedule } from "../api/client";

export function SchedulesPage() {
  const now = new Date();
  const [year, setYear] = useState(now.getFullYear());
  const [weekNumber, setWeekNumber] = useState(1);
  const [schedule, setSchedule] = useState<Schedule | null>(null);
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [shift, setShift] = useState({ employeeId: "", shiftDate: "", startTime: "16:00", endTime: "22:00", breakMinutes: 30, jobRole: "Service", notes: "" });

  const days = useMemo(() => {
    const start = firstDateOfIsoWeek(year, weekNumber);
    return Array.from({ length: 7 }, (_, index) => {
      const date = new Date(start);
      date.setDate(start.getDate() + index);
      return date.toISOString().slice(0, 10);
    });
  }, [year, weekNumber]);

  async function load() {
    setEmployees(await api<Employee[]>("/employees"));
    try {
      setSchedule(await api<Schedule>(`/schedules/week/${year}/${weekNumber}`));
    } catch {
      setSchedule(null);
    }
  }

  useEffect(() => {
    void load();
  }, [year, weekNumber]);

  async function ensureSchedule() {
    if (schedule) return schedule;
    const created = await api<Schedule>("/schedules", { method: "POST", body: JSON.stringify({ year, weekNumber }) });
    setSchedule(created);
    return created;
  }

  async function addShift(event: FormEvent) {
    event.preventDefault();
    const activeSchedule = await ensureSchedule();
    await api("/schedule-shifts", {
      method: "POST",
      body: JSON.stringify({
        ...shift,
        scheduleId: activeSchedule.id,
        startTime: normalizeTime(shift.startTime),
        endTime: normalizeTime(shift.endTime)
      })
    });
    await load();
  }

  async function publish() {
    if (!schedule) return;
    setSchedule(await api<Schedule>(`/schedules/${schedule.id}/publish`, { method: "POST" }));
  }

  async function copyPrevious() {
    setSchedule(await api<Schedule>(`/schedules/copy-from-previous-week?year=${year}&weekNumber=${weekNumber}`, { method: "POST" }));
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Weekrooster</h1>
        <div className="filters">
          <input type="number" value={year} onChange={(event) => setYear(Number(event.target.value))} />
          <input type="number" min="1" max="53" value={weekNumber} onChange={(event) => setWeekNumber(Number(event.target.value))} />
          <button className="secondary" type="button" onClick={copyPrevious} title="Vorige week kopieren"><Copy size={18} /> Kopieren</button>
          <button className="primary" type="button" onClick={publish} disabled={!schedule} title="Rooster publiceren"><Megaphone size={18} /> Publiceren</button>
        </div>
      </div>
      <form className="toolbar-form" onSubmit={addShift}>
        <select value={shift.employeeId} onChange={(event) => setShift({ ...shift, employeeId: event.target.value })} required>
          <option value="">Medewerker</option>
          {employees.map((employee) => <option key={employee.id} value={employee.id}>{employee.firstName} {employee.lastName}</option>)}
        </select>
        <input type="date" value={shift.shiftDate} onChange={(event) => setShift({ ...shift, shiftDate: event.target.value })} required />
        <input type="time" value={shift.startTime} onChange={(event) => setShift({ ...shift, startTime: event.target.value })} />
        <input type="time" value={shift.endTime} onChange={(event) => setShift({ ...shift, endTime: event.target.value })} />
        <input type="number" value={shift.breakMinutes} onChange={(event) => setShift({ ...shift, breakMinutes: Number(event.target.value) })} />
        <input value={shift.jobRole} onChange={(event) => setShift({ ...shift, jobRole: event.target.value })} />
        <input placeholder="Opmerking" value={shift.notes} onChange={(event) => setShift({ ...shift, notes: event.target.value })} />
        <button className="primary" type="submit" title="Shift toevoegen"><Plus size={18} /> Shift</button>
      </form>
      <div className="schedule-table">
        {days.map((day) => (
          <div className="day-column" key={day}>
            <strong>{new Date(day).toLocaleDateString("nl-NL", { weekday: "long", day: "2-digit", month: "2-digit" })}</strong>
            {(schedule?.shifts.filter((item) => item.shiftDate === day) ?? []).map((item) => (
              <div className="shift-block" key={item.id}>
                <b>{item.employeeName}</b>
                <span>{item.startTime} - {item.endTime}</span>
                <small>{item.jobRole} · {item.plannedHours} uur</small>
              </div>
            ))}
          </div>
        ))}
      </div>
    </section>
  );
}

function firstDateOfIsoWeek(year: number, week: number) {
  const simple = new Date(year, 0, 1 + (week - 1) * 7);
  const dayOfWeek = simple.getDay();
  const isoWeekStart = simple;
  if (dayOfWeek <= 4) {
    isoWeekStart.setDate(simple.getDate() - simple.getDay() + 1);
  } else {
    isoWeekStart.setDate(simple.getDate() + 8 - simple.getDay());
  }
  return isoWeekStart;
}

function normalizeTime(value: string) {
  return value.length === 5 ? `${value}:00` : value;
}
