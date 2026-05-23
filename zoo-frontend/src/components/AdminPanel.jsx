import { useState, useEffect, useCallback, useMemo } from 'react';
import {
  FaUsers, FaUserPlus, FaUserShield, FaTrash, FaKey,
  FaCheck, FaTimes, FaChartPie, FaCrown, FaUserTie, FaHardHat,
  FaArrowLeft, FaEdit, FaSave, FaClock, FaHistory, FaFilter,
  FaSearch, FaChevronLeft, FaChevronRight, FaEraser, FaTractor
} from 'react-icons/fa';
import { GiWheat, GiCow, GiPig, GiChicken, GiMilkCarton, GiFertilizerBag, GiPoisonBottle, GiWoodenCrate, GiGrass } from 'react-icons/gi';
import {
  getUsers, createUser, updateUserRole, updateUserPassword,
  updateUserPermissions, deleteUser, getAdminStats, getPendingAvatars, 
  approveAvatar, rejectAvatar, getAuditLogs, clearAuditLogs
} from '../api';
import UserAvatar from './UserAvatar';

const ROLES = ['Wlasciciel', 'Lekarz', 'Pracownik'];
const AUDIT_PAGE_SIZE = 20;

const ROLE_CONFIG = {
  Wlasciciel: { label: 'Właściciel', icon: <FaCrown size={14} />, cls: 'rb-owner' },
  Lekarz:     { label: 'Lekarz wet.', icon: <FaUserTie size={14} />, cls: 'rb-vet' },
  Pracownik:  { label: 'Pracownik',  icon: <FaHardHat size={14} />, cls: 'rb-work' },
};

const CAT_ICONS = {
  'Bydło': <GiCow size={16}/>,
  'Trzoda chlewna': <GiPig size={16}/>,
  'Drób': <GiChicken size={16}/>,
  'Produkty zwierzęce': <GiMilkCarton size={16}/>,
  'Sprzęt': <FaTractor size={16}/>,
  'Uprawy': <GiWheat size={16}/>,
  'Pasza': <GiGrass size={16}/>,
  'Nawóz': <GiFertilizerBag size={16}/>,
  'Środki ochrony': <GiPoisonBottle size={16}/>,
};

// ─── Mini bar chart (CSS only) ─────────────────────────────────────
function BarChart({ data }) {
  const max = Math.max(...data.map(d => d.count), 1);
  return (
    <div className="admin-bar-chart">
      {data.map((d, i) => (
        <div key={i} className="bar-row">
          <span className="bar-label">
            {CAT_ICONS[d.category] || <GiWoodenCrate size={14}/>}
            <span>{d.category}</span>
          </span>
          <div className="bar-track">
            <div
              className="bar-fill"
              style={{
                width: `${(d.count / max) * 100}%`,
                animationDelay: `${i * 80}ms`
              }}
            />
          </div>
          <span className="bar-value">{d.count}</span>
        </div>
      ))}
    </div>
  );
}

// ─── Stat card ────────────────────────────────────────────────────
function AdminStatCard({ icon, label, value, sub, color }) {
  return (
    <div className="admin-stat-card" style={{ borderColor: color }}>
      <div className="admin-stat-icon" style={{ color }}>{icon}</div>
      <div>
        <div className="admin-stat-value">{value}</div>
        <div className="admin-stat-label">{label}</div>
        {sub && <div className="admin-stat-sub">{sub}</div>}
      </div>
    </div>
  );
}

