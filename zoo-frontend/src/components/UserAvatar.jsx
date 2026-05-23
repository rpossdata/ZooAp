import { FaClock } from 'react-icons/fa';

export default function UserAvatar({ user, size = 32, onClick, className = '' }) {
  const hasImage = !!user?.avatarData;
  const showPendingAction = user?.hasPendingAvatar;
  
  const initials = user?.username ? user.username[0].toUpperCase() : '?';

  return (
    <div 
      className={`user-avatar-wrapper ${className}`} 
      onClick={onClick}
      style={{ 
        width: size, 
        height: size, 
        cursor: onClick ? 'pointer' : 'default',
        position: 'relative'
      }}
    >
      {hasImage ? (
        <img 
          src={user.avatarData} 
          alt={user.username} 
          className="user-avatar-img"
          style={{ width: '100%', height: '100%', borderRadius: '50%', objectFit: 'cover' }}
        />
      ) : (
        <div 
          className="user-avatar-initials"
          style={{ 
            width: '100%', height: '100%', borderRadius: '50%',
            display: 'flex', alignItems: 'center', justifyContent: 'center',
            background: 'linear-gradient(135deg, #4a7c59, #90d4a0)',
            color: '#fff', fontSize: size * 0.45, fontWeight: 700
          }}
        >
          {initials}
        </div>
      )}

      {showPendingAction && (
        <div 
          className="pending-badge" 
          title="Zdjęcie oczekuje na zatwierdzenie"
          style={{
            position: 'absolute', bottom: -2, right: -2,
            background: '#e9a84c', color: '#1a1f16',
            borderRadius: '50%', padding: '2px',
            display: 'flex', alignItems: 'center', justifyContent: 'center',
            boxShadow: '0 0 0 2px var(--bg-card)'
          }}
        >
          <FaClock size={size * 0.3} />
        </div>
      )}
    </div>
  );
}
