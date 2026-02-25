// pages/PatientFormPage.tsx — Handles creating new patients AND editing existing ones.
//
// HOW IT WORKS:
// - If the URL is /patients/new → we show an empty form (create mode).
// - If the URL is /patients/:id/edit → we load the patient data and pre-fill the form (edit mode).
// - If the URL is /patients/:id → we show the patient details (view mode).
// React Router's useParams() hook tells us which mode we're in based on the URL.
//
// FORM PATTERN:
// We use React's controlled components pattern — every input's value is stored in
// React state, and every change updates that state. This gives us full control over
// the form data and makes validation easy.

import React, { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { patientsApi, appointmentsApi, medicalRecordsApi } from '../services/api';
import { Patient, Appointment, MedicalRecord, CreatePatient } from '../types';

// The empty form state — used when creating a new patient.
const emptyForm: CreatePatient = {
  firstName: '',
  lastName: '',
  dateOfBirth: '',
  gender: '',
  email: '',
  phone: '',
  address: '',
  city: '',
  state: '',
  zipCode: '',
  insuranceProvider: '',
  insurancePolicyNumber: '',
  emergencyContactName: '',
  emergencyContactPhone: '',
};

export default function PatientFormPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const isNew = !id || id === 'new';
  const isEdit = window.location.pathname.endsWith('/edit');
  const isViewMode = !!id && id !== 'new' && !isEdit;

  // Form state.
  const [form, setForm] = useState<CreatePatient>(emptyForm);
  const [loading, setLoading] = useState(!isNew);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  // View mode extra data.
  const [patient, setPatient] = useState<Patient | null>(null);
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [records, setRecords] = useState<MedicalRecord[]>([]);

  // If editing or viewing, fetch the existing patient data.
  useEffect(() => {
    if (isNew) return;

    const fetchPatient = async () => {
      try {
        setLoading(true);
        const data = await patientsApi.getById(id!);
        setPatient(data);
        // Pre-fill the form with existing data for edit mode.
        setForm({
          firstName: data.firstName,
          lastName: data.lastName,
          dateOfBirth: data.dateOfBirth.split('T')[0], // Convert ISO to YYYY-MM-DD for input.
          gender: data.gender,
          email: data.email,
          phone: data.phone || '',
          address: data.address || '',
          city: data.city || '',
          state: data.state || '',
          zipCode: data.zipCode || '',
          insuranceProvider: data.insuranceProvider || '',
          insurancePolicyNumber: data.insurancePolicyNumber || '',
          emergencyContactName: data.emergencyContactName || '',
          emergencyContactPhone: data.emergencyContactPhone || '',
        });

        // For view mode, also fetch related appointments and records.
        if (isViewMode) {
          const [appts, recs] = await Promise.all([
            appointmentsApi.getByPatient(id!),
            medicalRecordsApi.getByPatient(id!),
          ]);
          setAppointments(appts);
          setRecords(recs);
        }
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load patient');
      } finally {
        setLoading(false);
      }
    };

    fetchPatient();
  }, [id, isNew, isViewMode]);

  // Handle form input changes — works for ALL inputs because we use the name attribute.
  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    setForm(prev => ({ ...prev, [e.target.name]: e.target.value }));
  };

  // Handle form submission (create or update).
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault(); // Prevent the browser from reloading the page.
    try {
      setSaving(true);
      setError('');
      if (isNew) {
        await patientsApi.create(form);
      } else {
        await patientsApi.update(id!, form);
      }
      navigate('/patients'); // Go back to the list after saving.
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to save patient');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center py-12">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  // ==================== VIEW MODE ====================
  if (isViewMode && patient) {
    return (
      <div>
        {/* Back button and action links */}
        <div className="flex justify-between items-center mb-6">
          <Link to="/patients" className="text-blue-600 hover:text-blue-800 text-sm">
            ← Back to Patients
          </Link>
          <Link
            to={`/patients/${id}/edit`}
            className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm"
          >
            Edit Patient
          </Link>
        </div>

        {/* Patient Info Card */}
        <div className="bg-white rounded-lg shadow p-6 mb-6">
          <div className="flex items-center mb-6">
            <div className="w-16 h-16 bg-blue-100 text-blue-700 rounded-full flex items-center justify-center text-2xl font-bold">
              {patient.firstName[0]}{patient.lastName[0]}
            </div>
            <div className="ml-4">
              <h1 className="text-2xl font-bold text-gray-900">{patient.firstName} {patient.lastName}</h1>
              <p className="text-gray-500">{patient.gender} · Age {patient.age}</p>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <InfoItem label="Email" value={patient.email} />
            <InfoItem label="Phone" value={patient.phone} />
            <InfoItem label="Date of Birth" value={new Date(patient.dateOfBirth).toLocaleDateString()} />
            <InfoItem label="Address" value={patient.address} />
            <InfoItem label="Insurance Provider" value={patient.insuranceProvider} />
            <InfoItem label="Policy Number" value={patient.insurancePolicyNumber} />
            <InfoItem label="Emergency Contact" value={patient.emergencyContactName} />
            <InfoItem label="Emergency Phone" value={patient.emergencyContactPhone} />
          </div>
        </div>

        {/* Appointments Section */}
        <div className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Appointments ({appointments.length})</h2>
          {appointments.length > 0 ? (
            <div className="space-y-3">
              {appointments.map(appt => (
                <div key={appt.id} className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div>
                    <p className="text-sm font-medium text-gray-900">
                      {appt.type} with {appt.doctorName}
                    </p>
                    <p className="text-xs text-gray-500">
                      {new Date(appt.appointmentDate).toLocaleString()}
                    </p>
                    {appt.notes && <p className="text-xs text-gray-400 mt-1">{appt.notes}</p>}
                  </div>
                  <span className={`px-2 py-1 text-xs rounded-full font-medium ${
                    appt.status === 'Completed' ? 'bg-green-100 text-green-700' :
                    appt.status === 'Cancelled' ? 'bg-red-100 text-red-700' :
                    appt.status === 'Confirmed' ? 'bg-blue-100 text-blue-700' :
                    'bg-yellow-100 text-yellow-700'
                  }`}>
                    {appt.status}
                  </span>
                </div>
              ))}
            </div>
          ) : (
            <p className="text-gray-500 text-sm">No appointments found.</p>
          )}
        </div>

        {/* Medical Records Section */}
        <div className="bg-white rounded-lg shadow p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Medical Records ({records.length})</h2>
          {records.length > 0 ? (
            <div className="space-y-3">
              {records.map(record => (
                <div key={record.id} className="p-3 bg-gray-50 rounded-lg">
                  <div className="flex justify-between items-start">
                    <div>
                      <p className="text-sm font-medium text-gray-900">{record.diagnosis}</p>
                      <p className="text-xs text-gray-500 mt-1">Treatment: {record.treatment}</p>
                      {record.notes && <p className="text-xs text-gray-400 mt-1">{record.notes}</p>}
                    </div>
                    <span className="text-xs text-gray-400">
                      {new Date(record.recordDate).toLocaleDateString()}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <p className="text-gray-500 text-sm">No medical records found.</p>
          )}
        </div>
      </div>
    );
  }

  // ==================== CREATE / EDIT MODE ====================
  return (
    <div className="max-w-2xl mx-auto">
      {/* Back button */}
      <Link to="/patients" className="text-blue-600 hover:text-blue-800 text-sm">
        ← Back to Patients
      </Link>

      <h1 className="text-2xl font-bold text-gray-900 mt-4 mb-6">
        {isNew ? 'Add New Patient' : 'Edit Patient'}
      </h1>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-4">
          {error}
        </div>
      )}

      {/* The Patient Form */}
      <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow p-6 space-y-6">
        {/* Personal Information Section */}
        <div>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Personal Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <FormInput label="First Name" name="firstName" value={form.firstName} onChange={handleChange} required />
            <FormInput label="Last Name" name="lastName" value={form.lastName} onChange={handleChange} required />
            <FormInput label="Date of Birth" name="dateOfBirth" type="date" value={form.dateOfBirth} onChange={handleChange} required />
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Gender</label>
              <select
                name="gender"
                value={form.gender}
                onChange={handleChange}
                required
                className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm"
              >
                <option value="">Select gender</option>
                <option value="Male">Male</option>
                <option value="Female">Female</option>
                <option value="Other">Other</option>
              </select>
            </div>
          </div>
        </div>

        {/* Contact Information Section */}
        <div>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Contact Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <FormInput label="Email" name="email" type="email" value={form.email} onChange={handleChange} required />
            <FormInput label="Phone" name="phone" type="tel" value={form.phone || ''} onChange={handleChange} />
            <div className="md:col-span-2">
              <FormInput label="Address" name="address" value={form.address || ''} onChange={handleChange} />
            </div>
            <FormInput label="City" name="city" value={form.city || ''} onChange={handleChange} />
            <FormInput label="State" name="state" value={form.state || ''} onChange={handleChange} />
            <FormInput label="Zip Code" name="zipCode" value={form.zipCode || ''} onChange={handleChange} />
          </div>
        </div>

        {/* Insurance Information Section */}
        <div>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Insurance Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <FormInput label="Insurance Provider" name="insuranceProvider" value={form.insuranceProvider || ''} onChange={handleChange} />
            <FormInput label="Policy Number" name="insurancePolicyNumber" value={form.insurancePolicyNumber || ''} onChange={handleChange} />
          </div>
        </div>

        {/* Emergency Contact Section */}
        <div>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Emergency Contact</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <FormInput label="Contact Name" name="emergencyContactName" value={form.emergencyContactName || ''} onChange={handleChange} />
            <FormInput label="Contact Phone" name="emergencyContactPhone" type="tel" value={form.emergencyContactPhone || ''} onChange={handleChange} />
          </div>
        </div>

        {/* Submit Button */}
        <div className="flex justify-end gap-3 pt-4 border-t">
          <button
            type="button"
            onClick={() => navigate('/patients')}
            className="px-4 py-2 text-sm text-gray-700 border rounded-lg hover:bg-gray-50"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={saving}
            className="px-6 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50"
          >
            {saving ? 'Saving...' : isNew ? 'Create Patient' : 'Save Changes'}
          </button>
        </div>
      </form>
    </div>
  );
}

// ===== REUSABLE HELPER COMPONENTS =====

// A simple label + value display for the view mode.
function InfoItem({ label, value }: { label: string; value?: string }) {
  return (
    <div>
      <p className="text-xs font-medium text-gray-400 uppercase">{label}</p>
      <p className="text-sm text-gray-900 mt-1">{value || '—'}</p>
    </div>
  );
}

// A reusable form input that handles label, required indicator, and styling.
function FormInput({
  label, name, value, onChange, type = 'text', required = false,
}: {
  label: string;
  name: string;
  value: string;
  onChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  type?: string;
  required?: boolean;
}) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-700 mb-1">
        {label} {required && <span className="text-red-500">*</span>}
      </label>
      <input
        type={type}
        name={name}
        value={value}
        onChange={onChange}
        required={required}
        className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm"
      />
    </div>
  );
}