// ─── User row ─────────────────────────────────────────────────────
function UserRow({ user, currentName, onRoleChange, onPasswordReset, onPermissionsChange, onDelete }) {
  const [editingRole, setEditingRole] = useState(false);
  const [selectedRole, setSelectedRole] = useState(user.role);
  const [resetMode, setResetMode] = useState(false);
  const [newPwd, setNewPwd] = useState('');
  const [saving, setSaving] = useState(false);

  const cfg = ROLE_CONFIG[user.role] || ROLE_CONFIG.Pracownik;
  const isSelf = user.username === currentName;

  const saveRole = async () => {
    setSaving(true);
    await onRoleChange(user.id, selectedRole);
    setSaving(false);
    setEditingRole(false);
  };

  const savePassword = async () => {
    if (!newPwd.trim()) return;
    setSaving(true);
    await onPasswordReset(user.id, newPwd.trim());
    setSaving(false);
    setResetMode(false);
    setNewPwd('');
  };

  return (
    <tr className="admin-user-row fade-in">
      <td>
        <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
          <UserAvatar user={user} size={32} />
          <span className="user-name-text">{user.username}</span>
          {isSelf && <span className="self-badge">Ty</span>}
        </div>
      </td>
      <td>
        {editingRole ? (
          <div style={{ display: 'flex', gap: '6px', alignItems: 'center' }}>
            <select
              className="admin-select"
              value={selectedRole}
              onChange={e => setSelectedRole(e.target.value)}
            >
              {ROLES.map(r => (
                <option key={r} value={r}>{ROLE_CONFIG[r].label}</option>
              ))}
            </select>
            <button className="icon-btn green" onClick={saveRole} disabled={saving} title="Zapisz">
              <FaCheck size={13}/>
            </button>
            <button className="icon-btn red" onClick={() => { setEditingRole(false); setSelectedRole(user.role); }} title="Anuluj">
              <FaTimes size={13}/>
            </button>
          </div>
        ) : (
          <span className={`role-badge ${cfg.cls}`} style={{ display: 'inline-flex', alignItems: 'center', gap: '5px' }}>
            {cfg.icon} {cfg.label}
          </span>
        )}
      </td>
      <td>
        <div style={{ display: 'flex', flexDirection: 'column', gap: '4px', fontSize: '0.75rem', color: 'var(--text-muted)' }}>
          <label style={{ display: 'flex', alignItems: 'center', gap: '4px', cursor: user.role === 'Wlasciciel' ? 'not-allowed' : 'pointer', opacity: user.role === 'Wlasciciel' ? 0.5 : 1 }}>
            <input type="checkbox" checked={user.role === 'Wlasciciel' || user.canAdd} onChange={e => onPermissionsChange(user.id, { ...user, canAdd: e.target.checked })} disabled={user.role === 'Wlasciciel'} /> Dodawanie
          </label>
          <label style={{ display: 'flex', alignItems: 'center', gap: '4px', cursor: user.role === 'Wlasciciel' ? 'not-allowed' : 'pointer', opacity: user.role === 'Wlasciciel' ? 0.5 : 1 }}>
            <input type="checkbox" checked={user.role === 'Wlasciciel' || user.canEdit} onChange={e => onPermissionsChange(user.id, { ...user, canEdit: e.target.checked })} disabled={user.role === 'Wlasciciel'} /> Edycja
          </label>
          <label style={{ display: 'flex', alignItems: 'center', gap: '4px', cursor: user.role === 'Wlasciciel' ? 'not-allowed' : 'pointer', opacity: user.role === 'Wlasciciel' ? 0.5 : 1 }}>
            <input type="checkbox" checked={user.role === 'Wlasciciel' || user.canDelete} onChange={e => onPermissionsChange(user.id, { ...user, canDelete: e.target.checked })} disabled={user.role === 'Wlasciciel'} /> Usuwanie
          </label>
        </div>
      </td>
      <td>
        {resetMode ? (
          <div style={{ display: 'flex', gap: '6px', alignItems: 'center' }}>
            <input
              className="admin-pwd-input"
              type="password"
              placeholder="Nowe hasło..."
              value={newPwd}
              onChange={e => setNewPwd(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && savePassword()}
            />
            <button className="icon-btn green" onClick={savePassword} disabled={saving || !newPwd} title="Zapisz">
              <FaSave size={13}/>
            </button>
            <button className="icon-btn red" onClick={() => { setResetMode(false); setNewPwd(''); }} title="Anuluj">
              <FaTimes size={13}/>
            </button>
          </div>
        ) : (
          <span style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>••••••••</span>
        )}
      </td>
      <td>
        <div className="action-btns">
          {!editingRole && (
            <button className="icon-btn blue" onClick={() => setEditingRole(true)} title="Zmień rolę">
              <FaEdit size={13}/>
            </button>
          )}
          {!resetMode && (
            <button className="icon-btn amber" onClick={() => setResetMode(true)} title="Resetuj hasło">
              <FaKey size={13}/>
            </button>
          )}
          {!isSelf && (
            <button className="icon-btn red" onClick={() => onDelete(user.id, user.username)} title="Usuń użytkownika">
              <FaTrash size={13}/>
            </button>
          )}
        </div>
      </td>
    </tr>
  );
}

// ─── Add user form ────────────────────────────────────────────────
function AddUserForm({ onAdd, onCancel }) {
  const [form, setForm] = useState({ username: '', password: '', role: 'Pracownik', canAdd: false, canEdit: false, canDelete: false });
  const [saving, setSaving] = useState(false);
  const [err, setErr] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.username || !form.password) { setErr('Wypełnij wszystkie pola'); return; }
    setSaving(true);
    setErr('');
    try {
      await onAdd(form);
    } catch (ex) {
      setErr(ex.response?.data || 'Błąd podczas tworzenia użytkownika');
    } finally {
      setSaving(false);
    }
  };

  return (
    <form className="add-user-form glass-panel fade-in" onSubmit={handleSubmit}>
      <h3 style={{ marginBottom: '1rem', display: 'flex', alignItems: 'center', gap: '8px' }}>
        <FaUserPlus size={18} color="var(--accent)" /> Nowy użytkownik
      </h3>
      {err && <div className="error-message" style={{ marginBottom: '0.75rem' }}>{err}</div>}
      <div className="add-user-grid">
        <div className="form-group" style={{ margin: 0 }}>
          <label>Login</label>
          <input
            type="text"
            placeholder="Nazwa użytkownika..."
            value={form.username}
            onChange={e => setForm(f => ({ ...f, username: e.target.value }))}
            required
          />
        </div>
        <div className="form-group" style={{ margin: 0 }}>
          <label>Hasło</label>
          <input
            type="password"
            placeholder="Hasło..."
            value={form.password}
            onChange={e => setForm(f => ({ ...f, password: e.target.value }))}
            required
          />
        </div>
        <div className="form-group" style={{ margin: 0 }}>
          <label>Rola</label>
          <select
            className="admin-select full-width"
            value={form.role}
            onChange={e => setForm(f => ({ ...f, role: e.target.value }))}
          >
            {ROLES.map(r => <option key={r} value={r}>{ROLE_CONFIG[r].label}</option>)}
          </select>
        </div>
        <div style={{ display: 'flex', gap: '8px', alignItems: 'flex-end', gridColumn: '1 / -1' }}>
          <div style={{ flex: 1, display: 'flex', gap: '15px' }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: '4px', fontSize: '0.85rem' }}>
              <input type="checkbox" checked={form.role === 'Wlasciciel' || form.canAdd} onChange={e => setForm(f => ({ ...f, canAdd: e.target.checked }))} disabled={form.role === 'Wlasciciel'} /> Dodawanie
            </label>
            <label style={{ display: 'flex', alignItems: 'center', gap: '4px', fontSize: '0.85rem' }}>
              <input type="checkbox" checked={form.role === 'Wlasciciel' || form.canEdit} onChange={e => setForm(f => ({ ...f, canEdit: e.target.checked }))} disabled={form.role === 'Wlasciciel'} /> Edycja
            </label>
            <label style={{ display: 'flex', alignItems: 'center', gap: '4px', fontSize: '0.85rem' }}>
              <input type="checkbox" checked={form.role === 'Wlasciciel' || form.canDelete} onChange={e => setForm(f => ({ ...f, canDelete: e.target.checked }))} disabled={form.role === 'Wlasciciel'} /> Usuwanie
            </label>
          </div>
          <button type="submit" className="btn-primary" disabled={saving}>
            {saving ? 'Tworzenie...' : 'Utwórz'}
          </button>
          <button type="button" className="btn-secondary" onClick={onCancel}>Anuluj</button>
        </div>
      </div>
    </form>
  );
}

