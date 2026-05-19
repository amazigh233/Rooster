import { FormEvent, useState } from "react";
import { Navigate, useNavigate } from "react-router-dom";
import { Flame } from "lucide-react";
import { useAuth } from "../state/AuthContext";
import { defaultRouteForRole } from "../auth/routes";

export function LoginPage() {
  const { login, token, user } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState("owner@sultanabbq.local");
  const [password, setPassword] = useState("ChangeMe!12345");
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  if (token) {
    return <Navigate to={defaultRouteForRole(user?.role)} replace />;
  }

  async function submit(event: FormEvent) {
    event.preventDefault();
    setIsLoading(true);
    setError(null);
    try {
      const response = await login(email, password);
      navigate(defaultRouteForRole(response.role), { replace: true });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Inloggen mislukt.");
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <main className="login-page">
      <form className="login-panel" onSubmit={submit}>
        <div className="login-brand">
          <Flame size={34} />
          <div>
            <h1>Sultana Staff Planner</h1>
            <span>Personeel, roosters en uren</span>
          </div>
        </div>
        <label>
          E-mail
          <input value={email} onChange={(event) => setEmail(event.target.value)} type="email" autoComplete="email" required />
        </label>
        <label>
          Wachtwoord
          <input value={password} onChange={(event) => setPassword(event.target.value)} type="password" autoComplete="current-password" required />
        </label>
        {error && <p className="error">{error}</p>}
        <button className="primary large" disabled={isLoading} type="submit">
          {isLoading ? "Bezig..." : "Inloggen"}
        </button>
      </form>
    </main>
  );
}
