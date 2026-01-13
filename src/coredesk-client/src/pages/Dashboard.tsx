import { useState, useEffect } from 'react';
import { useAuth } from '../contexts/AuthContext';
import { api } from '../services/api';
import { AssetDto, LeaveBalanceDto, NotificationDto, getAssetTypeName, getAssetStatusName } from '../types/api';

export function Dashboard() {
  const { user } = useAuth();
  const [assets, setAssets] = useState<AssetDto[]>([]);
  const [balance, setBalance] = useState<LeaveBalanceDto | null>(null);
  const [notifications, setNotifications] = useState<NotificationDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      api.get<AssetDto[]>('/api/assets/my'),
      api.get<LeaveBalanceDto>('/api/leave/balance'),
      api.get<NotificationDto[]>('/api/notifications/my')
    ])
      .then(([assetsData, balanceData, notificationsData]) => {
        setAssets(assetsData);
        setBalance(balanceData);
        setNotifications(notificationsData);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  if (loading) {
    return (
      <div className="d-flex justify-content-center py-5">
        <div className="spinner-border text-primary" role="status" />
      </div>
    );
  }

  return (
    <div>
      <h1 className="mb-4">Welcome, {user?.fullName}</h1>

      <div className="row">
        <div className="col-md-4 mb-4">
          <div className="card h-100">
            <div className="card-header">Leave Balance</div>
            <div className="card-body">
              {balance ? (
                <div>
                  <div className="row text-center">
                    <div className="col">
                      <h3 className="text-primary">{balance.totalDays}</h3>
                      <small className="text-muted">Total</small>
                    </div>
                    <div className="col">
                      <h3 className="text-warning">{balance.usedDays}</h3>
                      <small className="text-muted">Used</small>
                    </div>
                    <div className="col">
                      <h3 className="text-success">{balance.remainingDays}</h3>
                      <small className="text-muted">Remaining</small>
                    </div>
                  </div>
                </div>
              ) : (
                <p className="text-muted">No balance data</p>
              )}
            </div>
          </div>
        </div>

        <div className="col-md-8 mb-4">
          <div className="card h-100">
            <div className="card-header">My Assets</div>
            <div className="card-body">
              {assets.length > 0 ? (
                <table className="table table-sm mb-0">
                  <thead>
                    <tr>
                      <th>Name</th>
                      <th>Type</th>
                      <th>Serial</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {assets.map(asset => (
                      <tr key={asset.id}>
                        <td>{asset.name}</td>
                        <td>{getAssetTypeName(asset.type)}</td>
                        <td><code>{asset.serialNumber}</code></td>
                        <td>
                          <span className={`badge bg-${asset.status === 1 ? 'success' : 'secondary'}`}>
                            {getAssetStatusName(asset.status)}
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              ) : (
                <p className="text-muted mb-0">No assets assigned</p>
              )}
            </div>
          </div>
        </div>
      </div>

      <div className="card">
        <div className="card-header">Recent Notifications</div>
        <div className="card-body">
          {notifications.length > 0 ? (
            <ul className="list-group list-group-flush">
              {notifications.map(n => (
                <li key={n.id} className="list-group-item">
                  <strong>{n.title}</strong>
                  <p className="mb-0 text-muted">{n.message}</p>
                  <small className="text-muted">
                    {new Date(n.createdAt).toLocaleString()}
                  </small>
                </li>
              ))}
            </ul>
          ) : (
            <p className="text-muted mb-0">No notifications</p>
          )}
        </div>
      </div>
    </div>
  );
}
