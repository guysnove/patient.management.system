// pages/AppointmentsPage.tsx — Manages appointment scheduling and status.
//
// FEATURES:
// - View all appointments or filter to today's appointments only.
// - Create new appointments via a modal dialog.
// - Update appointment status (e.g., mark as Completed or Cancelled).
// - Color-coded status badges for quick visual scanning.
//
// MODAL PATTERN:
// Instead of navigating to a separate page for creating an appointment, we use a
// modal (popup). This keeps the user on the same page and feels faster. The modal
// is controlled by a simple boolean state: showModal true = visible, false = hidden.

import React, { useState, useEffect } from 'react';
import { appointmentsApi, patientsApi } from '../services/api';
import { Appointment, CreateAppointment, PatientListItem } from '../types';

export default function AppointmentsPage() {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Toggle between "All" and "Today" views.
  const [filter, setFilter] = useState<'all' | 'today'>('all');

  // Modal state.
  const [showModal, setShowModal] = useState(false);
  const [patients, setPatients] = useState<PatientListItem[]>([]);
  const [saving, setSaving] = useState(false);

  // New appointment form state.
  const [newAppt, setNewAppt] = useState<CreateAppointment>({
    patientId: '',
    doctorName: '',
    appointmentDate: '',
    durationMinutes: 30,
    type: 'Checkup',
    notes: '',
  });

  // Fetch appointments based on the current filter.
  const fetchAppointments = async () => {
    try {
      setLoading(true);
      setError('');
      const data = filter === 'today'
        ? await appointmentsApi.getToday()
        : await appointmentsApi.getAll();
      setAppointments(data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load appointments');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAppointments();
  }, [filter]);

  // When opening the modal, fetch the patient list for the dropdown.
  const openModal = async () => {
    try {
      const data = await patientsApi.getAll(1, 100); // Get first 100 patients.
      setPatients(data.items);
      setShowModal(true);
    } catch {
      alert('Failed to load patients');
    }
  };

  // Handle new appointment form submission.
  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSaving(true);
      await appointmentsApi.create(newAppt);
      setShowModal(false);
      // Reset form.
      setNewAppt({
        patientId: '',
        doctorName: '',
        appointmentDate: '',
        durationMinutes: 30,
        type: 'Checkup',
        notes: '',
      });
      fetchAppointments(); // Refresh the list.
    } catch (err: any) {
      alert(err.response?.data?.message || 'Failed to create appointment');
    } finally {
      setSaving(false);
    }
  };

  // Update appointment status (e.g., Confirmed → Completed).
  const updateStatus = async (apptId: string, appt: Appointment, newStatus: string) => {
    try {
      await appointmentsApi.update(apptId, {
        patientId: appt.patientId,
        doctorName: appt.doctorName,
        appointmentDate: appt.appointmentDate,
        status: newStatus,
        type: appt.type,
        notes: appt.notes,
      });
      fetchAppointments();
    } catch (err: any) {
      alert(err.response?.data?.message || 'Failed to update status');
    }
  };

  // Returns tailwind classes for each status badge.
  const statusColor = (status: string) => {
    switch (status) {
      case 'Completed': return 'bg-green-100 text-green-700';
      case 'Cancelled': return 'bg-red-100 text-red-700';
      case 'Confirmed': return 'bg-blue-100 text-blue-700';
      case 'NoShow': return 'bg-gray-100 text-gray-700';
      default: return 'bg-yellow-100 text-yellow-700'; // Scheduled
    }
  };

  return (
    <div>
      {/* ===== PAGE HEADER ===== */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center mb-6 gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Appointments</h1>
          <p className="text-sm text-gray-500 mt-1">{appointments.length} appointments</p>
        </div>
        <div className="flex gap-3">
          {/* Filter Toggle */}
          <div className="flex bg-gray-100 rounded-lg p-1">
            <button
              onClick={() => setFilter('all')}
              className={`px-3 py-1 text-sm rounded-md transition-colors ${
                filter === 'all' ? 'bg-white shadow text-gray-900' : 'text-gray-500'
              }`}
            >
              All
            </button>
            <button
              onClick={() => setFilter('today')}
              className={`px-3 py-1 text-sm rounded-md transition-colors ${
                filter === 'today' ? 'bg-white shadow text-gray-900' : 'text-gray-500'
              }`}
            >
              Today
            </button>
          </div>
          <button
            onClick={openModal}
            className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium"
          >
            + New Appointment
          </button>
        </div>
      </div>

      {/* ===== ERROR ===== */}
      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-4">
          {error}
        </div>
      )}

      {/* ===== LOADING ===== */}
      {loading ? (
        <div className="flex justify-center py-12">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
        </div>
      ) : appointments.length > 0 ? (
        /* ===== APPOINTMENTS LIST ===== */
        <div className="space-y-3">
          {appointments.map(appt => (
            <div key={appt.id} className="bg-white rounded-lg shadow p-4 hover:shadow-md transition-shadow">
              <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                {/* Left: Appointment Details */}
                <div className="flex-1">
                  <div className="flex items-center gap-2 mb-1">
                    <h3 className="text-sm font-semibold text-gray-900">
                      {appt.patientName || 'Unknown Patient'}
                    </h3>
                    <span className={`px-2 py-0.5 text-xs rounded-full font-medium ${statusColor(appt.status)}`}>
                      {appt.status}
                    </span>
                    <span className="px-2 py-0.5 text-xs rounded-full bg-purple-100 text-purple-700 font-medium">
                      {appt.type}
                    </span>
                  </div>
                  <p className="text-sm text-gray-600">
                    Dr. {appt.doctorName} · {new Date(appt.appointmentDate).toLocaleString()}
                  </p>
                  {appt.notes && (
                    <p className="text-xs text-gray-400 mt-1">{appt.notes}</p>
                  )}
                </div>

                {/* Right: Status Action Buttons */}
                <div className="flex gap-2">
                  {appt.status !== 'Completed' && appt.status !== 'Cancelled' && (
                    <>
                      {appt.status === 'Scheduled' && (
                        <button
                          onClick={() => updateStatus(appt.id, appt, 'Confirmed')}
                          className="px-3 py-1 text-xs bg-blue-50 text-blue-700 rounded-lg hover:bg-blue-100"
                        >
                          Confirm
                        </button>
                      )}
                      <button
                        onClick={() => updateStatus(appt.id, appt, 'Completed')}
                        className="px-3 py-1 text-xs bg-green-50 text-green-700 rounded-lg hover:bg-green-100"
                      >
                        Complete
                      </button>
                      <button
                        onClick={() => updateStatus(appt.id, appt, 'Cancelled')}
                        className="px-3 py-1 text-xs bg-red-50 text-red-700 rounded-lg hover:bg-red-100"
                      >
                        Cancel
                      </button>
                    </>
                  )}
                </div>
              </div>
            </div>
          ))}
        </div>
      ) : (
        /* ===== EMPTY STATE ===== */
        <div className="text-center py-12 bg-white rounded-lg shadow">
          <p className="text-gray-500 text-lg">
            {filter === 'today' ? 'No appointments scheduled for today.' : 'No appointments found.'}
          </p>
          <button
            onClick={openModal}
            className="inline-block mt-4 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
          >
            Schedule an Appointment
          </button>
        </div>
      )}

      {/* ===== NEW APPOINTMENT MODAL ===== */}
      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center">
          {/* Overlay (darkened background) */}
          <div
            className="absolute inset-0 bg-black bg-opacity-50"
            onClick={() => setShowModal(false)}
          />

          {/* Modal Content */}
          <div className="relative bg-white rounded-lg shadow-xl w-full max-w-md mx-4 p-6">
            <h2 className="text-lg font-semibold text-gray-900 mb-4">New Appointment</h2>

            <form onSubmit={handleCreate} className="space-y-4">
              {/* Patient Select */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Patient <span className="text-red-500">*</span>
                </label>
                <select
                  value={newAppt.patientId}
                  onChange={e => setNewAppt(prev => ({ ...prev, patientId: e.target.value }))}
                  required
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500"
                >
                  <option value="">Select a patient</option>
                  {patients.map(p => (
                    <option key={p.id} value={p.id}>{p.fullName}</option>
                  ))}
                </select>
              </div>

              {/* Doctor Name */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Doctor Name <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={newAppt.doctorName}
                  onChange={e => setNewAppt(prev => ({ ...prev, doctorName: e.target.value }))}
                  required
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500"
                />
              </div>

              {/* Date & Time */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Date & Time <span className="text-red-500">*</span>
                </label>
                <input
                  type="datetime-local"
                  value={newAppt.appointmentDate}
                  onChange={e => setNewAppt(prev => ({ ...prev, appointmentDate: e.target.value }))}
                  required
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500"
                />
              </div>

              {/* Appointment Type */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Type</label>
                <select
                  value={newAppt.type}
                  onChange={e => setNewAppt(prev => ({ ...prev, type: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500"
                >
                  <option value="Checkup">Checkup</option>
                  <option value="FollowUp">Follow Up</option>
                  <option value="Emergency">Emergency</option>
                  <option value="Consultation">Consultation</option>
                  <option value="Surgery">Surgery</option>
                  <option value="LabWork">Lab Work</option>
                </select>
              </div>

              {/* Notes */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Notes</label>
                <input
                  type="text"
                  value={newAppt.notes || ''}
                  onChange={e => setNewAppt(prev => ({ ...prev, notes: e.target.value }))}
                  placeholder="Optional notes..."
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500"
                />
              </div>

              {/* Buttons */}
              <div className="flex justify-end gap-3 pt-2">
                <button
                  type="button"
                  onClick={() => setShowModal(false)}
                  className="px-4 py-2 text-sm text-gray-700 border rounded-lg hover:bg-gray-50"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={saving}
                  className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50"
                >
                  {saving ? 'Creating...' : 'Create Appointment'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
