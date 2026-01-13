import { useState, useEffect } from 'react';
import { api } from '../../services/api';
import { EmployeeDto } from '../../types/api';

export function EmployeeList() {
  const [employees, setEmployees] = useState<EmployeeDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get<EmployeeDto[]>('/api/employees')
      .then(setEmployees)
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
      <h1 className="mb-4">Employees</h1>

      <table className="table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Email</th>
            <th>Department</th>
            <th>Manager</th>
            <th>Hire Date</th>
          </tr>
        </thead>
        <tbody>
          {employees.map(emp => (
            <tr key={emp.id}>
              <td>{emp.fullName}</td>
              <td>{emp.email}</td>
              <td>{emp.department || '-'}</td>
              <td>{emp.managerName || '-'}</td>
              <td>{new Date(emp.hireDate).toLocaleDateString()}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
