import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../../services/api';
import { LeaveRequestDto, getLeaveTypeName, getLeaveStatusName, LeaveStatus } from '../../types/api';

export function MyLeaves() {
  const [leaves, setLeaves] = useState<LeaveRequestDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get<LeaveRequestDto[]>('/api/leave')
      .then(setLeaves)
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  const getStatusBadge = (status: LeaveStatus) => {
    const colors: Record<LeaveStatus, string> = {
      [LeaveStatus.Pending]: 'warning',
      [LeaveStatus.Approved]: 'success',
      [LeaveStatus.Rejected]: 'danger',
      [LeaveStatus.Cancelled]: 'secondary'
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
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h1>My Leave Requests</h1>
        <Link to="/leave/create" className="btn btn-primary">Request Leave</Link>
      </div>

      {leaves.length > 0 ? (
        <table className="table">
          <thead>
            <tr>
              <th>Type</th>
              <th>Start Date</th>
              <th>End Date</th>
              <th>Status</th>
              <th>Reviewed By</th>
            </tr>
          </thead>
          <tbody>
            {leaves.map(leave => (
              <tr key={leave.id}>
                <td>{getLeaveTypeName(leave.type)}</td>
                <td>{new Date(leave.startDate).toLocaleDateString()}</td>
                <td>{new Date(leave.endDate).toLocaleDateString()}</td>
                <td>
                  <span className={`badge bg-${getStatusBadge(leave.status)}`}>
                    {getLeaveStatusName(leave.status)}
                  </span>
                </td>
                <td>{leave.reviewedByName || '-'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      ) : (
        <div className="alert alert-info">No leave requests found</div>
      )}
    </div>
  );
}
