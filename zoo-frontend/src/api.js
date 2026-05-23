import axios from 'axios';

export const api = axios.create({
  baseURL: 'http://localhost:5065/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// dołącza totek do zapytania
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const login = (credentials) => api.post('/auth/login', credentials);
export const getAnimals = () => api.get('/animals');
export const getAnimal = (id) => api.get(`/animals/${id}`);
export const createAnimal = (animal) => api.post('/animals', animal);
export const updateAnimal = (id, animal) => api.put(`/animals/${id}`, animal);
export const deleteAnimal = (id) => api.delete(`/animals/${id}`);

// Admin – user management
export const getUsers = () => api.get('/users');
export const createUser = (data) => api.post('/users', data);
export const updateUserRole = (id, role) => api.put(`/users/${id}/role`, { role });
export const updateUserPassword = (id, newPassword) => api.put(`/users/${id}/password`, { newPassword });
export const updateUserPermissions = (id, perms) => api.put(`/users/${id}/permissions`, perms);
export const deleteUser = (id) => api.delete(`/users/${id}`);

// Admin – stats
export const getAdminStats = () => api.get('/users/stats');

// Admin – avatar approvals
export const getPendingAvatars = () => api.get('/users/pending-avatars');
export const approveAvatar = (id) => api.put(`/users/${id}/approve-avatar`);
export const rejectAvatar = (id) => api.put(`/users/${id}/reject-avatar`);

// Profile – current user
export const getMyProfile = () => api.get('/profile/me');
export const uploadAvatar = (avatarData) => api.put('/profile/avatar', { avatarData });
export const cancelPendingAvatar = () => api.delete('/profile/avatar/pending');

// Audit log
export const getAuditLogs = (params = {}) => api.get('/audit', { params });
export const clearAuditLogs = () => api.delete('/audit');

// Działki rolne (GeoJSON / mapa)
export const getParcels = () =>
  api.get('/parcels', { headers: { Accept: 'application/json' } });

export const importParcels = (file) => {
  const formData = new FormData();
  formData.append('file', file);
  return api.post('/parcels/import', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  });
};

export const assignFarmParcel = (body) => api.post('/farm-parcels', body);
export const getFarms = () => api.get('/farms');

