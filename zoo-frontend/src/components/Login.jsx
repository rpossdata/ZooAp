import { useState, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { login } from '../api';
import { jwtDecode } from 'jwt-decode';
import { FaKey, FaLock } from 'react-icons/fa';
import { GiWheat } from 'react-icons/gi';

export default function Login({ setAuth }) {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleLogin = useCallback(async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const { data } = await login({ username, password }); // Zapisuje i odczytuje token 
      const token = data.token;
      localStorage.setItem('token', token);
      const decoded = jwtDecode(token);
      const roleClaim = Object.keys(decoded).find(k => k.endsWith('role'));
      const userClaim = Object.keys(decoded).find(k => k.endsWith('name'));
      const role = decoded[roleClaim] || 'Pracownik';
      const name = decoded[userClaim] || username;
      setAuth({
        token,
        role,
        name,
        permissions: {
          CanAdd: decoded['CanAdd'] === 'True' || role === 'Wlasciciel',
          CanEdit: decoded['CanEdit'] === 'True' || role === 'Wlasciciel',
          CanDelete: decoded['CanDelete'] === 'True' || role === 'Wlasciciel',
        },
      });
      navigate('/');
    } catch {
      setError('Nieprawidłowa nazwa użytkownika lub hasło.');
    } finally {
      setLoading(false);
    }
  }, [username, password, login, setAuth, navigate]);

  return (
    <div className="login-container">
      <div className="glass-panel login-box fade-in">
        <div className="login-logo"><GiWheat size={56} color="#e9a84c" style={{ margin: '0 auto' }} /></div>
        <h2 className="login-title">Inwentarz Gospodarstwa</h2>
        <p className="login-subtitle">Panel zarządzania — zaloguj się, aby kontynuować</p>

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleLogin}>
          <div className="form-group">
            <label>Nazwa użytkownika</label>
            <input type="text" value={username} onChange={(e) => setUsername(e.target.value)} placeholder="Wpisz login..." required />
          </div>
          <div className="form-group">
            <label>Hasło</label>
            <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Wpisz hasło..." required />
          </div>
          <button type="submit" className="btn-primary" style={{ width: '100%', marginTop: '0.5rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px' }} disabled={loading}>
            {loading ? 'Logowanie...' : <><FaKey size={18} /> Zaloguj się</>}
          </button>
        </form>

        <div className="roles-hint">
          <strong style={{ display: 'flex', alignItems: 'center', gap: '6px', marginBottom: '0.5rem' }}><FaLock size={16} /> Konta testowe</strong>
          <div className="role-row"><span className="role-badge rb-owner">Właściciel</span> admin / admin123</div>
          <div className="role-row"><span className="role-badge rb-vet">Lekarz wet.</span> doktor / doktor123</div>
          <div className="role-row"><span className="role-badge rb-work">Pracownik</span> pracownik / pracownik123</div>
        </div>
      </div>
    </div>
  );
}
