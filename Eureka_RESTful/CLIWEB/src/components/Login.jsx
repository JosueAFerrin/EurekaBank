import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { LogIn } from 'lucide-react';
import './Login.css';

export default function Login() {
  const [codigoUsuario, setCodigoUsuario] = useState('');
  const [clave, setClave] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      await login(codigoUsuario, clave);
      navigate('/dashboard');
    } catch (err) {
      setError(err.message);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="login-container flex items-center justify-center">
      <div className="card glass login-card">
        <div className="login-header text-center mb-8">
          <div className="logo-container mx-auto mb-4 flex items-center justify-center">
            <LogIn size={32} color="var(--primary)" />
          </div>
          <h1 className="text-2xl font-bold">EurekaBank</h1>
          <p className="text-muted mt-2">Bienvenido a tu banca digital</p>
        </div>

        {error && <div className="error-message mb-4">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="input-group">
            <label htmlFor="codigoUsuario">Usuario</label>
            <input
              id="codigoUsuario"
              type="text"
              placeholder="Ingresa tu código de usuario"
              value={codigoUsuario}
              onChange={(e) => setCodigoUsuario(e.target.value)}
              required
            />
          </div>

          <div className="input-group">
            <label htmlFor="clave">Contraseña</label>
            <input
              id="clave"
              type="password"
              placeholder="••••••••"
              value={clave}
              onChange={(e) => setClave(e.target.value)}
              required
            />
          </div>

          <button 
            type="submit" 
            className="btn-primary w-full mt-4 flex justify-center items-center gap-2"
            disabled={isLoading}
          >
            {isLoading ? 'Iniciando sesión...' : 'Ingresar'}
          </button>
        </form>
      </div>
    </div>
  );
}
