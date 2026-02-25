// pages/DashboardPage.tsx — The home page after login.
//
// This page gives staff a quick overview of the hospital's activity:
// - Total patients, appointments today, completed visits, upcoming appointments
// - A list of today's appointments for quick reference
//
// It fetches data from TWO API endpoints on mount:
//   1. /api/dashboard/stats → aggregate numbers
//   2. /api/appointments/today → today's appointment list

import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { DashboardStats, Appointment } from '../types';
import { dashboardApi, appointmentsApi } from '../services/api';

export default function DashboardPage() {
  // State for dashboard statistics
  const [stats, setStats] = useState<DashboardStats | null>(null);
  // State for today's appointments list
  const [todayAppointments, setTodayAppointments] = useState<Appointment[]>([]);
  // Loading and error states
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // useEffect runs once when the component first appears on screen.
  // We fetch both stats and today's appointments in parallel.
  useEffect(() => {
    const fetchData = async () => {
      try {
        // Promise.all runs both API calls at the same time (not one after another).
        // This is faster than awaiting each one sequentially.
        const [statsData, appointmentsData] = await Promise.all([
          dashboardApi.getStats(),
          appointmentsApi.getToday(),
        ]);
        setStats(statsData);
        setTodayAppointments(appointmentsData);
      } catch (err) {
        setError('Failed to load dashboard data. Please try again.');
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);  // Empty array = run only once on mount

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-10 w-10 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-red-50 border border-red-200 rounded-lg p-4 text-red-700">
        {error}
      </div>
    );
  }

  // Helper to get a color-coded badge for appointment status
  const getStatusBadge = (status: string) => {
    const colors: Record<string, string> = {
      Scheduled: 'bg-blue-100 text-blue-800',
      Confirmed: 'bg-green-100 text-green-800',
      Completed: 'bg-gray-100 text-gray-800',
      Cancelled: 'bg-red-100 text-red-800',
      NoShow: 'bg-yellow-100 text-yellow-800',
    };
    return colors[status] || 'bg-gray-100 text-gray-800';
  };

  // The 4 stat cards to show at the top
  const statCards = [
    { label: 'Total Patients', value: stats?.totalPatients ?? 0, color: 'bg-blue-500', icon: '👥' },
    { label: "Today's Appointments", value: stats?.todayAppointments ?? 0, color: 'bg-green-500', icon: '📅' },
    { label: 'Completed Visits', value: stats?.completedAppointments ?? 0, color: 'bg-purple-500', icon: '✅' },
    { label: 'Upcoming', value: stats?.upcomingAppointments ?? 0, color: 'bg-orange-500', icon: '⏰' },
  ];

  return (
    <div className="space-y-6">
      {/* ===== STAT CARDS ROW ===== */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {statCards.map((card) => (
          <div key={card.label} className="bg-white rounded-xl shadow-sm border border-gray-200 p-5">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-gray-500">{card.label}</p>
                <p className="text-2xl font-bold text-gray-900 mt-1">{card.value}</p>
              </div>
              <div className={`${card.color} w-12 h-12 rounded-lg flex items-center justify-center text-xl text-white`}>
                {card.icon}
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* ===== TODAY'S APPOINTMENTS TABLE ===== */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-200">
        <div className="px-6 py-4 border-b border-gray-200 flex items-center justify-between">
          <h3 className="text-lg font-semibold text-gray-900">Today's Appointments</h3>
          <Link to="/appointments" className="text-sm text-blue-600 hover:text-blue-800 font-medium">
            View All →
          </Link>
        </div>

        {todayAppointments.length === 0 ? (
          <div className="p-8 text-center text-gray-500">
            <p className="text-4xl mb-2">📋</p>
            <p>No appointments scheduled for today.</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Patient</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Doctor</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Time</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Type</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-200">
                {todayAppointments.map((apt) => (
                  <tr key={apt.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 text-sm font-medium text-gray-900">
                      {apt.patientName || 'Unknown'}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-600">{apt.doctorName}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">
                      {new Date(apt.appointmentDate).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-600">{apt.type}</td>
                    <td className="px-6 py-4">
                      <span className={`inline-flex px-2 py-1 text-xs font-semibold rounded-full ${getStatusBadge(apt.status)}`}>
                        {apt.status}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* ===== QUICK ACTIONS ===== */}
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
        <Link
          to="/patients/new"
          className="bg-white rounded-xl shadow-sm border border-gray-200 p-5 hover:border-blue-300 hover:shadow-md transition group"
        >
          <div className="flex items-center">
            <div className="bg-blue-100 w-10 h-10 rounded-lg flex items-center justify-center text-blue-600 text-lg group-hover:bg-blue-200 transition">
              +
            </div>
            <div className="ml-4">
              <p className="font-medium text-gray-900">Register New Patient</p>
              <p className="text-sm text-gray-500">Add a new patient to the system</p>
            </div>
          </div>
        </Link>
        <Link
          to="/patients"
          className="bg-white rounded-xl shadow-sm border border-gray-200 p-5 hover:border-blue-300 hover:shadow-md transition group"
        >
          <div className="flex items-center">
            <div className="bg-green-100 w-10 h-10 rounded-lg flex items-center justify-center text-green-600 text-lg group-hover:bg-green-200 transition">
              🔍
            </div>
            <div className="ml-4">
              <p className="font-medium text-gray-900">Search Patients</p>
              <p className="text-sm text-gray-500">Find and manage existing patients</p>
            </div>
          </div>
        </Link>
      </div>
    </div>
  );
}
