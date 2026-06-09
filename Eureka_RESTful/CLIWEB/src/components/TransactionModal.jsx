import { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { API_BASE_URL } from '../config';
import { X } from 'lucide-react';
import './TransactionModal.css';

export default function TransactionModal({ cuenta, onClose, onSuccess }) {
  const { token, user } = useAuth();
  const [tipoMovimiento, setTipoMovimiento] = useState('3'); // 3 = Depósito, 4 = Retiro, 9 = Transferencia
  const [monto, setMonto] = useState('');
  const [cuentaReferencia, setCuentaReferencia] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    if (parseFloat(monto) <= 0) {
      setError('El monto debe ser mayor a 0');
      setIsLoading(false);
      return;
    }

    try {
      const response = await fetch(`${API_BASE_URL}/Movimientos`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify({
          cuentaSesion: cuenta.cuentaSesion,
          tipoMovimiento: parseInt(tipoMovimiento),
          monto: parseFloat(monto),
          cuentaReferencia: tipoMovimiento === '9' ? cuentaReferencia : null,
          codigoEmpleado: user.codigoEmpleado || user.codigoUsuario // Usar el empleado logueado
        })
      });

      if (!response.ok) {
        const errData = await response.json();
        throw new Error(errData.mensaje || 'Error al procesar la transacción');
      }

      onSuccess();
    } catch (err) {
      setError(err.message);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="modal-overlay flex items-center justify-center">
      <div className="modal-content card glass">
        <div className="flex justify-between items-center mb-6">
          <h2 className="text-xl font-bold">Nueva Operación</h2>
          <button onClick={onClose} className="text-muted hover:text-white transition-colors">
            <X size={24} />
          </button>
        </div>

        {error && <div className="error-message mb-4">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="input-group">
            <label>Tipo de Operación</label>
            <select 
              value={tipoMovimiento} 
              onChange={(e) => setTipoMovimiento(e.target.value)}
              required
            >
              <option value="3">Depósito</option>
              <option value="4">Retiro</option>
              <option value="9">Transferencia</option>
            </select>
          </div>

          {tipoMovimiento === '9' && (
            <div className="input-group">
              <label>Cuenta de Destino</label>
              <input 
                type="text" 
                placeholder="Número de cuenta destino"
                value={cuentaReferencia}
                onChange={(e) => setCuentaReferencia(e.target.value)}
                required
                maxLength="8"
              />
            </div>
          )}

          <div className="input-group">
            <label>Monto (S/)</label>
            <input 
              type="number" 
              step="0.01" 
              placeholder="0.00"
              value={monto}
              onChange={(e) => setMonto(e.target.value)}
              required
              min="0.01"
            />
          </div>

          <div className="flex gap-4 mt-8">
            <button type="button" onClick={onClose} className="btn-secondary flex-1">
              Cancelar
            </button>
            <button type="submit" className="btn-primary flex-1" disabled={isLoading}>
              {isLoading ? 'Procesando...' : 'Confirmar'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
