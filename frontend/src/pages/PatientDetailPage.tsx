// pages/PatientDetailPage.tsx — Re-exports PatientFormPage.
// PatientFormPage handles ALL three modes: create, edit, AND view.
// When the URL is /patients/:id (no /edit, no /new), PatientFormPage
// automatically switches to "view mode" and shows patient details.
// This file exists so the import in App.tsx works cleanly.

export { default } from './PatientFormPage';
