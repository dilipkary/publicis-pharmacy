const API_BASE = process.env.REACT_APP_API_URL || '';
const REQUEST_TIMEOUT_MS = 15000;

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

function getAuthHeaders() {
  const stored = localStorage.getItem('pharmacy_user');
  if (stored) {
    const { token } = JSON.parse(stored);
    if (token) return { Authorization: `Bearer ${token}` };
  }
  return {};
}

export async function request(url, options = {}) {
  const controller = new AbortController();
  const timeoutId = setTimeout(() => controller.abort(), REQUEST_TIMEOUT_MS);

  const headers = { ...getAuthHeaders(), ...options.headers };

  try {
    const res = await fetch(url, { ...options, headers, signal: controller.signal });

    if (res.status === 401) {
      localStorage.removeItem('pharmacy_user');
      window.location.reload();
      throw new ApiError('Session expired. Please login again.', 401);
    }

    if (!res.ok) {
      const body = await res.json().catch(() => ({}));
      const message = body.error || body.title || `Request failed (${res.status})`;
      throw new ApiError(message, res.status);
    }

    return res.json();
  } catch (err) {
    if (err.name === 'AbortError') {
      throw new ApiError('Request timed out. Please try again.', 0);
    }
    throw err;
  } finally {
    clearTimeout(timeoutId);
  }
}

export { API_BASE };
