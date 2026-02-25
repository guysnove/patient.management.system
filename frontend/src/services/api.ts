// services/api.ts — The API service layer.
// This file centralizes ALL communication with the backend.
// Instead of every component making its own HTTP calls (messy and duplicated),
// they all go through these functions. If the API URL changes, you only fix it HERE.

import axios from 'axios';
import {
  Patient, PatientListItem, CreatePatient, Appointment, CreateAppointment,
  MedicalRecord, DashboardStats, PaginatedResult, AuthResponse,
  LoginCredentials, RegisterCredentials
} from '../types';

// Create an Axios instance with default settings.
// Every request made through this instance will automatically include
// the base URL and the Authorization header (JWT token).
const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000/api',
  headers: { 'Content-Type': 'application/json' },
});

// REQUEST INTERCEPTOR: runs BEFORE every request is sent.
// It attaches the JWT token from localStorage to the Authorization header.
// This way, you don't have to manually add the token to every single API call.
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// RESPONSE INTERCEPTOR: runs AFTER every response is received.
// If we get a 401 (Unauthorized), the token is expired or invalid.
// We clear local storage and redirect to the login page.
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// ===== AUTH API =====
export const authApi = {
  login: async (credentials: LoginCredentials): Promise<AuthResponse> => {
    const { data } = await api.post<AuthResponse>('/auth/login', credentials);
    return data;
  },
  register: async (credentials: RegisterCredentials): Promise<AuthResponse> => {
    const { data } = await api.post<AuthResponse>('/auth/register', credentials);
    return data;
  },
};

// ===== PATIENTS API =====
export const patientsApi = {
  getAll: async (page = 1, pageSize = 10, search?: string): Promise<PaginatedResult<PatientListItem>> => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (search) params.append('search', search);
    const { data } = await api.get<PaginatedResult<PatientListItem>>(`/patients?${params}`);
    return data;
  },
  getById: async (id: string): Promise<Patient> => {
    const { data } = await api.get<Patient>(`/patients/${id}`);
    return data;
  },
  create: async (patient: CreatePatient): Promise<Patient> => {
    const { data } = await api.post<Patient>('/patients', patient);
    return data;
  },
  update: async (id: string, patient: CreatePatient): Promise<Patient> => {
    const { data } = await api.put<Patient>(`/patients/${id}`, patient);
    return data;
  },
  delete: async (id: string): Promise<void> => {
    await api.delete(`/patients/${id}`);
  },
};

// ===== APPOINTMENTS API =====
export const appointmentsApi = {
  getAll: async (): Promise<Appointment[]> => {
    const { data } = await api.get<Appointment[]>('/appointments');
    return data;
  },
  getByPatient: async (patientId: string): Promise<Appointment[]> => {
    const { data } = await api.get<Appointment[]>(`/appointments/patient/${patientId}`);
    return data;
  },
  getToday: async (): Promise<Appointment[]> => {
    const { data } = await api.get<Appointment[]>('/appointments/today');
    return data;
  },
  create: async (appointment: CreateAppointment): Promise<Appointment> => {
    const { data } = await api.post<Appointment>('/appointments', appointment);
    return data;
  },
  update: async (id: string, appointment: any): Promise<Appointment> => {
    const { data } = await api.put<Appointment>(`/appointments/${id}`, appointment);
    return data;
  },
  delete: async (id: string): Promise<void> => {
    await api.delete(`/appointments/${id}`);
  },
};

// ===== MEDICAL RECORDS API =====
export const medicalRecordsApi = {
  getByPatient: async (patientId: string): Promise<MedicalRecord[]> => {
    const { data } = await api.get<MedicalRecord[]>(`/medicalrecords/patient/${patientId}`);
    return data;
  },
  create: async (record: any): Promise<MedicalRecord> => {
    const { data } = await api.post<MedicalRecord>('/medicalrecords', record);
    return data;
  },
};

// ===== DASHBOARD API =====
export const dashboardApi = {
  getStats: async (): Promise<DashboardStats> => {
    const { data } = await api.get<DashboardStats>('/dashboard/stats');
    return data;
  },
};

export default api;
