import React, { useState, useEffect, useCallback } from 'react';
import { medicineApi, saleApi } from '../../api';
import { formatDateTime, formatPrice } from '../../utils/formatters';

export default function SalesPage() {
  const [sales, setSales] = useState([]);
  const [medicines, setMedicines] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [form, setForm] = useState({ medicineId: '', quantity: '' });

  const loadData = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const [salesData, medsData] = await Promise.all([
        saleApi.getAll(),
        medicineApi.getAll(),
      ]);
      setSales(salesData);
      setMedicines(medsData);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setSubmitting(true);

    try {
      await saleApi.add({
        medicineId: form.medicineId,
        quantity: parseInt(form.quantity, 10),
      });
      setSuccess('Sale recorded successfully!');
      setForm({ medicineId: '', quantity: '' });
      await loadData();
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <p className="loading">Loading...</p>;

  return (
    <div className="sales-page">
      <div className="sale-form-section">
        <h3>Record a Sale</h3>
        {error && <div className="error-message">{error}</div>}
        {success && <div className="success-message">{success}</div>}

        <form onSubmit={handleSubmit} className="sale-form">
          <div className="form-group">
            <label htmlFor="medicineId">Medicine *</label>
            <select
              id="medicineId"
              value={form.medicineId}
              onChange={(e) =>
                setForm((prev) => ({ ...prev, medicineId: e.target.value }))
              }
              required
            >
              <option value="">-- Select Medicine --</option>
              {medicines
                .filter((m) => m.quantity > 0)
                .map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.fullName} (Stock: {m.quantity}, Price: {formatPrice(m.price)})
                  </option>
                ))}
            </select>
          </div>

          <div className="form-group">
            <label htmlFor="saleQty">Quantity *</label>
            <input
              id="saleQty"
              type="number"
              min={1}
              max={
                form.medicineId
                  ? medicines.find((m) => m.id === form.medicineId)?.quantity || 1
                  : 1
              }
              value={form.quantity}
              onChange={(e) =>
                setForm((prev) => ({ ...prev, quantity: e.target.value }))
              }
              required
              placeholder="Enter quantity"
            />
          </div>

          <button
            type="submit"
            className="btn btn-primary"
            disabled={submitting}
          >
            {submitting ? 'Recording...' : 'Record Sale'}
          </button>
        </form>
      </div>

      <h3>Sales History</h3>
      {sales.length === 0 ? (
        <p className="no-data">No sales recorded yet.</p>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>Medicine</th>
              <th>Quantity</th>
              <th>Unit Price</th>
              <th>Total</th>
              <th>Date</th>
            </tr>
          </thead>
          <tbody>
            {sales.map((sale) => (
              <tr key={sale.id}>
                <td>{sale.medicineName}</td>
                <td>{sale.quantity}</td>
                <td>{formatPrice(sale.unitPrice)}</td>
                <td>{formatPrice(sale.quantity * sale.unitPrice)}</td>
                <td>{formatDateTime(sale.saleDate)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
