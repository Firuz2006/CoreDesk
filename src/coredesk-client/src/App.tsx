import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { Login } from './pages/Login';
import { Dashboard } from './pages/Dashboard';
import { MyLeaves } from './pages/leave/MyLeaves';
import { CreateLeave } from './pages/leave/CreateLeave';
import { ReviewLeaves } from './pages/leave/ReviewLeaves';
import { TeamList } from './pages/team/TeamList';
import { TeamCalendar } from './pages/team/TeamCalendar';
import { AssetList } from './pages/admin/AssetList';
import { EmployeeList } from './pages/admin/EmployeeList';
import { BroadcastNotification } from './pages/admin/BroadcastNotification';

function AppRoutes() {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="d-flex justify-content-center align-items-center min-vh-100">
        <div className="spinner-border text-primary" role="status">
          <span className="visually-hidden">Loading...</span>
        </div>
      </div>
    );
  }

  return (
    <Routes>
      <Route
        path="/login"
        element={isAuthenticated ? <Navigate to="/" replace /> : <Login />}
      />
      <Route
        element={
          <ProtectedRoute>
            <Layout />
          </ProtectedRoute>
        }
      >
        <Route path="/" element={<Dashboard />} />
        <Route path="/leave" element={<MyLeaves />} />
        <Route path="/leave/create" element={<CreateLeave />} />
        <Route
          path="/leave/review"
          element={
            <ProtectedRoute requiredRole="Manager">
              <ReviewLeaves />
            </ProtectedRoute>
          }
        />
        <Route
          path="/team"
          element={
            <ProtectedRoute requiredRole="Manager">
              <TeamList />
            </ProtectedRoute>
          }
        />
        <Route
          path="/team/calendar"
          element={
            <ProtectedRoute requiredRole="Manager">
              <TeamCalendar />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin/assets"
          element={
            <ProtectedRoute requiredRole="Admin">
              <AssetList />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin/employees"
          element={
            <ProtectedRoute requiredRole="Admin">
              <EmployeeList />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin/broadcast"
          element={
            <ProtectedRoute requiredRole="Admin">
              <BroadcastNotification />
            </ProtectedRoute>
          }
        />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <AppRoutes />
      </AuthProvider>
    </BrowserRouter>
  );
}
