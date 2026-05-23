import { useState, useEffect, useRef, useCallback } from 'react';
import { createPortal } from 'react-dom';
import { FaTimes, FaCamera, FaUpload, FaClock, FaCheck, FaTrash } from 'react-icons/fa';
import { getMyProfile, uploadAvatar, cancelPendingAvatar } from '../api';
import UserAvatar from './UserAvatar';

export default function ProfileModal({ onClose }) {
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  
  const fileInputRef = useRef(null);

  const fetchProfile = useCallback(async () => {
    setLoading(true);
    try {
      const response = await getMyProfile();
      setProfile(response.data);
    } catch {
      setError('Nie udało się załadować profilu.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchProfile();
  }, [fetchProfile]);

  const handleUpload = useCallback(async (base64Data) => {
    setUploading(true);
    setError('');
    setSuccess('');
    try {
      await uploadAvatar(base64Data);
      setSuccess('Zdjęcie zostało przesłane! Czeka na zatwierdzenie.');
      await fetchProfile();
    } catch (err) {
      setError(err.response?.data || 'Błąd podczas wgrywania.');
    } finally {
      setUploading(false);
    }
  }, [fetchProfile]);

  const processFile = useCallback((file) => {
    if (!file.type.startsWith('image/')) {
      setError('Wybierz plik obrazu (JPG, PNG, WEBP).');
      return;
    }

    const reader = new FileReader();
    reader.onload = (event) => {
      const img = new Image();
      img.onload = () => {
        const canvas = document.createElement('canvas');
        const MAX_SIZE = 200;
        let { width, height } = img;

        if (width > height) {
          if (width > MAX_SIZE) {
            height *= MAX_SIZE / width;
            width = MAX_SIZE;
          }
        } else {
          if (height > MAX_SIZE) {
            width *= MAX_SIZE / height;
            height = MAX_SIZE;
          }
        }

        canvas.width = width;
        canvas.height = height;
        const ctx = canvas.getContext('2d');
        ctx.drawImage(img, 0, 0, width, height);

        const dataUrl = canvas.toDataURL('image/jpeg', 0.85); // Compress it
        handleUpload(dataUrl);
      };
      img.src = event.target.result;
    };
    reader.readAsDataURL(file);
  }, [handleUpload]);

  const handleFileChange = useCallback((e) => {
    setError('');
    const file = e.target.files[0];
    if (file) {
      processFile(file);
    }
    // Zresetowanie inputu, aby móc wgrać ten sam plik ponownie, jeśli zajdzie potrzeba
    e.target.value = null;
  }, [processFile]);

  const handleCancelPending = useCallback(async () => {
    setUploading(true);
    setError('');
    setSuccess('');
    try {
      await cancelPendingAvatar();
      setSuccess('Prośba o nowy avatar została anulowana.');
      await fetchProfile();
    } catch {
      setError('Nie udało się anulować prośby.');
    } finally {
      setUploading(false);
    }
  }, [fetchProfile]);

  return createPortal(
    <div className="modal-overlay fade-in">
      <div className="modal-content glass-panel">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.5rem' }}>
          <h2 style={{ margin: 0, display: 'flex', alignItems: 'center', gap: '8px' }}>
            <FaCamera color="var(--accent)" /> Twój profil
          </h2>
          <button className="icon-btn red" onClick={onClose} title="Zamknij"><FaTimes/></button>
        </div>

        {loading ? (
          <div className="loader-container" style={{ minHeight: '150px' }}><div className="loader"/></div>
        ) : profile ? (
          <div className="profile-details">
            {error && <div className="error-message">{error}</div>}
            {success && <div className="admin-toast success" style={{position: 'relative', bottom: 0, right: 0, marginBottom: '1rem', animation:'none'}}><FaCheck size={14}/> {success}</div>}
            
            <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: '1rem', marginBottom: '2rem' }}>
              <UserAvatar user={profile} size={100} />
              
              <div style={{ textAlign: 'center' }}>
                <h3 style={{ fontSize: '1.2rem', marginBottom: '0.25rem' }}>{profile.username}</h3>
                <span className="role-badge rb-work">{profile.role}</span>
              </div>
            </div>

            <div className="avatar-upload-section">
              {profile.hasPendingAvatar ? (
                <div className="pending-notice" style={{ background: 'rgba(233,168,76,0.1)', padding: '1.25rem', borderRadius: 'var(--radius-md)', border: '1px solid rgba(233,168,76,0.3)', textAlign: 'center' }}>
                  <FaClock size={24} color="#e9a84c" style={{ marginBottom: '8px' }} />
                  <h4 style={{ color: '#e9a84c', marginBottom: '4px' }}>Zdjęcie oczekuje na weryfikację</h4>
                  <p style={{ fontSize: '0.85rem', color: 'var(--text-muted)', marginBottom: '1rem' }}>Twój nowy avatar został przesłany i czeka na akceptację właściciela gospodarstwa.</p>
                  
                  <button className="btn-danger" onClick={handleCancelPending} disabled={uploading}>
                    {uploading ? 'Anulowanie...' : <><FaTrash /> Anuluj prośbę</>}
                  </button>
                </div>
              ) : (
                <div 
                  className="upload-dropzone"
                  onClick={() => fileInputRef.current.click()}
                  style={{
                    border: '2px dashed var(--primary)',
                    borderRadius: 'var(--radius-md)',
                    padding: '2rem',
                    textAlign: 'center',
                    cursor: 'pointer',
                    background: 'rgba(74,124,89,0.05)',
                    transition: 'all 0.2s'
                  }}
                  onMouseOver={(e) => e.currentTarget.style.background = 'rgba(74,124,89,0.1)'}
                  onMouseOut={(e) => e.currentTarget.style.background = 'rgba(74,124,89,0.05)'}
                >
                  <input 
                    type="file" 
                    accept="image/jpeg, image/png, image/webp" 
                    ref={fileInputRef} 
                    style={{ display: 'none' }} 
                    onChange={handleFileChange}
                  />
                  <FaUpload size={28} color="var(--primary)" style={{ marginBottom: '10px' }} />
                  <h4>Zmień zdjęcie profilowe</h4>
                  <p style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>Kliknij, aby wybrać zdjęcie z dysku. Maksymalnie ok 5 MB (zostanie zmniejszone automatycznie).</p>
                  {uploading && <p style={{ color: 'var(--accent)', marginTop: '10px' }}>Przetwarzanie i wysyłanie...</p>}
                </div>
              )}
            </div>
          </div>
        ) : (
          <div style={{ textAlign: 'center', color: 'var(--text-muted)' }}>Nie udało się załadować danych.</div>
        )}
      </div>
    </div>,
    document.body
  );
}
