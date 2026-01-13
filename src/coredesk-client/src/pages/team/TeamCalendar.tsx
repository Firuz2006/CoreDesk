import { useState, useEffect } from 'react';
import { api } from '../../services/api';
import { LeaveRequestDto, getLeaveTypeName, LeaveStatus } from '../../types/api';

export function TeamCalendar() {
  const [leaves, setLeaves] = useState<LeaveRequestDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get<LeaveRequestDto[]>('/api/leave/team/approved')
      .then(setLeaves)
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

  const today = new Date();
  const upcomingLeaves = leaves.filter(l => new Date(l.endDate) >= today);
  const pastLeaves = leaves.filter(l => new Date(l.endDate) < today);

  return (
    <div>
      <h1 className="mb-4">Team Calendar</h1>

      <div className="card mb-4">
        <div className="card-header">Upcoming & Current Leave</div>
        <div className="card-body">
          {upcomingLeaves.length > 0 ? (
            <table className="table table-sm mb-0">
              <thead>
                <tr>
                  <th>Employee</th>
                  <th>Type</th>
                  <th>Start</th>
                  <th>End</th>
                </tr>
              </thead>
              <tbody>
                {upcomingLeaves.map(leave => (
                  <tr key={leave.id}>
                    <td>{leave.employeeName}</td>
                    <td>{getLeaveTypeName(leave.type)}</td>
                    <td>{new Date(leave.startDate).toLocaleDateString()}</td>
                    <td>{new Date(leave.endDate).toLocaleDateString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <p className="text-muted mb-0">No upcoming leave</p>
          )}
        </div>
      </div>

      <div className="card">
        <div className="card-header">Past Leave (Last 30 days)</div>
        <div className="card-body">
          {pastLeaves.length > 0 ? (
            <table className="table table-sm mb-0">
              <thead>
                <tr>
                  <th>Employee</th>
                  <th>Type</th>
                  <th>Start</th>
                  <th>End</th>
                </tr>
              </thead>
              <tbody>
                {pastLeaves.slice(0, 10).map(leave => (
                  <tr key={leave.id} className="text-muted">
                    <td>{leave.employeeName}</td>
                    <td>{getLeaveTypeName(leave.type)}</td>
                    <td>{new Date(leave.startDate).toLocaleDateString()}</td>
                    <td>{new Date(leave.endDate).toLocaleDateString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <p className="text-muted mb-0">No past leave</p>
          )}
        </div>
      </div>
    </div>
  );
}
