import { useState, useEffect } from 'react';
import { api } from '../../services/api';
import { EmployeeDto } from '../../types/api';

export function TeamList() {
  const [team, setTeam] = useState<EmployeeDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get<EmployeeDto[]>('/api/employees/team')
      .then(setTeam)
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
      <h1 className="mb-4">My Team</h1>

      {team.length > 0 ? (
        <div className="row">
          {team.map(member => (
            <div key={member.id} className="col-md-4 mb-3">
              <div className="card">
                <div className="card-body">
                  <h5 className="card-title">{member.fullName}</h5>
                  <p className="card-text text-muted mb-1">{member.email}</p>
                  <p className="card-text">
                    <small className="text-muted">
                      Department: {member.department || 'N/A'}
                    </small>
                  </p>
                  <p className="card-text">
                    <small className="text-muted">
                      Hire Date: {new Date(member.hireDate).toLocaleDateString()}
                    </small>
                  </p>
                </div>
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="alert alert-info">No direct reports</div>
      )}
    </div>
  );
}
