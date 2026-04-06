import React, { useState, useEffect, useCallback } from 'react';
import { medicineApi } from '../../api';
import useDebounce from '../../hooks/useDebounce';
import { formatDate, formatPrice } from '../../utils/formatters';

export default function MedicineList({ refreshKey, onSellClick }) {
  const [medicines, setMedicines] = useState([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const debouncedSearch = useDebounce(search, 400);

  const loadMedicines = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const data = await medicineApi.getAll(debouncedSearch);
      setMedicines(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [debouncedSearch]);

  useEffect(() => {
    loadMedicines();
  }, [loadMedicines, refreshKey]);

  const getRowStyle = (medicine) => {
    const expiryDate = new Date(medicine.expiryDate);
    const now = new Date();
    const diffDays = Math.ceil((expiryDate - now) / (1000 * 60 * 60 * 24));

    if (diffDays < 30) {
      return { backgroundColor: '#ffcccc' };
    }
    if (medicine.quantity < 10) {
      return { backgroundColor: '#ffffcc' };
    }
    return {};
  };

  return (
    <div className="medicine-list">
      <div className="search-bar">
        <input
          type="text"
          placeholder="Search by medicine name..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      <div className="legend">
        <span className="legend-item">
          <span className="legend-color legend-red"></span> Expiry &lt; 30 days
        </span>
        <span className="legend-item">
          <span className="legend-color legend-yellow"></span> Stock &lt; 10
        </span>
      </div>

      {error && <div className="error-message">{error}</div>}
      {loading ? (
        <p className="loading">Loading medicines...</p>
      ) : medicines.length === 0 ? (
        <p className="no-data">No medicines found.</p>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>Full Name</th>
              <th>Brand</th>
              <th>Expiry Date</th>
              <th>Quantity</th>
              <th>Price</th>
              {onSellClick && <th>Action</th>}
            </tr>
          </thead>
          <tbody>
            {medicines.map((med) => (
              <tr key={med.id} style={getRowStyle(med)}>
                <td>{med.fullName}</td>
                <td>{med.brand}</td>
                <td>{formatDate(med.expiryDate)}</td>
                <td>{med.quantity}</td>
                <td>{formatPrice(med.price)}</td>
                {onSellClick && (
                  <td>
                    <button
                      className="btn btn-small btn-sell"
                      onClick={() => onSellClick(med)}
                      disabled={med.quantity === 0}
                    >
                      Sell
                    </button>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
