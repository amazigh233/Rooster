import { FormEvent, useEffect, useState } from "react";
import { Search, UserPlus } from "lucide-react";
import { api, Employee, UserRole } from "../api/client";

export function EmployeesPage() {
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [search, setSearch] = useState("");
  const [role, setRole] = useState<UserRole | "">("");
  const [form, setForm] = useState({
    firstName: "",
    lastName: "",
    email: "",
    phoneNumber: "",
    role: "Employee" as UserRole,
    jobTitle: "",
    temporaryPassword: ""
  });

  async function load() {
    const params = new URLSearchParams();
    if (search) params.set("search", search);
    if (role) params.set("role", role);
    setEmployees(await api<Employee[]>(`/employees?${params}`));
  }

  useEffect(() => {
    void load();
  }, []);

  async function submit(event: FormEvent) {
    event.preventDefault();
    await api<Employee>("/employees", {
      method: "POST",
      body: JSON.stringify({
        ...form,
        hourlyRate: null,
        temporaryPassword: form.temporaryPassword || null
      })
    });
    setForm({ firstName: "", lastName: "", email: "", phoneNumber: "", role: "Employee", jobTitle: "", temporaryPassword: "" });
    await load();
  }

  async function deactivate(id: string) {
    await api(`/employees/${id}`, { method: "DELETE" });
    await load();
  }

  return (
    <section className="page">
      <div className="page-header">
        <h1>Medewerkers</h1>
        <div className="filters">
          <div className="input-with-icon">
            <Search size={18} />
            <input placeholder="Zoeken" value={search} onChange={(event) => setSearch(event.target.value)} onBlur={load} />
          </div>
          <select value={role} onChange={(event) => setRole(event.target.value as UserRole | "")} onBlur={load}>
            <option value="">Alle rollen</option>
            <option value="Owner">Owner</option>
            <option value="Manager">Manager</option>
            <option value="Employee">Employee</option>
          </select>
        </div>
      </div>
      <form className="toolbar-form" onSubmit={submit}>
        <input placeholder="Voornaam" value={form.firstName} onChange={(event) => setForm({ ...form, firstName: event.target.value })} required />
        <input placeholder="Achternaam" value={form.lastName} onChange={(event) => setForm({ ...form, lastName: event.target.value })} required />
        <input placeholder="E-mail" value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} required />
        <input placeholder="Functie" value={form.jobTitle} onChange={(event) => setForm({ ...form, jobTitle: event.target.value })} required />
        <select value={form.role} onChange={(event) => setForm({ ...form, role: event.target.value as UserRole })}>
          <option value="Employee">Employee</option>
          <option value="Manager">Manager</option>
          <option value="Owner">Owner</option>
        </select>
        <input placeholder="Tijdelijk wachtwoord" value={form.temporaryPassword} onChange={(event) => setForm({ ...form, temporaryPassword: event.target.value })} />
        <button className="primary" type="submit" title="Medewerker toevoegen">
          <UserPlus size={18} />
          Toevoegen
        </button>
      </form>
      <div className="employee-grid">
        {employees.map((employee) => (
          <article className={`employee-card ${employee.isActive ? "" : "inactive"}`} key={employee.id}>
            <div>
              <strong>{employee.firstName} {employee.lastName}</strong>
              <span>{employee.jobTitle}</span>
            </div>
            <span>{employee.email}</span>
            <span className="pill blue">{employee.role ?? "Geen login"}</span>
            <button type="button" className="danger" onClick={() => deactivate(employee.id)}>Deactiveren</button>
          </article>
        ))}
      </div>
    </section>
  );
}
