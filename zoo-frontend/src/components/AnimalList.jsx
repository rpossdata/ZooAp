import { useState, useEffect, useMemo, useCallback } from 'react';
import { 
  FaTractor, FaTrash, FaPen, FaPlus, FaSearch, FaSignOutAlt, FaClipboardList, FaUserShield, FaMap
} from 'react-icons/fa';
import { 
  GiCow, GiPig, GiChicken, GiMilkCarton, GiWheat, GiGrass, GiFertilizerBag, GiPoisonBottle, GiWoodenCrate 
} from 'react-icons/gi';
import { getAnimals, deleteAnimal, getMyProfile } from '../api';
import AnimalForm from './AnimalForm';
import UserAvatar from './UserAvatar';
import ProfileModal from './ProfileModal';

// Category configurations
const CATEGORIES = [
  { key: 'Zwierzęta',           cats: ['Bydło', 'Trzoda chlewna', 'Drób'],    icon: <GiCow size={18}/>,   cls: 'bydlo'   },
  { key: 'Produkty zwierzęce',  cats: ['Produkty zwierzęce'],                 icon: <GiMilkCarton size={18}/>, cls: 'uprawy'  },
  { key: 'Uprawy i rośliny',    cats: ['Uprawy'],                             icon: <GiWheat size={18}/>,   cls: 'uprawy'  },
  { key: 'Pasza i żywienie',    cats: ['Pasza'],                              icon: <GiGrass size={18}/>,  cls: 'pasza'   },
  { key: 'Sprzęt i maszyny',    cats: ['Sprzęt'],                             icon: <FaTractor size={18}/>, cls: 'sprzet'  },
  { key: 'Nawozy',              cats: ['Nawóz'],                              icon: <GiFertilizerBag size={18}/>, cls: 'nawoz'   },
  { key: 'Środki ochrony',      cats: ['Środki ochrony'],                     icon: <GiPoisonBottle size={18}/>, cls: 'ochrona' },
  { key: 'Inne',                cats: ['Inne'],                               icon: <GiWoodenCrate size={18}/>, cls: 'default' },
];

const ITEM_CATEGORY_CONFIG = {
  'Bydło':              { cls: 'bydlo',   icon: <GiCow size={18}/> },
  'Trzoda chlewna':     { cls: 'trzoda',  icon: <GiPig size={18}/> },
  'Drób':               { cls: 'dob',     icon: <GiChicken size={18}/> },
  'Produkty zwierzęce': { cls: 'uprawy',  icon: <GiMilkCarton size={18}/> },
  'Sprzęt':             { cls: 'sprzet',  icon: <FaTractor size={18}/> },
  'Uprawy':             { cls: 'uprawy',  icon: <GiWheat size={18}/> },
  'Pasza':              { cls: 'pasza',   icon: <GiGrass size={18}/> },
  'Środki ochrony':     { cls: 'ochrona', icon: <GiPoisonBottle size={18}/> },
  'Nawóz':              { cls: 'nawoz',   icon: <GiFertilizerBag size={18}/>  },
};

const getCatConfig = (cat) => ITEM_CATEGORY_CONFIG[cat] || { cls: 'default', icon: <GiWoodenCrate size={18}/> };

function AnimalCard({ item, canEdit, canDelete, onEdit, onDelete }) {
  const cfg = getCatConfig(item.category);
  return (
    <div className="animal-card fade-in">
      <div className="card-header">
        <h3 style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
          {cfg.icon} {item.name}
        </h3>
        <span className={`tag tag-${cfg.cls}`}>{item.category}</span>
      </div>
      <div className="card-quantity">
        <span className="quantity-num">{item.quantity}</span>
        <span className="quantity-unit">{item.unit}</span>
      </div>
      <div className="card-meta">
        {item.mass > 0 && (
          <div className="card-meta-row">
            <span>Waga/Wartość:</span>
            <strong>{item.mass} kg</strong>
          </div>
        )}
        {item.notes && (
          <div className="card-notes" style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
            <FaClipboardList size={14} /> {item.notes}
          </div>
        )}
      </div>
      <div className="card-actions">
        {canEdit && (
          <button className="btn-secondary" onClick={() => onEdit(item)} style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px' }}>
            <FaPen size={15}/> Edytuj
          </button>
        )}
        {canDelete && (
          <button className="btn-danger" onClick={() => onDelete(item.id)} style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px' }}>
            <FaTrash size={15}/> Usuń
          </button>
        )}
        {!canEdit && (
          <span style={{ fontSize: '0.8rem', color: 'var(--text-muted)', alignSelf: 'center' }}>
            Tylko odczyt
          </span>
        )}
      </div>
    </div>
  );
}

