import { FormEvent, useState } from "react";
import { Search } from "lucide-react";
import { api, ScheduleStatus } from "../api/client";

type HistoryRow = {
  id: string;
  year: number;
  weekNumber: number;
  status: ScheduleStatus;
  employeeCount: number;
  plannedHours: number;
  actualWorkedHours: number;
  differenceHours: number;
  createdByUserId: string;
  publishedByUserId?: string;
  publishedAt?: string;
};

export function ScheduleHistoryPage() {
  const [rows, setRows] = useState<HistoryRow[]>([]);
  const [filters, setFilters] = useState({ year: "", weekNumber: "", from: "", to: "", status: "" });

  async function search(event?: FormEvent) {
    event?.preventDefault();
    const params = new URLSearchParams();
    Object.entries(filters).forEach(([key, value]) => value && params.set(key, value));
    setRows(await api<HistoryRow[]>(`/schedules/history?${params}`));
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Roosterhistorie</h1>
        <span>Oude roosters blijven bewaard</span>
      </div>
      <form className="toolbar-form" onSubmit={search}>
        <input placeholder="Jaar" value={filters.year} onChange={(event) => setFilters({ ...filters, year: event.target.value })} />
        <input placeholder="Week" value={filters.weekNumber} onChange={(event) => setFilters({ ...filters, weekNumber: event.target.value })} />
        <input type="date" value={filters.from} onChange={(event) => setFilters({ ...filters, from: event.target.value })} />
        <input type="date" value={filters.to} onChange={(event) => setFilters({ ...filters, to: event.target.value })} />
        <select value={filters.status} onChange={(event) => setFilters({ ...filters, status: event.target.value })}>
          <option value="">Status</option>
          <option value="Draft">Concept</option>
          <option value="Published">Gepubliceerd</option>
          <option value="Archived">Gearchiveerd</option>
        </select>
        <button className="primary" type="submit"><Search size={18} /> Zoeken</button>
      </form>
      <div className="data-table">
        <div className="table-row header">
          <span>Week</span><span>Status</span><span>Medewerkers</span><span>Gepland</span><span>Werkelijk</span><span>Verschil</span><span>Publicatie</span>
        </div>
        {rows.map((row) => (
          <div className="table-row" key={row.id}>
            <span>{row.weekNumber}-{row.year}</span>
            <span className="pill blue">{row.status}</span>
            <span>{row.employeeCount}</span>
            <span>{row.plannedHours}</span>
            <span>{row.actualWorkedHours}</span>
            <span>{row.differenceHours}</span>
            <span>{row.publishedAt ? new Date(row.publishedAt).toLocaleDateString("nl-NL") : "-"}</span>
          </div>
        ))}
      </div>
    </section>
  );
}
