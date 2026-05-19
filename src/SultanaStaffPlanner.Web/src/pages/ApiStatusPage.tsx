import { useEffect, useState } from "react";
import { Activity, RefreshCw } from "lucide-react";
import { api } from "../api/client";

type ApiCheck = {
  name: string;
  path: string;
  method: "GET";
  area: string;
};

type ApiCheckResult = ApiCheck & {
  status: "checking" | "ok" | "error";
  statusCode?: number;
  message?: string;
};

const checks: ApiCheck[] = [
  { name: "Gebruiker sessie", area: "Auth", method: "GET", path: "/auth/me" },
  { name: "Dashboard", area: "Dashboard", method: "GET", path: "/dashboard" },
  { name: "Medewerkers", area: "Medewerkers", method: "GET", path: "/employees" },
  { name: "Roosters", area: "Roosters", method: "GET", path: "/schedules" },
  { name: "Rooster historie", area: "Roosters", method: "GET", path: "/schedules/history" },
  { name: "Inklokken vandaag", area: "Tijdklok", method: "GET", path: "/timeclock/today" },
  { name: "Dagrapport", area: "Rapportages", method: "GET", path: "/reports/daily" },
  { name: "Weekrapport", area: "Rapportages", method: "GET", path: "/reports/weekly" },
  { name: "Maandrapport", area: "Rapportages", method: "GET", path: "/reports/monthly" },
  { name: "Audit logs", area: "Beheer", method: "GET", path: "/audit-logs" }
];

export function ApiStatusPage() {
  const [results, setResults] = useState<ApiCheckResult[]>(() => checks.map((check) => ({ ...check, status: "checking" })));
  const [isRefreshing, setIsRefreshing] = useState(false);

  async function runChecks() {
    setIsRefreshing(true);
    setResults(checks.map((check) => ({ ...check, status: "checking" })));

    const next = await Promise.all(checks.map(async (check) => {
      const started = performance.now();
      try {
        await api<unknown>(check.path);
        return {
          ...check,
          status: "ok" as const,
          message: `${Math.round(performance.now() - started)} ms`
        };
      } catch (err) {
        return {
          ...check,
          status: "error" as const,
          message: err instanceof Error ? err.message : "API reageert niet."
        };
      }
    }));

    setResults(next);
    setIsRefreshing(false);
  }

  useEffect(() => {
    void runChecks();
  }, []);

  const okCount = results.filter((result) => result.status === "ok").length;
  const hasErrors = results.some((result) => result.status === "error");

  return (
    <section className="page">
      <div className="page-header">
        <div>
          <h1>API beheer</h1>
          <span>Alleen zichtbaar voor de eigenaar</span>
        </div>
        <button className="secondary" type="button" onClick={runChecks} disabled={isRefreshing}>
          <RefreshCw size={18} />
          Opnieuw testen
        </button>
      </div>

      <div className={`api-summary ${hasErrors ? "red" : "green"}`}>
        <Activity size={24} />
        <div>
          <strong>{okCount} van {results.length} API checks werken</strong>
          <span>{hasErrors ? "Controleer de rode regels hieronder." : "Alles reageert goed."}</span>
        </div>
      </div>

      <div className="api-status-list">
        {results.map((result) => (
          <article className="api-status-row" key={result.path}>
            <div>
              <strong>{result.name}</strong>
              <span>{result.area} · {result.method} {result.path}</span>
            </div>
            <span className={`api-status-button ${result.status}`}>
              {result.status === "checking" ? "Testen" : result.status === "ok" ? "Werkt" : "Fout"}
            </span>
            <small>{result.message ?? "-"}</small>
          </article>
        ))}
      </div>
    </section>
  );
}
