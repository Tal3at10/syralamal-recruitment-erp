import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

export const Navbar: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="navbar-brand">
          نظام ERP الاستقدام
        </Link>

        <div className="navbar-menu">
          <Link to="/" className="nav-link">لوحة التحكم</Link>
          <Link to="/customers" className="nav-link">العملاء</Link>
          <Link to="/orders" className="nav-link">الطلبات</Link>
          <Link to="/offices" className="nav-link">المكاتب</Link>
        </div>

        <div className="navbar-user">
          <span className="user-name">{user?.name}</span>
          <span className="user-role">({user?.role})</span>
          <button onClick={handleLogout} className="btn btn-sm btn-outline">
            تسجيل الخروج
          </button>
        </div>
      </div>
    </nav>
  );
};
