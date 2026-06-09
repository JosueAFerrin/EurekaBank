import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { LogOut, User } from 'lucide-react';
import './Navbar.css';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar glass">
      <div className="container flex items-center justify-between h-full">
        <div className="navbar-brand font-bold text-xl flex items-center gap-2 cursor-pointer" onClick={() => navigate('/dashboard')}>
          <div className="brand-icon">E</div>
          EurekaBank
        </div>
        
        {user && (
          <div className="navbar-actions flex items-center gap-4">
            <div className="user-info flex items-center gap-2">
              <div className="user-avatar flex items-center justify-center">
                <User size={16} />
              </div>
              <span className="font-semibold text-sm">{user.nombreEmpleado || user.codigoUsuario}</span>
            </div>
            <button onClick={handleLogout} className="btn-logout flex items-center gap-2">
              <LogOut size={18} />
              <span>Salir</span>
            </button>
          </div>
        )}
      </div>
    </nav>
  );
}
