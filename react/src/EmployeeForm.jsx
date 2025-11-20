import React, { useState, useEffect } from 'react';
import { EmployeesApi } from './api';

const empty = {
  firstName:'', lastName:'', email:'', phone:'', jobTitle:'', department:'', dateOfJoining:'', salary:''
};

export default function EmployeeForm({ editing, onSaved, onCancel }){
  const [form, setForm] = useState(empty);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(()=>{
    if(editing){
      setForm({
        id: editing.id,
        firstName: editing.firstName || '',
        lastName: editing.lastName || '',
        email: editing.email || '',
        phone: editing.phone || '',
        jobTitle: editing.jobTitle || '',
        department: editing.department || '',
        dateOfJoining: editing.dateOfJoining ? editing.dateOfJoining.split('T')[0] : '',
        salary: editing.salary ?? ''
      });
    } else {
      setForm(empty);
    }
    setError('');
  }, [editing]);

  function setField(k,v){ setForm(f=>({...f,[k]:v})); }

  async function submit(e){
    e.preventDefault();
    setError('');
    if(!form.firstName || !form.lastName || !form.email){
      setError('First name, last name and email are required.');
      return;
    }
    setLoading(true);
    try{
      const payload = {
        firstName: form.firstName,
        lastName: form.lastName,
        email: form.email,
        phone: form.phone || null,
        jobTitle: form.jobTitle || null,
        department: form.department || null,
        dateOfJoining: form.dateOfJoining || null,
        salary: form.salary ? parseFloat(form.salary) : null
      };
      if(editing && editing.id){
        payload.id = editing.id;
        await EmployeesApi.update(editing.id, payload);
      } else {
        await EmployeesApi.create(payload);
      }
      onSaved();
      setForm(empty);
    }catch(err){
      console.error(err);
      setError(err?.body?.message || err.message || 'API error');
    }finally{
      setLoading(false);
    }
  }

  return (
    <form onSubmit={submit}>
      <div className="form-grid">
        <label>First Name<input value={form.firstName} onChange={e=>setField('firstName', e.target.value)} /></label>
        <label>Last Name<input value={form.lastName} onChange={e=>setField('lastName', e.target.value)} /></label>
        <label>Email<input value={form.email} onChange={e=>setField('email', e.target.value)} /></label>
        <label>Phone<input value={form.phone} onChange={e=>setField('phone', e.target.value)} /></label>
        <label>Job Title<input value={form.jobTitle} onChange={e=>setField('jobTitle', e.target.value)} /></label>
        <label>Department<input value={form.department} onChange={e=>setField('department', e.target.value)} /></label>
        <label>Date of Joining<input type="date" value={form.dateOfJoining} onChange={e=>setField('dateOfJoining', e.target.value)} /></label>
        <label>Salary<input type="number" step="0.01" value={form.salary} onChange={e=>setField('salary', e.target.value)} /></label>
        <div style={{display:'flex', alignItems:'end', gap:8}}>
          <button className="btn primary" type="submit" disabled={loading}>{editing ? 'Update' : 'Add Employee'}</button>
          {editing && <button type="button" className="btn ghost" onClick={onCancel}>Cancel</button>}
        </div>
      </div>
      {error && <div style={{color:'#ef4444', marginTop:8}}>{error}</div>}
    </form>
  );
}
