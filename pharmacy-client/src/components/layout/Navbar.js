import React from 'react';
import { useAuth } from '../../context/AuthContext';

export default function Navbar({ activeTab, onTabChange }) {
  const { user, logout } = useAuth();
  const canManage = user.role === 'Admin' || user.role === 'Manager';

  return (
    <>
      <header className="app-header">
        <h1>💊 ABC Pharmacy</h1>
        <div className="user-bar">
          <span className="user-info">
            {user.username}{' '}
            <span className={`role-badge role-${user.role.toLowerCase()}`}>
              {user.role}
            </span>
          </span>
          <button className="btn btn-small btn-logout" onClick={logout}>
            Logout
          </button>
        </div>
      </header>

      <nav className="tab-nav">
        <button
          className={`tab-btn ${activeTab === 'list' ? 'active' : ''}`}
          onClick={() => onTabChange('list')}
        >
          Medicine List
        </button>
        {canManage && (
          <button
            className={`tab-btn ${activeTab === 'add' ? 'active' : ''}`}
            onClick={() => onTabChange('add')}
          >
            Add Medicine
          </button>
        )}
        <button
          className={`tab-btn ${activeTab === 'sales' ? 'active' : ''}`}
          onClick={() => onTabChange('sales')}
        >
          Sales
        </button>
      </nav>
    </>
  );
}
