import { lazy } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';

import { AppLayout } from './layouts/AppLayout';
import { LoginPage } from './pages/LoginPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { OverviewPage } from './pages/OverviewPage';
import { ProjectLayout } from './pages/ProjectLayout';
import { ProjectsPage } from './pages/ProjectsPage';
import { RegisterPage } from './pages/RegisterPage';
import { useAuthStore } from './store/auth';

// Loaded on first visit. The Suspense boundaries live next to the outlets, so the shell stays on screen.
const MyCalendarPage = lazy(() => import('./pages/MyCalendarPage').then((m) => ({ default: m.MyCalendarPage })));
const NotificationsFeedPage = lazy(() => import('./pages/NotificationsFeedPage').then((m) => ({ default: m.NotificationsFeedPage })));
const WorkItemsPage = lazy(() => import('./pages/project/WorkItemsPage').then((m) => ({ default: m.WorkItemsPage })));
const WikiPage = lazy(() => import('./pages/project/WikiPage').then((m) => ({ default: m.WikiPage })));
const TimePage = lazy(() => import('./pages/project/TimePage').then((m) => ({ default: m.TimePage })));
const MembersPage = lazy(() => import('./pages/project/MembersPage').then((m) => ({ default: m.MembersPage })));
const ProjectSettingsPage = lazy(() => import('./pages/project/ProjectSettingsPage').then((m) => ({ default: m.ProjectSettingsPage })));
const AdministrationPage = lazy(() => import('./pages/settings/AdministrationPage').then((m) => ({ default: m.AdministrationPage })));
const SettingsLayout = lazy(() => import('./pages/settings/SettingsLayout').then((m) => ({ default: m.SettingsLayout })));
const ProfilePage = lazy(() => import('./pages/settings/ProfilePage').then((m) => ({ default: m.ProfilePage })));
const PreferencesPage = lazy(() => import('./pages/settings/PreferencesPage').then((m) => ({ default: m.PreferencesPage })));
const NotificationsPage = lazy(() => import('./pages/settings/NotificationsPage').then((m) => ({ default: m.NotificationsPage })));
const WorkingHoursPage = lazy(() => import('./pages/settings/WorkingHoursPage').then((m) => ({ default: m.WorkingHoursPage })));
const SecurityPasswordPage = lazy(() => import('./pages/settings/SecurityPasswordPage').then((m) => ({ default: m.SecurityPasswordPage })));
const SecuritySessionsPage = lazy(() => import('./pages/settings/SecuritySessionsPage').then((m) => ({ default: m.SecuritySessionsPage })));
const ActivityPage = lazy(() => import('./pages/settings/ActivityPage').then((m) => ({ default: m.ActivityPage })));
const ExportDataPage = lazy(() => import('./pages/settings/ExportDataPage').then((m) => ({ default: m.ExportDataPage })));
const AccountManagementPage = lazy(() => import('./pages/settings/AccountManagementPage').then((m) => ({ default: m.AccountManagementPage })));
const CalendarPage = lazy(() => import('./pages/settings/CalendarPage').then((m) => ({ default: m.CalendarPage })));

function RequireAuth({ children }: { children: React.ReactNode }) {
  const token = useAuthStore((s) => s.token);
  if (!token) return <Navigate to="/login" replace />;
  return <>{children}</>;
}

function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route
        path="/"
        element={
          <RequireAuth>
            <AppLayout />
          </RequireAuth>
        }
      >
        <Route index element={<OverviewPage />} />
        <Route path="projects" element={<ProjectsPage />} />
        <Route path="calendar" element={<MyCalendarPage />} />
        <Route path="notifications" element={<NotificationsFeedPage />} />
        <Route path="administration" element={<AdministrationPage />} />
        <Route path="settings" element={<SettingsLayout />}>
          <Route index element={<Navigate to="profile" replace />} />
          <Route path="profile" element={<ProfilePage />} />
          <Route path="preferences" element={<PreferencesPage />} />
          <Route path="notifications" element={<NotificationsPage />} />
          <Route path="working-hours" element={<WorkingHoursPage />} />
          <Route path="calendar" element={<CalendarPage />} />
          <Route path="security/password" element={<SecurityPasswordPage />} />
          <Route path="security/sessions" element={<SecuritySessionsPage />} />
          <Route path="privacy/activity" element={<ActivityPage />} />
          <Route path="privacy/export" element={<ExportDataPage />} />
          <Route path="account" element={<AccountManagementPage />} />
        </Route>
        <Route path="projects/:projectId" element={<ProjectLayout />}>
          <Route index element={<WorkItemsPage />} />
          <Route path="wiki" element={<WikiPage />} />
          <Route path="time" element={<TimePage />} />
          <Route path="members" element={<MembersPage />} />
          <Route path="settings" element={<ProjectSettingsPage />} />
        </Route>
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}

export default App;
