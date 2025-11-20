import React, { useEffect, useState } from 'react';
import { EmployeesApi } from './api';

export default function EmployeeList({ onEdit, refreshKey }){
  const [data, setData] = useState({ items: [], total: 0, page:1, pageSize:10 });
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState('');
  const [department, setDepartment] = useState('');

  async function load(page=1){
    setLoading(true);
    try{
      const res = await EmployeesApi.list({ page, pageSize: data.pageSize, search, department });
      setData(res);
    }catch(err){
      console.error(err);
      alert(err?.body?.message || err.message || 'Failed to load employees');
    }finally{
      setLoading(false);
    }
  }

  useEffect(()=>{ load(1); }, [refreshKey]);

  function pageChange(delta){
    const next = Math.max(1, data.page + delta);
    load(next);
  }

  async function doDelete(id){
    if(!confirm('Delete this employee?')) return;
    try{
      await EmployeesApi.delete(id);
      await load(data.page);
    }catch(err){
      console.error(err);
      alert(err?.body?.message || err.message || 'Failed to delete');
    }
  }

  return (
    <div>
      <div className="controls">
        <input placeholder="Search name or email" value={search} onChange={e=>setSearch(e.target.value)} />
        <input placeholder="Department" value={department} onChange={e=>setDepartment(e.target.value)} />
        <div style={{display:'flex', gap:8}}>
          <button className="btn" onClick={()=>load(1)}>Search</button>
          <button className="btn ghost" onClick={() => { setSearch(''); setDepartment(''); load(1); }}>Clear</button>
        </div>
      </div>

      {loading ? <div className="small">Loading...</div> : (
        <>
          <table className="table" aria-label="Employees">
            <thead>
              <tr>
                <th>Id</th>
                <th>Name</th>
                <th>Email</th>
                <th>Phone</th>
                <th>Job Title</th>
                <th>Department</th>
                <th>Date Of Joining</th>
                <th>Salary</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {data.items.length === 0 ? (
                <tr><td colSpan="9">No employees found.</td></tr>
              ) : data.items.map(emp => (
                <tr key={emp.id}>
                  <td>{emp.id}</td>
                  <td>{emp.firstName} {emp.lastName}</td>
                  <td>{emp.email}</td>
                  <td>{emp.phone}</td>
                  <td>{emp.jobTitle}</td>
                  <td>{emp.department}</td>
                  <td>{emp.dateOfJoining ? emp.dateOfJoining.split('T')[0] : ''}</td>
                  <td>{emp.salary ? Number(emp.salary).toFixed(2) : ''}</td>
                  <td className="actions">
                    <button className="btn" onClick={() => onEdit(emp)}>Edit</button>
                    <button className="btn ghost" onClick={() => doDelete(emp.id)}>Delete</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className="footer">
            <div className="small">Showing {data.items.length} of {data.total}</div>
            <div className="pagination">
              <button className="btn" onClick={() => pageChange(-1)} disabled={data.page<=1}>Prev</button>
              <div className="small">Page {data.page}</div>
              <button className="btn" onClick={() => pageChange(1)} disabled={data.items.length < data.pageSize}>Next</button>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
