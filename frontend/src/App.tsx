// App.tsx — The "traffic controller" of our application.
//
// WHAT THIS FILE DOES:
// React Router lets us have multiple "pages" in a single-page app.
// When the user navigates to /patients, React Router shows the PatientsListPage.
// When they go to /login, it shows LoginPage. No full page reload needed!
//
// We also set up "route protection" here. If a user hasn't logged in,
// they get redirected to /login no matter what URL they try to visit.

import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './hooks/useAuth';

// Import all our page components
import LoginPage from './pages/LoginPage';
import DashboardPage from './pages/DashboardPage';
import PatientsListPage from './pages/PatientsListPage';
import PatientFormPage from './pages/PatientFormPage';
import PatientDetailPage from './pages/PatientDetailPage';
import AppointmentsPage from './pages/AppointmentsPage';
import Layout from './components/layout/Layout';

// ProtectedRoute — A wrapper that checks if the user is logged in.
// If NOT logged in → redirect to /login.
// If logged in → show the requested page inside the Layout (sidebar + header).
function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated, isLoading } = useAuth();

  // While checking localStorage for a saved token, show a loading spinner.
  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-screen bg-gray-100">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  // Not logged in? Send them to the login page.
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  // Logged in? Wrap the page in our Layout (sidebar + header).
  return <Layout>{children}</Layout>;
}

// The main App component that wires everything together.
function AppRoutes() {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-screen bg-gray-100">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  return (
    <Routes>
      {/* Public route — anyone can see the login page */}
      <Route 
        path="/login" 
        element={isAuthenticated ? <Navigate to="/" replace /> : <LoginPage />} 
      />

      {/* Protected routes — only logged-in users can see these */}
      <Route path="/" element={<ProtectedRoute><DashboardPage /></ProtectedRoute>} />
      <Route path="/patients" element={<ProtectedRoute><PatientsListPage /></ProtectedRoute>} />
      <Route path="/patients/new" element={<ProtectedRoute><PatientFormPage /></ProtectedRoute>} />
      <Route path="/patients/:id/edit" element={<ProtectedRoute><PatientFormPage /></ProtectedRoute>} />
      <Route path="/patients/:id" element={<ProtectedRoute><PatientDetailPage /></ProtectedRoute>} />
      <Route path="/appointments" element={<ProtectedRoute><AppointmentsPage /></ProtectedRoute>} />

      {/* Catch-all: any unknown URL redirects to dashboard */}
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    // BrowserRouter enables URL-based routing in the browser.
    // AuthProvider makes login state available to ALL components.
    <BrowserRouter>
      <AuthProvider>
        <AppRoutes />
      </AuthProvider>
    </BrowserRouter>
  );
}
