import React, { useState, useCallback } from 'react';
import { useAuth } from '../../context/AuthContext';
import Navbar from './Navbar';
import MedicineList from '../../pages/medicines/MedicineList';
import AddMedicine from '../../pages/medicines/AddMedicine';
import SalesPage from '../../pages/sales/SalesPage';

export default function DashboardLayout() {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState('list');
  const [refreshKey, setRefreshKey] = useState(0);

  const handleMedicineAdded = useCallback(() => {
    setRefreshKey((k) => k + 1);
  }, []);

  const canManage = user.role === 'Admin' || user.role === 'Manager';

  return (
    <div className="app">
      <Navbar activeTab={activeTab} onTabChange={setActiveTab} />

      <main className="main-content">
        {activeTab === 'list' && (
          <section>
            <h2>Medicines in Stock</h2>
            <MedicineList refreshKey={refreshKey} />
          </section>
        )}
        {activeTab === 'add' && canManage && (
          <section>
            <h2>Add New Medicine</h2>
            <AddMedicine onAdded={handleMedicineAdded} />
          </section>
        )}
        {activeTab === 'sales' && (
          <section>
            <h2>Sales Management</h2>
            <SalesPage />
          </section>
        )}
      </main>
    </div>
  );
}
