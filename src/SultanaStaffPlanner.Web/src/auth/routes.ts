import { UserRole } from "../api/client";

export function defaultRouteForRole(role?: UserRole) {
  return role === "Employee" ? "/time-clock" : "/dashboard";
}

export function canUseBackOffice(role?: UserRole) {
  return role === "Owner" || role === "Manager";
}

export function canUseOwnerTools(role?: UserRole) {
  return role === "Owner";
}
