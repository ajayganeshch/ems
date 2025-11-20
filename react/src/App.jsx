import React, { useState } from "react";
import EmployeeForm from "./EmployeeForm";
import EmployeeList from "./EmployeeList";

export default function App() {
  const [editing, setEditing] = useState(null);
  const [refresh, setRefresh] = useState(0);

  return (
    <div className="app">
      <div className="header">
        <div className="brand">
          <div className="logo">EMS</div>
          <div>
            <div className="title">Employee Management System</div>
            <div className="sub">Manage employees — Add, edit, delete</div>
          </div>
        </div>
      </div>

      <div className="card">
        <EmployeeForm
          editing={editing}
          onSaved={() => {
            setEditing(null);
            setRefresh((r) => r + 1);
          }}
          onCancel={() => setEditing(null)}
        />
      </div>

      <div style={{ height: 12 }} />

      <div className="card">
        <EmployeeList onEdit={(e) => setEditing(e)} refreshKey={refresh} />
      </div>
    </div>
  );
}
