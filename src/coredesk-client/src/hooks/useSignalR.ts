import { useEffect, useRef, useCallback, useState } from 'react';
import { HubConnectionBuilder, HubConnection, HubConnectionState } from '@microsoft/signalr';
import { useAuth } from '../contexts/AuthContext';

interface Notification {
  id: number;
  title: string;
  message: string;
}

export function useSignalR() {
  const { token, isAuthenticated } = useAuth();
  const connectionRef = useRef<HubConnection | null>(null);
  const [notifications, setNotifications] = useState<Notification[]>([]);

  const removeNotification = useCallback((id: number) => {
    setNotifications(prev => prev.filter(n => n.id !== id));
  }, []);

  useEffect(() => {
    if (!isAuthenticated || !token) return;

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/notification', {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect()
      .build();

    connection.on('ReceiveNotification', (title: string, message: string) => {
      const id = Date.now();
      setNotifications(prev => [...prev, { id, title, message }]);
      setTimeout(() => removeNotification(id), 5000);
    });

    connection.start().catch(console.error);
    connectionRef.current = connection;

    return () => {
      if (connectionRef.current?.state === HubConnectionState.Connected) {
        connectionRef.current.stop();
      }
    };
  }, [isAuthenticated, token, removeNotification]);

  return { notifications, removeNotification };
}
