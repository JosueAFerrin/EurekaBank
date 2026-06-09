import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { API_BASE_URL } from '../config';
import Navbar from './Navbar';
import { Search, CreditCard } from 'lucide-react';
import './Dashboard.css';

export default function Dashboard() {
  const [cuentas, setCuentas] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');
  const { token } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    const fetchCuentas = async () => {
      try {
        const response = await fetch(`${API_BASE_URL}/Cuentas`, {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });

        if (!response.ok) {
          throw new Error('Error al obtener cuentas');
        }

        const data = await response.json();
        setCuentas(data);
      } catch (err) {
        setError(err.message);
      } finally {
        setIsLoading(false);
      }
    };

    if (token) {
      fetchCuentas();
    }
  }, [token]);

  const filteredCuentas = cuentas.filter(cuenta => {
    const accountCode = cuenta.cuentaSesion || '';
    const clientCode = cuenta.codigoCliente || '';
    const clientName = cuenta.nombreCliente || '';
    return accountCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
           clientCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
           clientName.toLowerCase().includes(searchTerm.toLowerCase());
  });

  return (
    <div className="dashboard-page">
      <Navbar />
      <main className="container mt-8">
        <div className="dashboard-header flex justify-between items-center mb-8">
          <div>
            <h1 className="text-3xl font-bold">Cuentas</h1>
            <p className="text-muted mt-2">Gestiona las cuentas de los clientes</p>
          </div>
          
          <div className="search-box flex items-center">
            <Search size={20} className="search-icon text-muted" />
            <input 
              type="text" 
              placeholder="Buscar por número o cliente..." 
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="search-input"
            />
          </div>
        </div>

        {error && <div className="error-message mb-4">{error}</div>}

        {isLoading ? (
          <div className="text-center mt-8 text-muted">Cargando cuentas...</div>
        ) : (
          <div className="accounts-grid">
            {filteredCuentas.map((cuenta) => (
              <div 
                key={cuenta.cuentaSesion} 
                className="account-card card glass cursor-pointer"
                onClick={() => navigate(`/cuentas/${cuenta.cuentaSesion}`)}
              >
                <div className="account-card-header flex justify-between items-center mb-4">
                  <div className="account-icon">
                    <CreditCard size={24} />
                  </div>
                  <span className="account-status font-semibold text-sm">
                    {cuenta.estado === 'ACTIVO' ? '🟢 Activa' : '🔴 Inactiva'}
                  </span>
                </div>
                <h3 className="text-xl font-bold mb-1">{cuenta.cuentaSesion}</h3>
                <p className="text-muted text-sm mb-4">Cliente: {cuenta.nombreCliente || cuenta.codigoCliente}</p>
                <div className="account-balance">
                  <span className="text-sm text-muted block mb-1">Saldo Disponible</span>
                  <span className="text-2xl font-bold text-success">
                    S/ {cuenta.saldo?.toFixed(2)}
                  </span>
                </div>
              </div>
            ))}
            {filteredCuentas.length === 0 && !error && (
              <div className="text-center text-muted col-span-full py-8">
                No se encontraron cuentas.
              </div>
            )}
          </div>
        )}
      </main>
    </div>
  );
}
