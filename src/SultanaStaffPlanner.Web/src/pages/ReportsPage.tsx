import { FormEvent, useState } from "react";
import { Download, Search } from "lucide-react";
import { api, ReportRow } from "../api/client";

export function ReportsPage() {
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [filters, setFilters] = useState({ from: "", to: "" });

  async function search(event?: FormEvent) {
    event?.preventDefault();
    const params = new URLSearchParams();
    if (filters.from) params.set("from", filters.from);
    if (filters.to) params.set("to", filters.to);
    setRows(await api<ReportRow[]>(`/reports/daily?${params}`));
  }

  async function exportCsv() {
    const params = new URLSearchParams();
    if (filters.from) params.set("from", filters.from);
    if (filters.to) params.set("to", filters.to);
    const response = await fetch(`/api/reports/export.csv?${params}`, {
      headers: { Authorization: `Bearer ${localStorage.getItem("staffPlannerToken")}` }
    });
    const blob = await response.blob();
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "sultana-staff-report.csv";
    link.click();
    window.URL.revokeObjectURL(url);
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Rapportages</h1>
        <button className="secondary" type="button" onClick={exportCsv}><Download size={18} /> CSV</button>
      </div>
      <form className="toolbar-form" onSubmit={search}>
        <input type="date" value={filters.from} onChange={(event) => setFilters({ ...filters, from: event.target.value })} />
        <input type="date" value={filters.to} onChange={(event) => setFilters({ ...filters, to: event.target.value })} />
        <button className="primary" type="submit"><Search size={18} /> Tonen</button>
      </form>
      <div className="data-table">
        <div className="table-row header">
          <span>Datum</span><span>Medewerker</span><span>Gepland</span><span>Werkelijk</span><span>Pauze</span><span>Overuren</span><span>Correcties</span>
        </div>
        {rows.map((row) => (
          <div className="table-row" key={`${row.employeeId}-${row.workDate}`}>
            <span>{row.workDate}</span>
            <span>{row.employeeName}</span>
            <span>{row.plannedHours}</span>
            <span>{row.actualHours}</span>
            <span>{row.breakHours}</span>
            <span>{row.overtimeHours}</span>
            <span>{row.manualCorrectionCount}</span>
          </div>
        ))}
      </div>
    </section>
  );
}
