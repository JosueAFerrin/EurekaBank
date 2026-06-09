import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { API_BASE_URL } from '../config';
import Navbar from './Navbar';
import TransactionModal from './TransactionModal';
import { ArrowLeft, ArrowUpRight, ArrowDownRight, RefreshCw, Plus } from 'lucide-react';
import './AccountDetails.css';

export default function AccountDetails() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { token } = useAuth();
  
  const [cuenta, setCuenta] = useState(null);
  const [movimientos, setMovimientos] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');
  const [isModalOpen, setIsModalOpen] = useState(false);

  const fetchDetails = async () => {
    setIsLoading(true);
    try {
      const [resCuenta, resMovimientos] = await Promise.all([
        fetch(`${API_BASE_URL}/Cuentas/${id}`, { headers: { 'Authorization': `Bearer ${token}` } }),
        fetch(`${API_BASE_URL}/Movimientos/cuenta/${id}`, { headers: { 'Authorization': `Bearer ${token}` } })
      ]);

      if (!resCuenta.ok) throw new Error('Error al obtener los detalles de la cuenta');
      if (!resMovimientos.ok) throw new Error('Error al obtener los movimientos');

      const dataCuenta = await resCuenta.json();
      const dataMovimientos = await resMovimientos.json();

      setCuenta(dataCuenta);
      setMovimientos(dataMovimientos);
    } catch (err) {
      setError(err.message);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (token && id) {
      fetchDetails();
    }
  }, [token, id]);

  const handleTransactionSuccess = () => {
    setIsModalOpen(false);
    fetchDetails(); // Refresh after transaction
  };

  if (isLoading) {
    return (
      <div className="account-details-page">
        <Navbar />
        <div className="container mt-8 text-center text-muted">Cargando detalles...</div>
      </div>
    );
  }

  if (error || !cuenta) {
    return (
      <div className="account-details-page">
        <Navbar />
        <div className="container mt-8">
          <button onClick={() => navigate('/dashboard')} className="flex items-center gap-2 mb-4 text-primary">
            <ArrowLeft size={20} /> Volver
          </button>
          <div className="error-message">{error || 'No se encontró la cuenta'}</div>
        </div>
      </div>
    );
  }

  return (
    <div className="account-details-page">
      <Navbar />
      <main className="container mt-8">
        <button onClick={() => navigate('/dashboard')} className="flex items-center gap-2 mb-6 text-muted hover:text-white transition-colors">
          <ArrowLeft size={20} /> Volver al Dashboard
        </button>

        <div className="details-grid">
          {/* Account Info Card */}
          <div className="card glass info-card">
            <h2 className="text-xl font-bold mb-6">Detalles de la Cuenta</h2>
            <div className="info-item mb-4">
              <span className="text-muted text-sm block">Número de Cuenta</span>
              <span className="text-lg font-semibold">{cuenta.cuentaSesion}</span>
            </div>
            <div className="info-item mb-4">
              <span className="text-muted text-sm block">Cliente</span>
              <span className="text-lg font-semibold">{cuenta.nombreCliente || cuenta.codigoCliente}</span>
            </div>
            <div className="info-item mb-6">
              <span className="text-muted text-sm block">Estado</span>
              <span className="text-lg font-semibold flex items-center gap-2">
                {cuenta.estado === 'ACTIVO' ? <span className="text-success">🟢 Activa</span> : <span className="text-danger">🔴 Inactiva</span>}
              </span>
            </div>
            <div className="balance-box p-4 rounded-xl mb-6">
              <span className="text-muted text-sm block mb-1">Saldo Disponible</span>
              <span className="text-3xl font-bold text-success">
                S/ {cuenta.saldo?.toFixed(2)}
              </span>
            </div>
            
            <button 
              className="btn-primary w-full flex items-center justify-center gap-2"
              onClick={() => setIsModalOpen(true)}
              disabled={cuenta.estado !== 'ACTIVO'}
            >
              <Plus size={20} /> Nueva Operación
            </button>
          </div>

          {/* Movements List */}
          <div className="card glass movements-card">
            <div className="flex justify-between items-center mb-6">
              <h2 className="text-xl font-bold">Movimientos Recientes</h2>
              <button onClick={fetchDetails} className="text-muted hover:text-primary transition-colors" title="Actualizar">
                <RefreshCw size={20} />
              </button>
            </div>
            
            {movimientos.length === 0 ? (
              <div className="text-center text-muted py-8">
                No hay movimientos registrados para esta cuenta.
              </div>
            ) : (
              <div className="movements-list">
                {movimientos.map((mov, index) => {
                  const isDeposit = mov.accion === 'INGRESO';
                  
                  return (
                    <div key={index} className="movement-item flex justify-between items-center py-4 border-b border-border">
                      <div className="flex items-center gap-4">
                        <div className={`mov-icon ${isDeposit ? 'bg-success-light text-success' : 'bg-danger-light text-danger'}`}>
                          {isDeposit ? <ArrowDownRight size={20} /> : <ArrowUpRight size={20} />}
                        </div>
                        <div>
                          <p className="font-semibold">{mov.tipoMovimientoDescripcion || `Operación ${mov.tipoMovimientoCodigo}`}</p>
                          <p className="text-sm text-muted">
                            {new Date(mov.fecha).toLocaleString('es-PE')}
                          </p>
                        </div>
                      </div>
                      <div className="text-right">
                        <p className={`font-bold text-lg ${isDeposit ? 'text-success' : 'text-danger'}`}>
                          {isDeposit ? '+' : '-'} S/ {mov.monto?.toFixed(2)}
                        </p>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        </div>
      </main>

      {isModalOpen && (
        <TransactionModal 
          cuenta={cuenta} 
          onClose={() => setIsModalOpen(false)} 
          onSuccess={handleTransactionSuccess} 
        />
      )}
    </div>
  );
}
