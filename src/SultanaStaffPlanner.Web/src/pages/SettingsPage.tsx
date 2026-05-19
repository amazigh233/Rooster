import { ShieldCheck } from "lucide-react";

export function SettingsPage() {
  return (
    <section className="page">
      <div className="page-header">
        <h1>Instellingen</h1>
        <span>Bedrijf en beveiliging</span>
      </div>
      <div className="settings-grid">
        <label>
          Restaurantnaam
          <input defaultValue="Sultana BBQ" />
        </label>
        <label>
          Tijdzone
          <input defaultValue="Europe/Amsterdam" />
        </label>
        <label>
          Week start op
          <select defaultValue="Monday">
            <option value="Monday">Maandag</option>
            <option value="Sunday">Zondag</option>
          </select>
        </label>
        <div className="section-band">
          <h2><ShieldCheck size={20} /> Beveiliging</h2>
          <p>JWT, rollen, login rate limiting en tenant-isolatie zijn in de API actief.</p>
        </div>
      </div>
    </section>
  );
}
