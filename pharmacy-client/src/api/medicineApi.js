import { request, API_BASE } from './client';

const medicineApi = {
  getAll(search = '') {
    const url = search
      ? `${API_BASE}/api/medicines?search=${encodeURIComponent(search)}`
      : `${API_BASE}/api/medicines`;
    return request(url);
  },

  add(medicine) {
    return request(`${API_BASE}/api/medicines`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(medicine),
    });
  },
};

export default medicineApi;