// ─── Action badge colours ─────────────────────────────────────────
function ActionBadge({ action }) {
  const map = {
    'Dodano':             { bg: '#1a3a2a', color: '#3ecf8e', icon: '＋' },
    'Edytowano':          { bg: '#1a2a3a', color: '#7c6bff', icon: '✎' },
    'Usunięto':           { bg: '#3a1a1a', color: '#f87171', icon: '✕' },
    'Dodano użytkownika': { bg: '#1a3a2a', color: '#3ecf8e', icon: '＋' },
    'Usunięto użytkownika': { bg: '#3a1a1a', color: '#f87171', icon: '✕' },
    'Zmieniono rolę':     { bg: '#2a2a1a', color: '#e9a84c', icon: '⇄' },
    'Zresetowano hasło':  { bg: '#2a1a3a', color: '#c084fc', icon: '🔑' },
    'Zatwierdzono avatar':{ bg: '#1a3a2a', color: '#3ecf8e', icon: '✓' },
    'Odrzucono avatar':   { bg: '#3a1a1a', color: '#f87171', icon: '✕' },
  };
  const s = map[action] || { bg: '#1e2232', color: '#94a3b8', icon: '·' };
  return (
    <span style={{
      background: s.bg, color: s.color,
      padding: '2px 10px', borderRadius: '20px',
      fontSize: '0.78rem', fontWeight: 600,
      display: 'inline-flex', alignItems: 'center', gap: '5px',
      whiteSpace: 'nowrap'
    }}>
      <span>{s.icon}</span> {action}
    </span>
  );
}

