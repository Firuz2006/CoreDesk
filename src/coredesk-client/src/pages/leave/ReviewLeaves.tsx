import { useState, useEffect } from 'react';
import { api } from '../../services/api';
import { LeaveRequestDto, getLeaveTypeName } from '../../types/api';

export function ReviewLeaves() {
  const [leaves, setLeaves] = useState<LeaveRequestDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState<number | null>(null);

  const fetchPending = () => {
    api.get<LeaveRequestDto[]>('/api/leave/pending')
      .then(setLeaves)
      .catch(console.error)
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    fetchPending();
  }, []);

  const handleAction = async (id: number, action: 'approve' | 'reject') => {
    setActionLoading(id);
    try {
      await api.post(`/api/leave/${id}/${action}`);
      fetchPending();
    } catch (err) {
      alert(err instanceof Error ? err.message : 'Action failed');
    } finally {
      setActionLoading(null);
    }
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
      <h1 className="mb-4">Review Leave Requests</h1>

      {leaves.length > 0 ? (
        <table className="table">
          <thead>
            <tr>
              <th>Employee</th>
              <th>Type</th>
              <th>Start Date</th>
              <th>End Date</th>
              <th>Reason</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {leaves.map(leave => (
              <tr key={leave.id}>
                <td>{leave.employeeName}</td>
                <td>{getLeaveTypeName(leave.type)}</td>
                <td>{new Date(leave.startDate).toLocaleDateString()}</td>
                <td>{new Date(leave.endDate).toLocaleDateString()}</td>
                <td>{leave.reason || '-'}</td>
                <td>
                  <div className="btn-group btn-group-sm">
                    <button
                      className="btn btn-success"
                      onClick={() => handleAction(leave.id, 'approve')}
                      disabled={actionLoading === leave.id}
                    >
                      Approve
                    </button>
                    <button
                      className="btn btn-danger"
                      onClick={() => handleAction(leave.id, 'reject')}
                      disabled={actionLoading === leave.id}
                    >
                      Reject
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      ) : (
        <div className="alert alert-info">No pending leave requests</div>
      )}
    </div>
  );
}
