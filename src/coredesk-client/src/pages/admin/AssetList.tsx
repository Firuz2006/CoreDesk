import { useState, useEffect } from 'react';
import { api } from '../../services/api';
import { AssetDto, EmployeeDto, getAssetTypeName, getAssetStatusName, AssetStatus } from '../../types/api';

export function AssetList() {
  const [assets, setAssets] = useState<AssetDto[]>([]);
  const [employees, setEmployees] = useState<EmployeeDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [assignModal, setAssignModal] = useState<{ assetId: number; assetName: string } | null>(null);
  const [selectedEmployee, setSelectedEmployee] = useState('');

  const fetchData = () => {
    Promise.all([
      api.get<AssetDto[]>('/api/assets'),
      api.get<EmployeeDto[]>('/api/employees')
    ])
      .then(([assetsData, employeesData]) => {
        setAssets(assetsData);
        setEmployees(employeesData);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleAssign = async () => {
    if (!assignModal || !selectedEmployee) return;
    try {
      await api.post(`/api/assets/${assignModal.assetId}/assign`, { employeeId: selectedEmployee });
      setAssignModal(null);
      setSelectedEmployee('');
      fetchData();
    } catch (err) {
      alert(err instanceof Error ? err.message : 'Failed to assign');
    }
  };

  const handleUnassign = async (assetId: number) => {
    try {
      await api.post(`/api/assets/${assetId}/unassign`);
      fetchData();
    } catch (err) {
      alert(err instanceof Error ? err.message : 'Failed to unassign');
    }
  };

  const getStatusBadge = (status: AssetStatus) => {
    const colors: Record<AssetStatus, string> = {
      [AssetStatus.Available]: 'success',
      [AssetStatus.Assigned]: 'primary',
      [AssetStatus.Maintenance]: 'warning',
      [AssetStatus.Retired]: 'secondary'
    };
    return colors[status] || 'secondary';
  };

  if (loading) {
    return (
      <div className="d-flex justify-content-center py-5">
        <div className="spinner-border text-primary" role="status" />
      </div>
    );
  }

  return (
    <div>
      <h1 className="mb-4">Asset Management</h1>

      <table className="table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Serial Number</th>
            <th>Type</th>
            <th>Status</th>
            <th>Assigned To</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {assets.map(asset => (
            <tr key={asset.id}>
              <td>{asset.name}</td>
              <td><code>{asset.serialNumber}</code></td>
              <td>{getAssetTypeName(asset.type)}</td>
              <td>
                <span className={`badge bg-${getStatusBadge(asset.status)}`}>
                  {getAssetStatusName(asset.status)}
                </span>
              </td>
              <td>{asset.assignedToName || '-'}</td>
              <td>
                {asset.status === AssetStatus.Available ? (
                  <button
                    className="btn btn-sm btn-outline-primary"
                    onClick={() => setAssignModal({ assetId: asset.id, assetName: asset.name })}
                  >
                    Assign
                  </button>
                ) : asset.status === AssetStatus.Assigned ? (
                  <button
                    className="btn btn-sm btn-outline-secondary"
                    onClick={() => handleUnassign(asset.id)}
                  >
                    Unassign
                  </button>
                ) : null}
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {assignModal && (
        <div className="modal show d-block" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Assign {assignModal.assetName}</h5>
                <button className="btn-close" onClick={() => setAssignModal(null)} />
              </div>
              <div className="modal-body">
                <select
                  className="form-select"
                  value={selectedEmployee}
                  onChange={e => setSelectedEmployee(e.target.value)}
                >
                  <option value="">Select employee...</option>
                  {employees.map(emp => (
                    <option key={emp.id} value={emp.id}>{emp.fullName}</option>
                  ))}
                </select>
              </div>
              <div className="modal-footer">
                <button className="btn btn-secondary" onClick={() => setAssignModal(null)}>
                  Cancel
                </button>
                <button
                  className="btn btn-primary"
                  onClick={handleAssign}
                  disabled={!selectedEmployee}
                >
                  Assign
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
