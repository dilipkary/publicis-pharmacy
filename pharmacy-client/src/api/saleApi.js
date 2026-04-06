import { request, API_BASE } from './client';

const saleApi = {
  getAll() {
    return request(`${API_BASE}/api/sales`);
  },

  add(sale) {
    return request(`${API_BASE}/api/sales`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(sale),
    });
  },
};

export default saleApi;
