import { useState, useEffect, useCallback } from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { jwtDecode } from 'jwt-decode';
import AnimalList from './components/AnimalList';
import Login from './components/Login';
import AdminPanel from './components/AdminPanel';
import ParcelMap from './components/ParcelMap';

function App() {
  const [auth, setAuth] = useState(null);
  const [view, setView] = useState('inventory'); // 'inventory' | 'admin' | 'parcels'

  useEffect(() => {
    // Sprawdza przy odswiezeniu strony czy jestesmy zalogowani 1
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const decoded = jwtDecode(token);
        const roleClaim = Object.keys(decoded).find(k => k.endsWith('role'));
        const userClaim = Object.keys(decoded).find(k => k.endsWith('name'));

        setAuth({
          token,
          role: decoded[roleClaim] || 'Pracownik',
          name: decoded[userClaim] || 'User',
          permissions: {
            CanAdd: decoded['CanAdd'] === 'True',
            CanEdit: decoded['CanEdit'] === 'True',
            CanDelete: decoded['CanDelete'] === 'True'
          }
        });
      } catch {
        localStorage.removeItem('token');
      }
    }
  }, []);

  const handleLogout = useCallback(() => {
    localStorage.removeItem('token');
    setAuth(null);
    setView('inventory');
  }, []);

  const isOwner = auth?.role === 'Wlasciciel';

  return (
    <BrowserRouter>
      <div className="app-container fade-in">
        <Routes>
          <Route
            path="/login"
            element={!auth ? <Login setAuth={setAuth} /> : <Navigate to="/" />}
          />
          <Route
            path="/admin"
            element={
              auth && isOwner
                ? <AdminPanel auth={auth} onBack={() => setView('inventory')} />
                : <Navigate to={auth ? "/" : "/login"} />
            }
          />
          <Route
            path="/"
            element={
              auth
                ? (view === 'admin' && isOwner
                  ? <AdminPanel auth={auth} onBack={() => setView('inventory')} />
                  : view === 'parcels'
                    ? <ParcelMap auth={auth} onBack={() => setView('inventory')} />
                    : <AnimalList
                        auth={auth}
                        onLogout={handleLogout}
                        onOpenAdmin={() => setView('admin')}
                        onOpenParcels={() => setView('parcels')}
                      />
                )
                : <Navigate to="/login" />
            }
          />
        </Routes>
      </div>
    </BrowserRouter>
  );
}

export default App;