export default function AnimalList({ auth, onLogout, onOpenAdmin, onOpenParcels }) {
  const [animals, setAnimals] = useState([]);
  const [loading, setLoading] = useState(true);
  const [editingAnimal, setEditingAnimal] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [search, setSearch] = useState('');
  const [activeSection, setActiveSection] = useState('Wszystkie');
  const [showProfileModal, setShowProfileModal] = useState(false);
  const [profile, setProfile] = useState(null);

  const isOwner = auth.role === 'Wlasciciel';
  const canAdd = auth.permissions?.CanAdd || isOwner;
  const canEdit = auth.permissions?.CanEdit || isOwner;
  const canDelete = auth.permissions?.CanDelete || isOwner;

  const fetchAnimals = useCallback(async () => {
    try {
      setLoading(true);
      const { data } = await getAnimals();
      setAnimals(data);
    } catch (error) {
      console.error('Błąd pobierania danych', error);
    } finally {
      setLoading(false);
    }
  }, []);

  const fetchProfile = useCallback(async () => {
    try {
      const res = await getMyProfile();
      setProfile(res.data);
    } catch (error) {
      console.error('Błąd pobierania profilu', error);
    }
  }, []);

  useEffect(() => { 
    fetchAnimals(); 
    fetchProfile();
  }, [fetchAnimals, fetchProfile]);

  const handleDelete = useCallback(async (id) => {
    if (window.confirm('Na pewno chcesz usunąć ten wpis z inwentarza?')) {
      try {
        await deleteAnimal(id);
        fetchAnimals();
      } catch (error) {
        console.error('Błąd usuwania wpisu', error);
      }
    }
  }, [fetchAnimals]);

  const handleEdit = useCallback((item) => {
    setEditingAnimal(item);
    setShowForm(true);
  }, []);

  const handleAddNew = useCallback((defaultCat) => {
    setEditingAnimal(defaultCat ? { category: defaultCat } : null);
    setShowForm(true);
  }, []);

  const handleFormClose = useCallback((refresh) => {
    setShowForm(false);
    setEditingAnimal(null);
    if (refresh) fetchAnimals();
  }, [fetchAnimals]);

  const categoryCounts = useMemo(() => {
    const counts = { 'Wszystkie': animals.length };
    const definedCats = CATEGORIES.flatMap(g => g.key === 'Inne' ? [] : g.cats);

    CATEGORIES.forEach(group => {
      if (group.key === 'Inne') {
        counts[group.key] = animals.filter(a => !definedCats.includes(a.category)).length;
      } else {
        counts[group.key] = animals.filter(a => group.cats.includes(a.category)).length;
      }
    });
    return counts;
  }, [animals]);

  const groupedAnimals = useMemo(() => {
    const searchLower = search.toLowerCase();
    const matchSearch = (a) =>
      a.name.toLowerCase().includes(searchLower) || a.category.toLowerCase().includes(searchLower);

    const definedCats = CATEGORIES.flatMap(g => g.key === 'Inne' ? [] : g.cats);

    return CATEGORIES.map((group) => {
      const items = animals.filter(a => {
        const isMatch = matchSearch(a);
        const isCategoryMatch = group.key === 'Inne' 
          ? !definedCats.includes(a.category) 
          : group.cats.includes(a.category);
        return isMatch && isCategoryMatch;
      });
      return { ...group, items };
    }).filter(g => g.items.length > 0);
  }, [animals, search]);

  const displayedGroups = useMemo(() => {
    return activeSection === 'Wszystkie' 
      ? groupedAnimals 
      : groupedAnimals.filter(g => g.key === activeSection);
  }, [groupedAnimals, activeSection]);

  if (loading) {
    return (
      <div className="loader-container">
        <div className="loader"></div>
      </div>
    );
  }

  return (
    <div className="layout-root fade-in">
      {/* ===== SIDEBAR ===== */}
      <aside className="sidebar glass-panel">
        <div className="sidebar-logo">
          <GiWheat size={36} color="#e9a84c" style={{ margin: '0 auto' }}/>
        </div>
        <h2 className="sidebar-title">Inwentarz</h2>
        <p className="sidebar-sub">Gospodarstwo</p>

        <nav className="sidebar-nav">
          {['Wszystkie', ...CATEGORIES.map(g => g.key)].map((name) => {
            const group = CATEGORIES.find(g => g.key === name);
            const count = categoryCounts[name];
            
            return (
              <button
                key={name}
                className={`nav-item${activeSection === name ? ' active' : ''}`}
                onClick={() => setActiveSection(name)}
              >
                <span className="nav-icon" style={{ display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                  {group ? group.icon : <FaClipboardList size={16}/>}
                </span>
                <span className="nav-label">{name}</span>
                {count > 0 && <span className="nav-badge">{count}</span>}
              </button>
            );
          })}
        </nav>

        <div className="sidebar-user" style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', textAlign: 'center' }}>
          <UserAvatar 
            user={profile || { username: auth.name }} 
            size={48} 
            onClick={() => setShowProfileModal(true)} 
          />
          <div style={{ fontSize: '0.95rem', fontWeight: 600, marginTop: '0.5rem', color: 'var(--text-main)' }}>{auth.name}</div>
          <div style={{ fontSize: '0.75rem', color: 'var(--text-muted)', marginBottom: '0.75rem' }}>{auth.role}</div>
          
          <button
            className="btn-secondary"
            style={{ width: '100%', fontSize: '0.85rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px', marginBottom: '0.5rem' }}
            onClick={onOpenParcels}
          >
            <FaMap size={15}/> Mapa działek
          </button>
          {isOwner && (
            <button
              className="btn-admin"
              style={{ width: '100%', fontSize: '0.85rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px', marginBottom: '0.5rem' }}
              onClick={onOpenAdmin}
            >
              <FaUserShield size={15}/> Panel Admina
            </button>
          )}
          <button 
            className="btn-secondary" 
            style={{ width: '100%', fontSize: '0.85rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '6px' }} 
            onClick={onLogout}
          >
            <FaSignOutAlt size={15}/> Wyloguj
          </button>
        </div>
      </aside>

      {/* ===== MAIN CONTENT ===== */}
      <main className="main-content">
        {/* Top bar */}
        <div className="topbar">
          <div className="search-box">
            <input
              type="text"
              placeholder="Szukaj w inwentarzu..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          {canAdd && (
            <button className="btn-primary" onClick={() => handleAddNew(null)} style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
              <FaPlus size={18}/> Dodaj pozycję
            </button>
          )}
        </div>

        {/* Stats row */}
        <div className="stats-row">
          <div className="stat-card" onClick={() => setActiveSection('Wszystkie')} style={{ cursor: 'pointer' }}>
            <span className="stat-icon" style={{ display: 'flex' }}><GiWoodenCrate size={24}/></span>
            <div>
              <div className="stat-label">Wszystkich wpisów</div>
              <div className="stat-value">{animals.length}</div>
            </div>
          </div>
          {CATEGORIES.slice(0, 4).map(g => {
            const cnt = categoryCounts[g.key];
            if (!cnt) return null;
            return (
              <div key={g.key} className="stat-card" style={{ cursor: 'pointer' }} onClick={() => setActiveSection(g.key)}>
                <span className="stat-icon" style={{ display: 'flex' }}>{g.icon}</span>
                <div>
                  <div className="stat-label">{g.key}</div>
                  <div className="stat-value">{cnt}</div>
                </div>
              </div>
            );
          })}
        </div>

        {/* FORM MODAL */}
        {showForm && <AnimalForm animalToEdit={editingAnimal} onClose={handleFormClose} />}
        
        {/* PROFILE MODAL */}
        {showProfileModal && <ProfileModal onClose={() => { setShowProfileModal(false); fetchProfile(); }} />}

        {/* SECTIONS */}
        {displayedGroups.map((group) => (
          <section key={group.key} className="inventory-section">
            <div className="section-header">
              <h2 className="section-title" style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                {group.icon} {group.key}
              </h2>
              <span className="section-count">{group.items.length} pozycji</span>
              {canAdd && (
                <button 
                  className="btn-secondary" 
                  style={{ marginLeft: 'auto', fontSize: '0.82rem', padding: '0.4rem 0.9rem', display: 'flex', alignItems: 'center', gap: '4px' }}
                  onClick={() => handleAddNew(group.cats[0])}
                >
                  <FaPlus size={14}/> Dodaj
                </button>
              )}
            </div>
            <div className="animal-grid">
              {group.items.map(item => (
                <AnimalCard
                  key={item.id} 
                  item={item}
                  canEdit={canEdit} 
                  canDelete={canDelete}
                  onEdit={handleEdit} 
                  onDelete={handleDelete}
                />
              ))}
            </div>
          </section>
        ))}

        {displayedGroups.length === 0 && (
          <div className="empty-state">
            <div className="empty-icon"><FaSearch size={48} style={{ margin: '0 auto', opacity: 0.5 }} /></div>
            Nie znaleziono żadnych pozycji.
            {canAdd && (
              <>
                <br />
                <button className="btn-primary" style={{ marginTop: '1rem', display: 'inline-flex', alignItems: 'center', gap: '6px' }} onClick={() => handleAddNew(null)}>
                  <FaPlus size={18}/> Dodaj pierwszą pozycję
                </button>
              </>
            )}
          </div>
        )}
      </main>
    </div>
  );
}
