// types/index.ts — TypeScript interfaces that mirror the backend DTOs.
// These ensure type safety: if you try to access patient.fullName but the
// backend sends patient.full_name, TypeScript will catch the mismatch at compile time.

export interface Patient {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  dateOfBirth: string;
  age: number;
  gender: string;
  email: string;
  phone: string;
  address: string;
  city: string;
  state: string;
  zipCode: string;
  insuranceProvider: string;
  insurancePolicyNumber: string;
  emergencyContactName: string;
  emergencyContactPhone: string;
  createdAt: string;
  updatedAt: string;
}

export interface PatientListItem {
  id: string;
  fullName: string;
  dateOfBirth: string;
  age: number;
  gender: string;
  phone: string;
  insuranceProvider: string;
  createdAt: string;
}

export interface CreatePatient {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  email: string;
  phone: string;
  address: string;
  city: string;
  state: string;
  zipCode: string;
  insuranceProvider: string;
  insurancePolicyNumber: string;
  emergencyContactName: string;
  emergencyContactPhone: string;
}

export interface Appointment {
  id: string;
  patientId: string;
  patientName: string;
  doctorName: string;
  appointmentDate: string;
  durationMinutes: number;
  status: string;
  type: string;
  notes: string;
  createdAt: string;
}

export interface CreateAppointment {
  patientId: string;
  doctorName: string;
  appointmentDate: string;
  durationMinutes: number;
  type: string;
  notes: string;
}

export interface MedicalRecord {
  id: string;
  patientId: string;
  diagnosis: string;
  treatment: string;
  notes: string;
  recordDate: string;
  doctorName: string;
  createdAt: string;
}

export interface DashboardStats {
  totalPatients: number;
  todayAppointments: number;
  upcomingAppointments: number;
  completedAppointments: number;
  cancelledAppointments: number;
  newPatientsThisMonth: number;
  todaySchedule: Appointment[];
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface AuthResponse {
  token: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  expiresAt: string;
}

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface RegisterCredentials {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  role: string;
}
