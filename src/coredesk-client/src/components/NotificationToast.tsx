interface Notification {
  id: number;
  title: string;
  message: string;
}

interface Props {
  notifications: Notification[];
  onRemove: (id: number) => void;
}

export function NotificationToast({ notifications, onRemove }: Props) {
  if (notifications.length === 0) return null;

  return (
    <div className="toast-container position-fixed top-0 end-0 p-3" style={{ zIndex: 1100 }}>
      {notifications.map(n => (
        <div key={n.id} className="toast show" role="alert">
          <div className="toast-header">
            <strong className="me-auto">{n.title}</strong>
            <button
              type="button"
              className="btn-close"
              onClick={() => onRemove(n.id)}
            />
          </div>
          <div className="toast-body">{n.message}</div>
        </div>
      ))}
    </div>
  );
}
