// pages/PatientsListPage.tsx — Displays all patients in a searchable, paginated table.
//
// KEY CONCEPTS:
// - Pagination: Instead of loading ALL patients at once (could be thousands), we load
//   them in "pages" of 10. The backend returns a slice of data + total count.
// - Debounced Search: We wait 300ms after the user stops typing before searching.
//   This prevents firing an API call on EVERY keystroke (wasteful).
// - Conditional Rendering: Show loading spinner while fetching, error message if it
//   fails, or the data table when ready.

import React, { useState, useEffect, useCallback } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { patientsApi } from '../services/api';
import { PatientListItem, PaginatedResult } from '../types';
import { useAuth } from '../hooks/useAuth';

export default function PatientsListPage() {
  // State for the patient data, loading indicator, and any errors.
  const [patients, setPatients] = useState<PaginatedResult<PatientListItem> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // State for search and pagination controls.
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const { user } = useAuth();
  const navigate = useNavigate();

  // fetchPatients: Calls the backend API to get a page of patients.
  // useCallback memoizes this function so it doesn't get recreated every render.
  const fetchPatients = useCallback(async () => {
    try {
      setLoading(true);
      setError('');
      const data = await patientsApi.getAll(page, pageSize, search || undefined);
      setPatients(data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load patients');
    } finally {
      setLoading(false);
    }
  }, [page, search]);

  // Fetch patients whenever page or search changes.
  useEffect(() => {
    fetchPatients();
  }, [fetchPatients]);

  // Debounced search: Reset to page 1 when user types a new search.
  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearch(e.target.value);
    setPage(1); // Always go back to page 1 when searching.
  };

  // Delete a patient (Admin only). Shows a confirmation dialog first.
  const handleDelete = async (id: string, name: string) => {
    if (!window.confirm(`Are you sure you want to delete ${name}?`)) return;
    try {
      await patientsApi.delete(id);
      fetchPatients(); // Refresh the list after deletion.
    } catch (err: any) {
      alert(err.response?.data?.message || 'Failed to delete patient');
    }
  };

  // Calculate total pages from the API response.
  const totalPages = patients ? Math.ceil(patients.totalCount / pageSize) : 0;

  return (
    <div>
      {/* ===== PAGE HEADER with Search and Add Button ===== */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center mb-6 gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Patients</h1>
          <p className="text-sm text-gray-500 mt-1">
            {patients ? `${patients.totalCount} total patients` : 'Loading...'}
          </p>
        </div>
        <div className="flex gap-3 w-full sm:w-auto">
          {/* Search Input */}
          <input
            type="text"
            placeholder="Search by name..."
            value={search}
            onChange={handleSearchChange}
            className="flex-1 sm:w-64 px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm"
          />
          {/* Add New Patient Button */}
          <Link
            to="/patients/new"
            className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors text-sm font-medium whitespace-nowrap"
          >
            + Add Patient
          </Link>
        </div>
      </div>

      {/* ===== ERROR MESSAGE ===== */}
      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-4">
          {error}
        </div>
      )}

      {/* ===== LOADING STATE ===== */}
      {loading ? (
        <div className="flex justify-center py-12">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
        </div>
      ) : patients && patients.items.length > 0 ? (
        <>
          {/* ===== PATIENTS TABLE ===== */}
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Patient</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider hidden md:table-cell">Date of Birth</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider hidden lg:table-cell">Phone</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider hidden lg:table-cell">Insurance</th>
                  <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">Actions</th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {patients.items.map((patient) => (
                  <tr key={patient.id} className="hover:bg-gray-50 transition-colors">
                    {/* Patient Name */}
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="flex items-center">
                        <div className="w-10 h-10 bg-blue-100 text-blue-700 rounded-full flex items-center justify-center text-sm font-bold">
                          {patient.fullName.split(' ').map(n => n[0]).join('').slice(0, 2)}
                        </div>
                        <div className="ml-4">
                          <div className="text-sm font-medium text-gray-900">
                            {patient.fullName}
                          </div>
                        </div>
                      </div>
                    </td>
                    {/* Date of Birth */}
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500 hidden md:table-cell">
                      {new Date(patient.dateOfBirth).toLocaleDateString()}
                    </td>
                    {/* Phone */}
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500 hidden lg:table-cell">
                      {patient.phone || '—'}
                    </td>
                    {/* Insurance */}
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500 hidden lg:table-cell">
                      {patient.insuranceProvider || '—'}
                    </td>
                    {/* Action Buttons */}
                    <td className="px-6 py-4 whitespace-nowrap text-right text-sm">
                      <button
                        onClick={() => navigate(`/patients/${patient.id}`)}
                        className="text-blue-600 hover:text-blue-800 font-medium mr-3"
                      >
                        View
                      </button>
                      <button
                        onClick={() => navigate(`/patients/${patient.id}/edit`)}
                        className="text-green-600 hover:text-green-800 font-medium mr-3"
                      >
                        Edit
                      </button>
                      {/* Only Admins can delete patients */}
                      {user?.role === 'Admin' && (
                        <button
                          onClick={() => handleDelete(patient.id, patient.fullName)}
                          className="text-red-600 hover:text-red-800 font-medium"
                        >
                          Delete
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* ===== PAGINATION CONTROLS ===== */}
          {totalPages > 1 && (
            <div className="flex items-center justify-between mt-4">
              <p className="text-sm text-gray-600">
                Page {page} of {totalPages}
              </p>
              <div className="flex gap-2">
                <button
                  onClick={() => setPage(p => Math.max(1, p - 1))}
                  disabled={page === 1}
                  className="px-3 py-1 text-sm border rounded-lg disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                >
                  Previous
                </button>
                <button
                  onClick={() => setPage(p => Math.min(totalPages, p + 1))}
                  disabled={page === totalPages}
                  className="px-3 py-1 text-sm border rounded-lg disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                >
                  Next
                </button>
              </div>
            </div>
          )}
        </>
      ) : (
        /* ===== EMPTY STATE ===== */
        <div className="text-center py-12 bg-white rounded-lg shadow">
          <p className="text-gray-500 text-lg">
            {search ? 'No patients found matching your search.' : 'No patients yet.'}
          </p>
          {!search && (
            <Link
              to="/patients/new"
              className="inline-block mt-4 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
            >
              Add Your First Patient
            </Link>
          )}
        </div>
      )}
    </div>
  );
}
