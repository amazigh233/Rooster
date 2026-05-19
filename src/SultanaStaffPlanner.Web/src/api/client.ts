const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "/api";

export type ApiError = { error: string };

export async function api<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = localStorage.getItem("staffPlannerToken");
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers
    }
  });

  if (!response.ok) {
    const body = (await response.json().catch(() => ({ error: response.statusText }))) as ApiError;
    throw new Error(body.error || response.statusText);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export type UserRole = "Owner" | "Manager" | "Employee";
export type ScheduleStatus = "Draft" | "Published" | "Archived";
export type ClockStatus = "NotClockedIn" | "ClockedIn" | "OnBreak" | "ClockedOut";

export type AuthResponse = {
  accessToken: string;
  expiresAt: string;
  userId: string;
  restaurantId: string;
  email: string;
  role: UserRole;
  employeeId?: string;
};

export type Employee = {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  role?: UserRole;
  jobTitle: string;
  hourlyRate?: number;
  isActive: boolean;
};

export type Dashboard = {
  presentCount: number;
  onBreakCount: number;
  noShowCount: number;
  lateCount: number;
  forgottenClockOutCount: number;
  totalWorkedHoursToday: number;
  totalWorkedHoursThisWeek: number;
  plannedHoursThisWeek: number;
  actualVsPlannedDifference: number;
  warnings: string[];
};

export type ScheduleShift = {
  id: string;
  scheduleId: string;
  employeeId: string;
  employeeName: string;
  shiftDate: string;
  startTime: string;
  endTime: string;
  breakMinutes: number;
  jobRole: string;
  notes?: string;
  plannedHours: number;
};

export type Schedule = {
  id: string;
  year: number;
  weekNumber: number;
  status: ScheduleStatus;
  publishedAt?: string;
  shifts: ScheduleShift[];
};

export type ClockEmployee = {
  employeeId: string;
  employeeName: string;
  jobTitle: string;
  status: ClockStatus;
  entryId?: string;
  plannedStart?: string;
  plannedEnd?: string;
  lastClockAction?: string;
  totalWorkedMinutesToday: number;
  isLate: boolean;
  isEarlyClockOut: boolean;
  isUnplannedShift: boolean;
  hasOpenEntryOver12Hours: boolean;
};

export type ReportRow = {
  workDate: string;
  employeeId: string;
  employeeName: string;
  plannedHours: number;
  actualHours: number;
  breakHours: number;
  overtimeHours: number;
  isLate: boolean;
  isEarlyClockOut: boolean;
  manualCorrectionCount: number;
};
