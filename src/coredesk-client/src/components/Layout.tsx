import { Outlet } from 'react-router-dom';
import { NavMenu } from './NavMenu';
import { NotificationToast } from './NotificationToast';
import { useSignalR } from '../hooks/useSignalR';

export function Layout() {
  const { notifications, removeNotification } = useSignalR();

  return (
    <div className="d-flex flex-column min-vh-100">
      <NavMenu />
      <NotificationToast notifications={notifications} onRemove={removeNotification} />
      <main className="container py-4 flex-grow-1">
        <Outlet />
      </main>
      <footer className="bg-light py-3 mt-auto">
        <div className="container text-center text-muted">
          &copy; {new Date().getFullYear()} CoreDesk
        </div>
      </footer>
    </div>
  );
}
