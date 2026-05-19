import { createContext, PropsWithChildren, useContext, useMemo, useState } from "react";
import { api, AuthResponse } from "../api/client";

type AuthContextValue = {
  token: string | null;
  user: AuthResponse | null;
  login(email: string, password: string): Promise<AuthResponse>;
  logout(): void;
};

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: PropsWithChildren) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem("staffPlannerToken"));
  const [user, setUser] = useState<AuthResponse | null>(() => {
    const raw = localStorage.getItem("staffPlannerUser");
    return raw ? (JSON.parse(raw) as AuthResponse) : null;
  });

  const value = useMemo<AuthContextValue>(() => ({
    token,
    user,
    async login(email, password) {
      const response = await api<AuthResponse>("/auth/login", {
        method: "POST",
        body: JSON.stringify({ email, password })
      });
      localStorage.setItem("staffPlannerToken", response.accessToken);
      localStorage.setItem("staffPlannerUser", JSON.stringify(response));
      setToken(response.accessToken);
      setUser(response);
      return response;
    },
    logout() {
      localStorage.removeItem("staffPlannerToken");
      localStorage.removeItem("staffPlannerUser");
      setToken(null);
      setUser(null);
    }
  }), [token, user]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used inside AuthProvider");
  }

  return context;
}
