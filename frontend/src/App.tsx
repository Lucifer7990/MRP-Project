import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ProtectedRoute } from '@/features/auth/components/ProtectedRoute';
import { LoginPage } from '@/features/auth/pages/LoginPage';
import { AppShell } from '@/components/layout/AppShell';
import { UserManagementPage } from '@/features/users/pages/UserManagementPage';
import { ProjectListPage } from '@/features/projects/pages/ProjectListPage';
import { ProjectDashboardPage } from '@/features/projects/pages/ProjectDashboardPage';
import { MaterialListPage } from '@/features/materials/components/MaterialListPage';
import GRNListPage from '@/features/grn/GRNListPage';
import SupplierListPage from '@/features/grn/SupplierListPage';
import SubcontractorListPage from '@/features/subcontractors/SubcontractorListPage';
import { RABillListPage, ReportsPage, ExecutiveDashboardPage } from '@/features/billing/BillingPages';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 5 * 60 * 1000,
      retry: 1,
    },
  },
});

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          {/* Public */}
          <Route path="/login" element={<LoginPage />} />
          <Route path="/unauthorized" element={
            <div className="min-h-screen flex items-center justify-center text-white">
              <div className="text-center">
                <h1 className="text-4xl font-bold text-red-400 mb-2">403</h1>
                <p className="text-slate-400">You don't have permission to access this page.</p>
              </div>
            </div>
          } />

          {/* Protected — All authenticated users */}
          <Route element={<ProtectedRoute />}>
            <Route element={<AppShell />}>
              <Route index element={<Navigate to="/dashboard" replace />} />
              <Route path="/dashboard" element={<ExecutiveDashboardPage />} />
              <Route path="/projects" element={<ProjectListPage />} />
              <Route path="/projects/:id" element={<ProjectDashboardPage />} />
              <Route path="/materials" element={<MaterialListPage />} />
              <Route path="/grn" element={<GRNListPage />} />
              <Route path="/suppliers" element={<SupplierListPage />} />
              <Route path="/subcontractors" element={<SubcontractorListPage />} />
              <Route path="/ra-bills" element={<RABillListPage />} />
              <Route path="/reports" element={<ReportsPage />} />

              {/* Admin only */}
              <Route element={<ProtectedRoute allowedRoles={['Admin']} />}>
                <Route path="/users" element={<UserManagementPage />} />
              </Route>
            </Route>
          </Route>

          {/* Fallback */}
          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}

export default App;
