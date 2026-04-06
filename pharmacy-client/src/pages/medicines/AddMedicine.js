import React, { useState } from 'react';
import { medicineApi } from '../../api';

const emptyForm = {
  fullName: '',
  notes: '',
  expiryDate: '',
  quantity: '',
  price: '',
  brand: '',
};

export default function AddMedicine({ onAdded }) {
  const [form, setForm] = useState(emptyForm);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setSubmitting(true);

    try {
      const payload = {
        fullName: form.fullName.trim(),
        notes: form.notes.trim(),
        expiryDate: new Date(form.expiryDate).toISOString(),
        quantity: parseInt(form.quantity, 10),
        price: parseFloat(parseFloat(form.price).toFixed(2)),
        brand: form.brand.trim(),
      };

      await medicineApi.add(payload);
      setSuccess('Medicine added successfully!');
      setForm(emptyForm);
      if (onAdded) onAdded();
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="add-medicine">
      <form onSubmit={handleSubmit}>
        {error && <div className="error-message">{error}</div>}
        {success && <div className="success-message">{success}</div>}

        <div className="form-grid">
          <div className="form-group">
            <label htmlFor="fullName">Full Name *</label>
            <input
              id="fullName"
              name="fullName"
              type="text"
              required
              maxLength={200}
              value={form.fullName}
              onChange={handleChange}
              placeholder="e.g. Paracetamol 500mg"
            />
          </div>

          <div className="form-group">
            <label htmlFor="brand">Brand *</label>
            <input
              id="brand"
              name="brand"
              type="text"
              required
              maxLength={200}
              value={form.brand}
              onChange={handleChange}
              placeholder="e.g. GSK"
            />
          </div>

          <div className="form-group">
            <label htmlFor="expiryDate">Expiry Date *</label>
            <input
              id="expiryDate"
              name="expiryDate"
              type="date"
              required
              value={form.expiryDate}
              onChange={handleChange}
            />
          </div>

          <div className="form-group">
            <label htmlFor="quantity">Quantity *</label>
            <input
              id="quantity"
              name="quantity"
              type="number"
              required
              min={0}
              value={form.quantity}
              onChange={handleChange}
              placeholder="e.g. 100"
            />
          </div>

          <div className="form-group">
            <label htmlFor="price">Price ($) *</label>
            <input
              id="price"
              name="price"
              type="number"
              required
              min={0}
              step="0.01"
              value={form.price}
              onChange={handleChange}
              placeholder="e.g. 9.99"
            />
          </div>

          <div className="form-group full-width">
            <label htmlFor="notes">Notes</label>
            <textarea
              id="notes"
              name="notes"
              maxLength={1000}
              rows={3}
              value={form.notes}
              onChange={handleChange}
              placeholder="Optional notes about this medicine"
            />
          </div>
        </div>

        <button type="submit" className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Adding...' : 'Add Medicine'}
        </button>
      </form>
    </div>
  );
}