// ─── Entity type badge ────────────────────────────────────────────
function EntityBadge({ type }) {
  const map = {
    'Inwentarz':    { bg: '#1a2a3a', color: '#7c6bff' },
    'Użytkownicy':  { bg: '#2a1a3a', color: '#c084fc' },
  };
  const s = map[type] || { bg: '#1e2232', color: '#94a3b8' };
  return (
    <span style={{
      background: s.bg, color: s.color,
      padding: '2px 8px', borderRadius: '12px',
      fontSize: '0.75rem', fontWeight: 500
    }}>{type}</span>
  );
}

// ─── Main AdminPanel ──────────────────────────────────────────────
export default function AdminPanel({ auth, onBack }) {
  const [tab, setTab] = useState('dashboard');
  const [users, setUsers] = useState([]);
  const [stats, setStats] = useState(null);
  const [pendingAvatars, setPendingAvatars] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showAddForm, setShowAddForm] = useState(false);
  const [toast, setToast] = useState(null);

  // Audit log state
  const [auditLogs, setAuditLogs] = useState([]);
  const [auditTotal, setAuditTotal] = useState(0);
  const [auditPage, setAuditPage] = useState(1);
  const [auditSearch, setAuditSearch] = useState('');
  const [auditEntityType, setAuditEntityType] = useState('');
  const [auditLoading, setAuditLoading] = useState(false);


  const showToast = useCallback((msg, type = 'success') => {
    setToast({ msg, type });
    setTimeout(() => setToast(null), 3000);
  }, []);

  const fetchAll = useCallback(async () => {
    setLoading(true);
    try {
      const [usersRes, statsRes, pendingRes] = await Promise.all([
        getUsers(), 
        getAdminStats(),
        getPendingAvatars()
      ]);
      setUsers(usersRes.data);
      setStats(statsRes.data);
      setPendingAvatars(pendingRes.data);
    } catch {
      showToast('Błąd pobierania danych', 'error');
    } finally {
      setLoading(false);
    }
  }, [showToast]);

  const fetchAudit = useCallback(async (page, search, entityType) => {
    setAuditLoading(true);
    try {
      const res = await getAuditLogs({ page, pageSize: AUDIT_PAGE_SIZE, search: search || undefined, entityType: entityType || undefined });
      setAuditLogs(res.data.logs);
      setAuditTotal(res.data.total);
    } catch {
      showToast('Błąd pobierania historii', 'error');
    } finally {
      setAuditLoading(false);
    }
  }, [AUDIT_PAGE_SIZE, showToast]);

  useEffect(() => { fetchAll(); }, [fetchAll]);

  useEffect(() => {
    if (tab === 'history') fetchAudit(auditPage, auditSearch, auditEntityType);
  }, [tab, auditPage, auditSearch, auditEntityType, fetchAudit]);

  const handleRoleChange = useCallback(async (id, role) => {
    try {
      await updateUserRole(id, role);
      setUsers(us => us.map(u => u.id === id ? { ...u, role } : u));
      showToast('Rola została zmieniona');
    } catch { showToast('Błąd zmiany roli', 'error'); }
  }, [showToast]);

  const handlePasswordReset = useCallback(async (id, pwd) => {
    try {
      await updateUserPassword(id, pwd);
      showToast('Hasło zostało zmienione');
    } catch { showToast('Błąd resetowania hasła', 'error'); }
  }, [showToast]);

  const handlePermissionsChange = useCallback(async (id, newPerms) => {
    try {
      await updateUserPermissions(id, { canAdd: newPerms.canAdd, canEdit: newPerms.canEdit, canDelete: newPerms.canDelete });
      setUsers(us => us.map(u => u.id === id ? { ...u, canAdd: newPerms.canAdd, canEdit: newPerms.canEdit, canDelete: newPerms.canDelete } : u));
      showToast('Uprawnienia zostały zaktualizowane');
    } catch (err) { 
      alert(err.response ? err.response.data.title || err.response.data : err.message);
      showToast('Błąd zmiany uprawnień', 'error'); 
    }
  }, [showToast]);

  const handleDelete = useCallback(async (id, name) => {
    if (!window.confirm(`Usunąć użytkownika "${name}"?`)) return;
    try {
      await deleteUser(id);
      setUsers(us => us.filter(u => u.id !== id));
      setStats(s => s ? { ...s, userCount: s.userCount - 1 } : s);
      showToast(`Użytkownik "${name}" usunięty`);
    } catch { showToast('Błąd usuwania użytkownika', 'error'); }
  }, [showToast]);

  const handleAddUser = useCallback(async (form) => {
    const res = await createUser(form);
    setUsers(us => [...us, res.data]);
    setStats(s => s ? { ...s, userCount: s.userCount + 1 } : s);
    setShowAddForm(false);
    showToast(`Użytkownik "${form.username}" utworzony`);
  }, [showToast]);

  const handleApproveAvatar = useCallback(async (id, name) => {
    try {
      await approveAvatar(id);
      showToast(`Avatar dla ${name} zatwierdziony.`);
      fetchAll();
    } catch { showToast('Błąd zatwierdzania avatara', 'error'); }
  }, [showToast, fetchAll]);

  const handleRejectAvatar = useCallback(async (id, name) => {
    try {
      if (!window.confirm(`Odrzucić prośbę o avatar użytkownika ${name}?`)) return;
      await rejectAvatar(id);
      showToast(`Avatar dla ${name} odrzucony.`);
      fetchAll();
    } catch { showToast('Błąd odrzucania avatara', 'error'); }
  }, [showToast, fetchAll]);

  const handleClearAudit = useCallback(async () => {
    if (!window.confirm('Wyczyścić całą historię zmian? Tej operacji nie można cofnąć.')) return;
    try {
      await clearAuditLogs();
      setAuditLogs([]);
      setAuditTotal(0);
      showToast('Historia została wyczyszczona');
    } catch { showToast('Błąd czyszczenia historii', 'error'); }
  }, [showToast]);

  const auditTotalPages = useMemo(() => Math.ceil(auditTotal / AUDIT_PAGE_SIZE), [auditTotal, AUDIT_PAGE_SIZE]);

  const tabs = useMemo(() => [
    { key: 'dashboard', label: 'Dashboard',    icon: <FaChartPie size={15}/> },
    { key: 'users',     label: 'Użytkownicy',  icon: <FaUsers size={15}/> },
    { key: 'approvals', label: `Zatwierdzenia (${pendingAvatars.length})`, icon: <FaClock size={15}/> },
    { key: 'history',   label: 'Historia',     icon: <FaHistory size={15}/> },
  ], [pendingAvatars.length]);

  return (
    <div className="admin-panel fade-in">
      {/* Toast */}
      {toast && (
        <div className={`admin-toast ${toast.type}`}>
          {toast.type === 'success' ? <FaCheck size={14}/> : <FaTimes size={14}/>}
          {toast.msg}
        </div>
      )}

      {/* Header */}
      <div className="admin-header">
        <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
          <button className="btn-secondary" onClick={onBack} style={{ display: 'flex', alignItems: 'center', gap: '6px', padding: '0.45rem 0.9rem' }}>
            <FaArrowLeft size={13}/> Powrót
          </button>
          <div>
            <h1 className="admin-title">
              <FaUserShield size={22} color="var(--accent)"/> Panel Administratora
            </h1>
            <p className="admin-subtitle">Zalogowany jako <strong>{auth.name}</strong> · Właściciel</p>
          </div>
        </div>

        <div className="admin-tabs">
          {tabs.map(t => (
            <button
              key={t.key}
              className={`admin-tab${tab === t.key ? ' active' : ''}`}
              onClick={() => setTab(t.key)}
            >
              {t.icon} {t.label}
            </button>
          ))}
        </div>
      </div>

      {loading ? (
        <div className="loader-container"><div className="loader"/></div>
      ) : (
        <>
          {/* ── DASHBOARD TAB ── */}
          {tab === 'dashboard' && stats && (
            <div className="admin-dashboard">
              <div className="admin-stats-row">
                <AdminStatCard
                  icon={<GiWoodenCrate size={28}/>}
                  label="Pozycji w inwentarzu"
                  value={stats.totalItems}
                  color="#e9a84c"
                />
                <AdminStatCard
                  icon={<FaUsers size={28}/>}
                  label="Użytkownicy systemu"
                  value={stats.userCount}
                  color="#7c6bff"
                />
                <AdminStatCard
                  icon={<GiCow size={28}/>}
                  label="Ilość zwierząt"
                  value={`${stats.bydloSzt} szt.`}
                  sub="bydło, trzoda, drób"
                  color="#3ecf8e"
                />
                <AdminStatCard
                  icon={<GiWheat size={28}/>}
                  label="Masa upraw"
                  value={`${Number(stats.uprawyKg).toLocaleString('pl-PL')} kg`}
                  sub="uprawy, pasza"
                  color="#e9a84c"
                />
                <AdminStatCard
                  icon={<FaChartPie size={28}/>}
                  label="Kategorii"
                  value={stats.byCategory.length}
                  color="#f87171"
                />
              </div>

              <div className="admin-chart-panel glass-panel">
                <h2 style={{ marginBottom: '1.25rem', display: 'flex', alignItems: 'center', gap: '8px', fontSize: '1.05rem' }}>
                  <FaChartPie size={16} color="var(--accent)"/> Rozkład kategorii
                </h2>
                {stats.byCategory.length > 0
                  ? <BarChart data={stats.byCategory} />
                  : <p style={{ color: 'var(--text-muted)' }}>Brak danych</p>
                }
              </div>

              <div className="admin-roles-overview glass-panel">
                <h2 style={{ marginBottom: '1rem', fontSize: '1.05rem', display: 'flex', alignItems: 'center', gap: '8px' }}>
                  <FaUsers size={16} color="var(--accent)"/> Pracownicy według roli
                </h2>
                <div className="roles-breakdown">
                  {ROLES.map(role => {
                    const count = users.filter(u => u.role === role).length;
                    const cfg = ROLE_CONFIG[role];
                    return (
                      <div key={role} className="role-breakdown-item">
                        <span className={`role-badge ${cfg.cls}`} style={{ display:'inline-flex', alignItems:'center', gap:'5px' }}>
                          {cfg.icon} {cfg.label}
                        </span>
                        <span className="role-count">{count} {count === 1 ? 'osoba' : 'osoby'}</span>
                      </div>
                    );
                  })}
                </div>
              </div>
            </div>
          )}

          {/* ── USERS TAB ── */}
          {tab === 'users' && (
            <div className="admin-users">
              <div className="admin-section-bar">
                <h2 style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                  <FaUsers size={18} color="var(--accent)"/> Zarządzanie użytkownikami
                  <span className="nav-badge" style={{ marginLeft: '4px' }}>{users.length}</span>
                </h2>
                {!showAddForm && (
                  <button
                    className="btn-primary"
                    onClick={() => setShowAddForm(true)}
                    style={{ display: 'flex', alignItems: 'center', gap: '6px' }}
                  >
                    <FaUserPlus size={15}/> Dodaj użytkownika
                  </button>
                )}
              </div>

              {showAddForm && (
                <AddUserForm onAdd={handleAddUser} onCancel={() => setShowAddForm(false)} />
              )}

              <div className="admin-table-wrap glass-panel">
                <table className="admin-table">
                  <thead>
                    <tr>
                      <th>Użytkownik</th>
                      <th>Rola</th>
                      <th>Uprawnienia</th>
                      <th>Hasło</th>
                      <th>Akcje</th>
                    </tr>
                  </thead>
                  <tbody>
                    {users.map(u => (
                      <UserRow
                        key={u.id}
                        user={u}
                        currentName={auth.name}
                        onRoleChange={handleRoleChange}
                        onPasswordReset={handlePasswordReset}
                        onPermissionsChange={handlePermissionsChange}
                        onDelete={handleDelete}
                      />
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {/* ── APPROVALS TAB ── */}
          {tab === 'approvals' && (
            <div className="admin-users">
              <div className="admin-section-bar">
                <h2 style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                  <FaClock size={18} color="var(--accent)"/> Oczekujące Avatary
                  <span className="nav-badge" style={{ marginLeft: '4px' }}>{pendingAvatars.length}</span>
                </h2>
              </div>

              {pendingAvatars.length === 0 ? (
                <div className="empty-state">
                  <div className="empty-icon"><FaCheck size={48} style={{ margin: '0 auto', opacity: 0.5, color: 'var(--primary)' }} /></div>
                  Brak oczekujących próśb.
                </div>
              ) : (
                <div className="approval-grid" style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '1.5rem' }}>
                  {pendingAvatars.map(user => (
                    <div key={user.id} className="approval-card glass-panel" style={{ padding: '1.5rem', display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                        <h3 style={{ fontSize: '1.1rem', margin: 0 }}>{user.username}</h3>
                        <span className={`role-badge ${ROLE_CONFIG[user.role]?.cls}`}>{ROLE_CONFIG[user.role]?.label}</span>
                      </div>
                      
                      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', gap: '2rem', margin: '1rem 0' }}>
                        <div style={{ textAlign: 'center' }}>
                          <UserAvatar user={{ ...user, hasPendingAvatar: false }} size={64} />
                          <div style={{ fontSize: '0.8rem', color: 'var(--text-muted)', marginTop: '0.5rem' }}>Obecny</div>
                        </div>
                        <FaArrowLeft size={16} color="var(--text-muted)" style={{ transform: 'rotate(180deg)' }} />
                        <div style={{ textAlign: 'center' }}>
                          <img 
                            src={user.pendingAvatarData} 
                            alt="Proponowany avatar" 
                            style={{ width: 64, height: 64, borderRadius: '50%', objectFit: 'cover', border: '2px solid var(--accent)' }} 
                          />
                          <div style={{ fontSize: '0.8rem', color: 'var(--accent)', marginTop: '0.5rem' }}>Nowy</div>
                        </div>
                      </div>

                      <div style={{ display: 'flex', gap: '0.5rem' }}>
                        <button className="btn-primary" style={{ flex: 1, display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px' }} onClick={() => handleApproveAvatar(user.id, user.username)}>
                          <FaCheck size={14} /> Zatwierdź
                        </button>
                        <button className="btn-secondary" style={{ flex: 1, display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px', color: 'var(--danger)' }} onClick={() => handleRejectAvatar(user.id, user.username)}>
                          <FaTimes size={14} /> Odrzuć
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}
          {/* ── HISTORY TAB ── */}
          {tab === 'history' && (
            <div className="admin-users">
              <div className="admin-section-bar">
                <h2 style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                  <FaHistory size={18} color="var(--accent)"/> Historia zmian
                  <span className="nav-badge" style={{ marginLeft: '4px' }}>{auditTotal}</span>
                </h2>
                <button
                  className="btn-secondary"
                  onClick={handleClearAudit}
                  style={{ display: 'flex', alignItems: 'center', gap: '6px', color: 'var(--danger)' }}
                >
                  <FaEraser size={13}/> Wyczyść
                </button>
              </div>

              {/* Filters */}
              <div className="audit-filters glass-panel">
                <div className="audit-search-wrap">
                  <FaSearch size={13} style={{ color: 'var(--text-muted)' }}/>
                  <input
                    className="audit-search-input"
                    type="text"
                    placeholder="Szukaj użytkownika, akcji, elementu…"
                    value={auditSearch}
                    onChange={e => { setAuditSearch(e.target.value); setAuditPage(1); }}
                  />
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
                  <FaFilter size={12} style={{ color: 'var(--text-muted)' }}/>
                  <select
                    className="admin-select"
                    value={auditEntityType}
                    onChange={e => { setAuditEntityType(e.target.value); setAuditPage(1); }}
                  >
                    <option value="">Wszystkie kategorie</option>
                    <option value="Inwentarz">Inwentarz</option>
                    <option value="Użytkownicy">Użytkownicy</option>
                  </select>
                </div>
              </div>

              {auditLoading ? (
                <div className="loader-container"><div className="loader"/></div>
              ) : auditLogs.length === 0 ? (
                <div className="empty-state">
                  <div className="empty-icon"><FaHistory size={48} style={{ margin: '0 auto', opacity: 0.3 }}/></div>
                  Brak wpisów w historii zmian.
                </div>
              ) : (
                <>
                  <div className="admin-table-wrap glass-panel">
                    <table className="admin-table audit-table">
                      <thead>
                        <tr>
                          <th style={{ width: '160px' }}>Data i godzina</th>
                          <th>Użytkownik</th>
                          <th>Akcja</th>
                          <th>Kategoria</th>
                          <th>Element</th>
                          <th>Szczegóły</th>
                        </tr>
                      </thead>
                      <tbody>
                        {auditLogs.map(log => (
                          <tr key={log.id} className="admin-user-row fade-in">
                            <td>
                              <span className="audit-timestamp">
                                {new Date(log.timestamp).toLocaleString('pl-PL', {
                                  day: '2-digit', month: '2-digit', year: 'numeric',
                                  hour: '2-digit', minute: '2-digit', second: '2-digit'
                                })}
                              </span>
                            </td>
                            <td>
                              <span style={{ fontWeight: 600, color: 'var(--text-primary)' }}>
                                {log.username}
                              </span>
                            </td>
                            <td><ActionBadge action={log.action} /></td>
                            <td><EntityBadge type={log.entityType} /></td>
                            <td style={{ color: 'var(--text-primary)' }}>{log.entityName || '—'}</td>
                            <td style={{ color: 'var(--text-muted)', fontSize: '0.82rem' }}>{log.details || '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>

                  {/* Pagination */}
                  {auditTotalPages > 1 && (
                    <div className="audit-pagination">
                      <button
                        className="icon-btn blue"
                        onClick={() => setAuditPage(p => Math.max(1, p - 1))}
                        disabled={auditPage === 1}
                        title="Poprzednia strona"
                      >
                        <FaChevronLeft size={12}/>
                      </button>
                      <span className="audit-page-info">
                        Strona {auditPage} z {auditTotalPages}
                        <span style={{ color: 'var(--text-muted)', marginLeft: '8px' }}>({auditTotal} wpisów)</span>
                      </span>
                      <button
                        className="icon-btn blue"
                        onClick={() => setAuditPage(p => Math.min(auditTotalPages, p + 1))}
                        disabled={auditPage === auditTotalPages}
                        title="Następna strona"
                      >
                        <FaChevronRight size={12}/>
                      </button>
                    </div>
                  )}
                </>
              )}
            </div>
          )}
        </>
      )}
    </div>
  );
}
